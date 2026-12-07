/*
    LUMINA - DU LIEU MAU DUNG CHUNG
    SQL Server
    Database: LuminaDB

    Cach su dung:
    1. Tao cau truc database bang LuminaDB.sql (neu chua co).
    2. Dam bao rang rang buoc CK_TaiKhoan_TrangThai chap nhan:
       N'Dang hoat dong' va N'Ngung hoat dong' (dung chu co dau trong du lieu ben duoi).
    3. Chay file LuminaData.sql de nap du lieu mau.

    Luu y:
    - Script chi them du lieu mau, khong tao/xoa database, bang hay rang buoc.
    - Co kiem tra de han che them trung khi chay lai.
    - MatKhau tai khoan mau la gia tri danh dau, chua phai mat khau dang nhap that.
    - Cac trang thai tai khoan va nha cung cap dung theo giao dien:
      N'Dang hoat dong' va N'Ngung hoat dong' (du lieu SQL ben duoi dung tieng Viet co dau).
*/

USE LuminaDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_NAME() <> N'LuminaDB'
    THROW 50001, N'Hay chay script trong database LuminaDB.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    /* =====================================================
       1. VAI TRO
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.tblVaiTro WHERE TenVaiTro = N'Admin')
        INSERT INTO dbo.tblVaiTro (TenVaiTro, MoTa)
        VALUES (N'Admin', N'Quan tri he thong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblVaiTro WHERE TenVaiTro = N'Nhân viên kho')
        INSERT INTO dbo.tblVaiTro (TenVaiTro, MoTa)
        VALUES (N'Nhân viên kho', N'Quan ly nhap hang va ton kho');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblVaiTro WHERE TenVaiTro = N'Nhân viên bán hàng')
        INSERT INTO dbo.tblVaiTro (TenVaiTro, MoTa)
        VALUES (N'Nhân viên bán hàng', N'Quan ly dat hang, ban hang, doi tra');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblVaiTro WHERE TenVaiTro = N'Kế toán')
        INSERT INTO dbo.tblVaiTro (TenVaiTro, MoTa)
        VALUES (N'Kế toán', N'Theo doi doanh thu va thong ke');

    /* =====================================================
       2. TAI KHOAN MAU
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.tblTaiKhoan WHERE TenDangNhap = 'admin')
        INSERT INTO dbo.tblTaiKhoan
            (MaVaiTro, TenDangNhap, MatKhau, HoTen, Email, SDT, TrangThai)
        SELECT MaVaiTro, 'admin', N'CHUA_THIET_LAP_DANG_NHAP',
               N'Quản trị viên mẫu', 'admin@lumina.local', '0900000001', N'Đang hoạt động'
        FROM dbo.tblVaiTro WHERE TenVaiTro = N'Admin';

    IF NOT EXISTS (SELECT 1 FROM dbo.tblTaiKhoan WHERE TenDangNhap = 'kho01')
        INSERT INTO dbo.tblTaiKhoan
            (MaVaiTro, TenDangNhap, MatKhau, HoTen, Email, SDT, TrangThai)
        SELECT MaVaiTro, 'kho01', N'CHUA_THIET_LAP_DANG_NHAP',
               N'Nhân viên kho mẫu', 'kho01@lumina.local', '0900000002', N'Đang hoạt động'
        FROM dbo.tblVaiTro WHERE TenVaiTro = N'Nhân viên kho';

    IF NOT EXISTS (SELECT 1 FROM dbo.tblTaiKhoan WHERE TenDangNhap = 'banhang01')
        INSERT INTO dbo.tblTaiKhoan
            (MaVaiTro, TenDangNhap, MatKhau, HoTen, Email, SDT, TrangThai)
        SELECT MaVaiTro, 'banhang01', N'CHUA_THIET_LAP_DANG_NHAP',
               N'Nhân viên bán hàng mẫu', 'banhang01@lumina.local', '0900000003', N'Đang hoạt động'
        FROM dbo.tblVaiTro WHERE TenVaiTro = N'Nhân viên bán hàng';

    IF NOT EXISTS (SELECT 1 FROM dbo.tblTaiKhoan WHERE TenDangNhap = 'ketoan01')
        INSERT INTO dbo.tblTaiKhoan
            (MaVaiTro, TenDangNhap, MatKhau, HoTen, Email, SDT, TrangThai)
        SELECT MaVaiTro, 'ketoan01', N'CHUA_THIET_LAP_DANG_NHAP',
               N'Kế toán mẫu', 'ketoan01@lumina.local', '0900000004', N'Đang hoạt động'
        FROM dbo.tblVaiTro WHERE TenVaiTro = N'Kế toán';

    /* =====================================================
       3. THUONG HIEU
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.tblThuongHieu WHERE TenThuongHieu = N'LUMINA BASIC')
        INSERT INTO dbo.tblThuongHieu (TenThuongHieu, MoTa, TrangThai)
        VALUES (N'LUMINA BASIC', N'Dong thoi trang co ban', N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblThuongHieu WHERE TenThuongHieu = N'URBAN STYLE')
        INSERT INTO dbo.tblThuongHieu (TenThuongHieu, MoTa, TrangThai)
        VALUES (N'URBAN STYLE', N'Thong dung, tre trung', N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblThuongHieu WHERE TenThuongHieu = N'CLASSIC WEAR')
        INSERT INTO dbo.tblThuongHieu (TenThuongHieu, MoTa, TrangThai)
        VALUES (N'CLASSIC WEAR', N'Phong cach thanh lich', N'HoatDong');

    /* =====================================================
       4. SAN PHAM
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.tblSanPham WHERE TenSanPham = N'Áo thun basic')
        INSERT INTO dbo.tblSanPham (MaThuongHieu, TenSanPham, MoTa, TrangThai)
        SELECT MaThuongHieu, N'Áo thun basic', N'Áo thun cotton mặc hằng ngày', N'HoatDong'
        FROM dbo.tblThuongHieu WHERE TenThuongHieu = N'LUMINA BASIC';

    IF NOT EXISTS (SELECT 1 FROM dbo.tblSanPham WHERE TenSanPham = N'Áo sơ mi công sở')
        INSERT INTO dbo.tblSanPham (MaThuongHieu, TenSanPham, MoTa, TrangThai)
        SELECT MaThuongHieu, N'Áo sơ mi công sở', N'Áo sơ mi dài tay', N'HoatDong'
        FROM dbo.tblThuongHieu WHERE TenThuongHieu = N'CLASSIC WEAR';

    IF NOT EXISTS (SELECT 1 FROM dbo.tblSanPham WHERE TenSanPham = N'Quần jeans slim')
        INSERT INTO dbo.tblSanPham (MaThuongHieu, TenSanPham, MoTa, TrangThai)
        SELECT MaThuongHieu, N'Quần jeans slim', N'Quần jeans dáng slim fit', N'HoatDong'
        FROM dbo.tblThuongHieu WHERE TenThuongHieu = N'URBAN STYLE';

    IF NOT EXISTS (SELECT 1 FROM dbo.tblSanPham WHERE TenSanPham = N'Váy chữ A')
        INSERT INTO dbo.tblSanPham (MaThuongHieu, TenSanPham, MoTa, TrangThai)
        SELECT MaThuongHieu, N'Váy chữ A', N'Váy chữ A đơn giản', N'HoatDong'
        FROM dbo.tblThuongHieu WHERE TenThuongHieu = N'LUMINA BASIC';

    /* =====================================================
       5. MAU SAC
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.tblMauSac WHERE TenMauSac = N'Trắng')
        INSERT INTO dbo.tblMauSac (TenMauSac, MaMau) VALUES (N'Trắng', '#FFFFFF');
    IF NOT EXISTS (SELECT 1 FROM dbo.tblMauSac WHERE TenMauSac = N'Đen')
        INSERT INTO dbo.tblMauSac (TenMauSac, MaMau) VALUES (N'Đen', '#000000');
    IF NOT EXISTS (SELECT 1 FROM dbo.tblMauSac WHERE TenMauSac = N'Xanh navy')
        INSERT INTO dbo.tblMauSac (TenMauSac, MaMau) VALUES (N'Xanh navy', '#1B2A49');
    IF NOT EXISTS (SELECT 1 FROM dbo.tblMauSac WHERE TenMauSac = N'Be')
        INSERT INTO dbo.tblMauSac (TenMauSac, MaMau) VALUES (N'Be', '#D8C3A5');

    /* =====================================================
       6. KICH CO
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.tblKichCo WHERE TenKichCo = N'S')
        INSERT INTO dbo.tblKichCo (TenKichCo, MoTa, TrangThai) VALUES (N'S', N'Kich co nho', N'HoatDong');
    IF NOT EXISTS (SELECT 1 FROM dbo.tblKichCo WHERE TenKichCo = N'M')
        INSERT INTO dbo.tblKichCo (TenKichCo, MoTa, TrangThai) VALUES (N'M', N'Kich co vua', N'HoatDong');
    IF NOT EXISTS (SELECT 1 FROM dbo.tblKichCo WHERE TenKichCo = N'L')
        INSERT INTO dbo.tblKichCo (TenKichCo, MoTa, TrangThai) VALUES (N'L', N'Kich co lon', N'HoatDong');
    IF NOT EXISTS (SELECT 1 FROM dbo.tblKichCo WHERE TenKichCo = N'XL')
        INSERT INTO dbo.tblKichCo (TenKichCo, MoTa, TrangThai) VALUES (N'XL', N'Kich co rat lon', N'HoatDong');

    /* =====================================================
       7. KHACH HANG
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.tblKhachHang WHERE SDT = '0911000001')
        INSERT INTO dbo.tblKhachHang (TenKhachHang, SDT, Email, DiaChi, TrangThai)
        VALUES (N'Nguyễn Minh Anh', '0911000001', 'minhanh@example.local', N'Bắc Ninh', N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblKhachHang WHERE SDT = '0911000002')
        INSERT INTO dbo.tblKhachHang (TenKhachHang, SDT, Email, DiaChi, TrangThai)
        VALUES (N'Trần Thu Hà', '0911000002', 'thuha@example.local', N'Hà Nội', N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblKhachHang WHERE SDT = '0911000003')
        INSERT INTO dbo.tblKhachHang (TenKhachHang, SDT, Email, DiaChi, TrangThai)
        VALUES (N'Lê Hoàng Nam', '0911000003', 'hoangnam@example.local', N'Bắc Giang', N'HoatDong');

    /* =====================================================
       8. NHA CUNG CAP
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.tblNhaCungCap WHERE SDT = '0988000001')
        INSERT INTO dbo.tblNhaCungCap (TenNhaCungCap, SDT, DiaChi, Email, TrangThai)
        VALUES (N'Công ty May mặc An Phú', '0988000001', N'Hà Nội', 'anphu@example.local', N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblNhaCungCap WHERE SDT = '0988000002')
        INSERT INTO dbo.tblNhaCungCap (TenNhaCungCap, SDT, DiaChi, Email, TrangThai)
        VALUES (N'Thời trang Minh Long', '0988000002', N'Bắc Ninh', 'minhlong@example.local', N'Đang hoạt động');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblNhaCungCap WHERE SDT = '0988000003')
        INSERT INTO dbo.tblNhaCungCap (TenNhaCungCap, SDT, DiaChi, Email, TrangThai)
        VALUES (N'Dệt may Việt Thành', '0988000003', N'Nam Định', 'vietthanh@example.local', N'Đang hoạt động');

    /* =====================================================
       9. LAY MA DANH MUC VA TAO BIEN THE
       ===================================================== */
    DECLARE @AoThun INT = (SELECT TOP 1 MaSanPham FROM dbo.tblSanPham WHERE TenSanPham = N'Áo thun basic' ORDER BY MaSanPham);
    DECLARE @AoSoMi INT = (SELECT TOP 1 MaSanPham FROM dbo.tblSanPham WHERE TenSanPham = N'Áo sơ mi công sở' ORDER BY MaSanPham);
    DECLARE @QuanJeans INT = (SELECT TOP 1 MaSanPham FROM dbo.tblSanPham WHERE TenSanPham = N'Quần jeans slim' ORDER BY MaSanPham);
    DECLARE @Vay INT = (SELECT TOP 1 MaSanPham FROM dbo.tblSanPham WHERE TenSanPham = N'Váy chữ A' ORDER BY MaSanPham);

    DECLARE @Trang INT = (SELECT TOP 1 MaMauSac FROM dbo.tblMauSac WHERE TenMauSac = N'Trắng');
    DECLARE @Den INT = (SELECT TOP 1 MaMauSac FROM dbo.tblMauSac WHERE TenMauSac = N'Đen');
    DECLARE @Navy INT = (SELECT TOP 1 MaMauSac FROM dbo.tblMauSac WHERE TenMauSac = N'Xanh navy');
    DECLARE @Be INT = (SELECT TOP 1 MaMauSac FROM dbo.tblMauSac WHERE TenMauSac = N'Be');

    DECLARE @SizeS INT = (SELECT TOP 1 MaKichCo FROM dbo.tblKichCo WHERE TenKichCo = N'S');
    DECLARE @SizeM INT = (SELECT TOP 1 MaKichCo FROM dbo.tblKichCo WHERE TenKichCo = N'M');
    DECLARE @SizeL INT = (SELECT TOP 1 MaKichCo FROM dbo.tblKichCo WHERE TenKichCo = N'L');
    DECLARE @SizeXL INT = (SELECT TOP 1 MaKichCo FROM dbo.tblKichCo WHERE TenKichCo = N'XL');

    IF @AoThun IS NULL OR @AoSoMi IS NULL OR @QuanJeans IS NULL OR @Vay IS NULL
       OR @Trang IS NULL OR @Den IS NULL OR @Navy IS NULL OR @Be IS NULL
       OR @SizeS IS NULL OR @SizeM IS NULL OR @SizeL IS NULL OR @SizeXL IS NULL
        THROW 50002, N'Thieu du lieu danh muc can thiet de tao bien the.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.tblBienThe WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeS)
        INSERT INTO dbo.tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoThun, @Trang, @SizeS, 199000, 90000, 0, N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblBienThe WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeM)
        INSERT INTO dbo.tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoThun, @Trang, @SizeM, 199000, 90000, 0, N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblBienThe WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeL)
        INSERT INTO dbo.tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoThun, @Trang, @SizeL, 199000, 90000, 0, N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblBienThe WHERE MaSanPham = @AoThun AND MaMauSac = @Den AND MaKichCo = @SizeM)
        INSERT INTO dbo.tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoThun, @Den, @SizeM, 199000, 90000, 0, N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblBienThe WHERE MaSanPham = @AoThun AND MaMauSac = @Den AND MaKichCo = @SizeL)
        INSERT INTO dbo.tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoThun, @Den, @SizeL, 199000, 90000, 0, N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblBienThe WHERE MaSanPham = @AoSoMi AND MaMauSac = @Navy AND MaKichCo = @SizeM)
        INSERT INTO dbo.tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoSoMi, @Navy, @SizeM, 329000, 160000, 0, N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblBienThe WHERE MaSanPham = @AoSoMi AND MaMauSac = @Navy AND MaKichCo = @SizeL)
        INSERT INTO dbo.tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@AoSoMi, @Navy, @SizeL, 329000, 160000, 0, N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblBienThe WHERE MaSanPham = @QuanJeans AND MaMauSac = @Den AND MaKichCo = @SizeM)
        INSERT INTO dbo.tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@QuanJeans, @Den, @SizeM, 459000, 230000, 0, N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblBienThe WHERE MaSanPham = @QuanJeans AND MaMauSac = @Den AND MaKichCo = @SizeL)
        INSERT INTO dbo.tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@QuanJeans, @Den, @SizeL, 459000, 230000, 0, N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblBienThe WHERE MaSanPham = @Vay AND MaMauSac = @Be AND MaKichCo = @SizeS)
        INSERT INTO dbo.tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@Vay, @Be, @SizeS, 389000, 190000, 0, N'HoatDong');

    IF NOT EXISTS (SELECT 1 FROM dbo.tblBienThe WHERE MaSanPham = @Vay AND MaMauSac = @Be AND MaKichCo = @SizeM)
        INSERT INTO dbo.tblBienThe (MaSanPham, MaMauSac, MaKichCo, GiaBan, GiaNhap, SoLuongTon, TrangThai)
        VALUES (@Vay, @Be, @SizeM, 389000, 190000, 0, N'HoatDong');

    /* =====================================================
       10. PHIEU NHAP MAU - CAP NHAT TON - LICH SU KHO
       ===================================================== */
    DECLARE @NCC INT = (SELECT TOP 1 MaNhaCungCap FROM dbo.tblNhaCungCap WHERE SDT = '0988000001');
    DECLARE @TaiKhoanKho INT = (SELECT TOP 1 MaTaiKhoan FROM dbo.tblTaiKhoan WHERE TenDangNhap = 'kho01');
    DECLARE @MaPhieuNhap INT;

    IF @NCC IS NULL OR @TaiKhoanKho IS NULL
        THROW 50003, N'Thieu nha cung cap hoac tai khoan kho mau.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.tblPhieuNhap WHERE GhiChu = N'DU LIEU MAU LUMINA - PHIEU NHAP')
    BEGIN
        INSERT INTO dbo.tblPhieuNhap (MaNhaCungCap, MaTaiKhoan, NgayNhap, TrangThai, GhiChu, TongTien)
        VALUES (@NCC, @TaiKhoanKho, '2026-01-05T09:00:00', N'DaNhapKho',
                N'DU LIEU MAU LUMINA - PHIEU NHAP', 0);

        SET @MaPhieuNhap = CONVERT(INT, SCOPE_IDENTITY());

        INSERT INTO dbo.tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 20, GiaNhap FROM dbo.tblBienThe
        WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeS;

        INSERT INTO dbo.tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 20, GiaNhap FROM dbo.tblBienThe
        WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeM;

        INSERT INTO dbo.tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 15, GiaNhap FROM dbo.tblBienThe
        WHERE MaSanPham = @AoThun AND MaMauSac = @Den AND MaKichCo = @SizeM;

        INSERT INTO dbo.tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 10, GiaNhap FROM dbo.tblBienThe
        WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeL;

        INSERT INTO dbo.tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 10, GiaNhap FROM dbo.tblBienThe
        WHERE MaSanPham = @QuanJeans AND MaMauSac = @Den AND MaKichCo = @SizeM;

        INSERT INTO dbo.tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 10, GiaNhap FROM dbo.tblBienThe
        WHERE MaSanPham = @QuanJeans AND MaMauSac = @Den AND MaKichCo = @SizeL;

        INSERT INTO dbo.tblChiTietPhieuNhap (MaPhieuNhap, MaBienThe, SoLuongNhap, DonGiaNhap)
        SELECT @MaPhieuNhap, MaBienThe, 8, GiaNhap FROM dbo.tblBienThe
        WHERE MaSanPham = @AoSoMi AND MaMauSac = @Navy AND MaKichCo = @SizeM;

        IF (SELECT COUNT(*) FROM dbo.tblChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap) <> 7
            THROW 50004, N'Phieu nhap mau khong tao du 7 dong chi tiet.', 1;

        UPDATE bt
        SET SoLuongTon = bt.SoLuongTon + ct.SoLuongNhap
        FROM dbo.tblBienThe bt
        INNER JOIN dbo.tblChiTietPhieuNhap ct ON ct.MaBienThe = bt.MaBienThe
        WHERE ct.MaPhieuNhap = @MaPhieuNhap;

        INSERT INTO dbo.tblLichSuKho
            (MaBienThe, MaTaiKhoan, LoaiGiaoDich, SoLuongThayDoi,
             SoLuongTruoc, SoLuongSau, MaChungTu, NgayGiaoDich, GhiChu)
        SELECT ct.MaBienThe, @TaiKhoanKho, N'NhapHang', ct.SoLuongNhap,
               bt.SoLuongTon - ct.SoLuongNhap, bt.SoLuongTon,
               @MaPhieuNhap, '2026-01-05T09:00:00', N'Nhap kho du lieu mau'
        FROM dbo.tblChiTietPhieuNhap ct
        INNER JOIN dbo.tblBienThe bt ON bt.MaBienThe = ct.MaBienThe
        WHERE ct.MaPhieuNhap = @MaPhieuNhap;

        UPDATE dbo.tblPhieuNhap
        SET TongTien = (SELECT SUM(ThanhTien) FROM dbo.tblChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap)
        WHERE MaPhieuNhap = @MaPhieuNhap;
    END;

    /* =====================================================
       11. HOA DON BAN MAU
       Ban 2 ao thun trang M va 1 quan jeans den M.
       ===================================================== */
    DECLARE @TaiKhoanBan INT = (SELECT TOP 1 MaTaiKhoan FROM dbo.tblTaiKhoan WHERE TenDangNhap = 'banhang01');
    DECLARE @KhachA INT = (SELECT TOP 1 MaKhachHang FROM dbo.tblKhachHang WHERE SDT = '0911000001');
    DECLARE @MaHoaDon INT;

    DECLARE @BienTheAoTrangM INT = (
        SELECT TOP 1 MaBienThe FROM dbo.tblBienThe
        WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeM);
    DECLARE @BienTheQuanDenM INT = (
        SELECT TOP 1 MaBienThe FROM dbo.tblBienThe
        WHERE MaSanPham = @QuanJeans AND MaMauSac = @Den AND MaKichCo = @SizeM);
    DECLARE @BienTheAoTrangL INT = (
        SELECT TOP 1 MaBienThe FROM dbo.tblBienThe
        WHERE MaSanPham = @AoThun AND MaMauSac = @Trang AND MaKichCo = @SizeL);

    IF @TaiKhoanBan IS NULL OR @KhachA IS NULL OR @BienTheAoTrangM IS NULL
       OR @BienTheQuanDenM IS NULL OR @BienTheAoTrangL IS NULL
        THROW 50005, N'Thieu tai khoan, khach hang hoac bien the de tao hoa don mau.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.tblHoaDon WHERE GhiChu = N'DU LIEU MAU LUMINA - HOA DON BAN')
    BEGIN
        IF (SELECT SoLuongTon FROM dbo.tblBienThe WHERE MaBienThe = @BienTheAoTrangM) < 2
           OR (SELECT SoLuongTon FROM dbo.tblBienThe WHERE MaBienThe = @BienTheQuanDenM) < 1
            THROW 50006, N'Ton kho khong du de tao hoa don ban mau.', 1;

        INSERT INTO dbo.tblHoaDon
            (MaKhachHang, MaTaiKhoan, NgayLap, NgayXacNhan, LoaiHoaDon,
             GiamGia, PhuongThucThanhToan, TongTien, TrangThai,
             DaTruKho, DaHoanKho, GhiChu)
        VALUES
            (@KhachA, @TaiKhoanBan, '2026-01-06T10:30:00', '2026-01-06T10:35:00',
             N'BanHang', 0, N'TienMat', 857000, N'DaHoanTat', 1, 0,
             N'DU LIEU MAU LUMINA - HOA DON BAN');

        SET @MaHoaDon = CONVERT(INT, SCOPE_IDENTITY());

        INSERT INTO dbo.tblChiTietBan (MaHoaDon, MaBienThe, SoLuong, DonGiaBan)
        VALUES
            (@MaHoaDon, @BienTheAoTrangM, 2, 199000),
            (@MaHoaDon, @BienTheQuanDenM, 1, 459000);

        UPDATE bt
        SET SoLuongTon = bt.SoLuongTon - ct.SoLuong
        FROM dbo.tblBienThe bt
        INNER JOIN dbo.tblChiTietBan ct ON ct.MaBienThe = bt.MaBienThe
        WHERE ct.MaHoaDon = @MaHoaDon;

        INSERT INTO dbo.tblLichSuKho
            (MaBienThe, MaTaiKhoan, LoaiGiaoDich, SoLuongThayDoi,
             SoLuongTruoc, SoLuongSau, MaChungTu, NgayGiaoDich, GhiChu)
        SELECT ct.MaBienThe, @TaiKhoanBan, N'BanHang', -ct.SoLuong,
               bt.SoLuongTon + ct.SoLuong, bt.SoLuongTon,
               @MaHoaDon, '2026-01-06T10:35:00', N'Ban hang du lieu mau'
        FROM dbo.tblChiTietBan ct
        INNER JOIN dbo.tblBienThe bt ON bt.MaBienThe = ct.MaBienThe
        WHERE ct.MaHoaDon = @MaHoaDon;
    END;

    /* =====================================================
       12. HOA DON DAT HANG MAU - CHUA TRU KHO
       ===================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.tblHoaDon WHERE GhiChu = N'DU LIEU MAU LUMINA - DON DAT HANG')
    BEGIN
        INSERT INTO dbo.tblHoaDon
            (MaKhachHang, MaTaiKhoan, NgayLap, LoaiHoaDon, GiamGia,
             TongTien, TrangThai, DaTruKho, DaHoanKho, GhiChu)
        VALUES
            ((SELECT TOP 1 MaKhachHang FROM dbo.tblKhachHang WHERE SDT = '0911000002'),
             @TaiKhoanBan, '2026-01-07T14:00:00', N'DatHang', 0,
             398000, N'ChoXacNhan', 0, 0,
             N'DU LIEU MAU LUMINA - DON DAT HANG');

        DECLARE @MaDonDat INT = CONVERT(INT, SCOPE_IDENTITY());

        INSERT INTO dbo.tblChiTietBan (MaHoaDon, MaBienThe, SoLuong, DonGiaBan)
        VALUES (@MaDonDat, @BienTheAoTrangM, 2, 199000);
    END;

    /* =====================================================
       13. DOI SIZE MAU
       Tra 1 ao thun trang M va doi sang ao thun trang L.
       ===================================================== */
    DECLARE @MaHoaDonBanMau INT = (
        SELECT TOP 1 MaHoaDon FROM dbo.tblHoaDon
        WHERE GhiChu = N'DU LIEU MAU LUMINA - HOA DON BAN');
    DECLARE @MaChiTietBanMau INT = (
        SELECT TOP 1 MaChiTietBan FROM dbo.tblChiTietBan
        WHERE MaHoaDon = @MaHoaDonBanMau AND MaBienThe = @BienTheAoTrangM);

    IF @MaHoaDonBanMau IS NOT NULL
       AND @MaChiTietBanMau IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.tblPhieuDoiTra WHERE GhiChu = N'DU LIEU MAU LUMINA - PHIEU DOI SIZE')
    BEGIN
        DECLARE @TonAoM INT = (SELECT SoLuongTon FROM dbo.tblBienThe WHERE MaBienThe = @BienTheAoTrangM);
        DECLARE @TonAoL INT = (SELECT SoLuongTon FROM dbo.tblBienThe WHERE MaBienThe = @BienTheAoTrangL);
        DECLARE @MaPhieuDoiTra INT;

        INSERT INTO dbo.tblPhieuDoiTra
            (MaHoaDon, MaTaiKhoan, NgayDoiTra, LoaiDoiTra, LyDo,
             TongTienHoan, TrangThai, GhiChu)
        VALUES
            (@MaHoaDonBanMau, @TaiKhoanBan, '2026-01-08T11:00:00',
             N'DoiHang', N'Khach doi size M sang size L', 0,
             N'DaHoanTat', N'DU LIEU MAU LUMINA - PHIEU DOI SIZE');

        SET @MaPhieuDoiTra = CONVERT(INT, SCOPE_IDENTITY());

        INSERT INTO dbo.tblChiTietDoiTra
            (MaPhieuDoiTra, MaChiTietBan, MaBienTheTra, MaBienTheDoi,
             SoLuongTra, SoLuongDoi, DonGiaHoan, DonGiaDoi)
        VALUES
            (@MaPhieuDoiTra, @MaChiTietBanMau, @BienTheAoTrangM, @BienTheAoTrangL,
             1, 1, 199000, 199000);

        IF @TonAoL < 1
            THROW 50007, N'Ton kho size L khong du de doi size mau.', 1;

        UPDATE dbo.tblBienThe SET SoLuongTon = SoLuongTon + 1
        WHERE MaBienThe = @BienTheAoTrangM;

        UPDATE dbo.tblBienThe SET SoLuongTon = SoLuongTon - 1
        WHERE MaBienThe = @BienTheAoTrangL;

        INSERT INTO dbo.tblLichSuKho
            (MaBienThe, MaTaiKhoan, LoaiGiaoDich, SoLuongThayDoi,
             SoLuongTruoc, SoLuongSau, MaChungTu, NgayGiaoDich, GhiChu)
        VALUES
            (@BienTheAoTrangM, @TaiKhoanBan, N'DoiHang', 1,
             @TonAoM, @TonAoM + 1, @MaPhieuDoiTra, '2026-01-08T11:00:00', N'Nhan lai size M khi doi hang'),
            (@BienTheAoTrangL, @TaiKhoanBan, N'DoiHang', -1,
             @TonAoL, @TonAoL - 1, @MaPhieuDoiTra, '2026-01-08T11:00:00', N'Xuat size L khi doi hang');
    END;

    COMMIT TRANSACTION;
    PRINT N'Da nap du lieu mau Lumina thanh cong.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

/* =========================================================
   14. KIEM TRA DU LIEU SAU KHI NAP
   ========================================================= */
SELECT N'Vai tro' AS NhomDuLieu, COUNT(*) AS SoLuong FROM dbo.tblVaiTro
UNION ALL SELECT N'Tai khoan', COUNT(*) FROM dbo.tblTaiKhoan
UNION ALL SELECT N'Thuong hieu', COUNT(*) FROM dbo.tblThuongHieu
UNION ALL SELECT N'San pham', COUNT(*) FROM dbo.tblSanPham
UNION ALL SELECT N'Mau sac', COUNT(*) FROM dbo.tblMauSac
UNION ALL SELECT N'Kich co', COUNT(*) FROM dbo.tblKichCo
UNION ALL SELECT N'Bien the', COUNT(*) FROM dbo.tblBienThe
UNION ALL SELECT N'Khach hang', COUNT(*) FROM dbo.tblKhachHang
UNION ALL SELECT N'Nha cung cap', COUNT(*) FROM dbo.tblNhaCungCap
UNION ALL SELECT N'Phieu nhap', COUNT(*) FROM dbo.tblPhieuNhap
UNION ALL SELECT N'Chi tiet phieu nhap', COUNT(*) FROM dbo.tblChiTietPhieuNhap
UNION ALL SELECT N'Hoa don', COUNT(*) FROM dbo.tblHoaDon
UNION ALL SELECT N'Chi tiet ban', COUNT(*) FROM dbo.tblChiTietBan
UNION ALL SELECT N'Phieu doi tra', COUNT(*) FROM dbo.tblPhieuDoiTra
UNION ALL SELECT N'Chi tiet doi tra', COUNT(*) FROM dbo.tblChiTietDoiTra
UNION ALL SELECT N'Lich su kho', COUNT(*) FROM dbo.tblLichSuKho;
GO

SELECT
    sp.TenSanPham,
    ms.TenMauSac,
    kc.TenKichCo,
    bt.GiaBan,
    bt.GiaNhap,
    bt.SoLuongTon,
    bt.TrangThai
FROM dbo.tblBienThe bt
INNER JOIN dbo.tblSanPham sp ON sp.MaSanPham = bt.MaSanPham
INNER JOIN dbo.tblMauSac ms ON ms.MaMauSac = bt.MaMauSac
INNER JOIN dbo.tblKichCo kc ON kc.MaKichCo = bt.MaKichCo
ORDER BY sp.TenSanPham, ms.TenMauSac, kc.TenKichCo;
GO

SELECT
    hd.MaHoaDon, hd.LoaiHoaDon, hd.NgayLap,
    kh.TenKhachHang, tk.HoTen AS NhanVien,
    hd.TongTien, hd.TrangThai, hd.DaTruKho
FROM dbo.tblHoaDon hd
LEFT JOIN dbo.tblKhachHang kh ON kh.MaKhachHang = hd.MaKhachHang
INNER JOIN dbo.tblTaiKhoan tk ON tk.MaTaiKhoan = hd.MaTaiKhoan
WHERE hd.GhiChu LIKE N'DU LIEU MAU LUMINA%'
ORDER BY hd.MaHoaDon;
GO

SELECT
    pn.MaPhieuNhap, ncc.TenNhaCungCap, pn.NgayNhap,
    pn.TongTien, pn.TrangThai
FROM dbo.tblPhieuNhap pn
INNER JOIN dbo.tblNhaCungCap ncc ON ncc.MaNhaCungCap = pn.MaNhaCungCap
WHERE pn.GhiChu = N'DU LIEU MAU LUMINA - PHIEU NHAP';
GO

SELECT
    pdt.MaPhieuDoiTra, pdt.LoaiDoiTra, pdt.NgayDoiTra,
    pdt.LyDo, pdt.TrangThai
FROM dbo.tblPhieuDoiTra pdt
WHERE pdt.GhiChu = N'DU LIEU MAU LUMINA - PHIEU DOI SIZE';
GO

SELECT TenDangNhap, HoTen, TrangThai
FROM dbo.tblTaiKhoan
ORDER BY MaTaiKhoan;
GO

SELECT TenNhaCungCap, SDT, TrangThai
FROM dbo.tblNhaCungCap
ORDER BY MaNhaCungCap;
GO


