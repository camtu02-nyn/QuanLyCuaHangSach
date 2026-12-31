using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.BLL;

public sealed class ReportService
{
    private readonly ReportRepository _repository;

    public ReportService(ReportRepository repository) => _repository = repository;

    public IReadOnlyList<BaoCaoDoanhThu> Revenue(DateTime from, DateTime to)
    {
        EnsureAdmin();
        EnsureRange(from, to);
        return _repository.Revenue(from, to);
    }

    public IReadOnlyList<SachBanChay> BestSellers(DateTime from, DateTime to, int limit = 10)
    {
        EnsureAdmin();
        EnsureRange(from, to);
        if (limit <= 0)
            throw new ArgumentOutOfRangeException(nameof(limit));
        return _repository.BestSellers(from, to, limit);
    }

    public IReadOnlyList<Sach> LowStock(int threshold = 10)
    {
        EnsureAdmin();
        if (threshold < 0)
            throw new ArgumentOutOfRangeException(nameof(threshold));
        return _repository.LowStock(threshold);
    }

    public IReadOnlyList<InvoiceReportRow> InvoiceDetails(DateTime from, DateTime to)
    {
        EnsureAdmin();
        EnsureRange(from, to);
        return _repository.InvoiceDetails(from, to);
    }

    private static void EnsureAdmin()
    {
        if (!AppSession.IsAdmin)
            throw new UnauthorizedAccessException("Chỉ Admin được xem báo cáo.");
    }

    private static void EnsureRange(DateTime from, DateTime to)
    {
        if (to < from)
            throw new ArgumentException("Khoảng thời gian không hợp lệ.");
    }
}
