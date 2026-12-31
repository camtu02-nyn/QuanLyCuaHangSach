using QuanLyCuaHangSach.BLL;

namespace QuanLyCuaHangSach.GUI;

public sealed class ChangePasswordForm : Form
{
    private readonly TextBox _old = new() { UseSystemPasswordChar = true };
    private readonly TextBox _new = new() { UseSystemPasswordChar = true };
    private readonly TextBox _confirm = new() { UseSystemPasswordChar = true };

    public ChangePasswordForm()
    {
        Text = "Đổi mật khẩu";
        Size = new Size(380, 240);
        var p = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 2,
            RowCount = 4,
        };
        p.Controls.Add(new Label { Text = "Mật khẩu cũ", AutoSize = true }, 0, 0);
        p.Controls.Add(_old, 1, 0);
        p.Controls.Add(new Label { Text = "Mật khẩu mới", AutoSize = true }, 0, 1);
        p.Controls.Add(_new, 1, 1);
        p.Controls.Add(new Label { Text = "Xác nhận", AutoSize = true }, 0, 2);
        p.Controls.Add(_confirm, 1, 2);
        var save = new Button
        {
            Text = "Đổi mật khẩu",
            Width = 130,
            Height = 32,
        };
        p.Controls.Add(save, 1, 3);
        Controls.Add(p);
        FormNavigation.AddHomeButton(this);
        save.Click += (_, _) => Save();
    }

    private void Save()
    {
        try
        {
            if (_new.Text != _confirm.Text)
                throw new ArgumentException("Mật khẩu xác nhận không trùng khớp.");
            ServiceFactory.Accounts.ChangePassword(_old.Text, _new.Text);
            MessageBox.Show("Đổi mật khẩu thành công.");
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Không thể đổi mật khẩu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }
}
