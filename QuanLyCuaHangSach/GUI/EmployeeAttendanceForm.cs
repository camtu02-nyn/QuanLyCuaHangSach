using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class EmployeeAttendanceForm : Form
{
    private readonly ComboBox _job = new()
    {
        Width = 170,
        DropDownStyle = ComboBoxStyle.DropDownList,
    };
    private readonly ComboBox _employee = new()
    {
        Width = 230,
        DropDownStyle = ComboBoxStyle.DropDownList,
    };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = true,
        AllowUserToAddRows = false,
    };
    private readonly Button _punch = new()
    {
        Text = "Chấm vào / Chấm ra",
        Width = 170,
        Height = 36,
    };
    private List<NhanVien> _employees = [];

    public EmployeeAttendanceForm()
    {
        Text = "Chấm công nhân viên";
        Size = new Size(1000, 600);
        StartPosition = FormStartPosition.CenterParent;
        _job.Items.Add("Tất cả chức vụ");
        _job.Items.AddRange(EmployeeService.Jobs);
        _job.SelectedIndex = 0;
        var top = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 58,
            Padding = new Padding(8),
            WrapContents = false,
        };
        top.Controls.Add(
            new Label
            {
                Text = "Chức vụ",
                AutoSize = true,
                Padding = new Padding(0, 9, 6, 0),
            }
        );
        top.Controls.Add(_job);
        top.Controls.Add(
            new Label
            {
                Text = "Nhân viên",
                AutoSize = true,
                Padding = new Padding(12, 9, 6, 0),
            }
        );
        top.Controls.Add(_employee);
        top.Controls.Add(_punch);
        Controls.Add(_grid);
        Controls.Add(top);
        FormNavigation.AddHomeButton(this);
        _job.SelectedIndexChanged += (_, _) => FilterEmployees();
        _employee.SelectedIndexChanged += (_, _) => LoadData();
        _punch.Click += (_, _) => Punch();
        Shown += (_, _) => LoadEmployees();
    }

    private void LoadEmployees()
    {
        try
        {
            _employees = ServiceFactory.Employees.ActiveEmployees().ToList();
            FilterEmployees();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể tải nhân viên",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    private void FilterEmployees()
    {
        var job = _job.SelectedIndex <= 0 ? null : _job.Text;
        var filtered = _employees.Where(x => job is null || x.CongViec == job).ToList();
        _employee.DataSource = filtered;
        _employee.DisplayMember = nameof(NhanVien.HoTen);
        _employee.ValueMember = nameof(NhanVien.MaNhanVien);
        _employee.SelectedIndex = filtered.Count == 0 ? -1 : 0;
        LoadData();
    }

    private void Punch()
    {
        try
        {
            if (_employee.SelectedValue is not int employeeId || employeeId <= 0)
                throw new ArgumentException("Hãy chọn nhân viên cần chấm công.");
            ServiceFactory.Employees.PunchAttendance(employeeId);
            LoadData();
            MessageBox.Show(
                "Đã ghi nhận chấm công.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể chấm công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    private void LoadData()
    {
        if (_employee.SelectedValue is not int employeeId || employeeId <= 0)
        {
            _grid.DataSource = null;
            return;
        }
        try
        {
            _grid.DataSource = ServiceFactory
                .Employees.MyAttendance(employeeId, DateTime.Today.AddDays(-31), DateTime.Today)
                .ToList();
            if (_grid.Columns[nameof(ChamCong.LuongTheoGio)] is not null)
                _grid.Columns[nameof(ChamCong.LuongTheoGio)].Visible = false;
            if (_grid.Columns[nameof(ChamCong.TienCong)] is not null)
                _grid.Columns[nameof(ChamCong.TienCong)].Visible = false;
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
}
