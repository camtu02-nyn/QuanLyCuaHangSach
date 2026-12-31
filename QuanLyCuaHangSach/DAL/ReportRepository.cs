using Microsoft.Data.SqlClient;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.DAL;

public sealed class ReportRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ReportRepository(DbConnectionFactory connectionFactory) =>
        _connectionFactory = connectionFactory;

    public IReadOnlyList<BaoCaoDoanhThu> Revenue(DateTime from, DateTime to)
    {
        const string sql = """
            SELECT CONVERT(date, NgayLap) AS Ngay, COUNT(*) AS SoHoaDon,
                   SUM(TongTien - GiamGia) AS DoanhThu
            FROM dbo.HoaDon
            WHERE NgayLap >= @From AND NgayLap < @To
            GROUP BY CONVERT(date, NgayLap)
            ORDER BY Ngay;
            """;
        using var connection = _connectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@From", from.Date);
        command.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        connection.Open();
        using var reader = command.ExecuteReader();
        var result = new List<BaoCaoDoanhThu>();
        while (reader.Read())
            result.Add(
                new BaoCaoDoanhThu
                {
                    Ngay = (DateTime)reader["Ngay"],
                    SoHoaDon = (int)reader["SoHoaDon"],
                    DoanhThu = (decimal)reader["DoanhThu"],
                }
            );
        return result;
    }

    public IReadOnlyList<SachBanChay> BestSellers(DateTime from, DateTime to, int limit)
    {
        const string sql = """
            SELECT TOP (@Limit) s.MaSach, s.TenSach, SUM(ct.SoLuong) AS SoLuongBan,
                   SUM(ct.ThanhTien) AS DoanhThu
            FROM dbo.ChiTietHoaDon ct
            JOIN dbo.HoaDon hd ON hd.MaHD = ct.MaHD
            JOIN dbo.Sach s ON s.MaSach = ct.MaSach
            WHERE hd.NgayLap >= @From AND hd.NgayLap < @To
            GROUP BY s.MaSach, s.TenSach
            ORDER BY SoLuongBan DESC, DoanhThu DESC;
            """;
        using var connection = _connectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Limit", limit);
        command.Parameters.AddWithValue("@From", from.Date);
        command.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        connection.Open();
        using var reader = command.ExecuteReader();
        var result = new List<SachBanChay>();
        while (reader.Read())
            result.Add(
                new SachBanChay
                {
                    MaSach = (int)reader["MaSach"],
                    TenSach = (string)reader["TenSach"],
                    SoLuongBan = Convert.ToInt32(reader["SoLuongBan"]),
                    DoanhThu = (decimal)reader["DoanhThu"],
                }
            );
        return result;
    }

    public IReadOnlyList<Sach> LowStock(int threshold)
    {
        const string sql =
            "SELECT MaSach, TenSach, GiaNhap, GiaBan, SoLuongTon FROM dbo.Sach WHERE SoLuongTon < @Threshold ORDER BY SoLuongTon;";
        using var connection = _connectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Threshold", threshold);
        connection.Open();
        using var reader = command.ExecuteReader();
        var result = new List<Sach>();
        while (reader.Read())
            result.Add(
                new Sach
                {
                    MaSach = (int)reader["MaSach"],
                    TenSach = (string)reader["TenSach"],
                    GiaNhap = (decimal)reader["GiaNhap"],
                    GiaBan = (decimal)reader["GiaBan"],
                    SoLuongTon = (int)reader["SoLuongTon"],
                }
            );
        return result;
    }

    public IReadOnlyList<InvoiceReportRow> InvoiceDetails(DateTime from, DateTime to)
    {
        const string sql = """
            SELECT hd.NgayLap, hd.MaHD, hd.TenKhachHang, hd.SdtKhachHang,
                   s.TenSach, ct.SoLuong, hd.PhuongThucThanhToan,
                   ct.ThanhTien AS GiaGoc,
                   CONVERT(decimal(18,2), CASE WHEN invoice.TotalBeforeDiscount = 0 THEN 0
                       ELSE hd.GiamGia * ct.ThanhTien / invoice.TotalBeforeDiscount END) AS ApVoucher,
                   CONVERT(decimal(18,2), ct.ThanhTien - CASE WHEN invoice.TotalBeforeDiscount = 0 THEN 0
                       ELSE hd.GiamGia * ct.ThanhTien / invoice.TotalBeforeDiscount END) AS GiaSauGiam
            FROM dbo.HoaDon hd
            JOIN dbo.ChiTietHoaDon ct ON ct.MaHD = hd.MaHD
            JOIN dbo.Sach s ON s.MaSach = ct.MaSach
            CROSS APPLY (SELECT SUM(ct2.ThanhTien) AS TotalBeforeDiscount
                         FROM dbo.ChiTietHoaDon ct2 WHERE ct2.MaHD = hd.MaHD) invoice
            WHERE hd.NgayLap >= @From AND hd.NgayLap < @To
            ORDER BY CONVERT(date, hd.NgayLap), hd.MaHD, s.TenSach;
            """;
        using var connection = _connectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@From", from.Date);
        command.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        connection.Open();
        using var reader = command.ExecuteReader();
        var result = new List<InvoiceReportRow>();
        while (reader.Read())
        {
            result.Add(
                new InvoiceReportRow
                {
                    NgayLap = (DateTime)reader["NgayLap"],
                    MaHD = (int)reader["MaHD"],
                    TenKhachHang = reader["TenKhachHang"] as string ?? "",
                    SdtKhachHang = reader["SdtKhachHang"] as string ?? "",
                    TenSach = (string)reader["TenSach"],
                    SoLuong = (int)reader["SoLuong"],
                    PhuongThucThanhToan = reader["PhuongThucThanhToan"] as string ?? "Tiền mặt",
                    GiaGoc = (decimal)reader["GiaGoc"],
                    ApVoucher = (decimal)reader["ApVoucher"],
                    GiaSauGiam = (decimal)reader["GiaSauGiam"],
                }
            );
        }
        return result;
    }
}
