using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class BaoCaoService
    {
        private readonly BaoCaoRepository _repo;

        public BaoCaoService(BaoCaoRepository repo)
        {
            _repo = repo;
        }

        public Task<BaoCaoDTO> LayAsync(DateTime tuNgay, DateTime denNgay, string nhom)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.BaoCao);
            if (denNgay < tuNgay) throw new ArgumentException("Ngày kết thúc phải sau ngày bắt đầu.");
            return _repo.LayAsync(tuNgay, denNgay, nhom);
        }
    }
}
