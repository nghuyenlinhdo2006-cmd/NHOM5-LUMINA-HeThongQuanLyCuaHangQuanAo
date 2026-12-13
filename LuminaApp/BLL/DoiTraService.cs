using System.Text.RegularExpressions;
using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class DoiTraService
    {
        public static readonly string[] LyDoMau = { "Không vừa kích cỡ", "Sản phẩm bị lỗi", "Khách đổi ý", "Khác" };

        private readonly DoiTraRepository _repo;

        public DoiTraService(DoiTraRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<string>> GoiYDonAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DoiTra);
            var ds = await _repo.LayDonHoanTatGanDayAsync();
            return ds.Select(x => "DH-" + x.ma.ToString("D4")).Concat(ds.Select(x => x.khach).Where(k => k != "Khách lẻ").Distinct()).ToList();
        }

        // Nhận "DH-0186", "186"... ; ném lỗi dễ hiểu nếu không có hoặc chưa hoàn tất
        public async Task<DonGocDTO> TimDonAsync(string? maDon)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DoiTra);
            string nhap = (maDon ?? "").Trim();
            var m = Regex.Match(nhap, @"^\s*(?:dh)?[-\s]*(\d+)", RegexOptions.IgnoreCase);
            if (!m.Success && nhap.Length > 0)   // gõ tên khách: lấy đơn hoàn tất gần nhất khớp tên (không phân biệt dấu)
            {
                var khop = (await _repo.LayDonHoanTatGanDayAsync()).Where(x => VanBan.Khop(x.khach, nhap)).ToList();
                if (khop.Count == 0) throw new InvalidOperationException("Không có đơn hoàn tất nào của khách \"" + nhap + "\".");
                if (khop.Select(x => x.khach).Distinct().Count() > 1) throw new InvalidOperationException("Có nhiều khách khớp \"" + nhap + "\", vui lòng chọn một đơn trong gợi ý hoặc nhập mã đơn.");
                return await TimDonAsync("DH-" + khop[0].ma);
            }
            string so = m.Success ? m.Groups[1].Value : "";
            if (so.Length == 0 || so.Length >= 9) throw new InvalidOperationException("Vui lòng nhập mã đơn hợp lệ, ví dụ DH-0001.");
            var (don, tt) = await _repo.LayDonAsync(int.Parse(so));
            if (don == null) throw new InvalidOperationException("Không tìm thấy đơn " + maDon!.Trim() + ".");
            if (tt != "DaHoanTat") throw new InvalidOperationException("Đơn " + don.MaHienThi + " chưa hoàn tất hoặc đã hủy nên không đổi hàng được.");
            return don;
        }

        public Task<List<LuaChonDTO>> LaySanPhamDoiAsync() { PhienDangNhap.YeuCauQuyen(ChucNang.DoiTra); return _repo.LaySanPhamDoiAsync(); }
        public Task<List<BienTheDoiDTO>> LayBienTheDoiAsync(int maSanPham) { PhienDangNhap.YeuCauQuyen(ChucNang.DoiTra); return _repo.LayBienTheDoiAsync(maSanPham); }

        // Tính chênh lệch để giao diện hiện trước khi xác nhận (> 0 thu thêm, < 0 hoàn lại)
        public static decimal TinhChenhLech(decimal donGiaTra, int soLuong, decimal? giaThayThe) =>
            giaThayThe == null ? -donGiaTra * soLuong : (giaThayThe.Value - donGiaTra) * soLuong;

        // Đổi 1 mặt hàng lấy nhiều sản phẩm: tổng giá trị hàng đổi phải >= giá trị hàng cũ
        public Task<KetQuaDoiTraDTO> XacNhanNhieuAsync(int maHoaDon, int maChiTietBan, int soLuongTra, string? lyDo, IReadOnlyList<(int maBienThe, int soLuong)> doi)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.DoiTra);
            if (doi == null || doi.Count == 0) throw new InvalidOperationException("Vui lòng chọn ít nhất một sản phẩm thay thế.");
            if (string.IsNullOrWhiteSpace(lyDo)) throw new InvalidOperationException("Vui lòng chọn lý do.");
            return _repo.XacNhanNhieuAsync(PhienDangNhap.NguoiDung!.MaTaiKhoan, maHoaDon, maChiTietBan, soLuongTra, lyDo.Trim(), doi);
        }

        public Task<KetQuaDoiTraDTO> XacNhanAsync(int maHoaDon, int maChiTietBan, int soLuong, string? lyDo, int? maBienTheDoi)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.DoiTra);
            if (maBienTheDoi == null) throw new InvalidOperationException("Cửa hàng chỉ áp dụng đổi hàng, không nhận trả hàng hoàn tiền. Vui lòng chọn sản phẩm thay thế.");
            if (string.IsNullOrWhiteSpace(lyDo)) throw new InvalidOperationException("Vui lòng chọn lý do.");
            return _repo.XacNhanAsync(PhienDangNhap.NguoiDung!.MaTaiKhoan, maHoaDon, maChiTietBan, soLuong, lyDo.Trim(), maBienTheDoi);
        }
    }
}
