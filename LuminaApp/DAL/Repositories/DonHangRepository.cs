using System.Text.RegularExpressions;
using LuminaApp.DTO;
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
                int ma = chuSo.Length > 0 && chuSo.Length < 9 ? int.Parse(chuSo) : -1;
                q = q.Where(h => h.MaHoaDon == ma
                    || (h.MaKhachHangNavigation != null && h.MaKhachHangNavigation.TenKhachHang.Contains(k)));
            }
            if (ngay != null)
            {
                DateTime d = ngay.Value.Date, d2 = d.AddDays(1);
                q = q.Where(h => h.NgayLap >= d && h.NgayLap < d2);
            }
            if (!string.IsNullOrEmpty(trangThai)) q = q.Where(h => h.TrangThai == trangThai);

            return await q.OrderByDescending(h => h.NgayLap).Take(500)
                .Select(h => new DonHangDTO
                {
                    MaHoaDon = h.MaHoaDon,
                    TenKhach = h.MaKhachHangNavigation != null ? h.MaKhachHangNavigation.TenKhachHang : "Khách lẻ",
                    NgayLap = h.NgayLap,
                    GiamGia = h.GiamGia,
                    TongTien = h.TongTien,
                    TrangThai = h.TrangThai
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
        public async Task HuyAsync(int maHoaDon)
        {
            using var db = new AppDbContext(_options);
            var hd = await db.TblHoaDons.FindAsync(maHoaDon)
                ?? throw new InvalidOperationException("Không tìm thấy đơn hàng.");
            if (hd.TrangThai != ChoXacNhan || hd.DaTruKho)
                throw new InvalidOperationException("Chỉ hủy được đơn đang chờ xác nhận, chưa thanh toán.");
            hd.TrangThai = DaHuy;
            await db.SaveChangesAsync();
        }
    }
}
