-- =========================================================================
-- CO SO DU LIEU QUAN LY CUA HANG SUA VINAMILK (3NF - 11 BANG)
-- Chay file nay trong SSMS neu muon cai dat thu cong hoac bo sung SP/Trigger
-- =========================================================================
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'QLCuaHangSuaVinamilk')
BEGIN
    CREATE DATABASE QLCuaHangSuaVinamilk;
END
GO
USE QLCuaHangSuaVinamilk;
GO

IF OBJECT_ID('LoaiSanPham', 'U') IS NULL
CREATE TABLE LoaiSanPham (
    MaLoai  VARCHAR(10) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL UNIQUE,
    MoTa    NVARCHAR(250) NULL
);
GO

IF OBJECT_ID('SanPham', 'U') IS NULL
CREATE TABLE SanPham (
    MaSP        VARCHAR(15) PRIMARY KEY,
    TenSP       NVARCHAR(150) NOT NULL,
    MaLoai      VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES LoaiSanPham(MaLoai),
    DungTich_KL NVARCHAR(30) NOT NULL,
    DonViTinh   NVARCHAR(30) NOT NULL,
    GiaBan      DECIMAL(18,0) NOT NULL CHECK (GiaBan > 0),
    TrangThai   BIT NOT NULL DEFAULT 1
);
GO

IF OBJECT_ID('NhaCungCap', 'U') IS NULL
CREATE TABLE NhaCungCap (
    MaNCC     VARCHAR(10) PRIMARY KEY,
    TenNCC    NVARCHAR(150) NOT NULL,
    DienThoai VARCHAR(15) NOT NULL,
    DiaChi    NVARCHAR(250) NULL
);
GO

IF OBJECT_ID('LoHang', 'U') IS NULL
CREATE TABLE LoHang (
    MaLo        VARCHAR(20) PRIMARY KEY,
    MaSP        VARCHAR(15) NOT NULL FOREIGN KEY REFERENCES SanPham(MaSP),
    SoLoNSX     VARCHAR(30) NOT NULL,
    NgaySanXuat DATE NOT NULL,
    HanSuDung   DATE NOT NULL,
    SoLuongTon  INT NOT NULL CHECK (SoLuongTon >= 0),
    CONSTRAINT CK_LoHang_HSD CHECK (HanSuDung > NgaySanXuat)
);
GO

IF OBJECT_ID('NhanVien', 'U') IS NULL
CREATE TABLE NhanVien (
    MaNV       VARCHAR(10) PRIMARY KEY,
    HoTen      NVARCHAR(100) NOT NULL,
    ChucVu     NVARCHAR(50) NOT NULL,
    DienThoai  VARCHAR(15) NOT NULL,
    Email      VARCHAR(100) NULL,
    NgayVaoLam DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    TrangThai  BIT NOT NULL DEFAULT 1
);
GO

IF OBJECT_ID('TaiKhoan', 'U') IS NULL
CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50) PRIMARY KEY,
    MatKhauHash VARCHAR(64) NOT NULL,
    Quyen       NVARCHAR(30) NOT NULL,
    MaNV        VARCHAR(10) NOT NULL UNIQUE FOREIGN KEY REFERENCES NhanVien(MaNV),
    TrangThai   BIT NOT NULL DEFAULT 1
);
GO

IF OBJECT_ID('KhachHang', 'U') IS NULL
CREATE TABLE KhachHang (
    MaKH        VARCHAR(15) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    DienThoai   VARCHAR(15) NOT NULL UNIQUE,
    DiaChi      NVARCHAR(200) NULL,
    DiemTichLuy INT NOT NULL DEFAULT 0 CHECK (DiemTichLuy >= 0)
);
GO

IF OBJECT_ID('PhieuNhap', 'U') IS NULL
CREATE TABLE PhieuNhap (
    MaPN         VARCHAR(20) PRIMARY KEY,
    NgayNhap     DATETIME NOT NULL DEFAULT GETDATE(),
    MaNV         VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES NhanVien(MaNV),
    MaNCC        VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES NhaCungCap(MaNCC),
    TongTienNhap DECIMAL(18,0) NOT NULL DEFAULT 0
);
GO

IF OBJECT_ID('ChiTietPhieuNhap', 'U') IS NULL
CREATE TABLE ChiTietPhieuNhap (
    MaPN        VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES PhieuNhap(MaPN),
    MaLo        VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES LoHang(MaLo),
    SoLuongNhap INT NOT NULL CHECK (SoLuongNhap > 0),
    DonGiaNhap  DECIMAL(18,0) NOT NULL CHECK (DonGiaNhap > 0),
    PRIMARY KEY (MaPN, MaLo)
);
GO

IF OBJECT_ID('HoaDon', 'U') IS NULL
CREATE TABLE HoaDon (
    MaHD     VARCHAR(20) PRIMARY KEY,
    NgayLap  DATETIME NOT NULL DEFAULT GETDATE(),
    MaNV     VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES NhanVien(MaNV),
    MaKH     VARCHAR(15) NULL FOREIGN KEY REFERENCES KhachHang(MaKH),
    GiamGia  DECIMAL(18,0) NOT NULL DEFAULT 0,
    TongTien DECIMAL(18,0) NOT NULL CHECK (TongTien >= 0)
);
GO

IF OBJECT_ID('ChiTietHoaDon', 'U') IS NULL
CREATE TABLE ChiTietHoaDon (
    MaHD      VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaLo      VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES LoHang(MaLo),
    SoLuong   INT NOT NULL CHECK (SoLuong > 0),
    DonGiaBan DECIMAL(18,0) NOT NULL CHECK (DonGiaBan > 0),
    ThanhTien DECIMAL(18,0) NOT NULL,
    PRIMARY KEY (MaHD, MaLo)
);
GO

-- Stored Procedure lay lo hang theo nguyen tac FEFO
CREATE OR ALTER PROCEDURE SP_LayLoHangFEFO
    @MaSP VARCHAR(15)
AS
BEGIN
    SELECT MaLo, SoLoNSX, HanSuDung, SoLuongTon
    FROM LoHang
    WHERE MaSP = @MaSP AND SoLuongTon > 0 AND HanSuDung > CAST(GETDATE() AS DATE)
    ORDER BY HanSuDung ASC;
END;
GO

-- Stored Procedure canh bao lo can han su dung
CREATE OR ALTER PROCEDURE SP_CanhBaoLoCanHan
    @SoNgayCanhBao INT = 30
AS
BEGIN
    SELECT l.MaLo, sp.TenSP, l.SoLoNSX, l.HanSuDung,
           DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.HanSuDung) AS SoNgayConLai,
           l.SoLuongTon
    FROM LoHang l
    INNER JOIN SanPham sp ON l.MaSP = sp.MaSP
    WHERE l.SoLuongTon > 0
      AND DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.HanSuDung) <= @SoNgayCanhBao
    ORDER BY l.HanSuDung ASC;
END;
GO
