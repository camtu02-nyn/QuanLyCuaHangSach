using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class ImportForm : Form
{
    private readonly ComboBox _supplier = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 250,
    };
    private readonly ComboBox _book = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 250,
    };
    private readonly NumericUpDown _quantity = new()
    {
        Minimum = 1,
        Maximum = 100000,
        Value = 1,
    };
    private readonly NumericUpDown _cost = new()
    {
        Minimum = 0,
        Maximum = 100000000,
        DecimalPlaces = 2,
    };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = true,
    };
    private readonly List<ImportItem> _items = [];

    public ImportForm()
    {
        Text = "Nhập kho";
        Size = new Size(900, 600);
        var top = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 90,
            Padding = new Padding(8),
        };
        top.Controls.Add(
            new Label
            {
                Text = "Nhà cung cấp",
                AutoSize = true,
                Padding = new Padding(0, 7, 0, 0),
            }
        );
        top.Controls.Add(_supplier);
        top.Controls.Add(
            new Label
            {
                Text = "Sách",
                AutoSize = true,
                Padding = new Padding(0, 7, 0, 0),
            }
        );
        top.Controls.Add(_book);
        top.Controls.Add(
            new Label
            {
                Text = "SL",
                AutoSize = true,
                Padding = new Padding(0, 7, 0, 0),
            }
        );
        top.Controls.Add(_quantity);
        top.Controls.Add(
            new Label
            {
                Text = "Đơn giá",
                AutoSize = true,
                Padding = new Padding(0, 7, 0, 0),
            }
        );
        top.Controls.Add(_cost);
        var add = new Button
        {
            Text = "Thêm dòng",
            Width = 115,
            Height = 32,
        };
        top.Controls.Add(add);
        var save = new Button
        {
            Text = "Lưu phiếu",
            Width = 115,
            Height = 32,
        };
        var history = new Button
        {
            Text = "Lịch sử nhập kho",
            Width = 145,
            Height = 32,
        };
        top.Controls.Add(save);
        top.Controls.Add(history);
        Controls.Add(_grid);
        Controls.Add(top);
        FormNavigation.AddHomeButton(this);
        add.Click += (_, _) => AddItem();
        save.Click += (_, _) => Save();
        history.Click += (_, _) =>
        {
            using var form = new ImportHistoryForm();
            form.ShowDialog(this);
        };
        Shown += (_, _) => LoadData();
    }

    private void LoadData()
    {
        try
        {
            _supplier.DataSource = ServiceFactory.Catalog.Suppliers().ToList();
            _supplier.DisplayMember = "TenNCC";
            _supplier.ValueMember = "MaNCC";
            _book.DataSource = ServiceFactory.Books.Search("").ToList();
            _book.DisplayMember = "TenSach";
            _book.ValueMember = "MaSach";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void AddItem()
    {
        if (_book.SelectedItem is not Sach b)
            return;
        var old = _items.FirstOrDefault(x => x.MaSach == b.MaSach);
        if (old is null)
            _items.Add(
                new ImportItem
                {
                    MaSach = b.MaSach,
                    TenSach = b.TenSach,
                    SoLuongNhap = (int)_quantity.Value,
                    DonGiaNhap = _cost.Value,
                }
            );
        else
        {
            old.SoLuongNhap += (int)_quantity.Value;
            old.DonGiaNhap = _cost.Value;
        }
        _grid.DataSource = null;
        _grid.DataSource = _items.ToList();
    }

    private void Save()
    {
        try
        {
            if (_supplier.SelectedValue is null || _items.Count == 0)
                throw new ArgumentException("Chọn nhà cung cấp và thêm sản phẩm.");
            var id = ServiceFactory.AdvancedTransactions.Import(
                Convert.ToInt32(_supplier.SelectedValue),
                _items
            );
            MessageBox.Show($"Đã tạo phiếu nhập #{id}.");
            _items.Clear();
            _grid.DataSource = null;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể nhập kho",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }
}
