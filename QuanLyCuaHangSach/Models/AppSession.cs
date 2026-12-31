namespace QuanLyCuaHangSach.Models;

public static class AppSession
{
    public static TaiKhoan? CurrentUser { get; private set; }

    public static bool IsAdmin =>
        CurrentUser?.Quyen.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true;

    public static void SignIn(TaiKhoan user) => CurrentUser = user;

    public static void SignOut() => CurrentUser = null;
}
