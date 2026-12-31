using Microsoft.Data.SqlClient;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.DAL;

public sealed class EmployeeRepository
{
    private readonly DbConnectionFactory _factory;

    public EmployeeRepository(DbConnectionFactory factory) => _factory = factory;

    public IReadOnlyList<NhanVien> All(bool includeInactive = true)
    {
        const string sql =
            "SELECT MaNhanVien, HoTen, SoDienThoai, DiaChi, CongViec, LuongTheoGio, HinhAnh, DangLamViec FROM dbo.NhanVien WHERE @IncludeInactive = 1 OR DangLamViec = 1 ORDER BY DangLamViec DESC, HoTen;";
        using var connection = _factory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IncludeInactive", includeInactive ? 1 : 0);
        connection.Open();
        using var reader = command.ExecuteReader();
        var result = new List<NhanVien>();
        while (reader.Read())
            result.Add(ReadEmployee(reader));
        return result;
    }

    public int Save(NhanVien employee)
    {
        const string insert =
            "INSERT dbo.NhanVien(HoTen,SoDienThoai,DiaChi,CongViec,LuongTheoGio,HinhAnh,DangLamViec) VALUES(@Name,@Phone,@Address,@Job,@Rate,@Image,@Active); SELECT CAST(SCOPE_IDENTITY() AS INT);";
        const string update =
            "UPDATE dbo.NhanVien SET HoTen=@Name,SoDienThoai=@Phone,DiaChi=@Address,CongViec=@Job,LuongTheoGio=@Rate,HinhAnh=@Image,DangLamViec=@Active WHERE MaNhanVien=@Id; SELECT @Id;";
        using var connection = _factory.Create();
        using var command = new SqlCommand(employee.MaNhanVien == 0 ? insert : update, connection);
        command.Parameters.AddWithValue("@Id", employee.MaNhanVien);
        command.Parameters.AddWithValue("@Name", employee.HoTen);
        command.Parameters.AddWithValue("@Phone", (object?)employee.SoDienThoai ?? DBNull.Value);
        command.Parameters.AddWithValue("@Address", (object?)employee.DiaChi ?? DBNull.Value);
        command.Parameters.AddWithValue("@Job", employee.CongViec);
        command.Parameters.AddWithValue("@Rate", employee.LuongTheoGio);
        command.Parameters.AddWithValue("@Image", (object?)employee.HinhAnh ?? DBNull.Value);
        command.Parameters.AddWithValue("@Active", employee.DangLamViec);
        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Deactivate(int id)
    {
        using var connection = _factory.Create();
        using var command = new SqlCommand(
            "UPDATE dbo.NhanVien SET DangLamViec = 0 WHERE MaNhanVien = @Id;",
            connection
        );
        command.Parameters.AddWithValue("@Id", id);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Punch(int employeeId, DateTime now)
    {
        const string sql = """
            IF NOT EXISTS (SELECT 1 FROM dbo.ChamCong WHERE MaNhanVien = @EmployeeId AND NgayLam = @Date)
                INSERT dbo.ChamCong(MaNhanVien, NgayLam, GioVao, SoGioLam) VALUES(@EmployeeId, @Date, @Now, 0);
            ELSE IF EXISTS (SELECT 1 FROM dbo.ChamCong WHERE MaNhanVien = @EmployeeId AND NgayLam = @Date AND GioRa IS NULL)
                UPDATE dbo.ChamCong
                SET GioRa = @Now,
                    SoGioLam = CONVERT(DECIMAL(5,2), FLOOR(DATEDIFF(MINUTE, GioVao, @Now) / 60.0) +
                        CASE WHEN DATEDIFF(MINUTE, GioVao, @Now) % 60 > 30 THEN 1.0
                             WHEN DATEDIFF(MINUTE, GioVao, @Now) % 60 > 15 THEN 0.5 ELSE 0 END)
                WHERE MaNhanVien = @EmployeeId AND NgayLam = @Date;
            ELSE THROW 53001, N'Hôm nay bạn đã chấm công đủ vào và ra.', 1;
            """;
        using var connection = _factory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@EmployeeId", employeeId);
        command.Parameters.AddWithValue("@Date", now.Date);
        command.Parameters.AddWithValue("@Now", now.TimeOfDay);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public IReadOnlyList<ChamCong> Attendance(DateTime? from, DateTime? to, string? job)
    {
        const string sql = """
            SELECT cc.MaChamCong, cc.MaNhanVien, nv.HoTen, nv.CongViec, cc.NgayLam,
                   cc.GioVao, cc.GioRa, cc.SoGioLam, nv.LuongTheoGio
            FROM dbo.ChamCong cc JOIN dbo.NhanVien nv ON nv.MaNhanVien = cc.MaNhanVien
            WHERE (@From IS NULL OR cc.NgayLam >= @From)
              AND (@To IS NULL OR cc.NgayLam <= @To)
              AND (@Job = N'' OR nv.CongViec = @Job)
            ORDER BY cc.NgayLam DESC, nv.HoTen;
            """;
        using var connection = _factory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@From", (object?)from?.Date ?? DBNull.Value);
        command.Parameters.AddWithValue("@To", (object?)to?.Date ?? DBNull.Value);
        command.Parameters.AddWithValue("@Job", job ?? "");
        connection.Open();
        using var reader = command.ExecuteReader();
        var result = new List<ChamCong>();
        while (reader.Read())
            result.Add(
                new ChamCong
                {
                    MaChamCong = (int)reader["MaChamCong"],
                    MaNhanVien = (int)reader["MaNhanVien"],
                    HoTen = (string)reader["HoTen"],
                    CongViec = (string)reader["CongViec"],
                    NgayLam = (DateTime)reader["NgayLam"],
                    GioVao = reader["GioVao"] as TimeSpan?,
                    GioRa = reader["GioRa"] as TimeSpan?,
                    SoGioLam = (decimal)reader["SoGioLam"],
                    LuongTheoGio = (decimal)reader["LuongTheoGio"],
                }
            );
        return result;
    }

    public void SaveAttendance(
        int employeeId,
        DateTime date,
        TimeSpan? start,
        TimeSpan? end,
        decimal hours
    )
    {
        const string sql = """
            IF EXISTS (SELECT 1 FROM dbo.ChamCong WHERE MaNhanVien = @EmployeeId AND NgayLam = @Date)
                UPDATE dbo.ChamCong SET GioVao = @Start, GioRa = @End, SoGioLam = @Hours WHERE MaNhanVien = @EmployeeId AND NgayLam = @Date;
            ELSE
                INSERT dbo.ChamCong(MaNhanVien, NgayLam, GioVao, GioRa, SoGioLam) VALUES(@EmployeeId, @Date, @Start, @End, @Hours);
            """;
        using var connection = _factory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@EmployeeId", employeeId);
        command.Parameters.AddWithValue("@Date", date.Date);
        command.Parameters.AddWithValue("@Start", (object?)start ?? DBNull.Value);
        command.Parameters.AddWithValue("@End", (object?)end ?? DBNull.Value);
        command.Parameters.AddWithValue("@Hours", hours);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public IReadOnlyList<BangLuongNhanVien> Payroll(DateTime from, DateTime to, string? job)
    {
        const string sql = """
            SELECT nv.MaNhanVien, nv.HoTen, nv.CongViec, nv.LuongTheoGio,
                   COALESCE(SUM(cc.SoGioLam), 0) AS TongGioLam
            FROM dbo.NhanVien nv LEFT JOIN dbo.ChamCong cc ON cc.MaNhanVien = nv.MaNhanVien AND cc.NgayLam >= @From AND cc.NgayLam <= @To
            WHERE (@Job = N'' OR nv.CongViec = @Job)
            GROUP BY nv.MaNhanVien, nv.HoTen, nv.CongViec, nv.LuongTheoGio
            ORDER BY nv.HoTen;
            """;
        using var connection = _factory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@From", from.Date);
        command.Parameters.AddWithValue("@To", to.Date);
        command.Parameters.AddWithValue("@Job", job ?? "");
        connection.Open();
        using var reader = command.ExecuteReader();
        var result = new List<BangLuongNhanVien>();
        while (reader.Read())
            result.Add(
                new BangLuongNhanVien
                {
                    MaNhanVien = (int)reader["MaNhanVien"],
                    HoTen = (string)reader["HoTen"],
                    CongViec = (string)reader["CongViec"],
                    LuongTheoGio = (decimal)reader["LuongTheoGio"],
                    TongGioLam = (decimal)reader["TongGioLam"],
                }
            );
        return result;
    }

    private static NhanVien ReadEmployee(SqlDataReader reader) =>
        new()
        {
            MaNhanVien = (int)reader["MaNhanVien"],
            HoTen = (string)reader["HoTen"],
            SoDienThoai = reader["SoDienThoai"] as string,
            DiaChi = reader["DiaChi"] as string,
            CongViec = (string)reader["CongViec"],
            LuongTheoGio = (decimal)reader["LuongTheoGio"],
            HinhAnh = reader["HinhAnh"] as string,
            DangLamViec = (bool)reader["DangLamViec"],
        };
}
