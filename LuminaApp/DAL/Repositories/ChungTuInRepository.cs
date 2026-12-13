using System.Globalization;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    // Lấy dữ liệu chứng từ để in. Chỉ đọc, không thay đổi dữ liệu.
    public class ChungTuInRepository
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private static string Tien(decimal v) => v.ToString("N0", Vi) + " ₫";
        private readonly DbContextOptions<AppDbContext> _options;
        public ChungTuInRepository(DbContextOptions<AppDbContext> options) { _options = options; }

        private static string BienThe(Entities.TblBienThe b) =>
            b.MaSanPhamNavigation.TenSanPham + " (" + b.MaMauSacNavigation.TenMauSac + "/" + b.MaKichCoNavigation.TenKichCo + ")";

        public async Task<ChungTuInDTO> HoaDonAsync(int maHoaDon)
        {
            using var db = new AppDbContext(_options);
            var h = await db.TblHoaDons.AsNoTracking().Include(x => x.MaKhachHangNavigation).Include(x => x.MaTaiKhoanNavigation)
                .FirstOrDefaultAsync(x => x.MaHoaDon == maHoaDon) ?? throw new InvalidOperationException("Không tìm thấy hóa đơn.");
            var ct = await db.TblChiTietBans.AsNoTracking().Where(c => c.MaHoaDon == maHoaDon)
                .Include(c => c.MaBienTheNavigation).ThenInclude(b => b.MaSanPhamNavigation)
                .Include(c => c.MaBienTheNavigation).ThenInclude(b => b.MaMauSacNavigation)
                .Include(c => c.MaBienTheNavigation).ThenInclude(b => b.MaKichCoNavigation).ToListAsync();

            string tt = h.TrangThai == "DaHoanTat" ? "Hoàn thành" : h.TrangThai == "DaHuy" ? "Đã hủy" : "Chờ xác nhận";
            var d = new ChungTuInDTO
            {
                TieuDe = "HÓA ĐƠN BÁN HÀNG", MaChungTu = "DH-" + h.MaHoaDon.ToString("D4"),
                Cot = new[] { "STT", "Sản phẩm (màu/cỡ)", "SL", "Đơn giá", "Thành tiền" },
                TyLeCot = new[] { 0.07f, 0.45f, 0.08f, 0.19f, 0.21f },
                CanPhai = new[] { false, false, true, true, true },
                GhiChu = h.GhiChu
            };
            d.ThongTin.Add(("Mã hóa đơn", d.MaChungTu));
            d.ThongTin.Add(("Ngày lập", h.NgayLap.ToString("dd/MM/yyyy HH:mm")));
            d.ThongTin.Add(("Khách hàng", h.MaKhachHangNavigation?.TenKhachHang ?? "Khách lẻ"));
            d.ThongTin.Add(("Nhân viên bán", h.MaTaiKhoanNavigation.HoTen));
            d.ThongTin.Add(("Trạng thái", tt));
            int i = 0; decimal tam = 0;
            foreach (var c in ct)
            {
                decimal tt1 = c.SoLuong * c.DonGiaBan; tam += tt1;
                d.Dong.Add(new[] { (++i).ToString(), BienThe(c.MaBienTheNavigation), c.SoLuong.ToString(), Tien(c.DonGiaBan), Tien(tt1) });
            }
            d.Tong.Add(("Tạm tính", Tien(tam), false));
            if (h.GiamGia > 0) d.Tong.Add(("Giảm giá", "-" + Tien(h.GiamGia), false));
            d.Tong.Add(("TỔNG THANH TOÁN", Tien(h.TongTien), true));

            // hóa đơn gốc đã đổi hàng: ghi rõ đã đổi sản phẩm nào lấy sản phẩm nào
            var phieuDoi = await db.TblPhieuDoiTras.AsNoTracking().Where(p => p.MaHoaDon == maHoaDon && p.TrangThai == "DaHoanTat").OrderBy(p => p.NgayDoiTra)
                .Include(p => p.TblChiTietDoiTras).ThenInclude(c => c.MaBienTheTraNavigation).ThenInclude(b => b.MaSanPhamNavigation)
                .Include(p => p.TblChiTietDoiTras).ThenInclude(c => c.MaBienTheTraNavigation).ThenInclude(b => b.MaMauSacNavigation)
                .Include(p => p.TblChiTietDoiTras).ThenInclude(c => c.MaBienTheTraNavigation).ThenInclude(b => b.MaKichCoNavigation)
                .Include(p => p.TblChiTietDoiTras).ThenInclude(c => c.MaBienTheDoiNavigation).ThenInclude(b => b!.MaSanPhamNavigation)
                .Include(p => p.TblChiTietDoiTras).ThenInclude(c => c.MaBienTheDoiNavigation).ThenInclude(b => b!.MaMauSacNavigation)
                .Include(p => p.TblChiTietDoiTras).ThenInclude(c => c.MaBienTheDoiNavigation).ThenInclude(b => b!.MaKichCoNavigation).ToListAsync();
            foreach (var p in phieuDoi)
            {
                string ma = "PD-" + p.MaPhieuDoiTra.ToString("D4");
                d.GhiChuDoiHang.Add("Đã đổi hàng (" + ma + ", " + p.NgayDoiTra.ToString("dd/MM/yyyy") + "):");
                foreach (var c in p.TblChiTietDoiTras)
                {
                    string cu = c.SoLuongTra + " x " + BienThe(c.MaBienTheTraNavigation);
                    string moi = c.MaBienTheDoiNavigation == null ? "(không có)" : c.SoLuongDoi + " x " + BienThe(c.MaBienTheDoiNavigation);
                    d.GhiChuDoiHang.Add("Đổi " + cu + "  →  lấy " + moi);
                }
                if (p.TongTienHoan != 0) d.GhiChuDoiHang.Add(p.TongTienHoan > 0 ? "Hoàn lại khách: " + Tien(p.TongTienHoan) : "Khách trả thêm: " + Tien(-p.TongTienHoan));
            }
            return d;
        }

        public async Task<ChungTuInDTO> PhieuNhapAsync(int maPhieu)
        {
            using var db = new AppDbContext(_options);
            var p = await db.TblPhieuNhaps.AsNoTracking().Include(x => x.MaNhaCungCapNavigation).Include(x => x.MaTaiKhoanNavigation)
                .FirstOrDefaultAsync(x => x.MaPhieuNhap == maPhieu) ?? throw new InvalidOperationException("Không tìm thấy phiếu nhập.");
            var ct = await db.TblChiTietPhieuNhaps.AsNoTracking().Where(c => c.MaPhieuNhap == maPhieu)
                .Include(c => c.MaBienTheNavigation).ThenInclude(b => b.MaSanPhamNavigation)
                .Include(c => c.MaBienTheNavigation).ThenInclude(b => b.MaMauSacNavigation)
                .Include(c => c.MaBienTheNavigation).ThenInclude(b => b.MaKichCoNavigation).ToListAsync();

            var d = new ChungTuInDTO
            {
                TieuDe = "PHIẾU NHẬP KHO", MaChungTu = "PN-" + p.MaPhieuNhap.ToString("D4"),
                Cot = new[] { "STT", "Sản phẩm (màu/cỡ)", "SL nhập", "Đơn giá nhập", "Thành tiền" },
                TyLeCot = new[] { 0.07f, 0.42f, 0.10f, 0.20f, 0.21f },
                CanPhai = new[] { false, false, true, true, true },
                GhiChu = p.GhiChu
            };
            d.ThongTin.Add(("Mã phiếu", d.MaChungTu));
            d.ThongTin.Add(("Ngày nhập", p.NgayNhap.ToString("dd/MM/yyyy")));
            d.ThongTin.Add(("Nhà cung cấp", p.MaNhaCungCapNavigation.TenNhaCungCap));
            d.ThongTin.Add(("Nhân viên lập", p.MaTaiKhoanNavigation.HoTen));
            d.ThongTin.Add(("Trạng thái", p.TrangThai == "DaNhapKho" ? "Hoàn thành (đã nhập kho)" : "Chờ xác nhận"));
            int i = 0; int tongSl = 0;
            foreach (var c in ct)
            {
                tongSl += c.SoLuongNhap;
                d.Dong.Add(new[] { (++i).ToString(), BienThe(c.MaBienTheNavigation), c.SoLuongNhap.ToString(), Tien(c.DonGiaNhap), Tien(c.SoLuongNhap * c.DonGiaNhap) });
            }
            d.Tong.Add(("Tổng số lượng", tongSl.ToString(), false));
            d.Tong.Add(("TỔNG TIỀN NHẬP", Tien(p.TongTien), true));
            return d;
        }

        public async Task<ChungTuInDTO> PhieuDoiTraAsync(int maPhieu)
        {
            using var db = new AppDbContext(_options);
            var p = await db.TblPhieuDoiTras.AsNoTracking().Include(x => x.MaTaiKhoanNavigation).Include(x => x.MaHoaDonNavigation).ThenInclude(h => h.MaKhachHangNavigation)
                .FirstOrDefaultAsync(x => x.MaPhieuDoiTra == maPhieu) ?? throw new InvalidOperationException("Không tìm thấy phiếu đổi/trả.");
            var ct = await db.TblChiTietDoiTras.AsNoTracking().Where(c => c.MaPhieuDoiTra == maPhieu)
                .Include(c => c.MaBienTheTraNavigation).ThenInclude(b => b.MaSanPhamNavigation)
                .Include(c => c.MaBienTheTraNavigation).ThenInclude(b => b.MaMauSacNavigation)
                .Include(c => c.MaBienTheTraNavigation).ThenInclude(b => b.MaKichCoNavigation)
                .Include(c => c.MaBienTheDoiNavigation).ThenInclude(b => b!.MaSanPhamNavigation)
                .Include(c => c.MaBienTheDoiNavigation).ThenInclude(b => b!.MaMauSacNavigation)
                .Include(c => c.MaBienTheDoiNavigation).ThenInclude(b => b!.MaKichCoNavigation).ToListAsync();

            bool doi = p.LoaiDoiTra == "DoiHang";
            var d = new ChungTuInDTO
            {
                TieuDe = doi ? "PHIẾU ĐỔI HÀNG" : "PHIẾU TRẢ HÀNG", MaChungTu = "PD-" + p.MaPhieuDoiTra.ToString("D4"),
                Cot = new[] { "Hàng trả lại", "SL", "Hàng đổi", "Chênh lệch" },
                TyLeCot = new[] { 0.36f, 0.07f, 0.36f, 0.21f },
                CanPhai = new[] { false, true, false, true },
                GhiChu = p.GhiChu
            };
            d.ThongTin.Add(("Mã phiếu", d.MaChungTu));
            d.ThongTin.Add(("Hóa đơn gốc", "DH-" + p.MaHoaDon.ToString("D4")));
            d.ThongTin.Add(("Ngày lập", p.NgayDoiTra.ToString("dd/MM/yyyy HH:mm")));
            d.ThongTin.Add(("Khách hàng", p.MaHoaDonNavigation.MaKhachHangNavigation?.TenKhachHang ?? "Khách lẻ"));
            d.ThongTin.Add(("Nhân viên xử lý", p.MaTaiKhoanNavigation.HoTen));
            d.ThongTin.Add(("Lý do", p.LyDo ?? ""));
            decimal chenh = 0;
            foreach (var c in ct)
            {
                decimal cl = c.DonGiaDoi * c.SoLuongDoi - c.DonGiaHoan * c.SoLuongTra; chenh += cl;
                d.Dong.Add(new[] { c.SoLuongTra == 0 ? "" : BienThe(c.MaBienTheTraNavigation), c.SoLuongTra == 0 ? "" : c.SoLuongTra.ToString(),
                    c.MaBienTheDoiNavigation != null ? BienThe(c.MaBienTheDoiNavigation) : "—", (cl > 0 ? "+" : "") + Tien(cl) });
            }
            d.Tong.Add((chenh > 0 ? "KHÁCH THANH TOÁN THÊM" : chenh < 0 ? "CỬA HÀNG HOÀN LẠI KHÁCH" : "CHÊNH LỆCH", Tien(Math.Abs(chenh)), true));
            return d;
        }
    }
}
