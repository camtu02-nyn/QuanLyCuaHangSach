namespace QuanLyCuaHangSach.Models;

public sealed class InvoiceReportRow
{
    public DateTime NgayLap { get; set; }
    public int MaHD { get; set; }
    public string TenKhachHang { get; set; } = "";
    public string SdtKhachHang { get; set; } = "";
    public string TenSach { get; set; } = "";
    public int SoLuong { get; set; }
    public decimal GiaGoc { get; set; }
    public decimal ApVoucher { get; set; }
    public decimal GiaSauGiam { get; set; }
    public string PhuongThucThanhToan { get; set; } = "Tiền mặt";
}
