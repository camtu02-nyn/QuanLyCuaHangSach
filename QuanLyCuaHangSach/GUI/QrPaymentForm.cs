using QRCoder;

namespace QuanLyCuaHangSach.GUI;

public sealed class QrPaymentForm : Form
{
    public QrPaymentForm(decimal amount, string? customerName)
    {
        Text = "Thanh toán QR";
        Size = new Size(440, 590);
        StartPosition = FormStartPosition.CenterParent;
        var title = new Label
        {
            Dock = DockStyle.Top,
            Height = 42,
            Text = "QUÉT MÃ QR ĐỂ THANH TOÁN",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = Color.FromArgb(39, 68, 90),
        };
        var amountLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 38,
            Text = $"Số tiền: {amount:N0} VNĐ",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
        };
        var image = new PictureBox
        {
            Dock = DockStyle.Top,
            Height = 330,
            SizeMode = PictureBoxSizeMode.CenterImage,
            BackColor = Color.White,
        };
        var note = new Label
        {
            Dock = DockStyle.Fill,
            Text =
                "Mở ứng dụng ngân hàng, quét mã và kiểm tra đúng số tiền.\nSau khi giao dịch thành công, nhấn nút bên dưới.",
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = new Padding(10),
        };
        var confirm = new Button
        {
            Text = "Đã quét thành công",
            Width = 180,
            Height = 38,
            DialogResult = DialogResult.OK,
        };
        var cancel = new Button
        {
            Text = "Hủy",
            Width = 100,
            Height = 38,
            DialogResult = DialogResult.Cancel,
        };
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 58,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(8),
        };
        buttons.Controls.Add(confirm);
        buttons.Controls.Add(cancel);
        Controls.Add(note);
        Controls.Add(buttons);
        Controls.Add(image);
        Controls.Add(amountLabel);
        Controls.Add(title);
        AcceptButton = confirm;
        CancelButton = cancel;
        image.Image = CreateQr(amount, customerName);
    }

    private static Bitmap CreateQr(decimal amount, string? customerName)
    {
        var payload =
            $"QUAN_LY_NHA_SACH|AMOUNT={amount:0.00}|CUSTOMER={customerName ?? "Khach"}|TIME={DateTime.Now:yyyyMMddHHmmss}";
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var qr = new PngByteQRCode(data);
        using var stream = new MemoryStream(qr.GetGraphic(8));
        using var source = Image.FromStream(stream);
        return new Bitmap(source);
    }
}
