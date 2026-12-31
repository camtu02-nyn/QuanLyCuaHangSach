using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class LoginForm : Form
{
    private readonly TextBox _username = new() { Width = 240 };
    private readonly TextBox _password = new() { Width = 240, UseSystemPasswordChar = true };
    private readonly Button _login = new() { Text = "Đăng nhập", Width = 120 };

    public LoginForm()
    {
        Text = "Đăng nhập - Quản lý nhà sách";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        ClientSize = new Size(390, 220);
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(35),
            RowCount = 4,
            ColumnCount = 2,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.Controls.Add(new Label { Text = "Tài khoản", AutoSize = true }, 0, 0);
        layout.Controls.Add(_username, 1, 0);
        layout.Controls.Add(new Label { Text = "Mật khẩu", AutoSize = true }, 0, 1);
        layout.Controls.Add(_password, 1, 1);
        layout.Controls.Add(_login, 1, 2);
        layout.Controls.Add(
            new Label
            {
                Text = "Mặc định: admin / Admin@123",
                AutoSize = true,
                ForeColor = Color.Gray,
            },
            1,
            3
        );
        Controls.Add(layout);
        AcceptButton = _login;
        _login.Click += LoginClicked;
    }

    private void LoginClicked(object? sender, EventArgs e)
    {
        try
        {
            AppSession.SignIn(ServiceFactory.Auth.Login(_username.Text, _password.Text));
            Hide();
            using var main = new MainForm();
            main.ShowDialog(this);
            AppSession.SignOut();
            Show();
        }
        catch (Exception ex)
            when (ex
                    is InvalidOperationException
                        or Microsoft.Data.SqlClient.SqlException
                        or FileNotFoundException
            )
        {
            MessageBox.Show(
                ex.Message,
                "Đăng nhập thất bại",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }
}
