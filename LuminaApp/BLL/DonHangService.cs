using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class DonHangService
    {
        private readonly DonHangRepository _repo;

        public DonHangService(DonHangRepository repo)
        {
            _repo = repo;
        }

        public Task<List<DonHangDTO>> TimAsync(string? tuKhoa, DateTime? ngay, string? trangThai)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DonHang);
            return _repo.TimAsync(tuKhoa, ngay, trangThai);
        }

        public Task<List<DongDonHangDTO>> LayChiTietAsync(int maHoaDon)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DonHang);
            return _repo.LayChiTietAsync(maHoaDon);
        }

        public Task HuyAsync(int maHoaDon, string? lyDo)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.HuyDon);
            if (string.IsNullOrWhiteSpace(lyDo))
                throw new InvalidOperationException("Vui lòng nhập lý do hủy đơn.");
            return _repo.HuyAsync(maHoaDon, lyDo.Trim());
        }

        public Task XacNhanAsync(int maHoaDon)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.DonHang);
            return _repo.XacNhanAsync(maHoaDon, PhienDangNhap.NguoiDung!.MaTaiKhoan);
        }
    }
}
