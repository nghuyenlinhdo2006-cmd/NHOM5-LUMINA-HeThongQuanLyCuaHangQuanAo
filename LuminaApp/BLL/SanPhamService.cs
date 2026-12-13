using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class SanPhamService
    {
        private readonly SanPhamRepository _repo;

        public SanPhamService(SanPhamRepository repo)
        {
            _repo = repo;
        }

        private static void Quyen() => PhienDangNhap.YeuCauQuyen(ChucNang.QuanLySanPham);
        private static void QuyenGhi() => PhienDangNhap.YeuCauQuyenGhi(ChucNang.QuanLySanPham);

        public Task<List<SanPhamQLDTO>> TimAsync(string? tuKhoa, int? maThuongHieu, bool? dangBan) { Quyen(); return _repo.TimAsync(tuKhoa, maThuongHieu, dangBan); }
        public Task<List<LuaChonDTO>> LayThuongHieuAsync(bool chiHoatDong) { Quyen(); return _repo.LayThuongHieuAsync(chiHoatDong); }
        public Task<List<LuaChonDTO>> LayMauAsync() { Quyen(); return _repo.LayMauAsync(); }
        public Task<List<LuaChonDTO>> LayCoAsync() { Quyen(); return _repo.LayCoAsync(); }
        public Task<List<BienTheQLDTO>> LayBienTheAsync(int maSanPham) { Quyen(); return _repo.LayBienTheAsync(maSanPham); }

        private static string KiemTraTen(string? ten)
        {
            string t = (ten ?? "").Trim();
            if (t.Length == 0) throw new InvalidOperationException("Vui lòng nhập tên sản phẩm.");
            if (t.Length > 150) throw new InvalidOperationException("Tên sản phẩm tối đa 150 ký tự.");
            return t;
        }

        public Task<int> ThemAsync(string? ten, int maThuongHieu)
        {
            QuyenGhi();
            if (maThuongHieu <= 0) throw new InvalidOperationException("Vui lòng chọn thương hiệu.");
            return _repo.ThemAsync(KiemTraTen(ten), maThuongHieu);
        }

        public Task SuaAsync(int ma, string? ten, int maThuongHieu, decimal? gia)
        {
            QuyenGhi();
            if (maThuongHieu <= 0) throw new InvalidOperationException("Vui lòng chọn thương hiệu.");
            if (gia != null && (gia <= 0 || gia > 1_000_000_000m)) throw new InvalidOperationException("Giá bán phải lớn hơn 0 và không vượt quá 1.000.000.000 ₫.");
            return _repo.SuaAsync(ma, KiemTraTen(ten), maThuongHieu, gia);
        }

        public Task DoiTrangThaiAsync(int ma, bool dangBan) { QuyenGhi(); return _repo.DoiTrangThaiAsync(ma, dangBan); }

        public Task<int> LayMaTiepTheoAsync() { Quyen(); return _repo.LayMaTiepTheoAsync(); }

        public Task XoaAsync(int ma) { QuyenGhi(); return _repo.XoaAsync(ma); }

        public Task<(int them, int boQua)> ThemNhieuBienTheAsync(int maSanPham, IReadOnlyList<(int maMau, int maCo)> cacCap, decimal giaBan, decimal giaNhap)
        {
            QuyenGhi();
            if (cacCap.Count == 0) throw new InvalidOperationException("Vui lòng tick ít nhất một biến thể (màu - cỡ) chưa có.");
            if (giaBan <= 0) throw new InvalidOperationException("Giá bán phải lớn hơn 0.");
            if (giaBan > 1_000_000_000m || giaNhap > 1_000_000_000m) throw new InvalidOperationException("Giá không được vượt quá 1.000.000.000 ₫.");
            if (giaNhap <= 0) throw new InvalidOperationException("Giá nhập là bắt buộc và phải lớn hơn 0.");
            if (giaNhap > giaBan) throw new InvalidOperationException("Giá nhập không được lớn hơn giá bán.");
            return _repo.ThemNhieuBienTheAsync(maSanPham, cacCap, giaBan, giaNhap);
        }

        public Task SuaGiaBienTheAsync(int maBienThe, decimal giaBan, decimal giaNhap)
        {
            QuyenGhi();
            if (giaBan <= 0) throw new InvalidOperationException("Giá bán phải lớn hơn 0.");
            if (giaBan > 1_000_000_000m || giaNhap > 1_000_000_000m) throw new InvalidOperationException("Giá không được vượt quá 1.000.000.000 ₫.");
            if (giaNhap <= 0) throw new InvalidOperationException("Giá nhập là bắt buộc và phải lớn hơn 0.");
            if (giaNhap > giaBan) throw new InvalidOperationException("Giá nhập không được lớn hơn giá bán.");
            return _repo.SuaGiaBienTheAsync(maBienThe, giaBan, giaNhap);
        }

        public Task ThemBienTheAsync(int maSanPham, int maMau, int maCo, decimal giaBan, decimal giaNhap)
        {
            QuyenGhi();
            if (maMau <= 0 || maCo <= 0) throw new InvalidOperationException("Vui lòng chọn màu sắc và kích cỡ.");
            if (giaBan <= 0) throw new InvalidOperationException("Giá bán phải lớn hơn 0.");
            if (giaBan > 1_000_000_000m || giaNhap > 1_000_000_000m) throw new InvalidOperationException("Giá không được vượt quá 1.000.000.000 ₫.");
            if (giaNhap <= 0) throw new InvalidOperationException("Giá nhập là bắt buộc và phải lớn hơn 0.");
            if (giaNhap > giaBan) throw new InvalidOperationException("Giá nhập không được lớn hơn giá bán.");
            return _repo.ThemBienTheAsync(maSanPham, maMau, maCo, giaBan, giaNhap);
        }
    }
}
