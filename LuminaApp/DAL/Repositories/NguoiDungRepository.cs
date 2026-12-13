using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using LuminaApp.Common;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    // Quản lý tài khoản & vai trò (màn hình Người dùng). Mỗi thao tác dùng DbContext riêng.
    public class NguoiDungRepository
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public NguoiDungRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        private AppDbContext Tao() => new AppDbContext(_options);

        private static TaiKhoanDTO ToDto(TblTaiKhoan t) => new TaiKhoanDTO
        {
            MaTaiKhoan = t.MaTaiKhoan,
            MaVaiTro = t.MaVaiTro,
            TenVaiTro = t.MaVaiTroNavigation?.TenVaiTro ?? "",
            TenDangNhap = t.TenDangNhap,
            HoTen = t.HoTen,
            Email = t.Email,
            Sdt = t.Sdt,
            TrangThai = t.TrangThai
        };

        public async Task<List<VaiTroDTO>> GetVaiTroAsync()
        {
            using var db = Tao();
            return await db.TblVaiTros.AsNoTracking().OrderBy(v => v.MaVaiTro)
                .Select(v => new VaiTroDTO { MaVaiTro = v.MaVaiTro, TenVaiTro = v.TenVaiTro }).ToListAsync();
        }

        public async Task<List<TaiKhoanDTO>> TimKiemAsync(string? tuKhoa, int? maVaiTro, string? trangThai)
        {
            using var db = Tao();
            var q = db.TblTaiKhoans.AsNoTracking().Include(t => t.MaVaiTroNavigation).AsQueryable();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string k = tuKhoa.Trim();
                var ids = (await db.TblTaiKhoans.Select(t => new { t.MaTaiKhoan, t.TenDangNhap, t.HoTen, t.Email, t.Sdt }).ToListAsync())
                    .Where(t => VanBan.Khop(t.TenDangNhap, k) || VanBan.Khop(t.HoTen, k) || VanBan.Khop(t.Email, k) || VanBan.Khop(t.Sdt, k)).Select(t => t.MaTaiKhoan).ToList();
                q = q.Where(t => ids.Contains(t.MaTaiKhoan));
            }
            if (maVaiTro.HasValue) q = q.Where(t => t.MaVaiTro == maVaiTro.Value);
            if (!string.IsNullOrEmpty(trangThai)) q = q.Where(t => t.TrangThai == trangThai);
            var ds = await q.OrderBy(t => t.MaTaiKhoan).ToListAsync();
            return ds.Select(ToDto).ToList();
        }

        public async Task<TaiKhoanDTO?> GetByIdAsync(int id)
        {
            using var db = Tao();
            var t = await db.TblTaiKhoans.AsNoTracking().Include(x => x.MaVaiTroNavigation)
                .FirstOrDefaultAsync(x => x.MaTaiKhoan == id);
            return t == null ? null : ToDto(t);
        }

        public async Task<string?> GetMatKhauAsync(int id)
        {
            using var db = Tao();
            return await db.TblTaiKhoans.Where(x => x.MaTaiKhoan == id).Select(x => x.MatKhau).FirstOrDefaultAsync();
        }

        public async Task<bool> TenDangNhapTonTaiAsync(string ten, int? boQua = null)
        {
            using var db = Tao();
            return await db.TblTaiKhoans.AnyAsync(t => t.TenDangNhap == ten && t.MaTaiKhoan != boQua);
        }

        public async Task<bool> EmailTonTaiAsync(string email, int? boQua = null)
        {
            using var db = Tao();
            return await db.TblTaiKhoans.AnyAsync(t => t.Email == email && t.MaTaiKhoan != boQua);
        }

        public async Task<int> ThemAsync(TaiKhoanDTO u, string matKhauDaBam)
        {
            using var db = Tao();
            var t = new TblTaiKhoan
            {
                MaVaiTro = u.MaVaiTro, TenDangNhap = u.TenDangNhap, MatKhau = matKhauDaBam, HoTen = u.HoTen,
                Email = u.Email, Sdt = u.Sdt, TrangThai = u.TrangThai
            };
            db.TblTaiKhoans.Add(t);
            await db.SaveChangesAsync();
            return t.MaTaiKhoan;
        }

        public async Task SuaAsync(TaiKhoanDTO u)
        {
            using var db = Tao();
            var t = await db.TblTaiKhoans.FindAsync(u.MaTaiKhoan)
                ?? throw new InvalidOperationException("Không tìm thấy tài khoản.");
            t.MaVaiTro = u.MaVaiTro; t.HoTen = u.HoTen; t.Email = u.Email; t.Sdt = u.Sdt;
            await db.SaveChangesAsync();
        }

        public async Task DatMatKhauAsync(int id, string matKhauDaBam)
        {
            using var db = Tao();
            var t = await db.TblTaiKhoans.FindAsync(id) ?? throw new InvalidOperationException("Không tìm thấy tài khoản.");
            t.MatKhau = matKhauDaBam;
            await db.SaveChangesAsync();
        }

        public async Task DatTrangThaiAsync(int id, string trangThai)
        {
            using var db = Tao();
            var t = await db.TblTaiKhoans.FindAsync(id) ?? throw new InvalidOperationException("Không tìm thấy tài khoản.");
            t.TrangThai = trangThai;
            await db.SaveChangesAsync();
        }

        public async Task<int> DemAdminHoatDongAsync(int? boQua = null)
        {
            using var db = Tao();
            return await db.TblTaiKhoans.CountAsync(t => t.MaVaiTroNavigation.TenVaiTro == "Admin"
                && t.TrangThai == "Đang hoạt động" && t.MaTaiKhoan != boQua);
        }

        // Tài khoản đã phát sinh chứng từ thì không xóa cứng (BR04)
        public async Task<bool> DaPhatSinhGiaoDichAsync(int id)
        {
            using var db = Tao();
            return await db.TblHoaDons.AnyAsync(x => x.MaTaiKhoan == id)
                || await db.TblPhieuNhaps.AnyAsync(x => x.MaTaiKhoan == id)
                || await db.TblPhieuDoiTras.AnyAsync(x => x.MaTaiKhoan == id)
                || await db.TblLichSuKhos.AnyAsync(x => x.MaTaiKhoan == id);
        }

        public async Task XoaAsync(int id)
        {
            using var db = Tao();
            var t = await db.TblTaiKhoans.FindAsync(id);
            if (t == null) return;
            db.TblTaiKhoans.Remove(t);
            await db.SaveChangesAsync();
        }
    }
}
