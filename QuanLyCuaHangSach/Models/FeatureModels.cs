namespace QuanLyCuaHangSach.Models;

public sealed class CartItem
{
    public int MaSach { get; set; }
    public string TenSach { get; set; } = "";
    public string TenTacGia { get; set; } = "";
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien => SoLuong * DonGia;
}

public sealed class ImportItem
{
    public int MaSach { get; set; }
    public string TenSach { get; set; } = "";
    public int SoLuongNhap { get; set; }
    public decimal DonGiaNhap { get; set; }
    public decimal ThanhTien => SoLuongNhap * DonGiaNhap;
}

public sealed class ImportHistory
{
    public int MaPhieuNhap { get; set; }
    public DateTime NgayNhap { get; set; }
    public string TenNhaCungCap { get; set; } = "";
    public string NguoiNhap { get; set; } = "";
    public decimal TongTien { get; set; }
}

public sealed class BookEditModel
{
    public int MaSach { get; set; }
    public string TenSach { get; set; } = "";
    public int MaLoai { get; set; }
    public int MaTacGia { get; set; }
    public int MaNXB { get; set; }
    public decimal GiaNhap { get; set; }
    public decimal GiaBan { get; set; }
    public short? NamXuatBan { get; set; }
    public string? HinhAnh { get; set; }
    public string? MoTa { get; set; }
}
