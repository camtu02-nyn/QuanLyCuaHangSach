using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.BLL;

public sealed class TransactionService
{
    private readonly TransactionRepository _repository;

    public TransactionService(TransactionRepository repository) => _repository = repository;

    public int Import(int supplierId, int bookId, int quantity, decimal cost)
    {
        RequireSignedIn();
        RequireAdmin();
        ValidateItem(bookId, quantity, cost);
        return _repository.Import(
            AppSession.CurrentUser!.MaND,
            supplierId,
            new ChiTietGiaoDich
            {
                MaSach = bookId,
                SoLuong = quantity,
                DonGia = cost,
            }
        );
    }

    public int Sell(
        int bookId,
        int quantity,
        decimal discount,
        string? customerName,
        string? customerPhone
    )
    {
        RequireSignedIn();
        if (discount < 0)
            throw new ArgumentOutOfRangeException(nameof(discount));
        ValidateItem(bookId, quantity, 0);
        return _repository.Sell(
            AppSession.CurrentUser!.MaND,
            customerName,
            customerPhone,
            new ChiTietGiaoDich { MaSach = bookId, SoLuong = quantity },
            discount
        );
    }

    private static void ValidateItem(int bookId, int quantity, decimal price)
    {
        if (bookId <= 0)
            throw new ArgumentOutOfRangeException(nameof(bookId));
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price));
    }

    private static void RequireSignedIn()
    {
        if (AppSession.CurrentUser is null)
            throw new InvalidOperationException("Bạn chưa đăng nhập.");
    }

    private static void RequireAdmin()
    {
        if (!AppSession.IsAdmin)
            throw new UnauthorizedAccessException("Chỉ Admin được thực hiện nghiệp vụ nhập kho.");
    }
}
