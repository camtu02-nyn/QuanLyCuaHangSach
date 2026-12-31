using Microsoft.Data.SqlClient;
using QuanLyCuaHangSach.Configuration;

namespace QuanLyCuaHangSach.DAL;

public sealed class DbConnectionFactory
{
    public SqlConnection Create() => new(DatabaseOptions.BookstoreConnectionString);
}
