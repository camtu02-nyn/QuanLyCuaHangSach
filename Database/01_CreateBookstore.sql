USE master;
GO

IF DB_ID(N'QuanLyNhaSach') IS NULL
BEGIN
	CREATE DATABASE QuanLyNhaSach;
END;	
GO

USE QuanLyNhaSach;
GO

IF OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NOT NULL DROP TABLE dbo.ChiTietHoaDon;
IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NOT NULL DROP TABLE dbo.HoaDon;
IF OBJECT_ID(N'dbo.ChiTietPhieuNhap', N'U') IS NOT NULL DROP TABLE dbo.ChiTietPhieuNhap;
IF OBJECT_ID(N'dbo.PhieuNhap', N'U') IS NOT NULL DROP TABLE dbo.PhieuNhap;
IF OBJECT_ID(N'dbo.Sach', N'U') IS NOT NULL DROP TABLE dbo.Sach;
IF OBJECT_ID(N'dbo.NhaCungCap', N'U') IS NOT NULL DROP TABLE dbo.NhaCungCap;
IF OBJECT_ID(N'dbo.NhaXuatBan', N'U') IS NOT NULL DROP TABLE dbo.NhaXuatBan;
IF OBJECT_ID(N'dbo.TacGia', N'U') IS NOT NULL DROP TABLE dbo.TacGia;
IF OBJECT_ID(N'dbo.TheLoai', N'U') IS NOT NULL DROP TABLE dbo.TheLoai;
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NOT NULL DROP TABLE dbo.TaiKhoan;
GO

CREATE TABLE dbo.TaiKhoan
(
	MaND INT IDENTITY(1,1) CONSTRAINT PK_TaiKhoan PRIMARY KEY,
	TenDangNhap VARCHAR(50) NOT NULL CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE,
	MatKhau VARBINARY(32) NOT NULL,
	HoTen NVARCHAR(100) NOT NULL,
	Quyen VARCHAR(20) NOT NULL CONSTRAINT CK_TaiKhoan_Quyen CHECK (Quyen IN ('Admin', 'NhanVien')),
	TrangThai BIT NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT (1),
	NgayTao DATETIME2(0) NOT NULL CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT (SYSDATETIME())
);

CREATE TABLE dbo.TheLoai
(
	MaLoai INT IDENTITY(1,1) CONSTRAINT PK_TheLoai PRIMARY KEY,
	TenLoai NVARCHAR(100) NOT NULL CONSTRAINT UQ_TheLoai_TenLoai UNIQUE,
	MoTa NVARCHAR(500) NULL
);

CREATE TABLE dbo.TacGia
(
	MaTacGia INT IDENTITY(1,1) CONSTRAINT PK_TacGia PRIMARY KEY,
	TenTacGia NVARCHAR(150) NOT NULL,
	GhiChu NVARCHAR(500) NULL
);

CREATE TABLE dbo.NhaXuatBan
(
	MaNXB INT IDENTITY(1,1) CONSTRAINT PK_NhaXuatBan PRIMARY KEY,
	TenNXB NVARCHAR(200) NOT NULL,
	DiaChi NVARCHAR(300) NULL,
	Sdt VARCHAR(20) NULL
);

CREATE TABLE dbo.NhaCungCap
(
	MaNCC INT IDENTITY(1,1) CONSTRAINT PK_NhaCungCap PRIMARY KEY,
	TenNCC NVARCHAR(200) NOT NULL,
	DiaChi NVARCHAR(300) NULL,
	Sdt VARCHAR(20) NULL
);

CREATE TABLE dbo.Sach
(
	MaSach INT IDENTITY(1,1) CONSTRAINT PK_Sach PRIMARY KEY,
	TenSach NVARCHAR(250) NOT NULL,
	MaLoai INT NOT NULL,
	MaTacGia INT NOT NULL,
	MaNXB INT NOT NULL,
	GiaNhap DECIMAL(18,2) NOT NULL CONSTRAINT CK_Sach_GiaNhap CHECK (GiaNhap >= 0),
	GiaBan DECIMAL(18,2) NOT NULL CONSTRAINT CK_Sach_GiaBan CHECK (GiaBan >= 0),
	SoLuongTon INT NOT NULL CONSTRAINT DF_Sach_SoLuongTon DEFAULT (0) CONSTRAINT CK_Sach_SoLuongTon CHECK (SoLuongTon >= 0),
	NamXuatBan SMALLINT NULL CONSTRAINT CK_Sach_NamXuatBan CHECK (NamXuatBan BETWEEN 1000 AND YEAR(GETDATE())),
	HinhAnh NVARCHAR(500) NULL,
	MoTa NVARCHAR(1000) NULL,
	CONSTRAINT FK_Sach_TheLoai FOREIGN KEY (MaLoai) REFERENCES dbo.TheLoai(MaLoai),
	CONSTRAINT FK_Sach_TacGia FOREIGN KEY (MaTacGia) REFERENCES dbo.TacGia(MaTacGia),
	CONSTRAINT FK_Sach_NhaXuatBan FOREIGN KEY (MaNXB) REFERENCES dbo.NhaXuatBan(MaNXB)
);

CREATE TABLE dbo.PhieuNhap
(
	MaPhieuNhap INT IDENTITY(1,1) CONSTRAINT PK_PhieuNhap PRIMARY KEY,
	MaND INT NOT NULL,
	MaNCC INT NOT NULL,
	NgayNhap DATETIME2(0) NOT NULL CONSTRAINT DF_PhieuNhap_NgayNhap DEFAULT (SYSDATETIME()),
	TongTien DECIMAL(18,2) NOT NULL CONSTRAINT DF_PhieuNhap_TongTien DEFAULT (0) CONSTRAINT CK_PhieuNhap_TongTien CHECK (TongTien >= 0),
	CONSTRAINT FK_PhieuNhap_TaiKhoan FOREIGN KEY (MaND) REFERENCES dbo.TaiKhoan(MaND),
	CONSTRAINT FK_PhieuNhap_NhaCungCap FOREIGN KEY (MaNCC) REFERENCES dbo.NhaCungCap(MaNCC)
);

CREATE TABLE dbo.ChiTietPhieuNhap
(
	MaPhieuNhap INT NOT NULL,
	MaSach INT NOT NULL,
	SoLuongNhap INT NOT NULL CONSTRAINT CK_CTPN_SoLuong CHECK (SoLuongNhap > 0),
	DonGiaNhap DECIMAL(18,2) NOT NULL CONSTRAINT CK_CTPN_DonGia CHECK (DonGiaNhap >= 0),
	ThanhTien AS CONVERT(DECIMAL(18,2), SoLuongNhap * DonGiaNhap) PERSISTED,
	CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY (MaPhieuNhap, MaSach),
	CONSTRAINT FK_CTPN_PhieuNhap FOREIGN KEY (MaPhieuNhap) REFERENCES dbo.PhieuNhap(MaPhieuNhap),
	CONSTRAINT FK_CTPN_Sach FOREIGN KEY (MaSach) REFERENCES dbo.Sach(MaSach)
);

CREATE TABLE dbo.HoaDon
(
	MaHD INT IDENTITY(1,1) CONSTRAINT PK_HoaDon PRIMARY KEY,
	MaND INT NOT NULL,
	NgayLap DATETIME2(0) NOT NULL CONSTRAINT DF_HoaDon_NgayLap DEFAULT (SYSDATETIME()),
	TenKhachHang NVARCHAR(150) NULL,
	SdtKhachHang VARCHAR(20) NULL,
	TongTien DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_TongTien DEFAULT (0) CONSTRAINT CK_HoaDon_TongTien CHECK (TongTien >= 0),
	GiamGia DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_GiamGia DEFAULT (0) CONSTRAINT CK_HoaDon_GiamGia CHECK (GiamGia >= 0),
	CONSTRAINT FK_HoaDon_TaiKhoan FOREIGN KEY (MaND) REFERENCES dbo.TaiKhoan(MaND)
);

CREATE TABLE dbo.ChiTietHoaDon
(
	MaHD INT NOT NULL,
	MaSach INT NOT NULL,
	SoLuong INT NOT NULL CONSTRAINT CK_CTHD_SoLuong CHECK (SoLuong > 0),
	DonGia DECIMAL(18,2) NOT NULL CONSTRAINT CK_CTHD_DonGia CHECK (DonGia >= 0),
	ThanhTien AS CONVERT(DECIMAL(18,2), SoLuong * DonGia) PERSISTED,
	CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaSach),
	CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHD) REFERENCES dbo.HoaDon(MaHD),
	CONSTRAINT FK_CTHD_Sach FOREIGN KEY (MaSach) REFERENCES dbo.Sach(MaSach)
);
GO

CREATE INDEX IX_Sach_TenSach ON dbo.Sach(TenSach);
CREATE INDEX IX_Sach_MaLoai ON dbo.Sach(MaLoai);
CREATE INDEX IX_Sach_MaTacGia ON dbo.Sach(MaTacGia);
CREATE INDEX IX_HoaDon_NgayLap ON dbo.HoaDon(NgayLap);
CREATE INDEX IX_PhieuNhap_NgayNhap ON dbo.PhieuNhap(NgayNhap);
GO

INSERT dbo.TaiKhoan (TenDangNhap, MatKhau, HoTen, Quyen)
VALUES
('admin', HASHBYTES('SHA2_256', 'Admin@123'), N'Quản trị viên', 'Admin'),
('nhanvien', HASHBYTES('SHA2_256', 'NhanVien@123'), N'Nhân viên bán hàng', 'NhanVien');

INSERT dbo.TheLoai (TenLoai, MoTa) VALUES
(N'Văn học', N'Tác phẩm văn học trong nước và quốc tế'),
(N'Kinh tế', N'Sách kinh doanh, quản trị và tài chính'),
(N'Công nghệ thông tin', N'Lập trình và công nghệ');

INSERT dbo.TacGia (TenTacGia) VALUES
(N'Nguyễn Nhật Ánh'), (N'Robert C. Martin'), (N'Nguyễn Ngọc Thạch');

INSERT dbo.NhaXuatBan (TenNXB, DiaChi, Sdt) VALUES
(N'Nhà xuất bản Trẻ', N'161B Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', '02839316289'),
(N'Nhà xuất bản Kim Đồng', N'55 Quang Trung, Phường Nguyễn Du, Quận Hai Bà Trưng, Hà Nội', '02439434730'),
(N'Nhà xuất bản Lao động', N'175 Giảng Võ, Phường Cát Linh, Quận Đống Đa, Hà Nội', '02438515380');

INSERT dbo.NhaCungCap (TenNCC, DiaChi, Sdt) VALUES
(N'Công ty Phát hành sách Fahasa', N'Thành phố Hồ Chí Minh', '02837506666'),
(N'Công ty Sách Alpha', N'Hà Nội', '02435739798');

INSERT dbo.Sach (TenSach, MaLoai, MaTacGia, MaNXB, GiaNhap, GiaBan, SoLuongTon, NamXuatBan, HinhAnh, MoTa)
VALUES
(N'Tôi thấy hoa vàng trên cỏ xanh', 1, 1, 1, 65000, 90000, 25, 2015, N'poster/book_1.png', N'Về quê, tình bạn và những rung động đầu đời, câu chuyện đưa người đọc trở về miền ký ức trong veo của tuổi thơ.'),
(N'Clean Code', 3, 2, 3, 180000, 250000, 12, 2020, N'poster/book_2.png', N'Cuốn cẩm nang thực hành giúp lập trình viên viết mã nguồn rõ ràng, dễ bảo trì và bền vững qua thời gian.'),
(N'Khóc giữa Sài Gòn', 1, 3, 1, 70000, 95000, 8, 2016, N'poster/book_3.png', N'Những mảnh đời trẻ giữa thành phố náo nhiệt tìm cách chữa lành cô đơn, mất mát và những cuộc chia tay chưa trọn vẹn.'),
(N'Nhà giả kim', 1, 1, 2, 85000, 120000, 18, 2019, N'poster/book_4.png', N'Hành trình theo đuổi kho báu của Santiago trở thành câu chuyện giàu chất ngụ ngôn về ước mơ, lòng can đảm và việc lắng nghe trái tim.'),
(N'Đắc nhân tâm', 2, 3, 3, 90000, 135000, 20, 2021, N'poster/book_5.png', N'Những nguyên tắc ứng xử gần gũi giúp mỗi người thấu hiểu, kết nối và tạo ảnh hưởng tích cực trong các mối quan hệ.'),
(N'Tuổi trẻ đáng giá bao nhiêu', 2, 3, 1, 70000, 105000, 16, 2018, N'poster/book_6.png', N'Cuốn sách khơi gợi người trẻ học hỏi, trải nghiệm và sống chủ động để biến những năm tháng thanh xuân thành hành trang quý giá.'),
(N'Khi hơi thở hóa thinh không', 1, 2, 3, 115000, 165000, 10, 2022, N'poster/book_7.png', N'Hồi ký chân thành của một bác sĩ đứng trước bệnh tật, đặt ra những câu hỏi sâu sắc về nghề nghiệp, tình yêu và ý nghĩa sự sống.'),
(N'Tư duy nhanh và chậm', 2, 2, 3, 145000, 210000, 14, 2020, N'poster/book_8.png', N'Khám phá hai hệ thống tư duy vận hành trong tâm trí, từ đó nhận diện những thiên kiến chi phối lựa chọn hằng ngày.'),
(N'Đi tìm lẽ sống', 1, 1, 3, 95000, 140000, 11, 2017, N'poster/book_9.png', N'Từ trải nghiệm khắc nghiệt, tác giả cho thấy con người vẫn có thể tìm thấy tự do nội tâm và hy vọng khi lựa chọn thái độ sống.'),
(N'Những người khốn khổ', 1, 1, 2, 130000, 190000, 9, 2016, N'poster/book_10.png', N'Bức tranh lớn về lòng nhân ái, công lý và sự chuộc lỗi, theo bước những con người đi tìm một cơ hội sống tốt đẹp hơn.'),
(N'Bố già', 1, 3, 1, 120000, 175000, 13, 2019, N'poster/book_11.png', N'Câu chuyện gia đình và quyền lực trong thế giới ngầm, nơi lòng trung thành luôn phải đối mặt với tham vọng và những lựa chọn nghiệt ngã.'),
(N'Khởi nghiệp tinh gọn', 2, 2, 3, 125000, 185000, 15, 2021, N'poster/book_12.png', N'Phương pháp xây dựng sản phẩm bằng thử nghiệm nhanh, học hỏi liên tục và sử dụng nguồn lực hiệu quả trong môi trường bất định.'),
(N'7 thói quen hiệu quả', 2, 3, 2, 110000, 160000, 17, 2022, N'poster/book_13.png', N'Bộ thói quen thực tế giúp sắp xếp ưu tiên, làm chủ bản thân và xây dựng các mối quan hệ bền vững.' );
GO

CREATE OR ALTER VIEW dbo.vw_SachSapHet
AS
SELECT s.MaSach, s.TenSach, tl.TenLoai, tg.TenTacGia, s.GiaBan, s.SoLuongTon
FROM dbo.Sach s
JOIN dbo.TheLoai tl ON tl.MaLoai = s.MaLoai
JOIN dbo.TacGia tg ON tg.MaTacGia = s.MaTacGia
WHERE s.SoLuongTon < 10;
GO

CREATE OR ALTER VIEW dbo.vw_DoanhThuTheoNgay
AS
SELECT CONVERT(date, NgayLap) AS Ngay, COUNT(*) AS SoHoaDon,
	   SUM(TongTien - GiamGia) AS DoanhThu
FROM dbo.HoaDon
GROUP BY CONVERT(date, NgayLap);
GO

CREATE OR ALTER PROCEDURE dbo.usp_NhapKho
	@MaND INT,
	@MaNCC INT,
	@MaSach INT,
	@SoLuongNhap INT,
	@DonGiaNhap DECIMAL(18,2),
	@MaPhieuNhap INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;
	BEGIN TRANSACTION;
	BEGIN TRY
		IF @SoLuongNhap <= 0 OR @DonGiaNhap < 0 THROW 51000, N'Số lượng hoặc đơn giá nhập không hợp lệ.', 1;
		IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE MaND = @MaND AND TrangThai = 1) THROW 51001, N'Tài khoản không hoạt động.', 1;
		IF NOT EXISTS (SELECT 1 FROM dbo.NhaCungCap WHERE MaNCC = @MaNCC) THROW 51002, N'Nhà cung cấp không tồn tại.', 1;

		INSERT dbo.PhieuNhap (MaND, MaNCC) VALUES (@MaND, @MaNCC);
		SET @MaPhieuNhap = SCOPE_IDENTITY();
		INSERT dbo.ChiTietPhieuNhap (MaPhieuNhap, MaSach, SoLuongNhap, DonGiaNhap)
		VALUES (@MaPhieuNhap, @MaSach, @SoLuongNhap, @DonGiaNhap);
		UPDATE dbo.Sach SET SoLuongTon += @SoLuongNhap, GiaNhap = @DonGiaNhap WHERE MaSach = @MaSach;
		IF @@ROWCOUNT = 0 THROW 51003, N'Sách không tồn tại.', 1;
		UPDATE dbo.PhieuNhap SET TongTien = (SELECT SUM(ThanhTien) FROM dbo.ChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap) WHERE MaPhieuNhap = @MaPhieuNhap;
		COMMIT;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK;
		THROW;
	END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_BanHang
	@MaND INT,
	@TenKhachHang NVARCHAR(150) = NULL,
	@SdtKhachHang VARCHAR(20) = NULL,
	@MaSach INT,
	@SoLuong INT,
	@GiamGia DECIMAL(18,2) = 0,
	@MaHD INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;
	BEGIN TRANSACTION;
	BEGIN TRY
		IF @SoLuong <= 0 OR @GiamGia < 0 THROW 52000, N'Số lượng hoặc giảm giá không hợp lệ.', 1;
		IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE MaND = @MaND AND TrangThai = 1) THROW 52001, N'Tài khoản không hoạt động.', 1;
		DECLARE @GiaBan DECIMAL(18,2), @Ton INT;
		SELECT @GiaBan = GiaBan, @Ton = SoLuongTon FROM dbo.Sach WITH (UPDLOCK, ROWLOCK) WHERE MaSach = @MaSach;
		IF @GiaBan IS NULL THROW 52002, N'Sách không tồn tại.', 1;
		IF @Ton < @SoLuong THROW 52003, N'Số lượng tồn kho không đủ.', 1;

		INSERT dbo.HoaDon (MaND, TenKhachHang, SdtKhachHang, GiamGia) VALUES (@MaND, @TenKhachHang, @SdtKhachHang, @GiamGia);
		SET @MaHD = SCOPE_IDENTITY();
		INSERT dbo.ChiTietHoaDon (MaHD, MaSach, SoLuong, DonGia) VALUES (@MaHD, @MaSach, @SoLuong, @GiaBan);
		UPDATE dbo.Sach SET SoLuongTon -= @SoLuong WHERE MaSach = @MaSach;
		UPDATE dbo.HoaDon SET TongTien = (SELECT SUM(ThanhTien) FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD) WHERE MaHD = @MaHD;
		COMMIT;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK;
		THROW;
	END CATCH;
END;
GO
USE QuanLyNhaSach;

SELECT MaSach, TenSach, SoLuongTon
FROM Sach;