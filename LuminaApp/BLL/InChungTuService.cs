using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    // Lấy dữ liệu để in chứng từ; kiểm tra quyền XEM chức năng tương ứng (BR05)
    public class InChungTuService
    {
        private readonly ChungTuInRepository _repo;
        public InChungTuService(ChungTuInRepository repo) { _repo = repo; }

        public async Task<ChungTuInDTO> HoaDonAsync(int maHoaDon)
        {
            if (!PhienDangNhap.CoQuyen(ChucNang.DonHang)) PhienDangNhap.YeuCauQuyen(ChucNang.BanHang);
            var d = await _repo.HoaDonAsync(maHoaDon);
            d.KhoK80 = true;   // hóa đơn đưa khách in trên giấy bill 80 mm
            return d;
        }

        public Task<ChungTuInDTO> PhieuNhapAsync(int maPhieu)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.NhapKho);
            return _repo.PhieuNhapAsync(maPhieu);
        }

        public Task<ChungTuInDTO> PhieuDoiTraAsync(int maPhieu)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DoiTra);
            return _repo.PhieuDoiTraAsync(maPhieu);
        }
    }
}
