using Microsoft.Data.SqlClient;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.DAL;

public sealed class CatalogRepository
{
    private readonly DbConnectionFactory _factory;

    public CatalogRepository(DbConnectionFactory factory) => _factory = factory;

    public IReadOnlyList<TheLoai> Categories()
    {
        const string sql = "SELECT MaLoai, TenLoai, MoTa FROM TheLoai ORDER BY TenLoai";
        return Read(
            sql,
            r => new TheLoai
            {
                MaLoai = (int)r[0],
                TenLoai = (string)r[1],
                MoTa = r[2] as string,
            }
        );
    }

    public IReadOnlyList<TacGia> Authors()
    {
        const string sql = "SELECT MaTacGia, TenTacGia, GhiChu FROM TacGia ORDER BY TenTacGia";
        return Read(
            sql,
            r => new TacGia
            {
                MaTacGia = (int)r[0],
                TenTacGia = (string)r[1],
                GhiChu = r[2] as string,
            }
        );
    }

    public IReadOnlyList<NhaXuatBan> Publishers()
    {
        const string sql = "SELECT MaNXB, TenNXB, DiaChi, Sdt FROM NhaXuatBan ORDER BY TenNXB";
        return Read(
            sql,
            r => new NhaXuatBan
            {
                MaNXB = (int)r[0],
                TenNXB = (string)r[1],
                DiaChi = r[2] as string,
                Sdt = r[3] as string,
            }
        );
    }

    public IReadOnlyList<NhaCungCap> Suppliers()
    {
        const string sql = "SELECT MaNCC, TenNCC, DiaChi, Sdt FROM NhaCungCap ORDER BY TenNCC";
        return Read(
            sql,
            r => new NhaCungCap
            {
                MaNCC = (int)r[0],
                TenNCC = (string)r[1],
                DiaChi = r[2] as string,
                Sdt = r[3] as string,
            }
        );
    }

    public int GetOrCreateCategory(string name) =>
        GetOrCreate("TheLoai", "MaLoai", "TenLoai", name);

    public int GetOrCreateAuthor(string name) =>
        GetOrCreate("TacGia", "MaTacGia", "TenTacGia", name);

    public int GetOrCreatePublisher(string name) =>
        GetOrCreate("NhaXuatBan", "MaNXB", "TenNXB", name);

    public int SaveCategory(TheLoai x)
    {
        using var c = Open(
            out var cmd,
            x.MaLoai == 0
                ? "INSERT TheLoai(TenLoai,MoTa) VALUES(@Ten,@MoTa); SELECT CAST(SCOPE_IDENTITY() AS INT)"
                : "UPDATE TheLoai SET TenLoai=@Ten,MoTa=@MoTa WHERE MaLoai=@Id; SELECT @Id"
        );
        Add(cmd, "@Ten", x.TenLoai);
        Add(cmd, "@MoTa", x.MoTa);
        Add(cmd, "@Id", x.MaLoai);
        return (int)cmd.ExecuteScalar()!;
    }

    public int SaveAuthor(TacGia x)
    {
        using var c = Open(
            out var cmd,
            x.MaTacGia == 0
                ? "INSERT TacGia(TenTacGia,GhiChu) VALUES(@Ten,@Note); SELECT CAST(SCOPE_IDENTITY() AS INT)"
                : "UPDATE TacGia SET TenTacGia=@Ten,GhiChu=@Note WHERE MaTacGia=@Id; SELECT @Id"
        );
        Add(cmd, "@Ten", x.TenTacGia);
        Add(cmd, "@Note", x.GhiChu);
        Add(cmd, "@Id", x.MaTacGia);
        return (int)cmd.ExecuteScalar()!;
    }

    public int SavePublisher(NhaXuatBan x)
    {
        using var c = Open(
            out var cmd,
            x.MaNXB == 0
                ? "INSERT NhaXuatBan(TenNXB,DiaChi,Sdt) VALUES(@Ten,@Address,@Phone); SELECT CAST(SCOPE_IDENTITY() AS INT)"
                : "UPDATE NhaXuatBan SET TenNXB=@Ten,DiaChi=@Address,Sdt=@Phone WHERE MaNXB=@Id; SELECT @Id"
        );
        Add(cmd, "@Ten", x.TenNXB);
        Add(cmd, "@Address", x.DiaChi);
        Add(cmd, "@Phone", x.Sdt);
        Add(cmd, "@Id", x.MaNXB);
        return (int)cmd.ExecuteScalar()!;
    }

    public int SaveSupplier(NhaCungCap x)
    {
        using var c = Open(
            out var cmd,
            x.MaNCC == 0
                ? "INSERT NhaCungCap(TenNCC,DiaChi,Sdt) VALUES(@Ten,@Address,@Phone); SELECT CAST(SCOPE_IDENTITY() AS INT)"
                : "UPDATE NhaCungCap SET TenNCC=@Ten,DiaChi=@Address,Sdt=@Phone WHERE MaNCC=@Id; SELECT @Id"
        );
        Add(cmd, "@Ten", x.TenNCC);
        Add(cmd, "@Address", x.DiaChi);
        Add(cmd, "@Phone", x.Sdt);
        Add(cmd, "@Id", x.MaNCC);
        return (int)cmd.ExecuteScalar()!;
    }

    public void Delete(string table, string key, int id)
    {
        var allowed = new[] { "TheLoai", "TacGia", "NhaXuatBan", "NhaCungCap" };
        if (!allowed.Contains(table))
            throw new ArgumentException();
        using var c = Open(out var cmd, $"DELETE {table} WHERE {key}=@Id");
        Add(cmd, "@Id", id);
        cmd.ExecuteNonQuery();
    }

    private List<T> Read<T>(string sql, Func<SqlDataReader, T> map)
    {
        using var c = _factory.Create();
        using var cmd = new SqlCommand(sql, c);
        c.Open();
        using var r = cmd.ExecuteReader();
        var list = new List<T>();
        while (r.Read())
            list.Add(map(r));
        return list;
    }

    private int GetOrCreate(string table, string key, string nameColumn, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên danh mục không được để trống.");
        using var c = _factory.Create();
        using var cmd = new SqlCommand(
            $"SELECT TOP 1 {key} FROM {table} WHERE {nameColumn} = @Name;",
            c
        );
        cmd.Parameters.AddWithValue("@Name", name.Trim());
        c.Open();
        var existing = cmd.ExecuteScalar();
        if (existing is not null && existing != DBNull.Value)
            return Convert.ToInt32(existing);
        cmd.CommandText =
            $"INSERT {table} ({nameColumn}) VALUES (@Name); SELECT CAST(SCOPE_IDENTITY() AS INT);";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private SqlConnection Open(out SqlCommand command, string sql)
    {
        var c = _factory.Create();
        command = new SqlCommand(sql, c);
        c.Open();
        return c;
    }

    private static void Add(SqlCommand c, string name, object? value) =>
        c.Parameters.AddWithValue(name, value ?? DBNull.Value);
}
