using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class TonKhoService
    {
        private readonly TonKhoRepository _repo;

        public TonKhoService(TonKhoRepository repo)
        {
            _repo = repo;
        }

        public int DinhMucTon => TonKhoRepository.DinhMucTon;

        public Task<TonKhoTongDTO> TongHopAsync() { PhienDangNhap.YeuCauQuyen(ChucNang.TonKho); return _repo.TongHopAsync(); }
        public Task<LocTonKhoDTO> LayBoLocAsync() { PhienDangNhap.YeuCauQuyen(ChucNang.TonKho); return _repo.LayBoLocAsync(); }
        public Task<List<DongTonKhoDTO>> TimAsync(string? tuKhoa, int? maThuongHieu, int? maMau, int? maCo, int? trangThai = null)
        { PhienDangNhap.YeuCauQuyen(ChucNang.TonKho); return _repo.TimAsync(tuKhoa, maThuongHieu, maMau, maCo, trangThai); }
        public Task<int> KiemKeAsync(int maBienThe, int soThucTe, string? ghiChu)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.TonKho);
            if (soThucTe < 0) throw new InvalidOperationException("Số lượng thực tế không được âm.");
            return _repo.KiemKeAsync(maBienThe, soThucTe, PhienDangNhap.NguoiDung!.MaTaiKhoan, ghiChu);
        }

        public Task<List<LichSuTonDTO>> LichSuAsync(int maBienThe) { PhienDangNhap.YeuCauQuyen(ChucNang.TonKho); return _repo.LichSuAsync(maBienThe); }
    }
}
