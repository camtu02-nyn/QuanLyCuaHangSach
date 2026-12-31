using System.Collections.Generic;

namespace QuanLyCuaHangSach.GUI;

public static class FormNavigation
{
    public static void AddHomeButton(Form form)
    {
        StyleButtons(form.Controls);
        var panel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            Padding = new Padding(8),
        };
        var button = new Button
        {
            Text = "⌂  Trang chủ",
            Width = 130,
            Height = 32,
            AutoSize = false,
            Font = new Font("Segoe UI", 10F),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(220, 233, 248),
            ForeColor = Color.FromArgb(39, 68, 90),
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(154, 183, 215);
        button.Click += (_, _) => form.Close();
        panel.Controls.Add(button);
        form.Controls.Add(panel);
    }

    public static void StyleButtons(Control.ControlCollection controls)
    {
        foreach (var button in FindButtons(controls))
        {
            button.AutoSize = false;
            button.Height = Math.Max(button.Height, 34);
            button.Font = new Font("Segoe UI", 10F);
            var requiredWidth = TextRenderer.MeasureText(button.Text, button.Font).Width + 28;
            button.Width = Math.Max(button.Width, Math.Max(100, requiredWidth));
            button.Padding = new Padding(6, 0, 6, 0);
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Color.FromArgb(220, 233, 248);
            button.ForeColor = Color.FromArgb(39, 68, 90);
            button.FlatAppearance.BorderColor = Color.FromArgb(154, 183, 215);
            button.FlatAppearance.BorderSize = 1;
        }
    }

    private static IEnumerable<Button> FindButtons(Control.ControlCollection controls)
    {
        foreach (Control control in controls)
        {
            if (control is Button button)
                yield return button;
            foreach (var nested in FindButtons(control.Controls))
                yield return nested;
        }
    }
}
