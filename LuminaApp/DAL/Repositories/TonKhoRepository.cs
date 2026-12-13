using LuminaApp.DTO;
using LuminaApp.Common;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class TonKhoRepository
    {
        public const int DinhMucTon = TongQuanRepository.DinhMucTon;

        private readonly DbContextOptions<AppDbContext> _options;

        public TonKhoRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        public async Task<TonKhoTongDTO> TongHopAsync()
        {
            using var db = new AppDbContext(_options);
            var bt = db.TblBienThes.Where(b => !b.TrangThai.StartsWith("Ng"));
            return new TonKhoTongDTO
            {
                SoSanPham = await db.TblSanPhams.CountAsync(s => !s.TrangThai.StartsWith("Ng")),
                TongTon = await bt.SumAsync(b => (int?)b.SoLuongTon) ?? 0,
                BienTheSapHet = await bt.CountAsync(b => b.SoLuongTon > 0 && b.SoLuongTon <= DinhMucTon),
                BienTheHetHang = await bt.CountAsync(b => b.SoLuongTon <= 0)
            };
        }

        public async Task<LocTonKhoDTO> LayBoLocAsync()
        {
            using var db = new AppDbContext(_options);
            var r = new LocTonKhoDTO();
            r.ThuongHieu = (await db.TblThuongHieus.OrderBy(x => x.TenThuongHieu).Select(x => new { x.MaThuongHieu, x.TenThuongHieu }).ToListAsync())
                .Select(x => (x.MaThuongHieu, x.TenThuongHieu)).ToList();
            r.MauSac = (await db.TblMauSacs.OrderBy(x => x.TenMauSac).Select(x => new { x.MaMauSac, x.TenMauSac }).ToListAsync())
                .Select(x => (x.MaMauSac, x.TenMauSac)).ToList();
            r.KichCo = (await db.TblKichCos.OrderBy(x => x.MaKichCo).Select(x => new { x.MaKichCo, x.TenKichCo }).ToListAsync())
                .Select(x => (x.MaKichCo, x.TenKichCo)).ToList();
            return r;
        }

        // trangThai: 0 = hết hàng, 1 = sắp hết, 2 = đủ hàng
        public async Task<List<DongTonKhoDTO>> TimAsync(string? tuKhoa, int? maThuongHieu, int? maMau, int? maCo, int? trangThai = null)
        {
            using var db = new AppDbContext(_options);
            var q = db.TblBienThes.Where(b => !b.TrangThai.StartsWith("Ng"));
            string k = (tuKhoa ?? "").Trim();
            if (k.Length > 0)
            {
                string chuSo = new string(k.Where(char.IsDigit).ToArray());
                int ma = chuSo.Length > 0 && chuSo.Length < 9 ? int.Parse(chuSo) : -1;
                var ids = (await db.TblSanPhams.Select(s => new { s.MaSanPham, s.TenSanPham }).ToListAsync()).Where(s => VanBan.Khop(s.TenSanPham, k)).Select(s => s.MaSanPham).ToList();
                q = q.Where(b => ids.Contains(b.MaSanPham) || b.MaSanPham == ma);
            }
            if (maThuongHieu != null) q = q.Where(b => b.MaSanPhamNavigation.MaThuongHieu == maThuongHieu);
            if (maMau != null) q = q.Where(b => b.MaMauSac == maMau);
            if (maCo != null) q = q.Where(b => b.MaKichCo == maCo);
            if (trangThai == 0) q = q.Where(b => b.SoLuongTon <= 0);
            else if (trangThai == 1) q = q.Where(b => b.SoLuongTon > 0 && b.SoLuongTon <= DinhMucTon);
            else if (trangThai == 2) q = q.Where(b => b.SoLuongTon > DinhMucTon);

            return await q.OrderBy(b => b.MaSanPham).ThenBy(b => b.MaMauSac).ThenBy(b => b.MaKichCo).Take(1000)
                .Select(b => new DongTonKhoDTO
                {
                    MaBienThe = b.MaBienThe,
                    MaSanPham = b.MaSanPham,
                    TenSanPham = b.MaSanPhamNavigation.TenSanPham,
                    MauSac = b.MaMauSacNavigation.TenMauSac,
                    KichCo = b.MaKichCoNavigation.TenKichCo,
                    SoLuongTon = b.SoLuongTon
                }).ToListAsync();
        }

        // Kiểm kê: đặt tồn bằng số đếm thực tế; chênh lệch được ghi vào lịch sử kho (loại DieuChinh) trong 1 Transaction
        public async Task<int> KiemKeAsync(int maBienThe, int soThucTe, int maTaiKhoan, string? ghiChu)
        {
            using var db = new AppDbContext(_options);
            int chenh = 0;
            await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                db.ChangeTracker.Clear();
                using var tx = await db.Database.BeginTransactionAsync();
                var ds = await db.Database.SqlQuery<int>(
                    $"SELECT SoLuongTon AS Value FROM dbo.tblBienThe WITH (UPDLOCK, ROWLOCK) WHERE MaBienThe = {maBienThe}").ToListAsync();
                if (ds.Count == 0) throw new InvalidOperationException("Không tìm thấy biến thể.");
                chenh = soThucTe - ds[0];
                if (chenh != 0)
                    await LichSuKhoRepository.GhiAsync(db, maBienThe, maTaiKhoan, "DieuChinh", chenh, 0, null,
                        "Kiểm kê: hệ thống " + ds[0] + ", thực tế " + soThucTe + (string.IsNullOrWhiteSpace(ghiChu) ? "" : " - " + ghiChu));
                await tx.CommitAsync();
            });
            return chenh;
        }

        public async Task<List<LichSuTonDTO>> LichSuAsync(int maBienThe)
        {
            using var db = new AppDbContext(_options);
            return await db.TblLichSuKhos.Where(l => l.MaBienThe == maBienThe)
                .OrderByDescending(l => l.NgayGiaoDich).ThenByDescending(l => l.MaLichSuKho).Take(50)
                .Select(l => new LichSuTonDTO
                {
                    Ngay = l.NgayGiaoDich, LoaiGiaoDich = l.LoaiGiaoDich, MaChungTu = l.MaChungTu,
                    SoLuongThayDoi = l.SoLuongThayDoi, SoLuongSau = l.SoLuongSau
                }).ToListAsync();
        }
    }
}
