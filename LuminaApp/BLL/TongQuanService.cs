using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class TongQuanService
    {
        private readonly TongQuanRepository _repo;

        public TongQuanService(TongQuanRepository repo)
        {
            _repo = repo;
        }

        public int DinhMucTon => TongQuanRepository.DinhMucTon;

        public Task<TongQuanDTO> LayAsync(int soNgay = 7)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.TongQuan);
            return _repo.LayAsync(soNgay);
        }
    }
}
