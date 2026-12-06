--SELECT
--    @@SERVERNAME AS TenMayChu,
--    @@VERSION AS PhienBanSQL;
--GO


GO
/* =========================================================
   LUMINA - DATABASE
   SQL SERVER
   Version: 1.0
   ========================================================= */

CREATE DATABASE LuminaDB;
GO

USE LuminaDB;
GO

/* =========================================================
   1. PHAN QUYEN
   ========================================================= */

CREATE TABLE tblVaiTro
(
    MaVaiTro INT IDENTITY(1,1) PRIMARY KEY,
    TenVaiTro NVARCHAR(50) NOT NULL UNIQUE,
    MoTa NVARCHAR(255) NULL
);
GO

CREATE TABLE tblTaiKhoan
(
    MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
    MaVaiTro INT NOT NULL,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    Email VARCHAR(100) NULL,
    SDT VARCHAR(15) NULL,
    TrangThai NVARCHAR(20) NOT NULL
        DEFAULT N'HoatDong',

    CONSTRAINT FK_TaiKhoan_VaiTro
        FOREIGN KEY (MaVaiTro)
        REFERENCES tblVaiTro(MaVaiTro),

    CONSTRAINT CK_TaiKhoan_TrangThai
        CHECK (TrangThai IN (N'HoatDong', N'Khoa'))
);
GO

CREATE UNIQUE INDEX UX_TaiKhoan_Email
ON tblTaiKhoan(Email)
WHERE Email IS NOT NULL;
GO

/* =========================================================
   2. DANH MUC
   ========================================================= */

CREATE TABLE tblThuongHieu
(
    MaThuongHieu INT IDENTITY(1,1) PRIMARY KEY,
    TenThuongHieu NVARCHAR(100) NOT NULL UNIQUE,
    MoTa NVARCHAR(500) NULL,
    TrangThai NVARCHAR(20) NOT NULL
        DEFAULT N'HoatDong'
);
GO

CREATE TABLE tblSanPham
(
    MaSanPham INT IDENTITY(1,1) PRIMARY KEY,
    MaThuongHieu INT NOT NULL,
    TenSanPham NVARCHAR(150) NOT NULL,
    MoTa NVARCHAR(1000) NULL,
    HinhAnh NVARCHAR(500) NULL,
    TrangThai NVARCHAR(20) NOT NULL
        DEFAULT N'HoatDong',

    CONSTRAINT FK_SanPham_ThuongHieu
        FOREIGN KEY (MaThuongHieu)
        REFERENCES tblThuongHieu(MaThuongHieu)
);
GO

CREATE TABLE tblMauSac
(
    MaMauSac INT IDENTITY(1,1) PRIMARY KEY,
    TenMauSac NVARCHAR(50) NOT NULL UNIQUE,
    MaMau VARCHAR(10) NULL
);
GO

CREATE TABLE tblKichCo
(
    MaKichCo INT IDENTITY(1,1) PRIMARY KEY,
    TenKichCo NVARCHAR(20) NOT NULL UNIQUE,
    MoTa NVARCHAR(255) NULL,
    TrangThai NVARCHAR(20) NOT NULL
        DEFAULT N'HoatDong'
);
GO

/* =========================================================
   3. BIEN THE
   ========================================================= */

CREATE TABLE tblBienThe
(
    MaBienThe INT IDENTITY(1,1) PRIMARY KEY,
    MaSanPham INT NOT NULL,
    MaMauSac INT NOT NULL,
    MaKichCo INT NOT NULL,

    GiaBan DECIMAL(18,2) NOT NULL DEFAULT 0,
    GiaNhap DECIMAL(18,2) NOT NULL DEFAULT 0,
    SoLuongTon INT NOT NULL DEFAULT 0,

    TrangThai NVARCHAR(20) NOT NULL
        DEFAULT N'HoatDong',

    CONSTRAINT FK_BienThe_SanPham
        FOREIGN KEY (MaSanPham)
        REFERENCES tblSanPham(MaSanPham),

    CONSTRAINT FK_BienThe_MauSac
        FOREIGN KEY (MaMauSac)
        REFERENCES tblMauSac(MaMauSac),

    CONSTRAINT FK_BienThe_KichCo
        FOREIGN KEY (MaKichCo)
        REFERENCES tblKichCo(MaKichCo),

    CONSTRAINT UQ_BienThe
        UNIQUE (MaSanPham, MaMauSac, MaKichCo),

    CONSTRAINT CK_BienThe_GiaBan
        CHECK (GiaBan >= 0),

    CONSTRAINT CK_BienThe_GiaNhap
        CHECK (GiaNhap >= 0),

    CONSTRAINT CK_BienThe_Ton
        CHECK (SoLuongTon >= 0)
);
GO

/* =========================================================
   4. KHACH HANG - NHA CUNG CAP
   ========================================================= */

CREATE TABLE tblKhachHang
(
    MaKhachHang INT IDENTITY(1,1) PRIMARY KEY,
    TenKhachHang NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15) NULL,
    Email VARCHAR(100) NULL,
    DiaChi NVARCHAR(255) NULL,
    TrangThai NVARCHAR(20) NOT NULL
        DEFAULT N'HoatDong'
);
GO

CREATE UNIQUE INDEX UX_KhachHang_SDT
ON tblKhachHang(SDT)
WHERE SDT IS NOT NULL;
GO

CREATE TABLE tblNhaCungCap
(
    MaNhaCungCap INT IDENTITY(1,1) PRIMARY KEY,
    TenNhaCungCap NVARCHAR(150) NOT NULL,
    SDT VARCHAR(15) NULL,
    DiaChi NVARCHAR(255) NULL,
    Email VARCHAR(100) NULL,
    TrangThai NVARCHAR(20) NOT NULL
        DEFAULT N'HoatDong'
);
GO

CREATE UNIQUE INDEX UX_NhaCungCap_SDT
ON tblNhaCungCap(SDT)
WHERE SDT IS NOT NULL;
GO

/* =========================================================
   5. HOA DON
   ========================================================= */

CREATE TABLE tblHoaDon
(
    MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,

    MaKhachHang INT NULL,
    MaTaiKhoan INT NOT NULL,

    NgayLap DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    NgayXacNhan DATETIME2 NULL,

    LoaiHoaDon NVARCHAR(20) NOT NULL
        DEFAULT N'BanHang',

    GiamGia DECIMAL(18,2) NOT NULL DEFAULT 0,
    PhuongThucThanhToan NVARCHAR(30) NULL,

    TongTien DECIMAL(18,2) NOT NULL DEFAULT 0,

    TrangThai NVARCHAR(30) NOT NULL
        DEFAULT N'ChoXacNhan',

    DaTruKho BIT NOT NULL DEFAULT 0,
    DaHoanKho BIT NOT NULL DEFAULT 0,

    GhiChu NVARCHAR(500) NULL,

    CONSTRAINT FK_HoaDon_KhachHang
        FOREIGN KEY (MaKhachHang)
        REFERENCES tblKhachHang(MaKhachHang),

    CONSTRAINT FK_HoaDon_TaiKhoan
        FOREIGN KEY (MaTaiKhoan)
        REFERENCES tblTaiKhoan(MaTaiKhoan),

    CONSTRAINT CK_HoaDon_GiamGia
        CHECK (GiamGia >= 0),

    CONSTRAINT CK_HoaDon_TongTien
        CHECK (TongTien >= 0),

    CONSTRAINT CK_HoaDon_Loai
        CHECK (LoaiHoaDon IN (N'DatHang', N'BanHang')),

    CONSTRAINT CK_HoaDon_TrangThai
        CHECK (TrangThai IN
        (N'ChoXacNhan', N'DaXacNhan', N'DaThanhToan',
         N'DaHoanTat', N'DaHuy'))
);
GO

/* =========================================================
   6. CHI TIET BAN
   ========================================================= */

CREATE TABLE tblChiTietBan
(
    MaChiTietBan INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon INT NOT NULL,
    MaBienThe INT NOT NULL,

    SoLuong INT NOT NULL,
    DonGiaBan DECIMAL(18,2) NOT NULL,
    ThanhTien AS
        (CONVERT(DECIMAL(18,2), SoLuong * DonGiaBan)) PERSISTED,

    CONSTRAINT FK_ChiTietBan_HoaDon
        FOREIGN KEY (MaHoaDon)
        REFERENCES tblHoaDon(MaHoaDon),

    CONSTRAINT FK_ChiTietBan_BienThe
        FOREIGN KEY (MaBienThe)
        REFERENCES tblBienThe(MaBienThe),

    CONSTRAINT CK_ChiTietBan_SoLuong
        CHECK (SoLuong > 0),

    CONSTRAINT CK_ChiTietBan_DonGia
        CHECK (DonGiaBan >= 0)
);
GO

/* =========================================================
   7. PHIEU NHAP
   ========================================================= */

CREATE TABLE tblPhieuNhap
(
    MaPhieuNhap INT IDENTITY(1,1) PRIMARY KEY,
    MaNhaCungCap INT NOT NULL,
    MaTaiKhoan INT NOT NULL,
    NgayNhap DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    TrangThai NVARCHAR(20) NOT NULL DEFAULT N'ChoXacNhan',
    GhiChu NVARCHAR(500) NULL,
    TongTien DECIMAL(18,2) NOT NULL DEFAULT 0,

    CONSTRAINT FK_PhieuNhap_NCC
        FOREIGN KEY (MaNhaCungCap)
        REFERENCES tblNhaCungCap(MaNhaCungCap),

    CONSTRAINT FK_PhieuNhap_TaiKhoan
        FOREIGN KEY (MaTaiKhoan)
        REFERENCES tblTaiKhoan(MaTaiKhoan),

    CONSTRAINT CK_PhieuNhap_TongTien
        CHECK (TongTien >= 0),

    CONSTRAINT CK_PhieuNhap_TrangThai
        CHECK (TrangThai IN
        (N'ChoXacNhan', N'DaNhapKho', N'DaHuy'))
);
GO

/* =========================================================
   8. CHI TIET PHIEU NHAP
   ========================================================= */

CREATE TABLE tblChiTietPhieuNhap
(
    MaChiTietNhap INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieuNhap INT NOT NULL,
    MaBienThe INT NOT NULL,

    SoLuongNhap INT NOT NULL,
    DonGiaNhap DECIMAL(18,2) NOT NULL,

    ThanhTien AS
    (
        CONVERT(DECIMAL(18,2), SoLuongNhap * DonGiaNhap)
    ) PERSISTED,

    CONSTRAINT FK_CTPN_PhieuNhap
        FOREIGN KEY (MaPhieuNhap)
        REFERENCES tblPhieuNhap(MaPhieuNhap),

    CONSTRAINT FK_CTPN_BienThe
        FOREIGN KEY (MaBienThe)
        REFERENCES tblBienThe(MaBienThe),

    CONSTRAINT CK_CTPN_SoLuong
        CHECK (SoLuongNhap > 0),

    CONSTRAINT CK_CTPN_DonGia
        CHECK (DonGiaNhap >= 0)
);
GO

/* =========================================================
   9. PHIEU DOI TRA
   ========================================================= */

CREATE TABLE tblPhieuDoiTra
(
    MaPhieuDoiTra INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon INT NOT NULL,
    MaTaiKhoan INT NOT NULL,

    NgayDoiTra DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    LoaiDoiTra NVARCHAR(20) NOT NULL,
    LyDo NVARCHAR(500) NULL,

    TongTienHoan DECIMAL(18,2) NOT NULL DEFAULT 0,
    TrangThai NVARCHAR(20) NOT NULL DEFAULT N'ChoXacNhan',

    GhiChu NVARCHAR(500) NULL,

    CONSTRAINT FK_PhieuDoiTra_HoaDon
        FOREIGN KEY (MaHoaDon)
        REFERENCES tblHoaDon(MaHoaDon),

    CONSTRAINT FK_PhieuDoiTra_TaiKhoan
        FOREIGN KEY (MaTaiKhoan)
        REFERENCES tblTaiKhoan(MaTaiKhoan),

    CONSTRAINT CK_PhieuDoiTra_Loai
        CHECK (LoaiDoiTra IN (N'DoiHang', N'TraHang')),

    CONSTRAINT CK_PhieuDoiTra_TrangThai
        CHECK (TrangThai IN
        (N'ChoXacNhan', N'DaHoanTat', N'DaHuy')),

    CONSTRAINT CK_PhieuDoiTra_TienHoan
        CHECK (TongTienHoan >= 0)
);
GO

/* =========================================================
   10. CHI TIET DOI TRA
   ========================================================= */

CREATE TABLE tblChiTietDoiTra
(
    MaChiTietDoiTra INT IDENTITY(1,1) PRIMARY KEY,

    MaPhieuDoiTra INT NOT NULL,
    MaChiTietBan INT NOT NULL,

    MaBienTheTra INT NOT NULL,
    MaBienTheDoi INT NULL,

    SoLuongTra INT NOT NULL DEFAULT 0,
    SoLuongDoi INT NOT NULL DEFAULT 0,

    DonGiaHoan DECIMAL(18,2) NOT NULL DEFAULT 0,
    DonGiaDoi DECIMAL(18,2) NOT NULL DEFAULT 0,

    CONSTRAINT FK_CTDT_PhieuDoiTra
        FOREIGN KEY (MaPhieuDoiTra)
        REFERENCES tblPhieuDoiTra(MaPhieuDoiTra),

    CONSTRAINT FK_CTDT_ChiTietBan
        FOREIGN KEY (MaChiTietBan)
        REFERENCES tblChiTietBan(MaChiTietBan),

    CONSTRAINT FK_CTDT_BienTheTra
        FOREIGN KEY (MaBienTheTra)
        REFERENCES tblBienThe(MaBienThe),

    CONSTRAINT FK_CTDT_BienTheDoi
        FOREIGN KEY (MaBienTheDoi)
        REFERENCES tblBienThe(MaBienThe),

    CONSTRAINT CK_CTDT_SoLuong
        CHECK (
            SoLuongTra >= 0
            AND SoLuongDoi >= 0
            AND (SoLuongTra > 0 OR SoLuongDoi > 0)
        ),

    CONSTRAINT CK_CTDT_DonGia
        CHECK (
            DonGiaHoan >= 0
            AND DonGiaDoi >= 0
        )
);
GO

/* =========================================================
   11. LICH SU KHO
   ========================================================= */

CREATE TABLE tblLichSuKho
(
    MaLichSuKho BIGINT IDENTITY(1,1) PRIMARY KEY,

    MaBienThe INT NOT NULL,
    MaTaiKhoan INT NOT NULL,

    LoaiGiaoDich NVARCHAR(30) NOT NULL,

    SoLuongThayDoi INT NOT NULL,
    SoLuongTruoc INT NOT NULL,
    SoLuongSau INT NOT NULL,

    MaChungTu INT NULL,
    NgayGiaoDich DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    GhiChu NVARCHAR(500) NULL,

    CONSTRAINT FK_LSK_BienThe
        FOREIGN KEY (MaBienThe)
        REFERENCES tblBienThe(MaBienThe),

    CONSTRAINT FK_LSK_TaiKhoan
        FOREIGN KEY (MaTaiKhoan)
        REFERENCES tblTaiKhoan(MaTaiKhoan),

    CONSTRAINT CK_LSK_SoLuong
        CHECK (
            SoLuongTruoc >= 0
            AND SoLuongSau >= 0
            AND SoLuongSau = SoLuongTruoc + SoLuongThayDoi
        ),

    CONSTRAINT CK_LSK_Loai
        CHECK (LoaiGiaoDich IN
        (
            N'NhapHang',
            N'BanHang',
            N'TraHang',
            N'DoiHang',
            N'HuyDon',
            N'DieuChinh'
        ))
);
GO

/* =========================================================
   12. INDEX
   ========================================================= */

CREATE INDEX IX_BienThe_SanPham
ON tblBienThe(MaSanPham);

CREATE INDEX IX_HoaDon_NgayLap
ON tblHoaDon(NgayLap);

CREATE INDEX IX_HoaDon_TrangThai
ON tblHoaDon(TrangThai);

CREATE INDEX IX_ChiTietBan_HoaDon
ON tblChiTietBan(MaHoaDon);

CREATE INDEX IX_PhieuNhap_NgayNhap
ON tblPhieuNhap(NgayNhap);

CREATE INDEX IX_LichSuKho_BienThe_Ngay
ON tblLichSuKho(MaBienThe, NgayGiaoDich);
GO


-- Kiểm tra database
SELECT DB_NAME() AS DatabaseHienTai;
GO

-- Kiểm tra danh sách bảng
SELECT
    ROW_NUMBER() OVER (ORDER BY name) AS STT,
    name AS TenBang
FROM sys.tables
ORDER BY name;
GO

-- Đếm tổng số bảng
SELECT COUNT(*) AS TongSoBang
FROM sys.tables;
GO
--KIỂM TRA KHÓA NGOẠI
SELECT
    OBJECT_NAME(parent_object_id) AS Bang,
    name AS TenKhoaNgoai
FROM sys.foreign_keys
ORDER BY Bang;
GO


USE LuminaDB;
GO

-- Kiểm tra số lượng bảng
SELECT COUNT(*) AS TongSoBang
FROM sys.tables;
GO

-- Liệt kê các bảng hiện có
SELECT
    ROW_NUMBER() OVER (ORDER BY name) AS STT,
    name AS TenBang
FROM sys.tables
ORDER BY name;
GO

-- Kiểm tra số lượng khóa ngoại
SELECT COUNT(*) AS TongSoKhoaNgoai
FROM sys.foreign_keys;
GO
