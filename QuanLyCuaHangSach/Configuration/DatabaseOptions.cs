using System.Text.Json;

namespace QuanLyCuaHangSach.Configuration;

public static class DatabaseOptions
{
    private static readonly Lazy<string> ConnectionString = new(LoadConnectionString);

    public static string BookstoreConnectionString => ConnectionString.Value;

    private static string LoadConnectionString()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Không tìm thấy file cấu hình appsettings.json.", path);
        }

        using var document = JsonDocument.Parse(File.ReadAllText(path));
        var value = document
            .RootElement.GetProperty("ConnectionStrings")
            .GetProperty("Bookstore")
            .GetString();

        return string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException("Connection string Bookstore chưa được cấu hình.")
            : value;
    }
}
