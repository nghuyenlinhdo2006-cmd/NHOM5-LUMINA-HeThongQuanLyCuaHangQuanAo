using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class NhapKhoRepository
    {
        private readonly DbContextOptions<AppDbContext> _options;
        public NhapKhoRepository(DbContextOptions<AppDbContext> options) { _options = options; }

        public async Task<List<NccNhapDTO>> LayNhaCungCapAsync()
        {
            using var db = new AppDbContext(_options);
            return await db.TblNhaCungCaps.Where(n => !n.TrangThai.StartsWith("Ng")).OrderBy(n => n.TenNhaCungCap)
                .Select(n => new NccNhapDTO { Ma = n.MaNhaCungCap, Ten = n.TenNhaCungCap, Sdt = n.Sdt, Email = n.Email, DiaChi = n.DiaChi }).ToListAsync();
        }

        public async Task<List<LuaChonDTO>> LaySanPhamAsync(int? maNcc = null)
        {
            using var db = new AppDbContext(_options);
            return await db.TblSanPhams
                .Where(s => !s.TrangThai.StartsWith("Ng") && s.TblBienThes.Any(b => !b.TrangThai.StartsWith("Ng"))
                    && (maNcc == null || s.MaThuongHieuNavigation.MaNhaCungCap == null || s.MaThuongHieuNavigation.MaNhaCungCap == maNcc))
                .OrderBy(s => s.TenSanPham).Select(s => new LuaChonDTO { Ma = s.MaSanPham, Ten = s.TenSanPham }).ToListAsync();
        }

        public async Task<List<BienTheNhapDTO>> LayBienTheAsync(int maSanPham)
        {
            using var db = new AppDbContext(_options);
            return await db.TblBienThes.Where(b => b.MaSanPham == maSanPham && !b.TrangThai.StartsWith("Ng"))
                .OrderBy(b => b.MaMauSac).ThenBy(b => b.MaKichCo)
                .Select(b => new BienTheNhapDTO
                {
                    MaBienThe = b.MaBienThe, GiaNhap = b.GiaNhap, SoLuongTon = b.SoLuongTon,
                    MauSac = b.MaMauSacNavigation.TenMauSac, KichCo = b.MaKichCoNavigation.TenKichCo
                }).ToListAsync();
        }

        public async Task<int> MaDuKienAsync()
        {
            using var db = new AppDbContext(_options);
            return (await db.TblPhieuNhaps.MaxAsync(p => (int?)p.MaPhieuNhap) ?? 0) + 1;
        }

        public async Task<List<PhieuNhapDTO>> LayDanhSachAsync()
        {
            using var db = new AppDbContext(_options);
            return await db.TblPhieuNhaps.OrderByDescending(p => p.NgayNhap).ThenByDescending(p => p.MaPhieuNhap)
                .Select(p => new PhieuNhapDTO
                {
                    MaPhieuNhap = p.MaPhieuNhap, NhaCungCap = p.MaNhaCungCapNavigation.TenNhaCungCap, NgayNhap = p.NgayNhap,
                    TongTien = p.TongTien, TrangThai = p.TrangThai, SoDong = p.TblChiTietPhieuNhaps.Count
                }).ToListAsync();
        }

        // Tạo phiếu. xacNhan = true: nhập kho ngay (cộng tồn + lịch sử kho); false: lưu nháp (ChoXacNhan).
        public async Task<int> LuuAsync(int maTaiKhoan, int maNcc, DateTime ngay, List<DongNhapDTO> dong, bool xacNhan, string? ghiChu = null)
        {
            using var db = new AppDbContext(_options);
            var strategy = db.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                db.ChangeTracker.Clear();
                using var tx = await db.Database.BeginTransactionAsync();
                var ncc = await db.TblNhaCungCaps.FirstOrDefaultAsync(n => n.MaNhaCungCap == maNcc)
                    ?? throw new InvalidOperationException("Không tìm thấy nhà cung cấp.");
                if (ncc.TrangThai.StartsWith("Ng")) throw new InvalidOperationException("Nhà cung cấp này đã ngừng hoạt động.");
                var maBts = dong.Select(d => d.MaBienThe).Distinct().ToList();
                var saiNcc = await db.TblBienThes.Where(b => maBts.Contains(b.MaBienThe) && b.MaSanPhamNavigation.MaThuongHieuNavigation.MaNhaCungCap != null && b.MaSanPhamNavigation.MaThuongHieuNavigation.MaNhaCungCap != maNcc)
                    .Select(b => b.MaSanPhamNavigation.TenSanPham).FirstOrDefaultAsync();
                if (saiNcc != null) throw new InvalidOperationException("Sản phẩm \"" + saiNcc + "\" thuộc thương hiệu của nhà cung cấp khác, không nhập từ " + ncc.TenNhaCungCap + " được.");

                var phieu = new TblPhieuNhap
                {
                    MaNhaCungCap = maNcc, MaTaiKhoan = maTaiKhoan, NgayNhap = ngay,
                    TrangThai = "ChoXacNhan", TongTien = dong.Sum(d => d.ThanhTien), GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim()
                };
                foreach (var d in dong)
                    phieu.TblChiTietPhieuNhaps.Add(new TblChiTietPhieuNhap { MaBienThe = d.MaBienThe, SoLuongNhap = d.SoLuong, DonGiaNhap = d.DonGia });
                db.TblPhieuNhaps.Add(phieu);
                await db.SaveChangesAsync();
                if (xacNhan) await NhapKhoAsync(db, phieu, maTaiKhoan);
                await tx.CommitAsync();
                return phieu.MaPhieuNhap;
            });
        }

        public async Task XacNhanPhieuAsync(int maTaiKhoan, int maPhieu)
        {
            using var db = new AppDbContext(_options);
            var strategy = db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                db.ChangeTracker.Clear();
                using var tx = await db.Database.BeginTransactionAsync();
                var phieu = await db.TblPhieuNhaps.FirstOrDefaultAsync(p => p.MaPhieuNhap == maPhieu)
                    ?? throw new InvalidOperationException("Không tìm thấy phiếu nhập.");
                if (phieu.TrangThai != "ChoXacNhan") throw new InvalidOperationException("Chỉ phiếu đang chờ xác nhận mới nhập kho được.");
                await NhapKhoAsync(db, phieu, maTaiKhoan);
                await tx.CommitAsync();
            });
        }

        // Cộng tồn, cập nhật giá nhập gần nhất, ghi lịch sử kho, đổi trạng thái phiếu (trong giao dịch của caller)
        private static async Task NhapKhoAsync(AppDbContext db, TblPhieuNhap phieu, int maTaiKhoan)
        {
            var ct = await db.TblChiTietPhieuNhaps.Where(c => c.MaPhieuNhap == phieu.MaPhieuNhap).ToListAsync();
            foreach (var c in ct)
            {
                var bt = await db.TblBienThes.FirstAsync(b => b.MaBienThe == c.MaBienThe);
                await LichSuKhoRepository.GhiAsync(db, bt.MaBienThe, maTaiKhoan, "NhapHang", c.SoLuongNhap, bt.SoLuongTon, phieu.MaPhieuNhap, "Nhập kho theo phiếu nhập");
                bt.GiaNhap = c.DonGiaNhap;
            }
            phieu.TrangThai = "DaNhapKho";
            await db.SaveChangesAsync();
        }
    }
}
