using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class InvoiceDetailsForm : Form
{
    public InvoiceDetailsForm(
        int invoiceId,
        IReadOnlyCollection<CartItem> items,
        decimal discountAmount,
        decimal change,
        string paymentMethod
    )
    {
        Text = $"Hóa đơn #{invoiceId}";
        Size = new Size(850, 560);
        StartPosition = FormStartPosition.CenterParent;
        var header = new Label
        {
            Dock = DockStyle.Top,
            Height = 54,
            Text = $"HÓA ĐƠN #{invoiceId}    |    Thanh toán: {paymentMethod}",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(39, 68, 90),
        };
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AutoGenerateColumns = true,
            DataSource = items.ToList(),
            BackgroundColor = Color.White,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        };
        var total = items.Sum(x => x.ThanhTien);
        var footer = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 76,
            Padding = new Padding(12),
            TextAlign = ContentAlignment.MiddleRight,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Text =
                $"Tạm tính: {total:N0} VNĐ   |   Giảm: {discountAmount:N0} VNĐ   |   Tổng thanh toán: {total - discountAmount:N0} VNĐ   |   Tiền thừa: {change:N0} VNĐ",
        };
        Controls.Add(grid);
        Controls.Add(footer);
        Controls.Add(header);
        FormNavigation.AddHomeButton(this);
    }
}
