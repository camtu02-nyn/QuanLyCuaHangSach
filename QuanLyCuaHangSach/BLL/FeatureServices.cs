using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.BLL;

public sealed class CatalogService
{
    private readonly CatalogRepository _catalog;
    private readonly BookCrudRepository _books;

    public CatalogService(CatalogRepository catalog, BookCrudRepository books)
    {
        _catalog = catalog;
        _books = books;
    }

    public IReadOnlyList<TheLoai> Categories() => _catalog.Categories();

    public IReadOnlyList<TacGia> Authors() => _catalog.Authors();

    public IReadOnlyList<NhaXuatBan> Publishers() => _catalog.Publishers();

    public IReadOnlyList<NhaCungCap> Suppliers() => _catalog.Suppliers();

    public int GetOrCreateCategory(string name) => _catalog.GetOrCreateCategory(name);

    public int GetOrCreateAuthor(string name) => _catalog.GetOrCreateAuthor(name);

    public int GetOrCreatePublisher(string name) => _catalog.GetOrCreatePublisher(name);

    public int Save(BookEditModel x)
    {
        RequireAdmin();
        if (string.IsNullOrWhiteSpace(x.TenSach) || x.GiaBan < 0 || x.GiaNhap < 0)
            throw new ArgumentException("Thông tin sách không hợp lệ.");
        return _books.Save(x);
    }

    public void DeleteBook(int id)
    {
        RequireAdmin();
        _books.Delete(id);
    }

    public int Save(TheLoai x)
    {
        RequireAdmin();
        return _catalog.SaveCategory(x);
    }

    public int Save(TacGia x)
    {
        RequireAdmin();
        return _catalog.SaveAuthor(x);
    }

    public int Save(NhaXuatBan x)
    {
        RequireAdmin();
        return _catalog.SavePublisher(x);
    }

    public int Save(NhaCungCap x)
    {
        RequireAdmin();
        return _catalog.SaveSupplier(x);
    }

    public void Delete(string table, string key, int id)
    {
        RequireAdmin();
        _catalog.Delete(table, key, id);
    }

    private static void RequireAdmin()
    {
        if (!AppSession.IsAdmin)
            throw new UnauthorizedAccessException("Chỉ Admin được quản lý danh mục.");
    }
}

public sealed class AdvancedTransactionService
{
    private readonly AdvancedTransactionRepository _repository;

    public AdvancedTransactionService(AdvancedTransactionRepository repository) =>
        _repository = repository;

    public (int InvoiceId, decimal Change) Sell(
        string? name,
        string? phone,
        decimal discount,
        decimal cash,
        string paymentMethod,
        IReadOnlyCollection<CartItem> items
    )
    {
        if (AppSession.CurrentUser is null)
            throw new InvalidOperationException("Bạn chưa đăng nhập.");
        if (items.Count == 0)
            throw new ArgumentException("Giỏ hàng trống.");
        if (discount < 0 || cash < 0)
            throw new ArgumentException("Giảm giá hoặc tiền khách đưa không hợp lệ.");
        return _repository.Sell(
            AppSession.CurrentUser.MaND,
            name,
            phone,
            discount,
            cash,
            paymentMethod,
            items
        );
    }

    public int Import(int supplierId, IReadOnlyCollection<ImportItem> items)
    {
        if (!AppSession.IsAdmin)
            throw new UnauthorizedAccessException("Chỉ Admin được nhập kho.");
        return _repository.Import(AppSession.CurrentUser!.MaND, supplierId, items);
    }

    public IReadOnlyList<ImportHistory> ImportHistory()
    {
        if (!AppSession.IsAdmin)
            throw new UnauthorizedAccessException("Chỉ Admin được xem lịch sử nhập kho.");

        return _repository.ImportHistory();
    }
}

public sealed class AccountService
{
    private readonly AccountRepository _repository;

    public AccountService(AccountRepository repository) => _repository = repository;

    public IReadOnlyList<TaiKhoan> All()
    {
        if (!AppSession.IsAdmin)
            throw new UnauthorizedAccessException("Chỉ Admin được quản lý tài khoản.");
        return _repository.All();
    }

    public int Save(TaiKhoan x, string password)
    {
        if (!AppSession.IsAdmin)
            throw new UnauthorizedAccessException();
        if (x.MaND == 0 && string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Tài khoản mới cần có mật khẩu.");
        return _repository.Save(x, password);
    }

    public void ChangePassword(string oldPassword, string newPassword)
    {
        if (AppSession.CurrentUser is null)
            throw new InvalidOperationException("Bạn chưa đăng nhập.");
        _repository.ChangePassword(AppSession.CurrentUser.MaND, oldPassword, newPassword);
    }
}
