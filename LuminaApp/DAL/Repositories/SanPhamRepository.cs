using System;
using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using LuminaApp.Common;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class SanPhamRepository
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public SanPhamRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // trangThai: null = tất cả, true = đang bán, false = ngừng bán
        public async Task<List<SanPhamQLDTO>> TimAsync(string? tuKhoa, int? maThuongHieu, bool? dangBan)
        {
            using var db = new AppDbContext(_options);
            var q = db.TblSanPhams.AsQueryable();
            string k = (tuKhoa ?? "").Trim();
            if (k.Length > 0)
            {
                string chuSo = new string(k.Where(char.IsDigit).ToArray());
                int ma = chuSo.Length > 0 && chuSo.Length < 9 ? int.Parse(chuSo) : -1;
                var ids = (await db.TblSanPhams.Select(s => new { s.MaSanPham, s.TenSanPham }).ToListAsync()).Where(s => VanBan.Khop(s.TenSanPham, k)).Select(s => s.MaSanPham).ToList();
                q = q.Where(s => ids.Contains(s.MaSanPham) || s.MaSanPham == ma);
            }
            if (maThuongHieu != null) q = q.Where(s => s.MaThuongHieu == maThuongHieu);
            if (dangBan == true) q = q.Where(s => !s.TrangThai.StartsWith("Ng"));
            if (dangBan == false) q = q.Where(s => s.TrangThai.StartsWith("Ng"));

            return await q.OrderBy(s => s.MaSanPham).Take(1000).Select(s => new SanPhamQLDTO
            {
                MaSanPham = s.MaSanPham, TenSanPham = s.TenSanPham, MaThuongHieu = s.MaThuongHieu,
                TenThuongHieu = s.MaThuongHieuNavigation.TenThuongHieu,
                GiaBan = s.TblBienThes.Min(b => (decimal?)b.GiaBan),
                DangBan = !s.TrangThai.StartsWith("Ng"),
                SoBienThe = s.TblBienThes.Count()
            }).ToListAsync();
        }

        public async Task<List<LuaChonDTO>> LayThuongHieuAsync(bool chiHoatDong)
        {
            using var db = new AppDbContext(_options);
            var q = db.TblThuongHieus.AsQueryable();
            if (chiHoatDong) q = q.Where(t => !t.TrangThai.StartsWith("Ng"));
            return await q.OrderBy(t => t.TenThuongHieu).Select(t => new LuaChonDTO { Ma = t.MaThuongHieu, Ten = t.TenThuongHieu }).ToListAsync();
        }

        public async Task<List<LuaChonDTO>> LayMauAsync()
        {
            using var db = new AppDbContext(_options);
            return await db.TblMauSacs.Where(m => !m.TrangThai.StartsWith("Ng")).OrderBy(m => m.TenMauSac).Select(m => new LuaChonDTO { Ma = m.MaMauSac, Ten = m.TenMauSac }).ToListAsync();
        }

        public async Task<List<LuaChonDTO>> LayCoAsync()
        {
            using var db = new AppDbContext(_options);
            return await db.TblKichCos.Where(c => !c.TrangThai.StartsWith("Ng")).OrderBy(c => c.MaKichCo)
                .Select(c => new LuaChonDTO { Ma = c.MaKichCo, Ten = c.TenKichCo }).ToListAsync();
        }

        public async Task<List<BienTheQLDTO>> LayBienTheAsync(int maSanPham)
        {
            using var db = new AppDbContext(_options);
            return await db.TblBienThes.Where(b => b.MaSanPham == maSanPham)
                .OrderBy(b => b.MaMauSac).ThenBy(b => b.MaKichCo)
                .Select(b => new BienTheQLDTO
                {
                    MaBienThe = b.MaBienThe, MauSac = b.MaMauSacNavigation.TenMauSac,
                    KichCo = b.MaKichCoNavigation.TenKichCo, SoLuongTon = b.SoLuongTon,
                    MaMauSac = b.MaMauSac, MaKichCo = b.MaKichCo, GiaBan = b.GiaBan, GiaNhap = b.GiaNhap
                }).ToListAsync();
        }

        public async Task<int> ThemAsync(string ten, int maThuongHieu)
        {
            using var db = new AppDbContext(_options);
            var s = new TblSanPham { TenSanPham = ten, MaThuongHieu = maThuongHieu, TrangThai = "HoatDong" };
            db.TblSanPhams.Add(s);
            await db.SaveChangesAsync();
            return s.MaSanPham;
        }

        // gia > 0: áp giá bán mới cho mọi biến thể của sản phẩm
        public async Task SuaAsync(int ma, string ten, int maThuongHieu, decimal? gia)
        {
            using var db = new AppDbContext(_options);
            var s = await db.TblSanPhams.FindAsync(ma) ?? throw new InvalidOperationException("Không tìm thấy sản phẩm.");
            s.TenSanPham = ten; s.MaThuongHieu = maThuongHieu;
            if (gia != null)
            {
                var cacBt = await db.TblBienThes.Where(b => b.MaSanPham == ma).ToListAsync();
                if (cacBt.Any(b => b.GiaNhap > gia.Value)) throw new InvalidOperationException("Giá bán không được thấp hơn giá nhập của biến thể (giá nhập cao nhất: " + cacBt.Max(b => b.GiaNhap).ToString("N0") + " ₫).");
                foreach (var b in cacBt) b.GiaBan = gia.Value;
            }
            await db.SaveChangesAsync();
        }

        public async Task<int> LayMaTiepTheoAsync()
        {
            using var db = new AppDbContext(_options);
            var cn = db.Database.GetDbConnection();
            await cn.OpenAsync();
            try
            {
                using var cmd = cn.CreateCommand();
                cmd.CommandText = "SELECT CAST(IDENT_CURRENT('dbo.tblSanPham') + IDENT_INCR('dbo.tblSanPham') AS int)";
                return Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
            finally { await cn.CloseAsync(); }
        }

        public async Task DoiTrangThaiAsync(int ma, bool dangBan)
        {
            using var db = new AppDbContext(_options);
            var s = await db.TblSanPhams.FindAsync(ma) ?? throw new InvalidOperationException("Không tìm thấy sản phẩm.");
            s.TrangThai = dangBan ? "HoatDong" : "NgungHoatDong";
            await db.SaveChangesAsync();
        }

        // Xóa hẳn sản phẩm + biến thể; chặn nếu đã phát sinh giao dịch (bán, đổi trả, nhập kho)
        public async Task XoaAsync(int ma)
        {
            using var db = new AppDbContext(_options);
            var s = await db.TblSanPhams.Include(x => x.TblBienThes).FirstOrDefaultAsync(x => x.MaSanPham == ma) ?? throw new InvalidOperationException("Không tìm thấy sản phẩm.");
            var ids = s.TblBienThes.Select(b => b.MaBienThe).ToList();
            bool coGiaoDich = await db.TblChiTietBans.AnyAsync(c => ids.Contains(c.MaBienThe))
                || await db.TblChiTietPhieuNhaps.AnyAsync(c => ids.Contains(c.MaBienThe))
                || await db.TblChiTietDoiTras.AnyAsync(c => ids.Contains(c.MaBienTheTra) || (c.MaBienTheDoi != null && ids.Contains(c.MaBienTheDoi.Value)));
            if (coGiaoDich) throw new InvalidOperationException("Sản phẩm \"" + s.TenSanPham + "\" đã có giao dịch (bán/nhập/đổi trả) nên không thể xóa. Hãy dùng Ngừng bán.");
            db.TblBienThes.RemoveRange(s.TblBienThes);
            db.TblSanPhams.Remove(s);
            await db.SaveChangesAsync();
        }

        // Tạo hàng loạt các biến thể (cặp màu, cỡ) đã chọn trong 1 transaction; cặp đã có thì bỏ qua
        public async Task<(int them, int boQua)> ThemNhieuBienTheAsync(int maSanPham, IReadOnlyList<(int maMau, int maCo)> cacCap, decimal giaBan, decimal giaNhap)
        {
            using var db = new AppDbContext(_options);
            int them = 0, boQua = 0;
            await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                db.ChangeTracker.Clear(); them = 0; boQua = 0;
                using var tx = await db.Database.BeginTransactionAsync();
                var daCo = await db.TblBienThes.Where(b => b.MaSanPham == maSanPham).Select(b => new { b.MaMauSac, b.MaKichCo }).ToListAsync();
                foreach (var (m, c) in cacCap.Distinct())
                {
                    if (daCo.Any(x => x.MaMauSac == m && x.MaKichCo == c)) { boQua++; continue; }
                    db.TblBienThes.Add(new TblBienThe { MaSanPham = maSanPham, MaMauSac = m, MaKichCo = c, GiaBan = giaBan, GiaNhap = giaNhap, SoLuongTon = 0, TrangThai = "HoatDong" });
                    them++;
                }
                await db.SaveChangesAsync();
                await tx.CommitAsync();
            });
            return (them, boQua);
        }

        // Sửa giá bán + giá nhập của một biến thể (không đụng tồn kho)
        public async Task SuaGiaBienTheAsync(int maBienThe, decimal giaBan, decimal giaNhap)
        {
            using var db = new AppDbContext(_options);
            var b = await db.TblBienThes.FindAsync(maBienThe) ?? throw new InvalidOperationException("Không tìm thấy biến thể.");
            b.GiaBan = giaBan; b.GiaNhap = giaNhap;
            await db.SaveChangesAsync();
        }

        public async Task ThemBienTheAsync(int maSanPham, int maMau, int maCo, decimal giaBan, decimal giaNhap)
        {
            using var db = new AppDbContext(_options);
            if (await db.TblBienThes.AnyAsync(b => b.MaSanPham == maSanPham && b.MaMauSac == maMau && b.MaKichCo == maCo))
                throw new InvalidOperationException("Biến thể màu/cỡ này đã có.");
            db.TblBienThes.Add(new TblBienThe
            {
                MaSanPham = maSanPham, MaMauSac = maMau, MaKichCo = maCo,
                GiaBan = giaBan, GiaNhap = giaNhap, SoLuongTon = 0, TrangThai = "HoatDong"
            });
            await db.SaveChangesAsync();
        }
    }
}
