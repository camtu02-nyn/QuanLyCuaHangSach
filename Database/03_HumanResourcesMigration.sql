USE QuanLyNhaSach;
GO

IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.NhanVien
	(
		MaNhanVien INT IDENTITY(1,1) CONSTRAINT PK_NhanVien PRIMARY KEY,
		HoTen NVARCHAR(150) NOT NULL,
		SoDienThoai VARCHAR(20) NULL,
		DiaChi NVARCHAR(250) NULL,
		CongViec NVARCHAR(50) NOT NULL CONSTRAINT DF_NhanVien_CongViec DEFAULT (N'Thu ngân'),
		LuongTheoGio DECIMAL(18,2) NOT NULL CONSTRAINT DF_NhanVien_LuongTheoGio DEFAULT (0),
		HinhAnh NVARCHAR(500) NULL,
		DangLamViec BIT NOT NULL CONSTRAINT DF_NhanVien_DangLamViec DEFAULT (1),
		NgayTao DATETIME2(0) NOT NULL CONSTRAINT DF_NhanVien_NgayTao DEFAULT (SYSDATETIME()),
		CONSTRAINT CK_NhanVien_CongViec CHECK (CongViec IN (N'Thu ngân', N'Xếp sách', N'Quản lý kho')),
		CONSTRAINT CK_NhanVien_LuongTheoGio CHECK (LuongTheoGio >= 0)
	);
END;
GO

IF OBJECT_ID(N'dbo.ChamCong', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.ChamCong
	(
		MaChamCong INT IDENTITY(1,1) CONSTRAINT PK_ChamCong PRIMARY KEY,
		MaNhanVien INT NOT NULL,
		NgayLam DATE NOT NULL,
		GioVao TIME(0) NULL,
		GioRa TIME(0) NULL,
		SoGioLam DECIMAL(5,2) NOT NULL CONSTRAINT DF_ChamCong_SoGioLam DEFAULT (0),
		GhiChu NVARCHAR(500) NULL,
		CONSTRAINT UQ_ChamCong_NhanVien_Ngay UNIQUE (MaNhanVien, NgayLam),
		CONSTRAINT FK_ChamCong_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien),
		CONSTRAINT CK_ChamCong_SoGioLam CHECK (SoGioLam >= 0)
	);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ChamCong_NhanVien')
BEGIN
	ALTER TABLE dbo.ChamCong ADD CONSTRAINT FK_ChamCong_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ChamCong_NgayLam' AND object_id = OBJECT_ID(N'dbo.ChamCong'))
	CREATE INDEX IX_ChamCong_NgayLam ON dbo.ChamCong(NgayLam);
GO
