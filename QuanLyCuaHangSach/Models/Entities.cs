namespace QuanLyCuaHangSach.Models;

public sealed class TaiKhoan
{
    public int MaND { get; set; }
    public string TenDangNhap { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string Quyen { get; set; } = "NhanVien";
    public bool TrangThai { get; set; }
}

public sealed class Sach
{
    public int MaSach { get; set; }
    public string TenSach { get; set; } = "";
    public int MaLoai { get; set; }
    public string TenLoai { get; set; } = "";
    public int MaTacGia { get; set; }
    public string TenTacGia { get; set; } = "";
    public int MaNXB { get; set; }
    public string TenNXB { get; set; } = "";
    public decimal GiaNhap { get; set; }
    public decimal GiaBan { get; set; }
    public int SoLuongTon { get; set; }
    public short? NamXuatBan { get; set; }
    public string? HinhAnh { get; set; }
    public string? MoTa { get; set; }
}

public sealed class TheLoai
{
    public int MaLoai { get; set; }
    public string TenLoai { get; set; } = "";
    public string? MoTa { get; set; }
}

public sealed class TacGia
{
    public int MaTacGia { get; set; }
    public string TenTacGia { get; set; } = "";
    public string? GhiChu { get; set; }
}

public sealed class NhaXuatBan
{
    public int MaNXB { get; set; }
    public string TenNXB { get; set; } = "";
    public string? DiaChi { get; set; }
    public string? Sdt { get; set; }
}

public sealed class NhaCungCap
{
    public int MaNCC { get; set; }
    public string TenNCC { get; set; } = "";
    public string? DiaChi { get; set; }
    public string? Sdt { get; set; }
}

public sealed class ChiTietGiaoDich
{
    public int MaSach { get; set; }
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien => SoLuong * DonGia;
}

public sealed class BaoCaoDoanhThu
{
    public DateTime Ngay { get; set; }
    public int SoHoaDon { get; set; }
    public decimal DoanhThu { get; set; }
}
