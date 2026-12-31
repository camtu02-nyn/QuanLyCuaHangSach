using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class ImportHistoryForm : Form
{
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = false,
        AllowUserToAddRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        BackgroundColor = Color.White,
    };

    public ImportHistoryForm()
    {
        Text = "Lịch sử nhập kho";
        Size = new Size(900, 520);
        StartPosition = FormStartPosition.CenterParent;

        ConfigureColumns();
        Controls.Add(_grid);
        FormNavigation.AddHomeButton(this);
        Shown += (_, _) => LoadHistory();
    }

    private void ConfigureColumns()
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ImportHistory.MaPhieuNhap),
            HeaderText = "Mã phiếu",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ImportHistory.NgayNhap),
            HeaderText = "Ngày nhập",
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" },
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ImportHistory.TenNhaCungCap),
            HeaderText = "Nhà cung cấp",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ImportHistory.NguoiNhap),
            HeaderText = "Người nhập",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ImportHistory.TongTien),
            HeaderText = "Tổng tiền",
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0 VNĐ" },
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
        });
    }

    private void LoadHistory()
    {
        try
        {
            _grid.DataSource = ServiceFactory.AdvancedTransactions.ImportHistory().ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể tải lịch sử nhập kho",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }
}
