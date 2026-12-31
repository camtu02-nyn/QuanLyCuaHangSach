namespace QuanLyCuaHangSach.Models;

public sealed class NhanVien
{
    public int MaNhanVien { get; set; }
    public string HoTen { get; set; } = "";
    public string? SoDienThoai { get; set; }
    public string? DiaChi { get; set; }
    public string CongViec { get; set; } = "Thu ngân";
    public decimal LuongTheoGio { get; set; }
    public string? HinhAnh { get; set; }
    public bool DangLamViec { get; set; } = true;
}

public sealed class ChamCong
{
    public int MaChamCong { get; set; }
    public int MaNhanVien { get; set; }
    public string HoTen { get; set; } = "";
    public string CongViec { get; set; } = "";
    public DateTime NgayLam { get; set; }
    public TimeSpan? GioVao { get; set; }
    public TimeSpan? GioRa { get; set; }
    public decimal SoGioLam { get; set; }
    public decimal LuongTheoGio { get; set; }
    public decimal TienCong => SoGioLam * LuongTheoGio;
}

public sealed class BangLuongNhanVien
{
    public int MaNhanVien { get; set; }
    public string HoTen { get; set; } = "";
    public string CongViec { get; set; } = "";
    public decimal LuongTheoGio { get; set; }
    public decimal TongGioLam { get; set; }
    public decimal TongLuong => TongGioLam * LuongTheoGio;
}
