using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class NhapKhoService
    {
        private readonly NhapKhoRepository _repo;
        public NhapKhoService(NhapKhoRepository repo) { _repo = repo; }

        public Task<List<NccNhapDTO>> LayNhaCungCapAsync() { PhienDangNhap.YeuCauQuyen(ChucNang.NhapKho); return _repo.LayNhaCungCapAsync(); }
        public Task<List<LuaChonDTO>> LaySanPhamAsync(int? maNcc = null) { PhienDangNhap.YeuCauQuyen(ChucNang.NhapKho); return _repo.LaySanPhamAsync(maNcc); }
        public Task<List<BienTheNhapDTO>> LayBienTheAsync(int maSanPham) { PhienDangNhap.YeuCauQuyen(ChucNang.NhapKho); return _repo.LayBienTheAsync(maSanPham); }
        public Task<int> MaDuKienAsync() { PhienDangNhap.YeuCauQuyen(ChucNang.NhapKho); return _repo.MaDuKienAsync(); }
        public Task<List<PhieuNhapDTO>> LayDanhSachAsync() { PhienDangNhap.YeuCauQuyen(ChucNang.NhapKho); return _repo.LayDanhSachAsync(); }

        public Task<int> LuuAsync(int? maNcc, DateTime ngay, List<DongNhapDTO> dong, bool xacNhan, string? ghiChu = null)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.NhapKho);
            if (maNcc == null) throw new InvalidOperationException("Vui lòng chọn nhà cung cấp.");
            if (dong.Count == 0) throw new InvalidOperationException("Phiếu nhập chưa có sản phẩm nào.");
            if (dong.Any(d => d.SoLuong <= 0)) throw new InvalidOperationException("Số lượng nhập phải lớn hơn 0.");
            if (dong.Any(d => d.DonGia <= 0)) throw new InvalidOperationException("Giá nhập là bắt buộc và phải lớn hơn 0.");
            // ngày chọn + giờ hiện tại để phiếu cùng ngày sắp xếp đúng thứ tự
            DateTime thoiDiem = ngay.Date == DateTime.Today ? DateTime.Now : ngay.Date;
            return _repo.LuuAsync(PhienDangNhap.NguoiDung!.MaTaiKhoan, maNcc.Value, thoiDiem, dong, xacNhan, ghiChu);
        }

        public Task XacNhanPhieuAsync(int maPhieu)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.NhapKho);
            return _repo.XacNhanPhieuAsync(PhienDangNhap.NguoiDung!.MaTaiKhoan, maPhieu);
        }
    }
}
