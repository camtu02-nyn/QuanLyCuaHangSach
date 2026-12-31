using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class BookManagementForm : Form
{
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
    };
    private readonly TextBox _name = new() { Width = 240 };
    private readonly NumericUpDown _cost = new() { Maximum = 100000000, DecimalPlaces = 2 };
    private readonly NumericUpDown _price = new() { Maximum = 100000000, DecimalPlaces = 2 };
    private readonly NumericUpDown _year = new()
    {
        Minimum = 1000,
        Maximum = 2100,
        Value = 2025,
    };
    private readonly TextBox _image = new() { Width = 180 };
    private readonly TextBox _description = new()
    {
        Multiline = true,
        Height = 48,
        Width = 400,
        ScrollBars = ScrollBars.Vertical,
    };
    private readonly TextBox _category = new() { Width = 180 };
    private readonly TextBox _author = new() { Width = 180 };
    private readonly TextBox _publisher = new() { Width = 180 };
    private int _id;

    public BookManagementForm()
    {
        Text = "Quản lý sách";
        WindowState = FormWindowState.Maximized;
        var editor = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 205,
            ColumnCount = 4,
            RowCount = 6,
            Padding = new Padding(8),
        };
        for (int i = 0; i < 4; i++)
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        Add(editor, "Tên sách", _name, 0, 0);
        Add(editor, "Giá nhập", _cost, 1, 0);
        Add(editor, "Giá bán", _price, 2, 0);
        Add(editor, "Năm XB", _year, 3, 0);
        Add(editor, "Thể loại", _category, 0, 1);
        Add(editor, "Tác giả", _author, 1, 1);
        Add(editor, "NXB", _publisher, 2, 1);
        Add(editor, "Ảnh bìa", _image, 3, 1);
        Add(editor, "Mô tả ngắn", _description, 0, 2);
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            Padding = new Padding(6),
            WrapContents = false,
        };
        var addNew = new Button { Text = "Thêm mới", Width = 110 };
        var save = new Button { Text = "Lưu", Width = 100 };
        var delete = new Button { Text = "Xóa", Width = 100 };
        var image = new Button { Text = "Chọn ảnh", Width = 110 };
        var refresh = new Button { Text = "Làm mới", Width = 110 };
        buttons.Controls.AddRange([addNew, save, delete, image, refresh]);
        Controls.Add(_grid);
        Controls.Add(buttons);
        Controls.Add(editor);
        ApplySoftTheme(editor, buttons);
        FormNavigation.AddHomeButton(this);
        addNew.Click += (_, _) => Clear();
        save.Click += (_, _) => Save();
        delete.Click += (_, _) => Delete();
        image.Click += (_, _) => ChooseImage();
        refresh.Click += (_, _) => LoadData();
        _grid.SelectionChanged += (_, _) => SelectRow();
        _grid.CellClick += (_, e) =>
        {
            if (
                e.RowIndex >= 0
                && e.ColumnIndex >= 0
                && _grid.Columns[e.ColumnIndex].DataPropertyName == nameof(Sach.TenSach)
            )
                ShowDetails();
        };
        _grid.CellDoubleClick += (_, _) => ShowDetails();
        Shown += (_, _) => LoadData();
    }

    private void LoadData()
    {
        try
        {
            _grid.DataSource = ServiceFactory.Books.Search("").ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void Save()
    {
        try
        {
            var x = new BookEditModel
            {
                MaSach = _id,
                TenSach = _name.Text.Trim(),
                MaLoai = ServiceFactory.Catalog.GetOrCreateCategory(_category.Text),
                MaTacGia = ServiceFactory.Catalog.GetOrCreateAuthor(_author.Text),
                MaNXB = ServiceFactory.Catalog.GetOrCreatePublisher(_publisher.Text),
                GiaNhap = _cost.Value,
                GiaBan = _price.Value,
                NamXuatBan = (short)_year.Value,
                HinhAnh = string.IsNullOrWhiteSpace(_image.Text) ? null : _image.Text,
                MoTa = string.IsNullOrWhiteSpace(_description.Text)
                    ? null
                    : _description.Text.Trim(),
            };
            ServiceFactory.Catalog.Save(x);
            MessageBox.Show("Đã lưu sách.");
            Clear();
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void Delete()
    {
        if (_id == 0)
            return;
        if (MessageBox.Show(
                "Bạn có chắc muốn xóa sách này không? Sách đã có trong hóa đơn hoặc phiếu nhập sẽ được giữ lại để bảo toàn lịch sử.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) != DialogResult.Yes)
            return;
        try
        {
            ServiceFactory.Catalog.DeleteBook(_id);
            MessageBox.Show("Đã xóa sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Clear();
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể xóa sách", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ChooseImage()
    {
        using var dialog = new OpenFileDialog { Filter = "Ảnh|*.jpg;*.jpeg;*.png;*.bmp" };
        if (dialog.ShowDialog() != DialogResult.OK)
            return;
        var folder = Path.Combine(AppContext.BaseDirectory, "BookImages");
        Directory.CreateDirectory(folder);
        var extension = Path.GetExtension(dialog.FileName);
        var destination = Path.Combine(folder, $"{Guid.NewGuid():N}{extension}");
        File.Copy(dialog.FileName, destination, true);
        _image.Text = destination;
    }

    private void ShowDetails()
    {
        if (_grid.CurrentRow?.DataBoundItem is Sach book)
        {
            using var form = new BookDetailsForm(book);
            form.ShowDialog(this);
        }
    }

    private void SelectRow()
    {
        if (_grid.CurrentRow?.DataBoundItem is not Sach x)
            return;
        _id = x.MaSach;
        _name.Text = x.TenSach;
        _cost.Value = x.GiaNhap;
        _price.Value = x.GiaBan;
        _year.Value = x.NamXuatBan ?? 2025;
        _image.Text = x.HinhAnh ?? "";
        _description.Text = x.MoTa ?? "";
        _category.Text = x.TenLoai;
        _author.Text = x.TenTacGia;
        _publisher.Text = x.TenNXB;
    }

    private void Clear()
    {
        _id = 0;
        _name.Clear();
        _image.Clear();
        _description.Clear();
        _category.Clear();
        _author.Clear();
        _publisher.Clear();
        _cost.Value = 0;
        _price.Value = 0;
    }

    private void ApplySoftTheme(TableLayoutPanel editor, FlowLayoutPanel buttons)
    {
        BackColor = Color.FromArgb(245, 248, 250);
        editor.BackColor = Color.FromArgb(232, 242, 247);
        _grid.BackgroundColor = Color.FromArgb(250, 252, 253);
        _grid.BorderStyle = BorderStyle.FixedSingle;
        _grid.EnableHeadersVisualStyles = false;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(184, 213, 224);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 55, 65);
        _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(184, 213, 224);
        _grid.RowsDefaultCellStyle.BackColor = Color.White;
        _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 251);
        _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(137, 190, 207);
        _grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 45, 55);
        buttons.BackColor = Color.FromArgb(232, 242, 247);
        foreach (Control control in buttons.Controls)
        {
            control.BackColor = Color.FromArgb(214, 233, 241);
            control.ForeColor = Color.FromArgb(35, 65, 75);
            if (control is ButtonBase button)
                button.FlatStyle = FlatStyle.Flat;
        }
    }

    private static void Add(TableLayoutPanel p, string label, Control c, int col, int row)
    {
        p.Controls.Add(new Label { Text = label, AutoSize = true }, col, row * 2);
        p.Controls.Add(c, col, row * 2 + 1);
    }
}
