using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangSach.Configuration;

public static class DatabaseInitializer
{
    public static void Initialize()
    {
        var connectionString = DatabaseOptions.BookstoreConnectionString;
        var builder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = builder.InitialCatalog;
        if (string.IsNullOrWhiteSpace(databaseName))
            throw new InvalidOperationException(
                "Connection string Bookstore chưa có tên cơ sở dữ liệu."
            );

        builder.InitialCatalog = "master";
        using (var master = new SqlConnection(builder.ConnectionString))
        {
            master.Open();
            using var check = new SqlCommand("SELECT DB_ID(@DatabaseName);", master);
            check.Parameters.AddWithValue("@DatabaseName", databaseName);
            var databaseId = check.ExecuteScalar();
            var exists = databaseId is not null and not DBNull;
            if (!exists)
                ExecuteScript(master, "Database/01_CreateBookstore.sql");
        }

        using var database = new SqlConnection(connectionString);
        database.Open();
        ExecuteScript(database, "Database/02_FeatureMigration.sql");
    }

    private static void ExecuteScript(SqlConnection connection, string relativePath)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            relativePath.Replace('/', Path.DirectorySeparatorChar)
        );
        if (!File.Exists(path))
            throw new FileNotFoundException(
                $"Không tìm thấy script cơ sở dữ liệu: {relativePath}",
                path
            );

        var script = File.ReadAllText(path);
        var batches = Regex.Split(
            script,
            @"^\s*GO\s*(?:--.*)?$",
            RegexOptions.Multiline | RegexOptions.IgnoreCase
        );
        foreach (var batch in batches.Where(x => !string.IsNullOrWhiteSpace(x)))
        {
            using var command = new SqlCommand(batch, connection) { CommandTimeout = 120 };
            command.ExecuteNonQuery();
        }
    }
}
