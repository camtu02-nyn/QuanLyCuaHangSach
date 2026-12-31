using System.Security.Cryptography;
using System.Text;

namespace QuanLyCuaHangSach.Helpers;

public static class PasswordHasher
{
    public static byte[] Hash(string password)
    {
        ArgumentNullException.ThrowIfNull(password);
        return SHA256.HashData(Encoding.UTF8.GetBytes(password));
    }

    public static bool Verify(string password, byte[] hash)
    {
        var candidate = Hash(password);
        return CryptographicOperations.FixedTimeEquals(candidate, hash);
    }
}
