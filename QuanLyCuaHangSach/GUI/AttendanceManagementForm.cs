using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class AttendanceManagementForm : Form
{
    private readonly DataGridView _attendanceGrid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = true,
        AllowUserToAddRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
    };
    private readonly DataGridView _payrollGrid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = true,
        AllowUserToAddRows = false,
    };
    private readonly ComboBox _periodMode = new()
    {
        Width = 100,
        DropDownStyle = ComboBoxStyle.DropDownList,
    };
    private readonly DateTimePicker _from = new()
    {
        Width = 115,
        Format = DateTimePickerFormat.Short,
    };
    private readonly DateTimePicker _to = new()
    {
        Width = 115,
        Format = DateTimePickerFormat.Short,
    };
    private readonly ComboBox _filterJob = new()
    {
        Width = 130,
        DropDownStyle = ComboBoxStyle.DropDownList,
    };
    private readonly Label _payrollPeriod = new()
    {
        Dock = DockStyle.Top,
        Height = 36,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(8, 0, 0, 0),
        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
        ForeColor = Color.FromArgb(39, 68, 90),
    };

    public AttendanceManagementForm()
    {
        Text = "Chấm công và bảng lương";
        Size = new Size(1200, 720);
        StartPosition = FormStartPosition.CenterParent;
        _periodMode.Items.AddRange(["Theo ngày", "Theo tháng", "Tất cả"]);
        _periodMode.SelectedIndex = 1;
        _filterJob.Items.Add("Tất cả công việc");
        _filterJob.Items.AddRange(EmployeeService.Jobs);
        _filterJob.SelectedIndex = 0;

        var tabs = new TabControl { Dock = DockStyle.Fill };
        var attendancePage = new TabPage("Chấm công từng ngày");
        var payrollPage = new TabPage("Bảng lương");
        attendancePage.Controls.Add(BuildAttendancePage());
        payrollPage.Controls.Add(_payrollGrid);
        payrollPage.Controls.Add(_payrollPeriod);
        tabs.TabPages.Add(attendancePage);
        tabs.TabPages.Add(payrollPage);

        Controls.Add(tabs);
        FormNavigation.AddHomeButton(this);
        _periodMode.SelectedIndexChanged += (_, _) => UpdatePeriod();
        Shown += (_, _) =>
        {
            UpdatePeriod();
            LoadAttendance();
            LoadPayroll();
        };
    }

    private Control BuildAttendancePage()
    {
        var container = new Panel { Dock = DockStyle.Fill };
        var filter = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(6),
            WrapContents = false,
        };
        filter.Controls.Add(
            new Label
            {
                Text = "Lọc",
                AutoSize = true,
                Padding = new Padding(0, 8, 8, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            }
        );
        filter.Controls.Add(_periodMode);
        filter.Controls.Add(
            new Label
            {
                Text = "Từ",
                AutoSize = true,
                Padding = new Padding(4, 8, 2, 0),
            }
        );
        filter.Controls.Add(_from);
        filter.Controls.Add(
            new Label
            {
                Text = "Đến",
                AutoSize = true,
                Padding = new Padding(4, 8, 2, 0),
            }
        );
        filter.Controls.Add(_to);
        filter.Controls.Add(
            new Label
            {
                Text = "Công việc",
                AutoSize = true,
                Padding = new Padding(8, 8, 2, 0),
            }
        );
        filter.Controls.Add(_filterJob);
        var filterButton = new Button { Text = "Lọc", Width = 70 };
        filter.Controls.Add(filterButton);

        container.Controls.Add(_attendanceGrid);
        container.Controls.Add(filter);
        filterButton.Click += (_, _) => LoadAttendance();
        return container;
    }

    private void LoadAttendance()
    {
        try
        {
            DateTime? from = _periodMode.SelectedIndex == 2 ? null : _from.Value.Date;
            DateTime? to = _periodMode.SelectedIndex == 2 ? null : _to.Value.Date;
            var job = _filterJob.SelectedIndex <= 0 ? "" : _filterJob.Text;
            _attendanceGrid.DataSource = ServiceFactory
                .Employees.Attendance(from, to, job)
                .ToList();
            ConfigureGrid(
                _attendanceGrid,
                new Dictionary<string, string>
                {
                    [nameof(ChamCong.MaChamCong)] = "Mã",
                    [nameof(ChamCong.MaNhanVien)] = "Mã NV",
                    [nameof(ChamCong.HoTen)] = "Nhân viên",
                    [nameof(ChamCong.CongViec)] = "Công việc",
                    [nameof(ChamCong.NgayLam)] = "Ngày làm",
                    [nameof(ChamCong.GioVao)] = "Giờ vào",
                    [nameof(ChamCong.GioRa)] = "Giờ ra",
                    [nameof(ChamCong.SoGioLam)] = "Số giờ",
                    [nameof(ChamCong.LuongTheoGio)] = "Lương/giờ",
                    [nameof(ChamCong.TienCong)] = "Tiền công",
                }
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể tải chấm công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    private void LoadPayroll()
    {
        try
        {
            var period = EmployeeService.CurrentPayrollPeriod(DateTime.Today);
            var job = _filterJob.SelectedIndex <= 0 ? "" : _filterJob.Text;
            _payrollGrid.DataSource = ServiceFactory
                .Employees.Payroll(period.From, period.To, job)
                .ToList();
            _payrollPeriod.Text =
                $"Kỳ lương: {period.From:dd/MM/yyyy} - {period.To:dd/MM/yyyy} | Ngày trả lương: ngày 15 hằng tháng";
            ConfigureGrid(
                _payrollGrid,
                new Dictionary<string, string>
                {
                    [nameof(BangLuongNhanVien.MaNhanVien)] = "Mã NV",
                    [nameof(BangLuongNhanVien.HoTen)] = "Nhân viên",
                    [nameof(BangLuongNhanVien.CongViec)] = "Công việc",
                    [nameof(BangLuongNhanVien.LuongTheoGio)] = "Lương/giờ",
                    [nameof(BangLuongNhanVien.TongGioLam)] = "Tổng giờ",
                    [nameof(BangLuongNhanVien.TongLuong)] = "Tổng lương",
                }
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể tải bảng lương",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    private void UpdatePeriod()
    {
        if (_periodMode.SelectedIndex == 0)
        {
            _from.Value = DateTime.Today;
            _to.Value = DateTime.Today;
        }
        else if (_periodMode.SelectedIndex == 1)
        {
            _from.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            _to.Value = _from.Value.Date.AddMonths(1).AddDays(-1);
        }
        _from.Enabled = _periodMode.SelectedIndex != 2;
        _to.Enabled = _periodMode.SelectedIndex != 2;
    }

    private static void ConfigureGrid(DataGridView grid, Dictionary<string, string> headers)
    {
        foreach (var item in headers)
            if (grid.Columns[item.Key] is DataGridViewColumn column)
            {
                column.HeaderText = item.Value;
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
    }
}
