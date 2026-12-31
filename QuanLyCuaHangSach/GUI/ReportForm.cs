using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class ReportForm : Form
{
    private readonly DateTimePicker _from = new() { Value = DateTime.Today.AddMonths(-1) };
    private readonly DateTimePicker _to = new() { Value = DateTime.Today };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = true,
    };
    private readonly DataGridView _invoiceGrid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = false,
        AllowUserToAddRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
    };
    private readonly TextBox _invoiceFilter = new() { Width = 240 };
    private readonly Label _invoiceTotal = new()
    {
        Dock = DockStyle.Bottom,
        Height = 42,
        TextAlign = ContentAlignment.MiddleRight,
        Font = new Font("Segoe UI", 11F, FontStyle.Bold),
        ForeColor = Color.FromArgb(39, 68, 90),
    };
    private readonly BarPanel _chart = new();
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private IReadOnlyList<InvoiceReportRow> _invoiceData = [];

    public ReportForm()
    {
        Text = "Báo cáo thống kê";
        Size = new Size(1100, 700);
        var top = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 50,
            Padding = new Padding(8),
        };
        top.Controls.Add(
            new Label
            {
                Text = "Từ",
                AutoSize = true,
                Padding = new Padding(0, 7, 0, 0),
            }
        );
        top.Controls.Add(_from);
        top.Controls.Add(
            new Label
            {
                Text = "Đến",
                AutoSize = true,
                Padding = new Padding(0, 7, 0, 0),
            }
        );
        top.Controls.Add(_to);
        var revenue = new Button
        {
            Text = "Doanh thu",
            Width = 110,
            Height = 32,
        };
        var best = new Button
        {
            Text = "Bán chạy",
            Width = 110,
            Height = 32,
        };
        var low = new Button
        {
            Text = "Sắp hết",
            Width = 110,
            Height = 32,
        };
        var invoices = new Button
        {
            Text = "Tổng hóa đơn",
            Width = 125,
            Height = 32,
        };
        top.Controls.AddRange([revenue, best, low, invoices]);
        var page1 = new TabPage("Dữ liệu");
        page1.Controls.Add(_grid);
        var page2 = new TabPage("Biểu đồ doanh thu");
        page2.Controls.Add(_chart);
        var invoicePage = new TabPage("Tổng hóa đơn");
        var invoiceFilterPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 42,
            Padding = new Padding(6),
        };
        invoiceFilterPanel.Controls.Add(
            new Label
            {
                Text = "Tìm khách hàng / SĐT / mã HĐ",
                AutoSize = true,
                Padding = new Padding(0, 7, 0, 0),
            }
        );
        invoiceFilterPanel.Controls.Add(_invoiceFilter);
        var filterButton = new Button { Text = "Lọc", Width = 70 };
        var clearFilterButton = new Button { Text = "Xóa lọc", Width = 80 };
        invoiceFilterPanel.Controls.Add(filterButton);
        invoiceFilterPanel.Controls.Add(clearFilterButton);
        invoicePage.Controls.Add(_invoiceGrid);
        invoicePage.Controls.Add(_invoiceTotal);
        invoicePage.Controls.Add(invoiceFilterPanel);
        _tabs.TabPages.Add(page1);
        _tabs.TabPages.Add(page2);
        _tabs.TabPages.Add(invoicePage);
        Controls.Add(_tabs);
        Controls.Add(top);
        FormNavigation.AddHomeButton(this);
        revenue.Click += (_, _) => LoadRevenue();
        best.Click += (_, _) => LoadBest();
        low.Click += (_, _) => LoadLow();
        invoices.Click += (_, _) => LoadInvoices();
        filterButton.Click += (_, _) => FilterInvoices();
        clearFilterButton.Click += (_, _) =>
        {
            _invoiceFilter.Clear();
            FilterInvoices();
        };
        _invoiceFilter.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                FilterInvoices();
                e.SuppressKeyPress = true;
            }
        };
        Shown += (_, _) => LoadRevenue();
    }

    private void LoadRevenue()
    {
        try
        {
            var data = ServiceFactory.Reports.Revenue(_from.Value, _to.Value);
            _grid.DataSource = data.ToList();
            _chart.SetData(data.Select(x => (x.Ngay.ToString("dd/MM"), x.DoanhThu)).ToList());
            _tabs.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void LoadBest()
    {
        try
        {
            _grid.DataSource = ServiceFactory.Reports.BestSellers(_from.Value, _to.Value).ToList();
            _tabs.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void LoadLow()
    {
        try
        {
            _grid.DataSource = ServiceFactory.Reports.LowStock().ToList();
            _tabs.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void LoadInvoices()
    {
        try
        {
            _invoiceData = ServiceFactory.Reports.InvoiceDetails(_from.Value, _to.Value);
            ConfigureInvoiceColumns();
            FilterInvoices();
            _tabs.SelectedIndex = 2;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void FilterInvoices()
    {
        var keyword = _invoiceFilter.Text.Trim();
        var data = string.IsNullOrWhiteSpace(keyword)
            ? _invoiceData
            : _invoiceData
                .Where(x =>
                    x.MaHD.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || x.TenKhachHang.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || x.SdtKhachHang.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                )
                .ToList();
        _invoiceGrid.DataSource = data.ToList();
        var daily = data.GroupBy(x => x.NgayLap.Date)
            .Select(x => $"{x.Key:dd/MM/yyyy}: {x.Sum(y => y.GiaSauGiam):N0} VNĐ");
        _invoiceTotal.Text =
            data.Count == 0
                ? "Không tìm thấy hóa đơn phù hợp."
                : $"Đang hiển thị {data.Select(x => x.MaHD).Distinct().Count()} hóa đơn | Doanh thu: {string.Join("   |   ", daily)}";
    }

    private void ConfigureInvoiceColumns()
    {
        if (_invoiceGrid.Columns.Count > 0)
            return;
        foreach (
            var column in new[]
            {
                (nameof(InvoiceReportRow.NgayLap), "Ngày lập"),
                (nameof(InvoiceReportRow.MaHD), "Mã HĐ"),
                (nameof(InvoiceReportRow.TenKhachHang), "Tên khách hàng"),
                (nameof(InvoiceReportRow.SdtKhachHang), "Số điện thoại"),
                (nameof(InvoiceReportRow.TenSach), "Tên sách"),
                (nameof(InvoiceReportRow.SoLuong), "Số lượng"),
                (nameof(InvoiceReportRow.GiaGoc), "Giá gốc"),
                (nameof(InvoiceReportRow.ApVoucher), "Áp voucher"),
                (nameof(InvoiceReportRow.GiaSauGiam), "Giá sau giảm"),
                (nameof(InvoiceReportRow.PhuongThucThanhToan), "Phương thức thanh toán"),
            }
        )
            _invoiceGrid.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = column.Item1,
                    HeaderText = column.Item2,
                    Name = column.Item1,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                }
            );
    }

    private sealed class BarPanel : Panel
    {
        private IReadOnlyList<(string Label, decimal Value)> _data = [];

        public BarPanel()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(248, 250, 252);
            DoubleBuffered = true;
            Padding = new Padding(24);
        }

        public void SetData(IReadOnlyList<(string Label, decimal Value)> data)
        {
            _data = data;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            e.Graphics.Clear(BackColor);

            using var titleFont = new Font("Segoe UI", 15F, FontStyle.Bold);
            using var regularFont = new Font("Segoe UI", 9F);
            using var valueFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            using var titleBrush = new SolidBrush(Color.FromArgb(31, 41, 55));
            using var secondaryBrush = new SolidBrush(Color.FromArgb(107, 114, 128));
            e.Graphics.DrawString("Doanh thu theo ngày", titleFont, titleBrush, Padding.Left, 18);

            if (_data.Count == 0)
            {
                e.Graphics.DrawString(
                    "Chưa có dữ liệu doanh thu trong khoảng thời gian đã chọn.",
                    regularFont,
                    secondaryBrush,
                    Padding.Left,
                    58
                );
                return;
            }

            var total = _data.Sum(x => x.Value);
            var average = total / _data.Count;
            e.Graphics.DrawString(
                $"Tổng doanh thu: {total:N0} VNĐ",
                regularFont,
                secondaryBrush,
                Padding.Left,
                50
            );
            e.Graphics.DrawString(
                $"Trung bình/ngày: {average:N0} VNĐ",
                regularFont,
                secondaryBrush,
                Padding.Left + 220,
                50
            );

            var chartLeft = Padding.Left + 62;
            var chartTop = 92;
            var chartBottom = ClientSize.Height - Padding.Bottom - 42;
            var chartRight = ClientSize.Width - Padding.Right;
            var chartHeight = Math.Max(1, chartBottom - chartTop);
            var chartWidth = Math.Max(1, chartRight - chartLeft);
            var max = Math.Max(_data.Max(x => x.Value), 1m);
            var tickStep = max / 4m;

            using var gridPen = new Pen(Color.FromArgb(226, 232, 240), 1);
            using var axisPen = new Pen(Color.FromArgb(148, 163, 184), 1);
            for (var tick = 0; tick <= 4; tick++)
            {
                var y = chartBottom - (int)(chartHeight * tick / 4d);
                e.Graphics.DrawLine(gridPen, chartLeft, y, chartRight, y);
                var tickValue = tickStep * tick;
                var tickText = FormatAmount(tickValue);
                var tickSize = e.Graphics.MeasureString(tickText, regularFont);
                e.Graphics.DrawString(
                    tickText,
                    regularFont,
                    secondaryBrush,
                    chartLeft - tickSize.Width - 10,
                    y - tickSize.Height / 2
                );
            }
            e.Graphics.DrawLine(axisPen, chartLeft, chartTop, chartLeft, chartBottom);
            e.Graphics.DrawLine(axisPen, chartLeft, chartBottom, chartRight, chartBottom);

            var slotWidth = (double)chartWidth / _data.Count;
            var barWidth = Math.Max(8, Math.Min(42, (int)(slotWidth * 0.62)));
            var labelStep = Math.Max(1, (int)Math.Ceiling(72 / slotWidth));
            using var labelBrush = new SolidBrush(Color.FromArgb(75, 85, 99));

            for (var i = 0; i < _data.Count; i++)
            {
                var item = _data[i];
                var x = (int)(chartLeft + i * slotWidth + (slotWidth - barWidth) / 2);
                var height = (int)(chartHeight * (double)(item.Value / max));
                var y = chartBottom - height;
                var barRect = new Rectangle(x, y, barWidth, Math.Max(2, height));
                using var gradient = new System.Drawing.Drawing2D.LinearGradientBrush(
                    barRect,
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(14, 165, 233),
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical
                );
                using var path = CreateRoundedRectangle(barRect, 6);
                e.Graphics.FillPath(gradient, path);

                if (_data.Count <= 14 || i % labelStep == 0 || i == _data.Count - 1)
                {
                    var label = item.Label;
                    var labelSize = e.Graphics.MeasureString(label, regularFont);
                    e.Graphics.DrawString(
                        label,
                        regularFont,
                        labelBrush,
                        x + barWidth / 2 - labelSize.Width / 2,
                        chartBottom + 10
                    );
                }
                if (_data.Count <= 10 && height > 22)
                {
                    var valueText = FormatAmount(item.Value);
                    var valueSize = e.Graphics.MeasureString(valueText, valueFont);
                    e.Graphics.DrawString(
                        valueText,
                        valueFont,
                        secondaryBrush,
                        x + barWidth / 2 - valueSize.Width / 2,
                        y - valueSize.Height - 4
                    );
                }
            }
        }

        private static string FormatAmount(decimal value) =>
            value >= 1000000m ? $"{value / 1000000m:0.#}M"
            : value >= 1000m ? $"{value / 1000m:0.#}K"
            : value.ToString("0");

        private static System.Drawing.Drawing2D.GraphicsPath CreateRoundedRectangle(
            Rectangle rectangle,
            int radius
        )
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            var diameter = Math.Min(radius * 2, Math.Min(rectangle.Width, rectangle.Height));
            path.AddArc(rectangle.X, rectangle.Y, diameter, diameter, 180, 90);
            path.AddArc(rectangle.Right - diameter, rectangle.Y, diameter, diameter, 270, 90);
            path.AddArc(
                rectangle.Right - diameter,
                rectangle.Bottom - diameter,
                diameter,
                diameter,
                0,
                90
            );
            path.AddArc(rectangle.X, rectangle.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
