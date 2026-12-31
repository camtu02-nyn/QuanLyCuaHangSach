using Microsoft.Data.SqlClient;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.DAL;

public sealed class BookCrudRepository
{
    private readonly DbConnectionFactory _factory;

    public BookCrudRepository(DbConnectionFactory factory) => _factory = factory;

    public int Save(BookEditModel x)
    {
        const string insert =
            "INSERT Sach(TenSach,MaLoai,MaTacGia,MaNXB,GiaNhap,GiaBan,NamXuatBan,HinhAnh,MoTa) VALUES(@Name,@Category,@Author,@Publisher,@Cost,@Price,@Year,@Image,@Description); SELECT CAST(SCOPE_IDENTITY() AS INT);";
        const string update =
            "UPDATE Sach SET TenSach=@Name,MaLoai=@Category,MaTacGia=@Author,MaNXB=@Publisher,GiaNhap=@Cost,GiaBan=@Price,NamXuatBan=@Year,HinhAnh=@Image,MoTa=@Description WHERE MaSach=@Id; SELECT @Id;";
        using var c = _factory.Create();
        using var cmd = new SqlCommand(x.MaSach == 0 ? insert : update, c);
        Add(cmd, x);
        c.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public void Delete(int id)
    {
        using var c = _factory.Create();
        using var cmd = new SqlCommand(
            """
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;

            IF EXISTS (SELECT 1 FROM ChiTietHoaDon WHERE MaSach = @Id)
                THROW 52106, N'Không thể xóa sách vì sách đã xuất hiện trong hóa đơn. Hãy giữ lại bản ghi để bảo toàn lịch sử bán hàng.', 1;

            IF EXISTS (SELECT 1 FROM ChiTietPhieuNhap WHERE MaSach = @Id)
                THROW 52107, N'Không thể xóa sách vì sách đã xuất hiện trong phiếu nhập. Hãy giữ lại bản ghi để bảo toàn lịch sử nhập kho.', 1;

            DELETE Sach WHERE MaSach = @Id;
            COMMIT TRANSACTION;
            """,
            c
        );
        cmd.Parameters.AddWithValue("@Id", id);
        c.Open();
        cmd.ExecuteNonQuery();
    }

    private static void Add(SqlCommand c, BookEditModel x)
    {
        c.Parameters.AddWithValue("@Id", x.MaSach);
        c.Parameters.AddWithValue("@Name", x.TenSach);
        c.Parameters.AddWithValue("@Category", x.MaLoai);
        c.Parameters.AddWithValue("@Author", x.MaTacGia);
        c.Parameters.AddWithValue("@Publisher", x.MaNXB);
        c.Parameters.AddWithValue("@Cost", x.GiaNhap);
        c.Parameters.AddWithValue("@Price", x.GiaBan);
        c.Parameters.AddWithValue("@Year", (object?)x.NamXuatBan ?? DBNull.Value);
        c.Parameters.AddWithValue("@Image", (object?)x.HinhAnh ?? DBNull.Value);
        c.Parameters.AddWithValue("@Description", (object?)x.MoTa ?? DBNull.Value);
    }
}
