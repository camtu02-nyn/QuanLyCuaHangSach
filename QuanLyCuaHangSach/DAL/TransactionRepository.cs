using Microsoft.Data.SqlClient;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.DAL;

public sealed class TransactionRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public TransactionRepository(DbConnectionFactory connectionFactory) =>
        _connectionFactory = connectionFactory;

    public int Import(int userId, int supplierId, ChiTietGiaoDich item) =>
        ExecuteProcedure("dbo.usp_NhapKho", userId, supplierId, item, "@MaPhieuNhap");

    public int Sell(
        int userId,
        string? customerName,
        string? customerPhone,
        ChiTietGiaoDich item,
        decimal discount
    )
    {
        using var connection = _connectionFactory.Create();
        using var command = new SqlCommand("dbo.usp_BanHang", connection)
        {
            CommandType = System.Data.CommandType.StoredProcedure,
        };
        command.Parameters.AddWithValue("@MaND", userId);
        command.Parameters.AddWithValue("@TenKhachHang", (object?)customerName ?? DBNull.Value);
        command.Parameters.AddWithValue("@SdtKhachHang", (object?)customerPhone ?? DBNull.Value);
        command.Parameters.AddWithValue("@MaSach", item.MaSach);
        command.Parameters.AddWithValue("@SoLuong", item.SoLuong);
        command.Parameters.AddWithValue("@GiamGia", discount);
        var output = new SqlParameter("@MaHD", System.Data.SqlDbType.Int)
        {
            Direction = System.Data.ParameterDirection.Output,
        };
        command.Parameters.Add(output);
        connection.Open();
        command.ExecuteNonQuery();
        return (int)output.Value;
    }

    private int ExecuteProcedure(
        string procedure,
        int userId,
        int supplierId,
        ChiTietGiaoDich item,
        string outputName
    )
    {
        using var connection = _connectionFactory.Create();
        using var command = new SqlCommand(procedure, connection)
        {
            CommandType = System.Data.CommandType.StoredProcedure,
        };
        command.Parameters.AddWithValue("@MaND", userId);
        command.Parameters.AddWithValue("@MaNCC", supplierId);
        command.Parameters.AddWithValue("@MaSach", item.MaSach);
        command.Parameters.AddWithValue("@SoLuongNhap", item.SoLuong);
        command.Parameters.AddWithValue("@DonGiaNhap", item.DonGia);
        var output = new SqlParameter(outputName, System.Data.SqlDbType.Int)
        {
            Direction = System.Data.ParameterDirection.Output,
        };
        command.Parameters.Add(output);
        connection.Open();
        command.ExecuteNonQuery();
        return (int)output.Value;
    }
}
