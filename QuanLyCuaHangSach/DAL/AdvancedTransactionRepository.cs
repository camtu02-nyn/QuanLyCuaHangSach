using System.Text.Json;
using Microsoft.Data.SqlClient;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.DAL;

public sealed class AdvancedTransactionRepository
{
    private readonly DbConnectionFactory _factory;

    public AdvancedTransactionRepository(DbConnectionFactory factory) => _factory = factory;

    public (int InvoiceId, decimal Change) Sell(
        int userId,
        string? customerName,
        string? phone,
        decimal discount,
        decimal cash,
        string paymentMethod,
        IReadOnlyCollection<CartItem> items
    )
    {
        using var connection = _factory.Create();
        using var command = new SqlCommand("dbo.usp_BanHangNhieuDong", connection)
        {
            CommandType = System.Data.CommandType.StoredProcedure,
        };
        command.Parameters.AddWithValue("@MaND", userId);
        command.Parameters.AddWithValue("@TenKhachHang", (object?)customerName ?? DBNull.Value);
        command.Parameters.AddWithValue("@SdtKhachHang", (object?)phone ?? DBNull.Value);
        command.Parameters.AddWithValue("@GiamGia", discount);
        command.Parameters.AddWithValue("@TienKhachDua", cash);
        command.Parameters.AddWithValue("@PhuongThucThanhToan", paymentMethod);
        command.Parameters.AddWithValue(
            "@ChiTietJson",
            JsonSerializer.Serialize(items.Select(x => new { x.MaSach, x.SoLuong }))
        );
        var id = new SqlParameter("@MaHD", System.Data.SqlDbType.Int)
        {
            Direction = System.Data.ParameterDirection.Output,
        };
        var change = new SqlParameter("@TienThua", System.Data.SqlDbType.Decimal)
        {
            Precision = 18,
            Scale = 2,
            Direction = System.Data.ParameterDirection.Output,
        };
        command.Parameters.Add(id);
        command.Parameters.Add(change);
        connection.Open();
        command.ExecuteNonQuery();
        return ((int)id.Value, (decimal)change.Value);
    }

    public int Import(int userId, int supplierId, IReadOnlyCollection<ImportItem> items)
    {
        using var connection = _factory.Create();
        using var command = new SqlCommand("dbo.usp_NhapKhoNhieuDong", connection)
        {
            CommandType = System.Data.CommandType.StoredProcedure,
        };
        command.Parameters.AddWithValue("@MaND", userId);
        command.Parameters.AddWithValue("@MaNCC", supplierId);
        command.Parameters.AddWithValue(
            "@ChiTietJson",
            JsonSerializer.Serialize(
                items.Select(x => new
                {
                    x.MaSach,
                    x.SoLuongNhap,
                    x.DonGiaNhap,
                })
            )
        );
        var id = new SqlParameter("@MaPhieuNhap", System.Data.SqlDbType.Int)
        {
            Direction = System.Data.ParameterDirection.Output,
        };
        command.Parameters.Add(id);
        connection.Open();
        command.ExecuteNonQuery();
        return (int)id.Value;
    }

    public IReadOnlyList<ImportHistory> ImportHistory()
    {
        const string sql = """
            SELECT pn.MaPhieuNhap, pn.NgayNhap, ncc.TenNCC,
                   tk.HoTen AS NguoiNhap, pn.TongTien
            FROM dbo.PhieuNhap pn
            INNER JOIN dbo.NhaCungCap ncc ON ncc.MaNCC = pn.MaNCC
            INNER JOIN dbo.TaiKhoan tk ON tk.MaND = pn.MaND
            ORDER BY pn.NgayNhap DESC, pn.MaPhieuNhap DESC;
            """;

        using var connection = _factory.Create();
        using var command = new SqlCommand(sql, connection);
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<ImportHistory>();
        while (reader.Read())
        {
            result.Add(
                new ImportHistory
                {
                    MaPhieuNhap = (int)reader["MaPhieuNhap"],
                    NgayNhap = (DateTime)reader["NgayNhap"],
                    TenNhaCungCap = (string)reader["TenNCC"],
                    NguoiNhap = (string)reader["NguoiNhap"],
                    TongTien = (decimal)reader["TongTien"],
                }
            );
        }

        return result;
    }
}
