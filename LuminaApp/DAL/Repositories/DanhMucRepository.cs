using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using LuminaApp.Common;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class DanhMucRepository
    {
        public const string HoatDong = "HoatDong";
        public const string Ngung = "NgungHoatDong";

        private readonly DbContextOptions<AppDbContext> _options;

        public DanhMucRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        public async Task<List<DanhMucDTO>> LietKeAsync(LoaiDanhMuc loai, string? tuKhoa)
        {
            using var db = new AppDbContext(_options);
            string k = (tuKhoa ?? "").Trim();
            List<DanhMucDTO> ds;
            switch (loai)
            {
                case LoaiDanhMuc.ThuongHieu:
                    ds = await db.TblThuongHieus.Select(t => new DanhMucDTO
                    {
                        Ma = t.MaThuongHieu, Ten = t.TenThuongHieu, HoatDong = !t.TrangThai.StartsWith("Ng"),
                        SoSanPham = db.TblSanPhams.Count(s => s.MaThuongHieu == t.MaThuongHieu),
                        MaNhaCungCap = t.MaNhaCungCap, TenNhaCungCap = t.MaNhaCungCapNavigation != null ? t.MaNhaCungCapNavigation.TenNhaCungCap : ""
                    }).ToListAsync();
                    break;
                case LoaiDanhMuc.MauSac:
                    ds = await db.TblMauSacs.Select(m => new DanhMucDTO
                    {
                        Ma = m.MaMauSac, Ten = m.TenMauSac, HoatDong = !m.TrangThai.StartsWith("Ng"),
                        SoSanPham = db.TblBienThes.Where(b => b.MaMauSac == m.MaMauSac).Select(b => b.MaSanPham).Distinct().Count()
                    }).ToListAsync();
                    break;
                default:
                    ds = await db.TblKichCos.Select(c => new DanhMucDTO
                    {
                        Ma = c.MaKichCo, Ten = c.TenKichCo, HoatDong = !c.TrangThai.StartsWith("Ng"),
                        SoSanPham = db.TblBienThes.Where(b => b.MaKichCo == c.MaKichCo).Select(b => b.MaSanPham).Distinct().Count()
                    }).ToListAsync();
                    break;
            }
            if (k.Length > 0)
                ds = ds.Where(x => VanBan.Khop(x.Ten, k)
                                   || VanBan.Khop(MaHienThi(loai, x.Ma), k)).ToList();
            return ds.OrderBy(x => x.Ma).ToList();
        }

        public async Task<List<LuaChonDTO>> LayNhaCungCapAsync()
        {
            using var db = new AppDbContext(_options);
            return await db.TblNhaCungCaps.Where(n => !n.TrangThai.StartsWith("Ng")).OrderBy(n => n.TenNhaCungCap)
                .Select(n => new LuaChonDTO { Ma = n.MaNhaCungCap, Ten = n.TenNhaCungCap }).ToListAsync();
        }

        public static string MaHienThi(LoaiDanhMuc loai, int ma) =>
            (loai == LoaiDanhMuc.ThuongHieu ? "TH-" : loai == LoaiDanhMuc.MauSac ? "MS-" : "KC-") + ma.ToString("D3");

        public async Task<bool> TrungTenAsync(LoaiDanhMuc loai, string ten, int? boQuaMa)
        {
            using var db = new AppDbContext(_options);
            return loai switch
            {
                LoaiDanhMuc.ThuongHieu => await db.TblThuongHieus.AnyAsync(x => x.TenThuongHieu == ten && x.MaThuongHieu != boQuaMa),
                LoaiDanhMuc.MauSac => await db.TblMauSacs.AnyAsync(x => x.TenMauSac == ten && x.MaMauSac != boQuaMa),
                _ => await db.TblKichCos.AnyAsync(x => x.TenKichCo == ten && x.MaKichCo != boQuaMa)
            };
        }

        public async Task ThemAsync(LoaiDanhMuc loai, string ten, int? maNcc = null)
        {
            using var db = new AppDbContext(_options);
            switch (loai)
            {
                case LoaiDanhMuc.ThuongHieu: db.TblThuongHieus.Add(new TblThuongHieu { TenThuongHieu = ten, MaNhaCungCap = maNcc, TrangThai = HoatDong }); break;
                case LoaiDanhMuc.MauSac: db.TblMauSacs.Add(new TblMauSac { TenMauSac = ten, TrangThai = HoatDong }); break;
                default: db.TblKichCos.Add(new TblKichCo { TenKichCo = ten, TrangThai = HoatDong }); break;
            }
            await db.SaveChangesAsync();
        }

        public async Task SuaAsync(LoaiDanhMuc loai, int ma, string ten, int? maNcc = null)
        {
            using var db = new AppDbContext(_options);
            switch (loai)
            {
                case LoaiDanhMuc.ThuongHieu:
                    var th = await db.TblThuongHieus.FindAsync(ma) ?? throw new InvalidOperationException("Không tìm thấy thương hiệu.");
                    th.TenThuongHieu = ten; th.MaNhaCungCap = maNcc; break;
                case LoaiDanhMuc.MauSac: (await db.TblMauSacs.FindAsync(ma) ?? throw new InvalidOperationException("Không tìm thấy màu sắc.")).TenMauSac = ten; break;
                default: (await db.TblKichCos.FindAsync(ma) ?? throw new InvalidOperationException("Không tìm thấy kích cỡ.")).TenKichCo = ten; break;
            }
            await db.SaveChangesAsync();
        }

        // Thương hiệu, kích cỡ: đổi trạng thái. Màu sắc (không có cột trạng thái): xóa nếu chưa dùng.
        public async Task DoiTrangThaiAsync(LoaiDanhMuc loai, int ma, bool hoatDong)
        {
            using var db = new AppDbContext(_options);
            string tt = hoatDong ? HoatDong : Ngung;
            switch (loai)
            {
                case LoaiDanhMuc.ThuongHieu:
                    (await db.TblThuongHieus.FindAsync(ma) ?? throw new InvalidOperationException("Không tìm thấy thương hiệu.")).TrangThai = tt;
                    break;
                case LoaiDanhMuc.KichCo:
                    (await db.TblKichCos.FindAsync(ma) ?? throw new InvalidOperationException("Không tìm thấy kích cỡ.")).TrangThai = tt;
                    break;
                default:
                    (await db.TblMauSacs.FindAsync(ma) ?? throw new InvalidOperationException("Không tìm thấy màu sắc.")).TrangThai = tt;
                    break;
            }
            await db.SaveChangesAsync();
        }
    }
}
