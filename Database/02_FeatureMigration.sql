USE QuanLyNhaSach;
GO

IF COL_LENGTH(N'dbo.HoaDon', N'PhuongThucThanhToan') IS NULL
BEGIN
	ALTER TABLE dbo.HoaDon ADD PhuongThucThanhToan NVARCHAR(20) NOT NULL CONSTRAINT DF_HoaDon_PhuongThucThanhToan DEFAULT (N'Tiền mặt');
END;
GO

IF COL_LENGTH(N'dbo.Sach', N'MoTa') IS NULL
BEGIN
	ALTER TABLE dbo.Sach ADD MoTa NVARCHAR(1000) NULL;
END;
GO

UPDATE dbo.NhaXuatBan SET DiaChi = N'161B Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', Sdt = '02839316289' WHERE TenNXB = N'Nhà xuất bản Trẻ';
UPDATE dbo.NhaXuatBan SET DiaChi = N'55 Quang Trung, Phường Nguyễn Du, Quận Hai Bà Trưng, Hà Nội', Sdt = '02439434730' WHERE TenNXB = N'Nhà xuất bản Kim Đồng';
UPDATE dbo.NhaXuatBan SET DiaChi = N'175 Giảng Võ, Phường Cát Linh, Quận Đống Đa, Hà Nội', Sdt = '02438515380' WHERE TenNXB = N'Nhà xuất bản Lao động';

UPDATE s SET HinhAnh = CONCAT(N'poster/book_', s.MaSach, N'.png'), MoTa = v.MoTa
FROM dbo.Sach s
JOIN (VALUES
	(N'Tôi thấy hoa vàng trên cỏ xanh', N'Về quê, tình bạn và những rung động đầu đời, câu chuyện đưa người đọc trở về miền ký ức trong veo của tuổi thơ.'),
	(N'Clean Code', N'Cuốn cẩm nang thực hành giúp lập trình viên viết mã nguồn rõ ràng, dễ bảo trì và bền vững qua thời gian.'),
	(N'Khóc giữa Sài Gòn', N'Những mảnh đời trẻ giữa thành phố náo nhiệt tìm cách chữa lành cô đơn, mất mát và những cuộc chia tay chưa trọn vẹn.')
) v(TenSach, MoTa) ON v.TenSach = s.TenSach;

INSERT dbo.Sach (TenSach, MaLoai, MaTacGia, MaNXB, GiaNhap, GiaBan, SoLuongTon, NamXuatBan, HinhAnh, MoTa)
SELECT v.TenSach, tl.MaLoai, tg.MaTacGia, nxb.MaNXB, v.GiaNhap, v.GiaBan, v.SoLuongTon, v.NamXuatBan, v.HinhAnh, v.MoTa
FROM (VALUES
 (N'Nhà giả kim',N'Văn học',N'Nguyễn Nhật Ánh',N'Nhà xuất bản Kim Đồng',85000,120000,18,2019,N'poster/book_4.png',N'Hành trình theo đuổi kho báu của Santiago trở thành câu chuyện giàu chất ngụ ngôn về ước mơ, lòng can đảm và việc lắng nghe trái tim.'),
 (N'Đắc nhân tâm',N'Kinh tế',N'Nguyễn Ngọc Thạch',N'Nhà xuất bản Lao động',90000,135000,20,2021,N'poster/book_5.png',N'Những nguyên tắc ứng xử gần gũi giúp mỗi người thấu hiểu, kết nối và tạo ảnh hưởng tích cực trong các mối quan hệ.'),
 (N'Tuổi trẻ đáng giá bao nhiêu',N'Kinh tế',N'Nguyễn Ngọc Thạch',N'Nhà xuất bản Trẻ',70000,105000,16,2018,N'poster/book_6.png',N'Cuốn sách khơi gợi người trẻ học hỏi, trải nghiệm và sống chủ động để biến những năm tháng thanh xuân thành hành trang quý giá.'),
 (N'Khi hơi thở hóa thinh không',N'Văn học',N'Robert C. Martin',N'Nhà xuất bản Lao động',115000,165000,10,2022,N'poster/book_7.png',N'Hồi ký chân thành của một bác sĩ đứng trước bệnh tật, đặt ra những câu hỏi sâu sắc về nghề nghiệp, tình yêu và ý nghĩa sự sống.'),
 (N'Tư duy nhanh và chậm',N'Kinh tế',N'Robert C. Martin',N'Nhà xuất bản Lao động',145000,210000,14,2020,N'poster/book_8.png',N'Khám phá hai hệ thống tư duy vận hành trong tâm trí, từ đó nhận diện những thiên kiến chi phối lựa chọn hằng ngày.'),
 (N'Đi tìm lẽ sống',N'Văn học',N'Nguyễn Nhật Ánh',N'Nhà xuất bản Lao động',95000,140000,11,2017,N'poster/book_9.png',N'Từ trải nghiệm khắc nghiệt, tác giả cho thấy con người vẫn có thể tìm thấy tự do nội tâm và hy vọng khi lựa chọn thái độ sống.'),
 (N'Những người khốn khổ',N'Văn học',N'Nguyễn Nhật Ánh',N'Nhà xuất bản Kim Đồng',130000,190000,9,2016,N'poster/book_10.png',N'Bức tranh lớn về lòng nhân ái, công lý và sự chuộc lỗi, theo bước những con người đi tìm một cơ hội sống tốt đẹp hơn.'),
 (N'Bố già',N'Văn học',N'Nguyễn Ngọc Thạch',N'Nhà xuất bản Trẻ',120000,175000,13,2019,N'poster/book_11.png',N'Câu chuyện gia đình và quyền lực trong thế giới ngầm, nơi lòng trung thành luôn phải đối mặt với tham vọng và những lựa chọn nghiệt ngã.'),
 (N'Khởi nghiệp tinh gọn',N'Kinh tế',N'Robert C. Martin',N'Nhà xuất bản Lao động',125000,185000,15,2021,N'poster/book_12.png',N'Phương pháp xây dựng sản phẩm bằng thử nghiệm nhanh, học hỏi liên tục và sử dụng nguồn lực hiệu quả trong môi trường bất định.'),
 (N'7 thói quen hiệu quả',N'Kinh tế',N'Nguyễn Ngọc Thạch',N'Nhà xuất bản Kim Đồng',110000,160000,17,2022,N'poster/book_13.png',N'Bộ thói quen thực tế giúp sắp xếp ưu tiên, làm chủ bản thân và xây dựng các mối quan hệ bền vững.')
) v(TenSach,TenLoai,TenTacGia,TenNXB,GiaNhap,GiaBan,SoLuongTon,NamXuatBan,HinhAnh,MoTa)
JOIN dbo.TheLoai tl ON tl.TenLoai = v.TenLoai JOIN dbo.TacGia tg ON tg.TenTacGia = v.TenTacGia JOIN dbo.NhaXuatBan nxb ON nxb.TenNXB = v.TenNXB
WHERE NOT EXISTS (SELECT 1 FROM dbo.Sach s WHERE s.TenSach = v.TenSach);
GO

CREATE OR ALTER PROCEDURE dbo.usp_BanHangNhieuDong
	@MaND INT,
	@TenKhachHang NVARCHAR(150) = NULL,
	@SdtKhachHang VARCHAR(20) = NULL,
	@GiamGia DECIMAL(18,2) = 0,
	@TienKhachDua DECIMAL(18,2) = 0,
	@PhuongThucThanhToan NVARCHAR(20) = N'Tiền mặt',
	@ChiTietJson NVARCHAR(MAX),
	@MaHD INT OUTPUT,
	@TienThua DECIMAL(18,2) OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;
	BEGIN TRANSACTION;
	BEGIN TRY
		IF @GiamGia < 0 OR @TienKhachDua < 0 THROW 52010, N'Giảm giá hoặc tiền khách đưa không hợp lệ.', 1;
		IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE MaND = @MaND AND TrangThai = 1) THROW 52011, N'Tài khoản không hoạt động.', 1;

		DECLARE @Items TABLE (MaSach INT NOT NULL, SoLuong INT NOT NULL);
		INSERT @Items (MaSach, SoLuong)
		SELECT MaSach, SUM(SoLuong)
		FROM OPENJSON(@ChiTietJson) WITH (MaSach INT '$.MaSach', SoLuong INT '$.SoLuong')
		GROUP BY MaSach;
		IF NOT EXISTS (SELECT 1 FROM @Items) THROW 52012, N'Hóa đơn chưa có sản phẩm.', 1;
		IF EXISTS (SELECT 1 FROM @Items WHERE SoLuong <= 0) THROW 52013, N'Số lượng sản phẩm không hợp lệ.', 1;
		IF EXISTS (SELECT 1 FROM @Items i JOIN dbo.Sach s WITH (UPDLOCK, HOLDLOCK) ON s.MaSach = i.MaSach WHERE s.SoLuongTon < i.SoLuong)
			THROW 52014, N'Có sản phẩm không đủ tồn kho.', 1;
		IF EXISTS (SELECT 1 FROM @Items i LEFT JOIN dbo.Sach s ON s.MaSach = i.MaSach WHERE s.MaSach IS NULL)
			THROW 52015, N'Có sản phẩm không tồn tại.', 1;

		IF @PhuongThucThanhToan NOT IN (N'Tiền mặt', N'QR') THROW 52017, N'Phương thức thanh toán không hợp lệ.', 1;
		IF @PhuongThucThanhToan = N'QR' SET @TienKhachDua = (SELECT SUM(s.GiaBan * i.SoLuong) FROM @Items i JOIN dbo.Sach s ON s.MaSach = i.MaSach) - @GiamGia;
		INSERT dbo.HoaDon (MaND, TenKhachHang, SdtKhachHang, GiamGia, PhuongThucThanhToan)
		VALUES (@MaND, @TenKhachHang, @SdtKhachHang, @GiamGia, @PhuongThucThanhToan);
		SET @MaHD = CONVERT(INT, SCOPE_IDENTITY());
		INSERT dbo.ChiTietHoaDon (MaHD, MaSach, SoLuong, DonGia)
		SELECT @MaHD, i.MaSach, i.SoLuong, s.GiaBan FROM @Items i JOIN dbo.Sach s ON s.MaSach = i.MaSach;
		UPDATE s SET SoLuongTon -= i.SoLuong FROM dbo.Sach s JOIN @Items i ON i.MaSach = s.MaSach;
		UPDATE dbo.HoaDon SET TongTien = (SELECT SUM(ThanhTien) FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD) WHERE MaHD = @MaHD;
		DECLARE @PhaiTra DECIMAL(18,2) = (SELECT TongTien - GiamGia FROM dbo.HoaDon WHERE MaHD = @MaHD);
		IF @TienKhachDua < @PhaiTra THROW 52016, N'Tiền khách đưa chưa đủ.', 1;
		SET @TienThua = @TienKhachDua - @PhaiTra;
		COMMIT;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK;
		THROW;
	END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_NhapKhoNhieuDong
	@MaND INT,
	@MaNCC INT,
	@ChiTietJson NVARCHAR(MAX),
	@MaPhieuNhap INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;
	BEGIN TRANSACTION;
	BEGIN TRY
		IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE MaND = @MaND AND TrangThai = 1 AND Quyen = 'Admin') THROW 52100, N'Chỉ Admin được nhập kho.', 1;
		IF NOT EXISTS (SELECT 1 FROM dbo.NhaCungCap WHERE MaNCC = @MaNCC) THROW 52101, N'Nhà cung cấp không tồn tại.', 1;
		DECLARE @Items TABLE (MaSach INT NOT NULL, SoLuongNhap INT NOT NULL, DonGiaNhap DECIMAL(18,2) NOT NULL);
		INSERT @Items SELECT MaSach, SoLuongNhap, DonGiaNhap FROM OPENJSON(@ChiTietJson) WITH (MaSach INT '$.MaSach', SoLuongNhap INT '$.SoLuongNhap', DonGiaNhap DECIMAL(18,2) '$.DonGiaNhap');
		IF NOT EXISTS (SELECT 1 FROM @Items) THROW 52102, N'Phiếu nhập chưa có sản phẩm.', 1;
		IF EXISTS (SELECT 1 FROM @Items WHERE SoLuongNhap <= 0 OR DonGiaNhap < 0) THROW 52103, N'Dữ liệu nhập kho không hợp lệ.', 1;
		IF EXISTS (SELECT 1 FROM @Items i LEFT JOIN dbo.Sach s ON s.MaSach = i.MaSach WHERE s.MaSach IS NULL) THROW 52104, N'Có sản phẩm không tồn tại.', 1;
		INSERT dbo.PhieuNhap (MaND, MaNCC) VALUES (@MaND, @MaNCC);
		SET @MaPhieuNhap = CONVERT(INT, SCOPE_IDENTITY());
		INSERT dbo.ChiTietPhieuNhap (MaPhieuNhap, MaSach, SoLuongNhap, DonGiaNhap) SELECT @MaPhieuNhap, MaSach, SUM(SoLuongNhap), MAX(DonGiaNhap) FROM @Items GROUP BY MaSach;
		UPDATE s SET SoLuongTon += i.SoLuongNhap, GiaNhap = i.DonGiaNhap FROM dbo.Sach s JOIN (SELECT MaSach, SUM(SoLuongNhap) SoLuongNhap, MAX(DonGiaNhap) DonGiaNhap FROM @Items GROUP BY MaSach) i ON i.MaSach = s.MaSach;
		UPDATE dbo.PhieuNhap SET TongTien = (SELECT SUM(ThanhTien) FROM dbo.ChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap) WHERE MaPhieuNhap = @MaPhieuNhap;
		COMMIT;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK;
		THROW;
	END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_DoiMatKhau
	@MaND INT,
	@MatKhauCu NVARCHAR(200),
	@MatKhauMoi NVARCHAR(200)
AS
BEGIN
	SET NOCOUNT ON;
	IF LEN(@MatKhauMoi) < 6 THROW 52200, N'Mật khẩu mới phải có ít nhất 6 ký tự.', 1;
	IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE MaND = @MaND AND MatKhau = HASHBYTES('SHA2_256', @MatKhauCu)) THROW 52201, N'Mật khẩu hiện tại không đúng.', 1;
	UPDATE dbo.TaiKhoan SET MatKhau = HASHBYTES('SHA2_256', @MatKhauMoi) WHERE MaND = @MaND;
END;
GO
USE QuanLyNhaSach;

SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Sach'
  AND COLUMN_NAME = 'MoTa';