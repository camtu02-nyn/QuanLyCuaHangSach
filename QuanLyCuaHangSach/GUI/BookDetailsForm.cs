using System.Drawing.Drawing2D;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class BookDetailsForm : Form
{
    private readonly PictureBox _cover = new()
    {
        Dock = DockStyle.Fill,
        SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = Color.White,
    };

    public BookDetailsForm(Sach book)
    {
        Text = $"Thông tin sách - {book.TenSach}";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(900, 590);
        BackColor = Color.FromArgb(245, 248, 250);
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 2,
            RowCount = 1,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var coverCard = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            BackColor = Color.White,
            Margin = new Padding(0, 0, 16, 0),
        };
        StyleRoundedCard(coverCard);
        StyleRoundedCard(_cover);
        coverCard.Controls.Add(_cover);
        layout.Controls.Add(coverCard, 0, 0);
        var infoCard = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            BackColor = Color.White,
        };
        StyleRoundedCard(infoCard);
        var info = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 9,
            BackColor = Color.White,
        };
        info.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135));
        info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 8; i++)
            info.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        info.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Add(info, "Mã sách", book.MaSach.ToString());
        Add(info, "Tên sách", book.TenSach);
        Add(info, "Thể loại", book.TenLoai);
        Add(info, "Tác giả", book.TenTacGia);
        Add(info, "Nhà xuất bản", book.TenNXB);
        Add(info, "Giá bán", book.GiaBan.ToString("N0") + " VNĐ");
        Add(info, "Tồn kho", book.SoLuongTon.ToString());
        Add(info, "Năm xuất bản", book.NamXuatBan?.ToString() ?? "Chưa cập nhật");
        Add(info, "Mô tả", string.IsNullOrWhiteSpace(book.MoTa) ? "Chưa có mô tả." : book.MoTa);
        infoCard.Controls.Add(info);
        layout.Controls.Add(infoCard, 1, 0);
        Controls.Add(layout);
        FormNavigation.AddHomeButton(this);
        LoadCover(book.HinhAnh);
    }

    private static void Add(TableLayoutPanel panel, string label, string value)
    {
        var row = panel.Controls.Count / 2;
        panel.Controls.Add(
            new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(55, 85, 95),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Margin = new Padding(0, 0, 8, 0),
            },
            0,
            row
        );
        panel.Controls.Add(
            new Label
            {
                Text = value,
                Dock = DockStyle.Fill,
                AutoEllipsis = row < 8,
                ForeColor = Color.FromArgb(35, 35, 35),
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 0, 0),
                AutoSize = false,
            },
            1,
            row
        );
    }

    private static void StyleRoundedCard(Control control)
    {
        void UpdateRegion()
        {
            using var path = new GraphicsPath();
            var bounds = new Rectangle(0, 0, control.Width, control.Height);
            path.AddRoundedRectangle(bounds, new Size(18, 18));
            control.Region = new Region(path);
        }

        control.Resize += (_, _) => UpdateRegion();
        control.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(205, 220, 226), 1);
            e.Graphics.DrawRoundedRectangle(
                pen,
                new Rectangle(0, 0, control.Width - 1, control.Height - 1),
                new Size(18, 18)
            );
        };
    }

    private void LoadCover(string? path)
    {
        var actualPath = ResolveImagePath(path);
        if (actualPath is null)
        {
            using var bitmap = new Bitmap(_cover.Width, _cover.Height);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.Gainsboro);
            graphics.DrawString("Chưa có ảnh bìa", Font, Brushes.DimGray, 65, 170);
            _cover.Image = new Bitmap(bitmap);
            return;
        }

        using var source = Image.FromFile(actualPath);
        _cover.Image = new Bitmap(source);
    }

    private static string? ResolveImagePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return null;
        var candidates = new[]
        {
            path,
            Path.Combine(AppContext.BaseDirectory, path.Replace('/', Path.DirectorySeparatorChar)),
            Path.Combine(AppContext.BaseDirectory, "BookImages", Path.GetFileName(path)),
            Path.Combine(
                Environment.CurrentDirectory,
                path.Replace('/', Path.DirectorySeparatorChar)
            ),
        };
        return candidates.FirstOrDefault(File.Exists);
    }
}
