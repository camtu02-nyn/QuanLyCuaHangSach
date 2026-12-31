# BÁO CÁO ĐỒ ÁN: HỆ THỐNG QUẢN LÝ NHÀ SÁCH

## 1. Mục tiêu

Hệ thống hỗ trợ quản lý sách, danh mục liên quan, nhập kho, bán hàng, người dùng và báo cáo doanh thu trên nền tảng C# WinForms và SQL Server.

## 2. Công nghệ sử dụng

- C# WinForms, .NET 10 Windows.
- SQL Server.
- Microsoft.Data.SqlClient.
- Kiến trúc 3 lớp: GUI, BLL, DAL.
- Mật khẩu được băm SHA-256 trước khi lưu.

## 3. Phân tích nghiệp vụ

### 3.1. Danh mục

Quản lý sách, thể loại, tác giả, nhà xuất bản và nhà cung cấp. Người dùng có thể tìm sách theo tên, mã sách, tác giả, thể loại hoặc nhà xuất bản.

### 3.2. Nhập kho

Admin tạo phiếu nhập với nhà cung cấp, sách, số lượng và đơn giá. Hệ thống cập nhật số lượng tồn và giá nhập trong cùng transaction. Nếu có lỗi, toàn bộ giao dịch được rollback.

### 3.3. Bán hàng

Nhân viên chọn sách, nhập số lượng và lập hóa đơn. Stored procedure khóa dòng sách bằng `UPDLOCK`, kiểm tra tồn kho rồi mới trừ tồn. Không đủ tồn kho sẽ phát sinh lỗi nghiệp vụ và không tạo hóa đơn.

### 3.4. Báo cáo

Admin có thể lấy doanh thu theo ngày trong khoảng thời gian, top sách bán chạy và danh sách sách có tồn kho dưới ngưỡng cảnh báo, mặc định là 10.

## 4. Thiết kế cơ sở dữ liệu

| Bảng | Vai trò |
|---|---|
| TaiKhoan | Tài khoản đăng nhập và quyền |
| TheLoai | Phân loại sách |
| TacGia | Tác giả |
| NhaXuatBan | Nhà xuất bản |
| NhaCungCap | Nhà cung cấp |
| Sach | Thông tin sách và tồn kho |
| PhieuNhap | Phiếu nhập kho |
| ChiTietPhieuNhap | Các dòng sách trong phiếu nhập |
| HoaDon | Hóa đơn bán hàng |
| ChiTietHoaDon | Các dòng sách trong hóa đơn |

Các quan hệ được bảo vệ bằng khóa ngoại và các ràng buộc `CHECK`. Các cột tìm kiếm và ngày giao dịch có index để cải thiện truy vấn.

## 5. Kiến trúc mã nguồn

```text
QuanLyCuaHangSach/
├── BLL/             Logic nghiệp vụ và phân quyền
├── Configuration/   Đọc cấu hình kết nối
├── DAL/             Kết nối, repository, stored procedure
├── GUI/             LoginForm và MainForm
├── Helpers/         Băm mật khẩu
└── Models/          Entity, session và model báo cáo
Database/
└── 01_CreateBookstore.sql
```

- **GUI** chỉ nhận thao tác và hiển thị kết quả.
- **BLL** kiểm tra dữ liệu, phiên đăng nhập và quyền.
- **DAL** thực hiện truy vấn parameterized hoặc gọi stored procedure.

## 6. Cài đặt và chạy

1. Mở SQL Server Management Studio.
2. Chạy toàn bộ file `Database/01_CreateBookstore.sql`.
3. Mở `QuanLyCuaHangSach/appsettings.json` và sửa `Server` theo máy SQL Server. Với SQL Express có thể dùng `Server=.\\SQLEXPRESS;...`.
4. Mở solution bằng Visual Studio có workload .NET Desktop Development.
5. Restore NuGet và chạy project `QuanLyCuaHangSach`.

Tài khoản mẫu:

| Tài khoản | Mật khẩu | Quyền |
|---|---|---|
| admin | Admin@123 | Admin |
| nhanvien | NhanVien@123 | NhanVien |

## 7. Kiểm thử đề xuất

- Đăng nhập đúng/sai tài khoản.
- Đăng nhập tài khoản Nhân viên và xác nhận không thấy chức năng nhập kho/báo cáo.
- Đăng xuất và xác nhận ứng dụng quay lại màn hình đăng nhập.
- CRUD sách, chọn ảnh bìa và CRUD bốn nhóm danh mục.
- POS thêm nhiều sản phẩm, thay đổi số lượng, giảm giá, tiền khách đưa và tiền thừa.
- Nhập kho nhiều dòng bằng tài khoản Admin.
- Đổi mật khẩu và đăng nhập lại bằng mật khẩu mới.
- Mở báo cáo doanh thu, top bán chạy, sách sắp hết và biểu đồ.
- Tìm sách theo tên, tác giả, thể loại và mã sách.
- Bán số lượng lớn hơn tồn kho: hệ thống phải từ chối.
- Bán thành công: tồn kho giảm đúng số lượng.
- Nhập kho thành công: tồn kho tăng và giá nhập cập nhật.
- Lỗi giữa transaction: dữ liệu phiếu và tồn kho không bị cập nhật dở dang.
- Báo cáo khoảng ngày hợp lệ và khoảng ngày ngược.

## 8. Hướng phát triển

- Bổ sung upload ảnh bìa vào thư mục lưu trữ riêng và kiểm tra kích thước file.
- Bổ sung in hóa đơn, xuất Excel/PDF.
- Thêm nhật ký thao tác và cơ chế salt riêng cho mật khẩu.

## 9. Kết luận

Thiết kế hiện tại đã tách biệt giao diện, nghiệp vụ và dữ liệu; bảo đảm các nghiệp vụ nhập/bán kho quan trọng được thực hiện nguyên tử ở SQL Server. Cấu trúc có thể tiếp tục mở rộng thành hệ thống hoàn chỉnh mà không đưa truy vấn SQL vào Form.
