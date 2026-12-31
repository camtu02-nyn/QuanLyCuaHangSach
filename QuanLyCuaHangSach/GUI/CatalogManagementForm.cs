using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.GUI;

public sealed class CatalogManagementForm : Form
{
    private readonly ComboBox _type = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AutoGenerateColumns = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
    };
    private readonly TextBox _name = new();
    private readonly TextBox _extra = new();
    private int _id;

    public CatalogManagementForm()
    {
        Text = "Quản lý danh mục";
        Size = new Size(900, 600);
        var top = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 100,
            Padding = new Padding(8),
        };
        _type.Items.AddRange(["Thể loại", "Tác giả", "Nhà xuất bản", "Nhà cung cấp"]);
        _type.SelectedIndex = 0;
        top.Controls.Add(
            new Label
            {
                Text = "Danh mục",
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0),
            }
        );
        top.Controls.Add(_type);
        top.Controls.Add(
            new Label
            {
                Text = "Tên",
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0),
            }
        );
        _name.Width = 220;
        top.Controls.Add(_name);
        _extra.Width = 220;
        top.Controls.Add(_extra);
        var save = new Button { Text = "Lưu", Width = 90 };
        var delete = new Button { Text = "Xóa", Width = 90 };
        top.Controls.Add(save);
        top.Controls.Add(delete);
        Controls.Add(_grid);
        Controls.Add(top);
        FormNavigation.AddHomeButton(this);
        _type.SelectedIndexChanged += (_, _) => LoadData();
        _grid.SelectionChanged += (_, _) => Select();
        save.Click += (_, _) => Save();
        delete.Click += (_, _) => Delete();
        Shown += (_, _) => LoadData();
    }

    private void LoadData()
    {
        _id = 0;
        _name.Clear();
        _extra.Clear();
        switch (_type.SelectedIndex)
        {
            case 0:
                _grid.DataSource = ServiceFactory.Catalog.Categories().ToList();
                _extra.PlaceholderText = "Mô tả";
                break;
            case 1:
                _grid.DataSource = ServiceFactory.Catalog.Authors().ToList();
                _extra.PlaceholderText = "Ghi chú";
                break;
            case 2:
                _grid.DataSource = ServiceFactory.Catalog.Publishers().ToList();
                _extra.PlaceholderText = "Địa chỉ";
                break;
            default:
                _grid.DataSource = ServiceFactory.Catalog.Suppliers().ToList();
                _extra.PlaceholderText = "Địa chỉ";
                break;
        }
    }

    private void Select()
    {
        if (_grid.CurrentRow?.DataBoundItem is null)
            return;
        var x = _grid.CurrentRow.DataBoundItem;
        switch (x)
        {
            case TheLoai v:
                _id = v.MaLoai;
                _name.Text = v.TenLoai;
                _extra.Text = v.MoTa ?? "";
                break;
            case TacGia v:
                _id = v.MaTacGia;
                _name.Text = v.TenTacGia;
                _extra.Text = v.GhiChu ?? "";
                break;
            case NhaXuatBan v:
                _id = v.MaNXB;
                _name.Text = v.TenNXB;
                _extra.Text = v.DiaChi ?? "";
                break;
            case NhaCungCap v:
                _id = v.MaNCC;
                _name.Text = v.TenNCC;
                _extra.Text = v.DiaChi ?? "";
                break;
        }
    }

    private void Save()
    {
        try
        {
            switch (_type.SelectedIndex)
            {
                case 0:
                    ServiceFactory.Catalog.Save(
                        new TheLoai
                        {
                            MaLoai = _id,
                            TenLoai = _name.Text,
                            MoTa = _extra.Text,
                        }
                    );
                    break;
                case 1:
                    ServiceFactory.Catalog.Save(
                        new TacGia
                        {
                            MaTacGia = _id,
                            TenTacGia = _name.Text,
                            GhiChu = _extra.Text,
                        }
                    );
                    break;
                case 2:
                    ServiceFactory.Catalog.Save(
                        new NhaXuatBan
                        {
                            MaNXB = _id,
                            TenNXB = _name.Text,
                            DiaChi = _extra.Text,
                        }
                    );
                    break;
                default:
                    ServiceFactory.Catalog.Save(
                        new NhaCungCap
                        {
                            MaNCC = _id,
                            TenNCC = _name.Text,
                            DiaChi = _extra.Text,
                        }
                    );
                    break;
            }
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void Delete()
    {
        try
        {
            var key = _type.SelectedIndex switch
            {
                0 => "MaLoai",
                1 => "MaTacGia",
                2 => "MaNXB",
                _ => "MaNCC",
            };
            var table = _type.SelectedIndex switch
            {
                0 => "TheLoai",
                1 => "TacGia",
                2 => "NhaXuatBan",
                _ => "NhaCungCap",
            };
            ServiceFactory.Catalog.Delete(table, key, _id);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thể xóa: " + ex.Message);
        }
    }
}
