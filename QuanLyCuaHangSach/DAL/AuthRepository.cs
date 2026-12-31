using Microsoft.Data.SqlClient;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.DAL;

public sealed class AuthRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public AuthRepository(DbConnectionFactory connectionFactory) =>
        _connectionFactory = connectionFactory;

    public TaiKhoan? Authenticate(string username, string password)
    {
        const string sql = """
            SELECT MaND, TenDangNhap, MatKhau, HoTen, Quyen, TrangThai
            FROM dbo.TaiKhoan
            WHERE TenDangNhap = @TenDangNhap AND TrangThai = 1;
            """;
        using var connection = _connectionFactory.Create();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@TenDangNhap", username.Trim());
        connection.Open();
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return null;
        var storedHash = (byte[])reader["MatKhau"];
        if (!Helpers.PasswordHasher.Verify(password, storedHash))
            return null;
        return new TaiKhoan
        {
            MaND = (int)reader["MaND"],
            TenDangNhap = (string)reader["TenDangNhap"],
            HoTen = (string)reader["HoTen"],
            Quyen = (string)reader["Quyen"],
            TrangThai = (bool)reader["TrangThai"],
        };
    }
}
