using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class BanHangService
    {
        public const string TienMat = "TienMat";
        public const string ChuyenKhoan = "ChuyenKhoan";
        public const string The = "The";

        private readonly BanHangRepository _repo;

        public BanHangService(BanHangRepository repo)
        {
            _repo = repo;
        }

        public Task<List<SanPhamBanDTO>> TimSanPhamAsync(string? tuKhoa)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.BanHang);
            return _repo.TimSanPhamAsync(tuKhoa);
        }

        public Task<List<BienTheBanDTO>> LayBienTheAsync(int maSanPham)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.BanHang);
            return _repo.LayBienTheAsync(maSanPham);
        }

        public Task<List<KhachBanDTO>> LayKhachHangAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.BanHang);
            return _repo.LayKhachHangAsync();
        }

        public Task<int> LuuDonAsync(int? maKhachHang, IReadOnlyList<DongGioDTO> gio, decimal giamGia, string phuongThuc, bool hoanTat)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.BanHang);
            if (gio.Count == 0) throw new InvalidOperationException("Giỏ hàng đang trống.");
            if (giamGia < 0) throw new InvalidOperationException("Giảm giá không hợp lệ.");
            int maTk = PhienDangNhap.NguoiDung!.MaTaiKhoan;
            return _repo.LuuDonAsync(maTk, maKhachHang, gio, giamGia, phuongThuc, hoanTat);
        }
    }
}
