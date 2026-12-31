using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.BLL;

public sealed class AuthService
{
    private readonly AuthRepository _repository;

    public AuthService(AuthRepository repository) => _repository = repository;

    public TaiKhoan Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            throw new ArgumentException("Tên đăng nhập và mật khẩu không được để trống.");
        return _repository.Authenticate(username, password)
            ?? throw new InvalidOperationException("Tên đăng nhập hoặc mật khẩu không đúng.");
    }
}
