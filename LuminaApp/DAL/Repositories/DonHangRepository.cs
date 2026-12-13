using System.Text.RegularExpressions;
using LuminaApp.DTO;
using LuminaApp.Common;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class DonHangRepository
    {
        public const string HoanTat = "DaHoanTat";
        public const string ChoXacNhan = "ChoXacNhan";
        public const string DaHuy = "DaHuy";

        private readonly DbContextOptions<AppDbContext> _options;

        public DonHangRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // tuKhoa: mã đơn (DH-0185 / 185) hoặc tên khách; ngay: lọc theo ngày lập; trangThai: mã trạng thái hoặc null
        public async Task<List<DonHangDTO>> TimAsync(string? tuKhoa, DateTime? ngay, string? trangThai)
        {
            using var db = new AppDbContext(_options);
            var q = db.TblHoaDons.AsQueryable();

            string k = (tuKhoa ?? "").Trim();
            if (k.Length > 0)
            {
                string chuSo = Regex.Replace(k, @"\D", "");
                // gõ mã đơn ("DH-0008", "8", "0008"): khớp đơn có số mã chứa dãy số đó; còn lại tìm theo khách, nhân viên lập, phương thức
                bool laMa = Regex.IsMatch(k, @"^\s*(dh)?[-\s]*\d+\s*$", RegexOptions.IgnoreCase);
                string so = chuSo.TrimStart('0');
                int ma = chuSo.Length > 0 && chuSo.Length < 9 ? int.Parse(chuSo) : -1;
                var kh = (await db.TblKhachHangs.Select(x => new { x.MaKhachHang, x.TenKhachHang }).ToListAsync()).Where(x => VanBan.Khop(x.TenKhachHang, k)).Select(x => x.MaKhachHang).ToList();
                var nv = (await db.TblTaiKhoans.Select(x => new { x.MaTaiKhoan, x.HoTen }).ToListAsync()).Where(x => VanBan.Khop(x.HoTen, k)).Select(x => x.MaTaiKhoan).ToList();
                bool khachLe = VanBan.Khop("Khách lẻ", k);
                q = q.Where(h => h.MaHoaDon == ma
                    || (laMa && so.Length > 0 && h.MaHoaDon.ToString().Contains(so))
                    || (!laMa && ((khachLe && h.MaKhachHang == null) || (h.MaKhachHang != null && kh.Contains(h.MaKhachHang.Value)) || nv.Contains(h.MaTaiKhoan))));
            }
            if (ngay != null)
            {
                DateTime d = ngay.Value.Date, d2 = d.AddDays(1);
                q = q.Where(h => h.NgayLap >= d && h.NgayLap < d2);
            }
            if (!string.IsNullOrEmpty(trangThai)) q = q.Where(h => h.TrangThai == trangThai);

            return await q.OrderBy(h => h.TrangThai == ChoXacNhan ? 0 : 1).ThenByDescending(h => h.NgayLap).Take(500)
                .Select(h => new DonHangDTO
                {
                    MaHoaDon = h.MaHoaDon,
                    TenKhach = h.MaKhachHangNavigation != null ? h.MaKhachHangNavigation.TenKhachHang : "Khách lẻ",
                    NgayLap = h.NgayLap,
                    GiamGia = h.GiamGia,
                    TongTien = h.TongTien,
                    TrangThai = h.TrangThai,
                    NhanVien = h.MaTaiKhoanNavigation.HoTen,
                    PhuongThuc = h.PhuongThucThanhToan ?? "",
                    LoaiHoaDon = h.LoaiHoaDon,
                    NgayXacNhan = h.NgayXacNhan,
                    GhiChu = h.GhiChu,
                    SoLanDoi = h.TblPhieuDoiTras.Count(p => p.TrangThai == "DaHoanTat")
                }).ToListAsync();
        }

        public async Task<List<DongDonHangDTO>> LayChiTietAsync(int maHoaDon)
        {
            using var db = new AppDbContext(_options);
            return await db.TblChiTietBans.Where(c => c.MaHoaDon == maHoaDon)
                .Select(c => new DongDonHangDTO
                {
                    MatHang = c.MaBienTheNavigation.MaSanPhamNavigation.TenSanPham + " · "
                        + c.MaBienTheNavigation.MaMauSacNavigation.TenMauSac + " / "
                        + c.MaBienTheNavigation.MaKichCoNavigation.TenKichCo,
                    SoLuong = c.SoLuong,
                    ThanhTien = c.ThanhTien ?? c.SoLuong * c.DonGiaBan
                }).ToListAsync();
        }

        // Chỉ hủy được đơn chưa thanh toán (Chờ xác nhận, chưa trừ kho)
        public async Task HuyAsync(int maHoaDon, string lyDo)
        {
            using var db = new AppDbContext(_options);
            var hd = await db.TblHoaDons.FindAsync(maHoaDon)
                ?? throw new InvalidOperationException("Không tìm thấy đơn hàng.");
            if (hd.TrangThai == HoanTat)
                throw new InvalidOperationException("Đơn đã hoàn thành không hủy trực tiếp được. Hãy dùng nghiệp vụ Đổi/Trả hàng.");
            if (hd.TrangThai != ChoXacNhan || hd.DaTruKho)
                throw new InvalidOperationException("Chỉ hủy được đơn đang chờ xác nhận.");
            hd.TrangThai = DaHuy;
            hd.GhiChu = "Lý do hủy: " + lyDo;
            await db.SaveChangesAsync();
        }

        // Xác nhận hoàn thành: kiểm tra tồn mọi biến thể, trừ kho + đổi trạng thái trong 1 Transaction (BR02)
        public async Task XacNhanAsync(int maHoaDon, int maTaiKhoan)
        {
            using var db = new AppDbContext(_options);
            await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                db.ChangeTracker.Clear();
                using var tx = await db.Database.BeginTransactionAsync();
                var hd = await db.TblHoaDons.Include(h => h.TblChiTietBans).FirstOrDefaultAsync(h => h.MaHoaDon == maHoaDon)
                    ?? throw new InvalidOperationException("Không tìm thấy đơn hàng.");
                if (hd.TrangThai != ChoXacNhan || hd.DaTruKho)
                    throw new InvalidOperationException("Chỉ xác nhận được đơn đang chờ xác nhận.");

                var ids = hd.TblChiTietBans.Select(c => c.MaBienThe).ToList();
                var bt = await db.TblBienThes.Include(b => b.MaSanPhamNavigation).Include(b => b.MaMauSacNavigation).Include(b => b.MaKichCoNavigation)
                    .Where(b => ids.Contains(b.MaBienThe)).ToDictionaryAsync(b => b.MaBienThe);

                var nhom = hd.TblChiTietBans.GroupBy(c => c.MaBienThe).Select(g => (Ma: g.Key, Can: g.Sum(c => c.SoLuong))).ToList();
                var thieu = nhom.Where(n => !bt.TryGetValue(n.Ma, out var b) || b.SoLuongTon < n.Can)
                    .Select(n => bt[n.Ma].MaSanPhamNavigation.TenSanPham + " " + bt[n.Ma].MaMauSacNavigation.TenMauSac + "/" + bt[n.Ma].MaKichCoNavigation.TenKichCo
                        + " (cần " + n.Can + ", còn " + bt[n.Ma].SoLuongTon + ")").ToList();
                if (thieu.Count > 0)
                    throw new InvalidOperationException("Không đủ tồn kho: " + string.Join("; ", thieu) + ". Đơn giữ nguyên Chờ xác nhận.");

                foreach (var n in nhom)
                {
                    var b = bt[n.Ma];
                    await LichSuKhoRepository.GhiAsync(db, b.MaBienThe, maTaiKhoan, "BanHang", -n.Can, b.SoLuongTon, hd.MaHoaDon, "Xác nhận hoàn thành đơn");
                }
                hd.TrangThai = HoanTat;
                hd.DaTruKho = true;
                hd.NgayXacNhan = DateTime.Now;
                await db.SaveChangesAsync();
                await tx.CommitAsync();
            });
        }
    }
}
