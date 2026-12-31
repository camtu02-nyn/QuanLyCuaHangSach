using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class AccountManagementForm : Form
{
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
    };
    private readonly TextBox _username = new();
    private readonly TextBox _name = new();
    private readonly TextBox _password = new() { UseSystemPasswordChar = true };
    private readonly ComboBox _role = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckBox _active = new() { Text = "Hoạt động", Checked = true };
    private int _id;

    public AccountManagementForm()
    {
        Text = "Quản lý tài khoản";
        Size = new Size(850, 550);
        _role.Items.AddRange(["Admin", "NhanVien"]);
        _role.SelectedIndex = 1;
        var top = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 90,
            Padding = new Padding(8),
        };
        top.Controls.Add(new Label { Text = "Tài khoản", AutoSize = true });
        top.Controls.Add(_username);
        top.Controls.Add(new Label { Text = "Họ tên", AutoSize = true });
        top.Controls.Add(_name);
        top.Controls.Add(new Label { Text = "Mật khẩu mới", AutoSize = true });
        top.Controls.Add(_password);
        top.Controls.Add(_role);
        top.Controls.Add(_active);
        var save = new Button
        {
            Text = "Lưu",
            Width = 100,
            Height = 32,
        };
        top.Controls.Add(save);
        Controls.Add(_grid);
        Controls.Add(top);
        FormNavigation.AddHomeButton(this);
        save.Click += (_, _) => Save();
        _grid.SelectionChanged += (_, _) => Select();
        Shown += (_, _) => LoadData();
    }

    private void LoadData()
    {
        try
        {
            _grid.DataSource = ServiceFactory.Accounts.All().ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void Select()
    {
        if (_grid.CurrentRow?.DataBoundItem is not TaiKhoan x)
            return;
        _id = x.MaND;
        _username.Text = x.TenDangNhap;
        _username.Enabled = false;
        _name.Text = x.HoTen;
        _role.SelectedItem = x.Quyen;
        _active.Checked = x.TrangThai;
        _password.Clear();
    }

    private void Save()
    {
        try
        {
            ServiceFactory.Accounts.Save(
                new TaiKhoan
                {
                    MaND = _id,
                    TenDangNhap = _username.Text,
                    HoTen = _name.Text,
                    Quyen = _role.Text,
                    TrangThai = _active.Checked,
                },
                _password.Text
            );
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
