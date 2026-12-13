using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class DoiTraRepository
    {
        public const string DoiHang = "DoiHang";
        public const string TraHang = "TraHang";

        private readonly DbContextOptions<AppDbContext> _options;

        public DoiTraRepository(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        // Trả null nếu không có đơn. Chỉ cần đơn hoàn tất mới đổi hàng được (kiểm tra ở service).
        public async Task<(DonGocDTO? don, string trangThai)> LayDonAsync(int maHoaDon)
        {
            using var db = new AppDbContext(_options);
            var h = await db.TblHoaDons.Where(x => x.MaHoaDon == maHoaDon)
                .Select(x => new { x.MaHoaDon, x.NgayLap, x.TrangThai, Khach = x.MaKhachHangNavigation != null ? x.MaKhachHangNavigation.TenKhachHang : "Khách lẻ" })
                .FirstOrDefaultAsync();
            if (h == null) return (null, "");

            var dong = await db.TblChiTietBans.Where(c => c.MaHoaDon == maHoaDon)
                .Select(c => new DongDonGocDTO
                {
                    MaChiTietBan = c.MaChiTietBan, MaBienThe = c.MaBienThe,
                    MaSanPham = c.MaBienTheNavigation.MaSanPham,
                    TenSanPham = c.MaBienTheNavigation.MaSanPhamNavigation.TenSanPham,
                    MauSac = c.MaBienTheNavigation.MaMauSacNavigation.TenMauSac,
                    KichCo = c.MaBienTheNavigation.MaKichCoNavigation.TenKichCo,
                    SoLuongMua = c.SoLuong, DonGia = c.DonGiaBan,
                    DaTra = db.TblChiTietDoiTras
                        .Where(d => d.MaChiTietBan == c.MaChiTietBan && d.MaPhieuDoiTraNavigation.TrangThai == "DaHoanTat")
                        .Sum(d => (int?)d.SoLuongTra) ?? 0
                }).ToListAsync();

            bool daDoi = await db.TblPhieuDoiTras.AnyAsync(p => p.MaHoaDon == maHoaDon && p.TrangThai == "DaHoanTat");
            return (new DonGocDTO { MaHoaDon = h.MaHoaDon, TenKhach = h.Khach, NgayLap = h.NgayLap, Dong = dong, DaDoi = daDoi }, h.TrangThai);
        }

        // Gợi ý tìm đơn gốc: các đơn đã hoàn tất gần đây (mã + tên khách)
        public async Task<List<(int ma, string khach)>> LayDonHoanTatGanDayAsync()
        {
            using var db = new AppDbContext(_options);
            var ds = await db.TblHoaDons.AsNoTracking().Where(h => h.TrangThai == "DaHoanTat").OrderByDescending(h => h.NgayLap).Take(500)
                .Select(h => new { h.MaHoaDon, Khach = h.MaKhachHangNavigation != null ? h.MaKhachHangNavigation.TenKhachHang : "Khách lẻ" }).ToListAsync();
            return ds.Select(x => (x.MaHoaDon, x.Khach)).ToList();
        }

        public async Task<List<LuaChonDTO>> LaySanPhamDoiAsync()
        {
            using var db = new AppDbContext(_options);
            return await db.TblSanPhams
                .Where(s => !s.TrangThai.StartsWith("Ng") && s.TblBienThes.Any(b => !b.TrangThai.StartsWith("Ng") && b.SoLuongTon > 0))
                .OrderBy(s => s.TenSanPham).Select(s => new LuaChonDTO { Ma = s.MaSanPham, Ten = s.TenSanPham }).ToListAsync();
        }

        public async Task<List<BienTheDoiDTO>> LayBienTheDoiAsync(int maSanPham)
        {
            using var db = new AppDbContext(_options);
            return await db.TblBienThes.Where(b => b.MaSanPham == maSanPham && !b.TrangThai.StartsWith("Ng") && b.SoLuongTon > 0)
                .OrderBy(b => b.MaMauSac).ThenBy(b => b.MaKichCo)
                .Select(b => new BienTheDoiDTO
                {
                    MaBienThe = b.MaBienThe, GiaBan = b.GiaBan, SoLuongTon = b.SoLuongTon,
                    Ten = b.MaMauSacNavigation.TenMauSac + " / " + b.MaKichCoNavigation.TenKichCo
                }).ToListAsync();
        }

        // Đổi 1 mặt hàng lấy 1 sản phẩm thay thế (giữ cho tương thích)
        public Task<KetQuaDoiTraDTO> XacNhanAsync(int maTaiKhoan, int maHoaDon, int maChiTietBan, int soLuong,
                                                  string lyDo, int? maBienTheDoi) =>
            XacNhanNhieuAsync(maTaiKhoan, maHoaDon, maChiTietBan, soLuong, lyDo,
                maBienTheDoi == null ? new List<(int, int)>() : new List<(int, int)> { (maBienTheDoi.Value, soLuong) });

        // Ghi phiếu + cập nhật kho trong một giao dịch: trả soLuongTra của 1 mặt hàng, nhận về 1..n sản phẩm thay thế.
        // Quy tắc: tổng giá trị hàng đổi phải >= giá trị hàng trả (khách không được hoàn tiền).
        public async Task<KetQuaDoiTraDTO> XacNhanNhieuAsync(int maTaiKhoan, int maHoaDon, int maChiTietBan, int soLuongTra,
                                                             string lyDo, IReadOnlyList<(int maBienThe, int soLuong)> doi)
        {
            if (doi == null || doi.Count == 0) throw new InvalidOperationException("Vui lòng chọn ít nhất một sản phẩm thay thế.");
            if (doi.Any(d => d.soLuong <= 0)) throw new InvalidOperationException("Số lượng sản phẩm thay thế phải lớn hơn 0.");
            var gop = doi.GroupBy(d => d.maBienThe).Select(g => (maBienThe: g.Key, soLuong: g.Sum(x => x.soLuong))).ToList();

            using var db = new AppDbContext(_options);
            var strategy = db.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                db.ChangeTracker.Clear();
                using var tx = await db.Database.BeginTransactionAsync();

                var hd = await db.TblHoaDons.FirstOrDefaultAsync(h => h.MaHoaDon == maHoaDon)
                    ?? throw new InvalidOperationException("Không tìm thấy đơn hàng.");
                if (hd.TrangThai != "DaHoanTat") throw new InvalidOperationException("Chỉ đơn đã hoàn tất mới đổi hàng được.");
                if (await db.TblPhieuDoiTras.AnyAsync(p => p.MaHoaDon == maHoaDon && p.TrangThai == "DaHoanTat"))
                    throw new InvalidOperationException("Đơn DH-" + maHoaDon.ToString("D4") + " đã đổi hàng 1 lần, mỗi hóa đơn chỉ được đổi hàng một lần.");

                var ct = await db.TblChiTietBans.FirstOrDefaultAsync(c => c.MaChiTietBan == maChiTietBan && c.MaHoaDon == maHoaDon)
                    ?? throw new InvalidOperationException("Mặt hàng không thuộc đơn này.");
                int daTra = await db.TblChiTietDoiTras
                    .Where(d => d.MaChiTietBan == maChiTietBan && d.MaPhieuDoiTraNavigation.TrangThai == "DaHoanTat")
                    .SumAsync(d => (int?)d.SoLuongTra) ?? 0;
                if (soLuongTra <= 0 || soLuongTra > ct.SoLuong - daTra)
                    throw new InvalidOperationException("Số lượng trả phải từ 1 đến " + (ct.SoLuong - daTra) + " (số còn lại có thể đổi hàng).");

                var btTra = await db.TblBienThes.FirstAsync(b => b.MaBienThe == ct.MaBienThe);
                var ids = gop.Select(g => g.maBienThe).ToList();
                var cacBt = await db.TblBienThes.Include(b => b.MaSanPhamNavigation).Where(b => ids.Contains(b.MaBienThe)).ToDictionaryAsync(b => b.MaBienThe);

                decimal hoan = ct.DonGiaBan * soLuongTra;
                decimal tongDoi = 0;
                foreach (var (ma, sl) in gop)
                {
                    if (ma == ct.MaBienThe) throw new InvalidOperationException("Sản phẩm thay thế phải khác mặt hàng đang trả.");
                    if (!cacBt.TryGetValue(ma, out var b)) throw new InvalidOperationException("Không tìm thấy sản phẩm thay thế.");
                    string ten = b.MaSanPhamNavigation.TenSanPham;
                    if (b.TrangThai.StartsWith("Ng") || b.MaSanPhamNavigation.TrangThai.StartsWith("Ng"))
                        throw new InvalidOperationException("Sản phẩm thay thế \"" + ten + "\" không còn kinh doanh.");
                    if (b.SoLuongTon < sl)
                        throw new InvalidOperationException("Sản phẩm thay thế \"" + ten + "\" chỉ còn " + b.SoLuongTon + " trong kho.");
                    tongDoi += b.GiaBan * sl;
                }
                decimal chenhLech = tongDoi - hoan;
                if (chenhLech < 0)
                    throw new InvalidOperationException("Giá trị hàng đổi (" + tongDoi.ToString("N0") + " ₫) phải lớn hơn hoặc bằng giá trị hàng cũ (" + hoan.ToString("N0") + " ₫). Cửa hàng không hoàn tiền.");

                var phieu = new TblPhieuDoiTra
                {
                    MaHoaDon = maHoaDon, MaTaiKhoan = maTaiKhoan, NgayDoiTra = DateTime.Now,
                    LoaiDoiTra = DoiHang, LyDo = lyDo, TongTienHoan = 0, TrangThai = "DaHoanTat"
                };
                bool dau = true;
                foreach (var (ma, sl) in gop)
                {
                    var b = cacBt[ma];
                    phieu.TblChiTietDoiTras.Add(new TblChiTietDoiTra
                    {
                        MaChiTietBan = maChiTietBan, MaBienTheTra = btTra.MaBienThe, MaBienTheDoi = ma,
                        SoLuongTra = dau ? soLuongTra : 0, SoLuongDoi = sl,
                        DonGiaHoan = ct.DonGiaBan, DonGiaDoi = b.GiaBan
                    });
                    dau = false;
                }
                db.TblPhieuDoiTras.Add(phieu);
                await db.SaveChangesAsync();   // có MaPhieuDoiTra để ghi lịch sử kho

                await LichSuKhoRepository.GhiAsync(db, btTra.MaBienThe, maTaiKhoan, DoiHang, soLuongTra, btTra.SoLuongTon, phieu.MaPhieuDoiTra, "Nhận lại hàng khi đổi");
                foreach (var (ma, sl) in gop)
                    await LichSuKhoRepository.GhiAsync(db, ma, maTaiKhoan, DoiHang, -sl, cacBt[ma].SoLuongTon, phieu.MaPhieuDoiTra, "Xuất hàng khi đổi");
                await db.SaveChangesAsync();
                await tx.CommitAsync();
                return new KetQuaDoiTraDTO { MaPhieu = phieu.MaPhieuDoiTra, ChenhLech = chenhLech };
            });
        }
    }
}
