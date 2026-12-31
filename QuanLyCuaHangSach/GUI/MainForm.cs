using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class MainForm : Form
{
    private readonly TextBox _search = new()
    {
        Width = 300,
        Height = 32,
        Font = new Font("Segoe UI", 10F),
    };
    private readonly DataGridView _books = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = true,
        AllowUserToAddRows = false,
    };
    private readonly Button _searchButton = new()
    {
        Text = "🔎  Tìm kiếm",
        Width = 120,
        Height = 36,
        Font = new Font("Segoe UI", 10F),
    };
    private readonly Button _sellButton = new()
    {
        Text = "💳  Bán sách",
        Width = 204,
        Height = 42,
        Font = new Font("Segoe UI", 10F),
    };
    private readonly Button _importButton = new()
    {
        Text = "📦  Nhập kho",
        Width = 204,
        Height = 42,
        Font = new Font("Segoe UI", 10F),
    };
    private IReadOnlyList<Sach> _currentBooks = [];

    public MainForm()
    {
        Text = $"Quản lý nhà sách - {AppSession.CurrentUser?.HoTen}";
        WindowState = FormWindowState.Maximized;
        BackColor = Color.FromArgb(248, 250, 252);
        var top = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 62,
            Padding = new Padding(14, 12, 14, 8),
            WrapContents = false,
            BackColor = Color.White,
        };
        top.Controls.Add(
            new Label
            {
                Text = "Từ khóa:",
                AutoSize = true,
                Padding = new Padding(0, 8, 8, 0),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
            }
        );
        top.Controls.Add(_search);
        top.Controls.Add(_searchButton);
        var sidebar = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            Width = 230,
            Padding = new Padding(12),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.FromArgb(232, 240, 252),
        };
        sidebar.Controls.Add(
            new Label
            {
                Text = "NHÀ SÁCH\nQUẢN LÝ",
                Width = 204,
                Height = 62,
                ForeColor = Color.FromArgb(39, 68, 90),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, 16),
            }
        );
        var posButton = CreateMenuButton("🛒  Bán hàng POS");
        var booksButton = CreateMenuButton("📚  Quản lý sách");
        var catalogButton = CreateMenuButton("🗂  Danh mục");
        var reportButton = CreateMenuButton("📊  Báo cáo");
        var passwordButton = CreateMenuButton("🔐  Đổi mật khẩu");
        var accountButton = CreateMenuButton("👥  Tài khoản");
        var employeeButton = CreateMenuButton("🧑‍💼  Nhân viên");
        var attendanceButton = CreateMenuButton("🕒  Chấm công & lương");
        var selfAttendanceButton = CreateMenuButton("🕒  Tự chấm công");
        var logoutButton = CreateMenuButton("↪  Đăng xuất");
        accountButton.Visible = AppSession.IsAdmin;
        employeeButton.Visible = AppSession.IsAdmin;
        attendanceButton.Visible = AppSession.IsAdmin;
        selfAttendanceButton.Visible = !AppSession.IsAdmin;
        sidebar.Controls.AddRange([
            _sellButton,
            _importButton,
            posButton,
            booksButton,
            catalogButton,
            reportButton,
            passwordButton,
            accountButton,
            employeeButton,
            attendanceButton,
            selfAttendanceButton,
            logoutButton,
        ]);
        FormNavigation.StyleButtons(sidebar.Controls);
        StyleActionButton(_sellButton, Color.FromArgb(191, 219, 254));
        StyleActionButton(_importButton, Color.FromArgb(187, 230, 215));
        _books.BackgroundColor = Color.White;
        _books.BorderStyle = BorderStyle.None;
        _books.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(174, 205, 235);
        _books.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 58, 95);
        _books.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _books.EnableHeadersVisualStyles = false;
        _books.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 255);
        Controls.Add(_books);
        Controls.Add(top);
        Controls.Add(sidebar);
        _searchButton.Click += (_, _) => LoadBooks();
        _search.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
                LoadBooks();
        };
        _sellButton.Click += (_, _) =>
        {
            using var f = new PosForm();
            f.ShowDialog(this);
            LoadBooks();
        };
        _importButton.Click += ImportClicked;
        posButton.Click += (_, _) =>
        {
            using var f = new PosForm();
            f.ShowDialog(this);
            LoadBooks();
        };
        booksButton.Click += (_, _) =>
        {
            using var f = new BookManagementForm();
            f.ShowDialog(this);
            LoadBooks();
        };
        catalogButton.Click += (_, _) =>
        {
            using var f = new CatalogManagementForm();
            f.ShowDialog(this);
            LoadBooks();
        };
        reportButton.Click += (_, _) =>
        {
            using var f = new ReportForm();
            f.ShowDialog(this);
        };
        passwordButton.Click += (_, _) =>
        {
            using var f = new ChangePasswordForm();
            f.ShowDialog(this);
        };
        accountButton.Click += (_, _) =>
        {
            using var f = new AccountManagementForm();
            f.ShowDialog(this);
        };
        employeeButton.Click += (_, _) =>
        {
            using var f = new EmployeeManagementForm();
            f.ShowDialog(this);
        };
        attendanceButton.Click += (_, _) =>
        {
            using var f = new AttendanceManagementForm();
            f.ShowDialog(this);
        };
        selfAttendanceButton.Click += (_, _) =>
        {
            using var f = new EmployeeAttendanceForm();
            f.ShowDialog(this);
        };
        logoutButton.Click += (_, _) => Close();
        _importButton.Visible = AppSession.IsAdmin;
        Shown += (_, _) => LoadBooks();
    }

    private static Button CreateMenuButton(string text) =>
        new()
        {
            Text = text,
            Width = 204,
            Height = 42,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 4, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(220, 233, 248),
            ForeColor = Color.FromArgb(39, 68, 90),
            FlatAppearance = { BorderColor = Color.FromArgb(174, 198, 224), BorderSize = 1 },
            Margin = new Padding(0, 0, 0, 8),
        };

    private static void StyleActionButton(Button button, Color color)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = color;
        button.ForeColor = Color.FromArgb(39, 68, 90);
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Padding = new Padding(12, 0, 4, 0);
        button.FlatAppearance.BorderColor = Color.FromArgb(154, 183, 215);
        button.FlatAppearance.BorderSize = 1;
        button.Margin = new Padding(0, 0, 0, 8);
    }

    private void LoadBooks()
    {
        try
        {
            _currentBooks = ServiceFactory.Books.Search(_search.Text);
            _books.DataSource = _currentBooks.ToList();
        }
        catch (Exception ex)
            when (ex is Microsoft.Data.SqlClient.SqlException or FileNotFoundException)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể tải dữ liệu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void SellClicked(object? sender, EventArgs e)
    {
        if (_books.CurrentRow?.DataBoundItem is not Sach book)
            return;
        var quantityText = Microsoft.VisualBasic.Interaction.InputBox(
            $"Số lượng bán (tồn: {book.SoLuongTon}):",
            "Bán sách",
            "1"
        );
        if (!int.TryParse(quantityText, out var quantity))
            return;
        try
        {
            var invoiceId = ServiceFactory.Transactions.Sell(book.MaSach, quantity, 0, null, null);
            MessageBox.Show(
                $"Đã lập hóa đơn #{invoiceId}.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
            LoadBooks();
        }
        catch (Exception ex)
            when (ex
                    is InvalidOperationException
                        or UnauthorizedAccessException
                        or Microsoft.Data.SqlClient.SqlException
            )
        {
            MessageBox.Show(
                ex.Message,
                "Không thể bán sách",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    private void ImportClicked(object? sender, EventArgs e)
    {
        using var form = new ImportForm();
        form.ShowDialog(this);
        LoadBooks();
    }
}
