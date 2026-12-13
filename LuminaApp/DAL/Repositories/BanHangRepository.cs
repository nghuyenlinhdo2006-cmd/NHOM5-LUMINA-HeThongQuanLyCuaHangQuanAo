using System.Text.RegularExpressions;
using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using LuminaApp.Common;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    // Truy vấn và lưu đơn bán tại quầy (không sửa AppDbContext/Entities)
    public class BanHangRepository
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public BanHangRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Tìm sản phẩm còn kinh doanh theo tên hoặc mã (SP-014 / 14)
        public async Task<List<SanPhamBanDTO>> TimSanPhamAsync(string? tuKhoa)
        {
            using var db = new AppDbContext(_options);
            var q = db.TblSanPhams.Where(s => !s.TrangThai.StartsWith("Ng")
                && s.TblBienThes.Any(b => !b.TrangThai.StartsWith("Ng") && b.SoLuongTon > 0));

            string k = (tuKhoa ?? "").Trim();
            if (k.Length > 0)
            {
                string chuSo = Regex.Replace(k, @"\D", "");
                int ma = chuSo.Length > 0 && chuSo.Length < 9 ? int.Parse(chuSo) : -1;
                var ids = (await db.TblSanPhams.Select(s => new { s.MaSanPham, s.TenSanPham }).ToListAsync()).Where(s => VanBan.Khop(s.TenSanPham, k)).Select(s => s.MaSanPham).ToList();
                q = q.Where(s => ids.Contains(s.MaSanPham) || s.MaSanPham == ma);
            }

            return await q.OrderBy(s => s.MaSanPham)
                .Select(s => new SanPhamBanDTO
                {
                    MaSanPham = s.MaSanPham,
                    TenSanPham = s.TenSanPham,
                    GiaTu = s.TblBienThes.Where(b => !b.TrangThai.StartsWith("Ng")).Min(b => b.GiaBan)
                }).ToListAsync();
        }

        public async Task<List<BienTheBanDTO>> LayBienTheAsync(int maSanPham)
        {
            using var db = new AppDbContext(_options);
            return await db.TblBienThes
                .Where(b => b.MaSanPham == maSanPham && !b.TrangThai.StartsWith("Ng"))
                .OrderBy(b => b.MaMauSac).ThenBy(b => b.MaKichCo)
                .Select(b => new BienTheBanDTO
                {
                    MaBienThe = b.MaBienThe,
                    MaMauSac = b.MaMauSac, TenMauSac = b.MaMauSacNavigation.TenMauSac,
                    MaKichCo = b.MaKichCo, TenKichCo = b.MaKichCoNavigation.TenKichCo,
                    GiaBan = b.GiaBan, SoLuongTon = b.SoLuongTon
                }).ToListAsync();
        }

        public async Task<List<KhachBanDTO>> LayKhachHangAsync()
        {
            using var db = new AppDbContext(_options);
            return await db.TblKhachHangs.Where(k => !k.TrangThai.StartsWith("Ng"))
                .OrderBy(k => k.TenKhachHang)
                .Select(k => new KhachBanDTO { MaKhachHang = k.MaKhachHang, TenKhachHang = k.TenKhachHang })
                .ToListAsync();
        }

        // Lưu đơn. hoanTat = true: đơn bán hoàn tất, trừ kho + ghi lịch sử kho.
        // hoanTat = false: lưu đơn "Chờ xác nhận", chưa trừ kho. Trả về mã hóa đơn.
        public async Task<int> LuuDonAsync(int maTaiKhoan, int? maKhachHang, IReadOnlyList<DongGioDTO> gio,
                                           decimal giamGia, string phuongThuc, bool hoanTat)
        {
            using var db = new AppDbContext(_options);
            var strategy = db.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                db.ChangeTracker.Clear();
                using var tx = await db.Database.BeginTransactionAsync();

                // Giá và tồn kho lấy lại từ database, không tin số liệu từ giao diện
                var ids = gio.Select(g => g.MaBienThe).ToList();
                var bienThe = await db.TblBienThes.Include(b => b.MaSanPhamNavigation).Where(b => ids.Contains(b.MaBienThe)).ToDictionaryAsync(b => b.MaBienThe);
                if (maKhachHang != null && !await db.TblKhachHangs.AnyAsync(k => k.MaKhachHang == maKhachHang))
                    throw new InvalidOperationException("Khách hàng không tồn tại.");

                var hd = new TblHoaDon
                {
                    MaKhachHang = maKhachHang,
                    MaTaiKhoan = maTaiKhoan,
                    NgayLap = DateTime.Now,
                    NgayXacNhan = hoanTat ? DateTime.Now : null,
                    LoaiHoaDon = hoanTat ? "BanHang" : "DatHang",
                    PhuongThucThanhToan = phuongThuc,
                    TrangThai = hoanTat ? "DaHoanTat" : "ChoXacNhan",
                    DaTruKho = hoanTat,
                    DaHoanKho = false,
                    GhiChu = "Bán tại quầy"
                };

                decimal tong = 0;
                foreach (var dong in gio)
                {
                    if (!bienThe.TryGetValue(dong.MaBienThe, out var bt) || bt.TrangThai.StartsWith("Ng") || bt.MaSanPhamNavigation.TrangThai.StartsWith("Ng"))
                        throw new InvalidOperationException("Sản phẩm \"" + dong.Ten + "\" không còn kinh doanh.");
                    if (dong.SoLuong <= 0)
                        throw new InvalidOperationException("Số lượng của \"" + dong.Ten + "\" phải lớn hơn 0.");
                    if (bt.SoLuongTon < dong.SoLuong)
                        throw new InvalidOperationException("\"" + dong.Ten + "\" chỉ còn " + bt.SoLuongTon + " sản phẩm trong kho.");

                    hd.TblChiTietBans.Add(new TblChiTietBan { MaBienThe = bt.MaBienThe, SoLuong = dong.SoLuong, DonGiaBan = bt.GiaBan });
                    tong += bt.GiaBan * dong.SoLuong;
                }
                hd.GiamGia = Math.Min(Math.Max(giamGia, 0), tong);
                hd.TongTien = tong - hd.GiamGia;

                db.TblHoaDons.Add(hd);
                await db.SaveChangesAsync();   // có MaHoaDon để ghi lịch sử kho

                if (hoanTat)
                {
                    foreach (var dong in gio)
                    {
                        var bt = bienThe[dong.MaBienThe];
                        await LichSuKhoRepository.GhiAsync(db, bt.MaBienThe, maTaiKhoan, "BanHang", -dong.SoLuong, bt.SoLuongTon, hd.MaHoaDon, "Bán tại quầy");
                    }
                    await db.SaveChangesAsync();
                }

                await tx.CommitAsync();
                return hd.MaHoaDon;
            });
        }
    }
}
