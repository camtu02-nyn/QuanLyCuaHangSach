using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class BookInfoPanel : Panel
{
    private readonly PictureBox _cover = new()
    {
        Width = 230,
        Height = 320,
        SizeMode = PictureBoxSizeMode.Zoom,
        BorderStyle = BorderStyle.FixedSingle,
    };
    private readonly TableLayoutPanel _details = new()
    {
        Dock = DockStyle.Fill,
        ColumnCount = 2,
        Padding = new Padding(16),
    };
    private readonly Label _title = new()
    {
        Dock = DockStyle.Top,
        Height = 48,
        Text = "Thông tin sách",
        TextAlign = ContentAlignment.MiddleCenter,
        Font = new Font("Segoe UI", 14F, FontStyle.Bold),
        ForeColor = Color.FromArgb(39, 68, 90),
    };

    public BookInfoPanel()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.White;
        Padding = new Padding(10);
        _details.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
        _details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(10),
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        content.Controls.Add(_cover, 0, 0);
        content.Controls.Add(_details, 1, 0);
        _cover.Dock = DockStyle.Fill;
        _cover.Margin = new Padding(10);
        Controls.Add(content);
        Controls.Add(_title);
        Clear();
    }

    public void ShowBook(Sach book)
    {
        _title.Text = book.TenSach;
        _details.Controls.Clear();
        AddRow("Mã sách", book.MaSach.ToString());
        AddRow("Tên sách", book.TenSach);
        AddRow("Tác giả", book.TenTacGia);
        AddRow("Thể loại", book.TenLoai);
        AddRow("Nhà xuất bản", book.TenNXB);
        AddRow("Năm xuất bản", book.NamXuatBan?.ToString() ?? "Chưa cập nhật");
        AddRow("Giá bán", $"{book.GiaBan:N0} VNĐ");
        AddRow("Tồn kho", book.SoLuongTon.ToString());
        AddRow("Mô tả", string.IsNullOrWhiteSpace(book.MoTa) ? "Chưa có mô tả." : book.MoTa);
        LoadCover(book.HinhAnh, book.MaSach);
    }

    private void Clear()
    {
        _title.Text = "Chọn một cuốn sách";
        _details.Controls.Clear();
        AddRow("Hướng dẫn", "Nhấp vào mã sách hoặc tên sách ở bên trái để xem thông tin.");
        LoadCover(null, 0);
    }

    private void AddRow(string label, string value)
    {
        var row = _details.Controls.Count / 2;
        _details.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _details.Controls.Add(
            new Label
            {
                Text = label,
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(39, 68, 90),
                Margin = new Padding(2, 5, 2, 5),
            },
            0,
            row
        );
        _details.Controls.Add(
            new Label
            {
                Text = value,
                AutoSize = true,
                MaximumSize = new Size(420, 0),
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(2, 5, 2, 5),
            },
            1,
            row
        );
    }

    private void LoadCover(string? path, int bookId)
    {
        _cover.Image?.Dispose();
        var actualPath = FindImage(path, bookId);
        if (actualPath is null)
        {
            ShowEmptyCover();
            return;
        }
        using var source = Image.FromFile(actualPath);
        _cover.Image = new Bitmap(source);
    }

    private static string? FindImage(string? path, int bookId)
    {
        var candidates = new List<string>();
        if (!string.IsNullOrWhiteSpace(path))
        {
            candidates.Add(path);
            candidates.Add(
                Path.Combine(AppContext.BaseDirectory, "BookImages", Path.GetFileName(path))
            );
        }
        var directories = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            Path.Combine(AppContext.BaseDirectory, "BookImages"),
            Path.Combine(AppContext.BaseDirectory, "poster"),
            Path.Combine(Environment.CurrentDirectory, "BookImages"),
            Path.Combine(Environment.CurrentDirectory, "poster"),
        };
        var parent = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 5 && parent is not null; i++, parent = parent.Parent)
            directories.Add(Path.Combine(parent.FullName, "poster"));

        foreach (var directory in directories)
        {
            if (!Directory.Exists(directory))
                continue;
            candidates.AddRange(
                Directory
                    .GetFiles(directory)
                    .Where(file =>
                        string.Equals(
                            Path.GetFileNameWithoutExtension(file),
                            bookId.ToString(),
                            StringComparison.OrdinalIgnoreCase
                        )
                        || string.Equals(
                            Path.GetFileNameWithoutExtension(file),
                            $"book_{bookId}",
                            StringComparison.OrdinalIgnoreCase
                        )
                        || string.Equals(
                            Path.GetFileNameWithoutExtension(file),
                            $"book-{bookId}",
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
            );
        }

        return candidates.FirstOrDefault(File.Exists);
    }

    private void ShowEmptyCover()
    {
        using var bitmap = new Bitmap(_cover.Width, _cover.Height);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(Color.FromArgb(239, 244, 250));
        graphics.DrawString("Chưa có ảnh bìa", Font, Brushes.DimGray, 65, 150);
        _cover.Image = new Bitmap(bitmap);
    }
}
