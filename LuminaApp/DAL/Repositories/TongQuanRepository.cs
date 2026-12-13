using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class TongQuanRepository
    {
        public const int DinhMucTon = 5;

        private readonly DbContextOptions<AppDbContext> _options;

        public TongQuanRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        public async Task<TongQuanDTO> LayAsync(int soNgay = 7)
        {
            using var db = new AppDbContext(_options);
            DateTime homNay = DateTime.Today, ngayMai = homNay.AddDays(1);

            decimal doanhThu = await db.TblHoaDons
                .Where(h => h.TrangThai == "DaHoanTat" && h.NgayLap >= homNay && h.NgayLap < ngayMai)
                .SumAsync(h => (decimal?)h.TongTien) ?? 0;
            decimal dieuChinh = await db.TblChiTietDoiTras
                .Where(p => p.MaPhieuDoiTraNavigation.TrangThai == "DaHoanTat" && p.MaPhieuDoiTraNavigation.NgayDoiTra >= homNay && p.MaPhieuDoiTraNavigation.NgayDoiTra < ngayMai)
                .SumAsync(p => (decimal?)(p.DonGiaDoi * p.SoLuongDoi - p.DonGiaHoan * p.SoLuongTra)) ?? 0;

            // Biến thể còn kinh doanh và tồn <= định mức (trạng thái ngừng đều bắt đầu bằng "Ng")
            var tonThap = db.TblBienThes.Where(b => !b.TrangThai.StartsWith("Ng") && b.SoLuongTon > 0 && b.SoLuongTon <= DinhMucTon);

            var dto = new TongQuanDTO
            {
                DoanhThuHomNay = doanhThu + dieuChinh,
                DonChoXacNhan = await db.TblHoaDons.CountAsync(h => h.TrangThai == "ChoXacNhan"),
                PhieuDoiTraHomNay = await db.TblPhieuDoiTras.CountAsync(p => p.NgayDoiTra >= homNay && p.NgayDoiTra < ngayMai),
                BienTheDuoiDinhMuc = await tonThap.CountAsync()
            };

            var don = await (from h in db.TblHoaDons.Where(h => h.TrangThai == "ChoXacNhan")
                             join k in db.TblKhachHangs on h.MaKhachHang equals k.MaKhachHang into kj
                             from k in kj.DefaultIfEmpty()
                             orderby h.NgayLap
                             select new { h.MaHoaDon, Ten = k != null ? k.TenKhachHang : "Khách lẻ", h.NgayLap, h.TongTien, h.LoaiHoaDon })
                            .Take(10).ToListAsync();
            dto.DonCanXuLy = don.Select(x => new DonCanXuLyDTO(x.MaHoaDon, x.Ten, x.NgayLap, x.TongTien, x.LoaiHoaDon)).ToList();

            var ton = await (from b in tonThap
                             join s in db.TblSanPhams on b.MaSanPham equals s.MaSanPham
                             join m in db.TblMauSacs on b.MaMauSac equals m.MaMauSac
                             join c in db.TblKichCos on b.MaKichCo equals c.MaKichCo
                             orderby b.SoLuongTon, s.TenSanPham
                             select new { b.MaBienThe, s.TenSanPham, m.TenMauSac, c.TenKichCo, b.SoLuongTon })
                            .Take(10).ToListAsync();
            dto.TonThap = ton.Select(x => new TonThapDTO(x.MaBienThe, x.TenSanPham, x.TenMauSac, x.TenKichCo, x.SoLuongTon)).ToList();

            var hd = await (from l in db.TblLichSuKhos
                            join t in db.TblTaiKhoans on l.MaTaiKhoan equals t.MaTaiKhoan
                            join b in db.TblBienThes on l.MaBienThe equals b.MaBienThe
                            join s in db.TblSanPhams on b.MaSanPham equals s.MaSanPham
                            orderby l.NgayGiaoDich descending, l.MaLichSuKho descending
                            select new { l.NgayGiaoDich, t.HoTen, l.LoaiGiaoDich, s.TenSanPham, l.SoLuongThayDoi })
                           .Take(10).ToListAsync();
            dto.HoatDongGanDay = hd.Select(x => new HoatDongDTO(x.NgayGiaoDich, x.HoTen, x.LoaiGiaoDich, x.TenSanPham, x.SoLuongThayDoi)).ToList();
            await DienSoLieuKyAsync(db, dto, soNgay);
            return dto;
        }

        // Số liệu theo kỳ báo cáo: soNgay <= 31 thì tính theo ngày, lớn hơn thì 12 tháng gần nhất
        private static async Task DienSoLieuKyAsync(AppDbContext db, TongQuanDTO dto, int soNgay)
        {
            DateTime homNay = DateTime.Today;
            DateTime den = homNay.AddDays(1);                       // mốc kết thúc (không gồm)
            bool theoThang = soNgay > 31;
            DateTime tu = theoThang ? new DateTime(homNay.Year, homNay.Month, 1).AddMonths(-11) : den.AddDays(-soNgay);
            DateTime tuTruoc = theoThang ? tu.AddMonths(-12) : tu.AddDays(-soNgay);

            dto.TheoThang = theoThang;
            dto.TuNgay = tu;
            dto.DenNgay = homNay;

            var hoaDon = await db.TblHoaDons
                .Where(h => h.NgayLap >= tuTruoc && h.NgayLap < den)
                .Select(h => new { h.NgayLap, h.TongTien, h.TrangThai })
                .ToListAsync();

            var hoanTat = hoaDon.Where(h => h.TrangThai == "DaHoanTat").ToList();
            dto.DoanhThuKy = hoanTat.Where(h => h.NgayLap >= tu).Sum(h => h.TongTien);
            dto.DoanhThuKyTruoc = hoanTat.Where(h => h.NgayLap < tu).Sum(h => h.TongTien);
            dto.SoDonKy = hoaDon.Count(h => h.NgayLap >= tu);
            dto.SoDonKyTruoc = hoaDon.Count(h => h.NgayLap < tu);

            // Điểm biểu đồ: luôn đủ mọi ngày/tháng của kỳ, kể cả khi doanh thu bằng 0
            if (theoThang)
            {
                for (int i = 0; i < 12; i++)
                {
                    DateTime t = tu.AddMonths(i);
                    decimal v = hoanTat.Where(h => h.NgayLap.Year == t.Year && h.NgayLap.Month == t.Month).Sum(h => h.TongTien);
                    dto.BieuDo.Add(new DiemBieuDoDTO(t.ToString("MM/yy"), v));
                }
            }
            else
            {
                for (int i = 0; i < soNgay; i++)
                {
                    DateTime t = tu.AddDays(i);
                    decimal v = hoanTat.Where(h => h.NgayLap.Date == t.Date).Sum(h => h.TongTien);
                    dto.BieuDo.Add(new DiemBieuDoDTO(t.ToString("dd/MM"), v));
                }
            }

            dto.SoSanPham = await db.TblSanPhams.CountAsync(s => !s.TrangThai.StartsWith("Ng"));
            dto.SoThuongHieu = await db.TblThuongHieus.CountAsync(t => !t.TrangThai.StartsWith("Ng"));

            var banChay = await (from c in db.TblChiTietBans
                                 join h in db.TblHoaDons on c.MaHoaDon equals h.MaHoaDon
                                 join b in db.TblBienThes on c.MaBienThe equals b.MaBienThe
                                 join s in db.TblSanPhams on b.MaSanPham equals s.MaSanPham
                                 join th in db.TblThuongHieus on s.MaThuongHieu equals th.MaThuongHieu
                                 where h.TrangThai == "DaHoanTat" && h.NgayLap >= tu && h.NgayLap < den
                                 group c by new { s.MaSanPham, s.TenSanPham, th.TenThuongHieu } into g
                                 orderby g.Sum(x => x.SoLuong) descending
                                 select new { g.Key.MaSanPham, g.Key.TenSanPham, g.Key.TenThuongHieu, SoLuong = g.Sum(x => x.SoLuong) })
                                .Take(3).ToListAsync();
            dto.BanChay = banChay.Select(x => new BanChayDTO(x.MaSanPham, x.TenSanPham, x.TenThuongHieu, x.SoLuong)).ToList();

            var gan = await (from h in db.TblHoaDons
                             join k in db.TblKhachHangs on h.MaKhachHang equals k.MaKhachHang into kj
                             from k in kj.DefaultIfEmpty()
                             orderby h.NgayLap descending, h.MaHoaDon descending
                             select new { h.MaHoaDon, Ten = k != null ? k.TenKhachHang : "Khách lẻ", h.NgayLap, h.TongTien, h.TrangThai })
                            .Take(5).ToListAsync();
            dto.DonGanDay = gan.Select(x => new DonGanDayDTO(x.MaHoaDon, x.Ten, x.NgayLap, x.TongTien, x.TrangThai)).ToList();
        }
    }
}
