using Microsoft.Data.SqlClient;
using QuanLyCuaHangSach.Helpers;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.DAL;

public sealed class AccountRepository
{
    private readonly DbConnectionFactory _factory;

    public AccountRepository(DbConnectionFactory factory) => _factory = factory;

    public IReadOnlyList<TaiKhoan> All()
    {
        using var c = _factory.Create();
        using var cmd = new SqlCommand(
            "SELECT MaND,TenDangNhap,HoTen,Quyen,TrangThai FROM TaiKhoan ORDER BY HoTen",
            c
        );
        c.Open();
        using var r = cmd.ExecuteReader();
        var a = new List<TaiKhoan>();
        while (r.Read())
            a.Add(
                new TaiKhoan
                {
                    MaND = (int)r[0],
                    TenDangNhap = (string)r[1],
                    HoTen = (string)r[2],
                    Quyen = (string)r[3],
                    TrangThai = (bool)r[4],
                }
            );
        return a;
    }

    public int Save(TaiKhoan x, string password)
    {
        using var c = _factory.Create();
        using var cmd = new SqlCommand(
            x.MaND == 0
                ? "INSERT TaiKhoan(TenDangNhap,MatKhau,HoTen,Quyen) VALUES(@User,@Hash,@Name,@Role); SELECT CAST(SCOPE_IDENTITY() AS INT)"
                : "UPDATE TaiKhoan SET HoTen=@Name,Quyen=@Role,TrangThai=@Active WHERE MaND=@Id; SELECT @Id",
            c
        );
        cmd.Parameters.AddWithValue("@User", x.TenDangNhap);
        cmd.Parameters.AddWithValue("@Hash", PasswordHasher.Hash(password));
        cmd.Parameters.AddWithValue("@Name", x.HoTen);
        cmd.Parameters.AddWithValue("@Role", x.Quyen);
        cmd.Parameters.AddWithValue("@Active", x.TrangThai);
        cmd.Parameters.AddWithValue("@Id", x.MaND);
        c.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public void ChangePassword(int id, string oldPassword, string newPassword)
    {
        using var c = _factory.Create();
        using var cmd = new SqlCommand("dbo.usp_DoiMatKhau", c)
        {
            CommandType = System.Data.CommandType.StoredProcedure,
        };
        cmd.Parameters.AddWithValue("@MaND", id);
        cmd.Parameters.AddWithValue("@MatKhauCu", oldPassword);
        cmd.Parameters.AddWithValue("@MatKhauMoi", newPassword);
        c.Open();
        cmd.ExecuteNonQuery();
    }
}
