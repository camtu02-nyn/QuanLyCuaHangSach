using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class PosForm : Form
{
    private readonly TextBox _search = new() { Width = 260 };
    private readonly DataGridView _books = new()
    {
        ReadOnly = true,
        AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        Dock = DockStyle.Fill,
    };
    private readonly DataGridView _cartGrid = new()
    {
        ReadOnly = true,
        AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        Dock = DockStyle.Fill,
    };
    private readonly NumericUpDown _quantity = new()
    {
        Minimum = 1,
        Maximum = 10000,
        Value = 1,
    };
    private readonly NumericUpDown _discount = new()
    {
        Minimum = 0,
        Maximum = 100,
        DecimalPlaces = 2,
    };
    private readonly NumericUpDown _cash = new()
    {
        Minimum = 0,
        Maximum = 100000000,
        DecimalPlaces = 2,
    };
    private readonly ComboBox _paymentMethod = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 120,
    };
    private readonly TextBox _customer = new();
    private readonly TextBox _phone = new();
    private readonly Label _total = new() { AutoSize = true };
    private readonly Label _change = new() { AutoSize = true };
    private readonly Label _selectedBook = new()
    {
        AutoSize = false,
        Dock = DockStyle.Fill,
        Padding = new Padding(24),
        Font = new Font("Segoe UI", 12F),
        TextAlign = ContentAlignment.TopLeft,
    };
    private readonly List<CartItem> _items = [];

    public PosForm()
    {
        Text = "Bán hàng POS";
        WindowState = FormWindowState.Maximized;
        _paymentMethod.Items.AddRange(["Tiền mặt", "QR"]);
        _paymentMethod.SelectedIndex = 0;

        ConfigureGrid(
            _books,
            [("MaSach", "Mã sách"), ("TenSach", "Tên sách"), ("TenTacGia", "Tác giả")]
        );
        ConfigureGrid(
            _cartGrid,
            [
                ("MaSach", "Mã sách"),
                ("TenSach", "Tên sách"),
                ("TenTacGia", "Tác giả"),
                ("SoLuong", "Số lượng"),
                ("DonGia", "Đơn giá"),
                ("ThanhTien", "Thành tiền"),
            ]
        );

        var search = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 45,
            Padding = new Padding(6),
        };
        search.Controls.Add(
            new Label
            {
                Text = "Tìm sách",
                AutoSize = true,
                Padding = new Padding(0, 7, 0, 0),
            }
        );
        search.Controls.Add(_search);
        var add = new Button
        {
            Text = "Thêm vào giỏ",
            Width = 120,
            Height = 32,
        };
        search.Controls.Add(_quantity);
        search.Controls.Add(add);

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(0, 0, 0, 4),
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
        content.Controls.Add(_books, 0, 0);
        content.Controls.Add(_selectedBook, 1, 0);
        content.Controls.Add(_cartGrid, 2, 0);

        var bottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 90,
            Padding = new Padding(6),
        };
        bottom.Controls.Add(new Label { Text = "Khách", AutoSize = true });
        bottom.Controls.Add(_customer);
        bottom.Controls.Add(new Label { Text = "SĐT", AutoSize = true });
        bottom.Controls.Add(_phone);
        bottom.Controls.Add(new Label { Text = "Giảm (%)", AutoSize = true });
        bottom.Controls.Add(_discount);
        bottom.Controls.Add(new Label { Text = "Thanh toán", AutoSize = true });
        bottom.Controls.Add(_paymentMethod);
        bottom.Controls.Add(new Label { Text = "Khách đưa", AutoSize = true });
        bottom.Controls.Add(_cash);
        bottom.Controls.Add(_total);
        bottom.Controls.Add(_change);
        var checkout = new Button
        {
            Text = "Thanh toán",
            Width = 120,
            Height = 32,
        };
        bottom.Controls.Add(checkout);

        Controls.Add(content);
        Controls.Add(bottom);
        Controls.Add(search);
        FormNavigation.AddHomeButton(this);
        _search.TextChanged += (_, _) => LoadBooks();
        add.Click += (_, _) => AddItem();
        _books.CellClick += (_, e) => SelectBook(e.RowIndex, e.ColumnIndex);
        _discount.ValueChanged += (_, _) => UpdateTotal();
        _cash.ValueChanged += (_, _) => UpdateTotal();
        _paymentMethod.SelectedIndexChanged += (_, _) => UpdateTotal();
        checkout.Click += (_, _) => Checkout();
        Shown += (_, _) => LoadBooks();
    }

    private static void ConfigureGrid(DataGridView grid, (string Property, string Header)[] columns)
    {
        foreach (var (property, header) in columns)
            grid.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = property,
                    HeaderText = header,
                    Name = property,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                }
            );
        grid.AllowUserToAddRows = false;
        grid.RowHeadersVisible = false;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
    }

    private void LoadBooks()
    {
        try
        {
            _books.DataSource = ServiceFactory.Books.Search(_search.Text).ToList();
            ConfigureBookColumns();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void ConfigureBookColumns()
    {
        var visible = new HashSet<string>([
            nameof(Sach.MaSach),
            nameof(Sach.TenSach),
            nameof(Sach.TenTacGia),
            nameof(Sach.TenLoai),
        ]);
        foreach (DataGridViewColumn column in _books.Columns)
        {
            column.Visible = visible.Contains(column.DataPropertyName);
            if (column.DataPropertyName == nameof(Sach.MaSach))
                column.HeaderText = "Mã sách";
            if (column.DataPropertyName == nameof(Sach.TenSach))
                column.HeaderText = "Tên sách";
            if (column.DataPropertyName == nameof(Sach.TenTacGia))
                column.HeaderText = "Tác giả";
            if (column.DataPropertyName == nameof(Sach.TenLoai))
                column.HeaderText = "Thể loại";
        }
    }

    private void SelectBook(int rowIndex, int columnIndex)
    {
        if (rowIndex < 0 || columnIndex < 0 || _books.Rows[rowIndex].DataBoundItem is not Sach book)
            return;
        var property = _books.Columns[columnIndex].DataPropertyName;
        if (property != nameof(Sach.MaSach) && property != nameof(Sach.TenSach))
            return;
        _selectedBook.Text =
            $"THÔNG TIN SÁCH\n\nMã sách: {book.MaSach}\nTên sách: {book.TenSach}\nTác giả: {book.TenTacGia}\nThể loại: {book.TenLoai}\nNhà xuất bản: {book.TenNXB}\nGiá bán: {book.GiaBan:N0} VNĐ\nTồn kho: {book.SoLuongTon}";
    }

    private void AddItem()
    {
        if (_books.CurrentRow?.DataBoundItem is not Sach book)
            return;
        var old = _items.FirstOrDefault(x => x.MaSach == book.MaSach);
        if (old is null)
            _items.Add(
                new CartItem
                {
                    MaSach = book.MaSach,
                    TenSach = book.TenSach,
                    TenTacGia = book.TenTacGia,
                    DonGia = book.GiaBan,
                    SoLuong = (int)_quantity.Value,
                }
            );
        else
            old.SoLuong += (int)_quantity.Value;
        RefreshCart();
    }

    private void RefreshCart()
    {
        _cartGrid.DataSource = null;
        _cartGrid.DataSource = _items.ToList();
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        var subtotal = _items.Sum(x => x.ThanhTien);
        var discountAmount = subtotal * _discount.Value / 100m;
        var payable = subtotal - discountAmount;
        var isQr = _paymentMethod.Text == "QR";
        _cash.Enabled = !isQr;
        _total.Text = $"Tổng: {payable:N0}";
        if (isQr)
            _change.Text = "QR: chờ xác nhận thanh toán";
        else if (_cash.Value >= payable)
            _change.Text = $"Thừa: {_cash.Value - payable:N0}";
        else
            _change.Text = $"Thiếu: {payable - _cash.Value:N0}";
    }

    private void Checkout()
    {
        try
        {
            if (_items.Count == 0)
                throw new ArgumentException(
                    "Giỏ hàng đang trống. Hãy thêm sách trước khi thanh toán."
                );
            var subtotal = _items.Sum(x => x.ThanhTien);
            var discountAmount = subtotal * _discount.Value / 100m;
            var payable = subtotal - discountAmount;
            var paymentMethod = _paymentMethod.Text;
            if (paymentMethod == "Tiền mặt" && _cash.Value < payable)
                throw new ArgumentException(
                    $"Tiền khách đưa chưa đủ. Còn thiếu {payable - _cash.Value:N0} VNĐ."
                );
            if (paymentMethod == "QR")
            {
                using var qrForm = new QrPaymentForm(payable, _customer.Text);
                if (qrForm.ShowDialog(this) != DialogResult.OK)
                    return;
            }
            var cash = paymentMethod == "QR" ? payable : _cash.Value;
            var result = ServiceFactory.AdvancedTransactions.Sell(
                _customer.Text,
                _phone.Text,
                discountAmount,
                cash,
                paymentMethod,
                _items
            );
            MessageBox.Show(
                "Thanh toán thành công.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
            using var invoice = new InvoiceDetailsForm(
                result.InvoiceId,
                _items.ToList(),
                discountAmount,
                result.Change,
                paymentMethod
            );
            invoice.ShowDialog(this);
            _items.Clear();
            RefreshCart();
            LoadBooks();
        }
        catch (Exception ex)
        {
            var message = ex.Message.Contains(
                "Could not find stored procedure",
                StringComparison.OrdinalIgnoreCase
            )
                ? "Database chưa được cập nhật nghiệp vụ POS nhiều dòng. Hãy chạy file Database\\02_FeatureMigration.sql trong SQL Server rồi thử lại."
                : ex.Message;
            MessageBox.Show(
                message,
                "Không thể thanh toán",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }
}
