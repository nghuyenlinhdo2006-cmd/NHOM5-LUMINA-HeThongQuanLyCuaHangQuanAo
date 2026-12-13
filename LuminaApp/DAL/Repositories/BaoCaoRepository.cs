using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class BaoCaoRepository
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public BaoCaoRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // nhom: "Ngay" | "Thang" | "Nam" — cách gom cột biểu đồ doanh thu
        public async Task<BaoCaoDTO> LayAsync(DateTime tuNgay, DateTime denNgay, string nhom)
        {
            using var db = new AppDbContext(_options);
            DateTime tu = tuNgay.Date, den = denNgay.Date.AddDays(1);
            var dto = new BaoCaoDTO { TuNgay = tu, DenNgay = den.AddDays(-1) };

            var hd = await db.TblHoaDons.Where(h => h.NgayLap >= tu && h.NgayLap < den)
                .Select(h => new { h.NgayLap, h.TongTien, h.TrangThai }).ToListAsync();
            var xong = hd.Where(h => h.TrangThai == "DaHoanTat").ToList();
            // Điều chỉnh từ đổi/trả: + khách trả thêm, - hoàn tiền (doanh thu thuần, Chương 2.1.9)
            var dc = (await db.TblChiTietDoiTras
                .Where(c => c.MaPhieuDoiTraNavigation.TrangThai == "DaHoanTat" && c.MaPhieuDoiTraNavigation.NgayDoiTra >= tu && c.MaPhieuDoiTraNavigation.NgayDoiTra < den)
                .Select(c => new { Ngay = c.MaPhieuDoiTraNavigation.NgayDoiTra, Tien = c.DonGiaDoi * c.SoLuongDoi - c.DonGiaHoan * c.SoLuongTra }).ToListAsync());
            dto.TongDoanhThu = xong.Sum(h => h.TongTien) + dc.Sum(x => x.Tien);
            dto.DonHoanTat = hd.Count(h => h.TrangThai == "DaHoanTat");
            dto.DonChoXacNhan = hd.Count(h => h.TrangThai == "ChoXacNhan");
            dto.DonDaHuy = hd.Count(h => h.TrangThai == "DaHuy");

            // Cột biểu đồ: luôn đủ mọi mốc trong kỳ, kể cả mốc không có doanh thu
            if (nhom == "Nam")
            {
                for (int y = tu.Year; y <= den.AddDays(-1).Year; y++)
                    dto.BieuDo.Add(new DiemBieuDoDTO(y.ToString(), xong.Where(h => h.NgayLap.Year == y).Sum(h => h.TongTien) + dc.Where(x => x.Ngay.Year == y).Sum(x => x.Tien)));
            }
            else if (nhom == "Thang")
            {
                for (var t = new DateTime(tu.Year, tu.Month, 1); t < den; t = t.AddMonths(1))
                    dto.BieuDo.Add(new DiemBieuDoDTO(t.ToString("MM/yy"),
                        xong.Where(h => h.NgayLap.Year == t.Year && h.NgayLap.Month == t.Month).Sum(h => h.TongTien) + dc.Where(x => x.Ngay.Year == t.Year && x.Ngay.Month == t.Month).Sum(x => x.Tien)));
            }
            else
            {
                for (var t = tu; t < den; t = t.AddDays(1))
                    dto.BieuDo.Add(new DiemBieuDoDTO(t.ToString("dd/MM"), xong.Where(h => h.NgayLap.Date == t).Sum(h => h.TongTien) + dc.Where(x => x.Ngay.Date == t).Sum(x => x.Tien)));
            }

            // Biến thể bán chạy = số bán thực tế: bán − đã trả/đổi đi + đổi sang (theo Màu - Cỡ)
            var ban = await (from c in db.TblChiTietBans
                             join h in db.TblHoaDons on c.MaHoaDon equals h.MaHoaDon
                             where h.TrangThai == "DaHoanTat" && h.NgayLap >= tu && h.NgayLap < den
                             select new { c.MaBienThe, c.SoLuong }).ToListAsync();
            var dt = await db.TblChiTietDoiTras
                .Where(c => c.MaPhieuDoiTraNavigation.TrangThai == "DaHoanTat" && c.MaPhieuDoiTraNavigation.NgayDoiTra >= tu && c.MaPhieuDoiTraNavigation.NgayDoiTra < den)
                .Select(c => new { c.MaBienTheTra, c.SoLuongTra, c.MaBienTheDoi, c.SoLuongDoi }).ToListAsync();
            var thucBan = new Dictionary<int, int>();
            void Cong(int ma, int sl) => thucBan[ma] = thucBan.GetValueOrDefault(ma) + sl;
            foreach (var b in ban) Cong(b.MaBienThe, b.SoLuong);
            foreach (var d in dt) { Cong(d.MaBienTheTra, -d.SoLuongTra); if (d.MaBienTheDoi != null) Cong(d.MaBienTheDoi.Value, d.SoLuongDoi); }
            var ten = await db.TblBienThes.Where(b => thucBan.Keys.Contains(b.MaBienThe))
                .Select(b => new { b.MaBienThe, Ten = b.MaSanPhamNavigation.TenSanPham + " · " + b.MaMauSacNavigation.TenMauSac + " / " + b.MaKichCoNavigation.TenKichCo })
                .ToDictionaryAsync(x => x.MaBienThe, x => x.Ten);
            dto.BanChay = thucBan.Where(kv => kv.Value > 0 && ten.ContainsKey(kv.Key))
                .Select(kv => new BanChayBaoCaoDTO(ten[kv.Key], kv.Value))
                .OrderByDescending(x => x.SoLuong).ThenBy(x => x.SanPham).Take(10).ToList();

            dto.KichCo = await db.TblKichCos.OrderBy(k => k.MaKichCo).Select(k => k.TenKichCo).ToListAsync();
            var ton = await db.TblBienThes.Where(b => !b.TrangThai.StartsWith("Ng"))
                .Select(b => new { Mau = b.MaMauSacNavigation.TenMauSac, Co = b.MaKichCoNavigation.TenKichCo, b.SoLuongTon }).ToListAsync();
            dto.TonTheoMau = ton.GroupBy(x => x.Mau).OrderBy(g => g.Key).Select(g =>
            {
                var m = new TonMauDTO { MauSac = g.Key };
                foreach (string co in dto.KichCo) m.TheoCo[co] = g.Where(x => x.Co == co).Sum(x => x.SoLuongTon);
                return m;
            }).ToList();
            return dto;
        }
    }
}
