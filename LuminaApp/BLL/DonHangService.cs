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

        public Task HuyAsync(int maHoaDon)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DonHang);
            return _repo.HuyAsync(maHoaDon);
        }
    }
}
