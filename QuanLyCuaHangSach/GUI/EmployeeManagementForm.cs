using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class EmployeeManagementForm : Form
{
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = true,
        AllowUserToAddRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
    };
    private readonly TextBox _name = new() { Dock = DockStyle.Fill, Height = 32 };
    private readonly TextBox _phone = new() { Dock = DockStyle.Fill, Height = 32 };
    private readonly TextBox _address = new() { Dock = DockStyle.Fill, Height = 32 };
    private readonly ComboBox _job = new()
    {
        Dock = DockStyle.Fill,
        Height = 32,
        DropDownStyle = ComboBoxStyle.DropDownList,
    };
    private readonly NumericUpDown _hourlyRate = new()
    {
        Dock = DockStyle.Fill,
        Height = 32,
        Maximum = 100000000,
        DecimalPlaces = 0,
        ThousandsSeparator = true,
    };
    private readonly TextBox _imagePath = new()
    {
        Dock = DockStyle.Fill,
        Height = 32,
        ReadOnly = true,
    };
    private readonly PictureBox _image = new()
    {
        Dock = DockStyle.Fill,
        SizeMode = PictureBoxSizeMode.Zoom,
        BorderStyle = BorderStyle.FixedSingle,
        Margin = new Padding(8),
    };
    private readonly CheckBox _active = new()
    {
        Text = "Đang làm việc",
        Checked = true,
        AutoSize = true,
    };
    private int _id;

    public EmployeeManagementForm()
    {
        Text = "Quản lý nhân viên";
        Size = new Size(1200, 760);
        StartPosition = FormStartPosition.CenterParent;
        _job.Items.AddRange(EmployeeService.Jobs);
        _job.SelectedIndex = 0;

        var editor = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 270,
            ColumnCount = 5,
            RowCount = 8,
            Padding = new Padding(8),
            GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
        };
        for (var i = 0; i < 5; i++)
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        for (var i = 0; i < 8; i++)
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, i % 2 == 0 ? 24 : 38));
        Add(editor, "Họ tên", _name, 0, 0);
        Add(editor, "Số điện thoại", _phone, 1, 0);
        Add(editor, "Công việc", _job, 2, 0);
        Add(editor, "Lương/giờ", _hourlyRate, 3, 0);
        Add(editor, "Địa chỉ", _address, 0, 1);
        Add(editor, "Ảnh nhân viên", _imagePath, 1, 1);
        editor.Controls.Add(_image, 4, 0);
        editor.SetRowSpan(_image, 5);
        editor.Controls.Add(_active, 4, 5);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 52,
            Padding = new Padding(6),
            WrapContents = false,
        };
        var addNew = new Button { Text = "Thêm mới", Width = 110 };
        var save = new Button { Text = "Lưu", Width = 100 };
        var deactivate = new Button { Text = "Cho nghỉ việc", Width = 130 };
        var chooseImage = new Button { Text = "Chọn ảnh", Width = 110 };
        var refresh = new Button { Text = "Làm mới", Width = 110 };
        buttons.Controls.AddRange([addNew, save, deactivate, chooseImage, refresh]);

        Controls.Add(_grid);
        Controls.Add(buttons);
        Controls.Add(editor);
        FormNavigation.AddHomeButton(this);
        addNew.Click += (_, _) => Clear();
        save.Click += (_, _) => Save();
        deactivate.Click += (_, _) => DeactivateEmployee();
        chooseImage.Click += (_, _) => ChooseImage();
        refresh.Click += (_, _) => LoadData();
        _grid.SelectionChanged += (_, _) => SelectRow();
        _grid.RowPrePaint += (_, e) =>
        {
            var row = _grid.Rows[e.RowIndex];
            row.DefaultCellStyle.BackColor =
                row.DataBoundItem is NhanVien employee && !employee.DangLamViec
                    ? Color.FromArgb(255, 235, 156)
                    : Color.Empty;
        };
        Shown += (_, _) => LoadData();
    }

    private void LoadData()
    {
        try
        {
            _grid.DataSource = ServiceFactory.Employees.All().ToList();
            var imageColumn = _grid.Columns[nameof(NhanVien.HinhAnh)];
            if (imageColumn is not null)
                imageColumn.Visible = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể tải nhân viên",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void Save()
    {
        try
        {
            ServiceFactory.Employees.Save(
                new NhanVien
                {
                    MaNhanVien = _id,
                    HoTen = _name.Text,
                    SoDienThoai = Optional(_phone.Text),
                    DiaChi = Optional(_address.Text),
                    CongViec = _job.Text,
                    LuongTheoGio = _hourlyRate.Value,
                    HinhAnh = Optional(_imagePath.Text),
                    DangLamViec = _active.Checked,
                }
            );
            MessageBox.Show(
                "Đã lưu thông tin nhân viên.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
            Clear();
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể lưu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    private void DeactivateEmployee()
    {
        if (_id == 0)
            return;
        if (
            MessageBox.Show(
                "Nhân viên sẽ được chuyển sang trạng thái nghỉ việc và vẫn giữ lại lịch sử chấm công. Tiếp tục?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) != DialogResult.Yes
        )
            return;
        try
        {
            ServiceFactory.Employees.Deactivate(_id);
            Clear();
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể cập nhật",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    private void ChooseImage()
    {
        using var dialog = new OpenFileDialog { Filter = "Ảnh|*.jpg;*.jpeg;*.png;*.bmp" };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        if (!TryLoadBitmap(dialog.FileName, out var selectedImage))
        {
            MessageBox.Show(
                "Tệp đã chọn không phải là ảnh hợp lệ hoặc không thể đọc được.",
                "Ảnh không hợp lệ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return;
        }
        selectedImage.Dispose();

        var folder = Path.Combine(AppContext.BaseDirectory, "EmployeeImages");
        Directory.CreateDirectory(folder);
        var extension = Path.GetExtension(dialog.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        File.Copy(dialog.FileName, Path.Combine(folder, fileName), true);
        _imagePath.Text = Path.Combine("EmployeeImages", fileName);
        LoadImage(_imagePath.Text);
    }

    private void SelectRow()
    {
        if (_grid.CurrentRow?.DataBoundItem is not NhanVien employee)
            return;
        _id = employee.MaNhanVien;
        _name.Text = employee.HoTen;
        _phone.Text = employee.SoDienThoai ?? "";
        _address.Text = employee.DiaChi ?? "";
        _job.SelectedItem = employee.CongViec;
        _hourlyRate.Value = Math.Min(_hourlyRate.Maximum, employee.LuongTheoGio);
        _imagePath.Text = employee.HinhAnh ?? "";
        _active.Checked = employee.DangLamViec;
        LoadImage(employee.HinhAnh);
    }

    private void Clear()
    {
        _id = 0;
        _name.Clear();
        _phone.Clear();
        _address.Clear();
        _imagePath.Clear();
        _job.SelectedIndex = 0;
        _hourlyRate.Value = 0;
        _active.Checked = true;
        LoadImage(null);
        _grid.ClearSelection();
    }

    private void LoadImage(string? path)
    {
        var actualPath = ResolveImagePath(path);
        if (actualPath is not null && TryLoadBitmap(actualPath, out var bitmap))
        {
            ReplaceImage(bitmap);
            return;
        }

        ReplaceImage(CreatePlaceholder());
    }

    private static string? ResolveImagePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return null;
        try
        {
            var normalizedPath = path.Replace('/', Path.DirectorySeparatorChar);
            var candidates = new[]
            {
                path,
                Path.Combine(AppContext.BaseDirectory, normalizedPath),
                Path.Combine(AppContext.BaseDirectory, "EmployeeImages", Path.GetFileName(path)),
                Path.Combine(Environment.CurrentDirectory, normalizedPath),
            };
            return candidates.FirstOrDefault(File.Exists);
        }
        catch (Exception ex)
            when (ex
                    is ArgumentException
                        or IOException
                        or NotSupportedException
                        or UnauthorizedAccessException
            )
        {
            return null;
        }
    }

    private void ReplaceImage(Image image)
    {
        var previous = _image.Image;
        _image.Image = image;
        previous?.Dispose();
    }

    private Bitmap CreatePlaceholder()
    {
        var bitmap = new Bitmap(_image.Width, _image.Height);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(Color.Gainsboro);
        graphics.DrawString("Chưa có ảnh", Font, Brushes.DimGray, 18, 42);
        return bitmap;
    }

    private static bool TryLoadBitmap(string path, out Bitmap bitmap)
    {
        bitmap = null!;
        try
        {
            using var stream = new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete
            );
            using var source = Image.FromStream(
                stream,
                useEmbeddedColorManagement: false,
                validateImageData: true
            );
            bitmap = new Bitmap(source);
            return true;
        }
        catch (Exception ex)
            when (ex
                    is ArgumentException
                        or System.Runtime.InteropServices.ExternalException
                        or IOException
                        or UnauthorizedAccessException
                        or OutOfMemoryException
            )
        {
            return false;
        }
    }

    private static string? Optional(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void Add(
        TableLayoutPanel panel,
        string label,
        Control control,
        int column,
        int row
    )
    {
        panel.Controls.Add(
            new Label
            {
                Text = label,
                AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                Margin = new Padding(3, 0, 3, 2),
            },
            column,
            row * 2
        );
        control.Margin = new Padding(3, 0, 3, 4);
        panel.Controls.Add(control, column, row * 2 + 1);
    }
}
