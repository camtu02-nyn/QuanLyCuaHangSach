using Microsoft.Data.SqlClient;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.DAL;

public sealed class SachRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public SachRepository(DbConnectionFactory connectionFactory) =>
        _connectionFactory = connectionFactory;

    public IReadOnlyList<Sach> Search(string? keyword)
    {
        const string sql = """
            SELECT s.MaSach, s.TenSach, s.MaLoai, tl.TenLoai, s.MaTacGia, tg.TenTacGia,
                   s.MaNXB, nxb.TenNXB, s.GiaNhap, s.GiaBan, s.SoLuongTon, s.NamXuatBan, s.HinhAnh, s.MoTa
            FROM dbo.Sach s
            JOIN dbo.TheLoai tl ON tl.MaLoai = s.MaLoai
            JOIN dbo.TacGia tg ON tg.MaTacGia = s.MaTacGia
            JOIN dbo.NhaXuatBan nxb ON nxb.MaNXB = s.MaNXB
            WHERE @Keyword = N'' OR s.TenSach LIKE @Search OR tg.TenTacGia LIKE @Search
               OR tl.TenLoai LIKE @Search OR nxb.TenNXB LIKE @Search OR CONVERT(varchar(20), s.MaSach) = @Keyword
            ORDER BY s.TenSach;
            """;
        var result = new List<Sach>();
        var value = keyword?.Trim() ?? "";
        using var connection = _connectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Keyword", value);
        command.Parameters.AddWithValue("@Search", $"%{value}%");
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(
                new Sach
                {
                    MaSach = (int)reader["MaSach"],
                    TenSach = (string)reader["TenSach"],
                    MaLoai = (int)reader["MaLoai"],
                    TenLoai = (string)reader["TenLoai"],
                    MaTacGia = (int)reader["MaTacGia"],
                    TenTacGia = (string)reader["TenTacGia"],
                    MaNXB = (int)reader["MaNXB"],
                    TenNXB = (string)reader["TenNXB"],
                    GiaNhap = (decimal)reader["GiaNhap"],
                    GiaBan = (decimal)reader["GiaBan"],
                    SoLuongTon = (int)reader["SoLuongTon"],
                    NamXuatBan = reader["NamXuatBan"] as short?,
                    HinhAnh = reader["HinhAnh"] as string,
                    MoTa = reader["MoTa"] as string,
                }
            );
        }
        return result;
    }
}
