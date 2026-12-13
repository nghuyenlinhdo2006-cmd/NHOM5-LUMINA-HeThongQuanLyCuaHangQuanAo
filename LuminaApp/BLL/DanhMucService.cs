using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class DanhMucService
    {
        private readonly DanhMucRepository _repo;

        public DanhMucService(DanhMucRepository repo)
        {
            _repo = repo;
        }

        public Task<List<DanhMucDTO>> LietKeAsync(LoaiDanhMuc loai, string? tuKhoa)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.DanhMuc);
            return _repo.LietKeAsync(loai, tuKhoa);
        }

        private async Task<string> KiemTraTenAsync(LoaiDanhMuc loai, string? ten, int? ma)
        {
            string t = (ten ?? "").Trim();
            if (t.Length == 0) throw new InvalidOperationException("Vui lòng nhập tên.");
            int toiDa = loai == LoaiDanhMuc.ThuongHieu ? 100 : loai == LoaiDanhMuc.MauSac ? 50 : 20;
            if (t.Length > toiDa) throw new InvalidOperationException("Tên tối đa " + toiDa + " ký tự.");
            if (await _repo.TrungTenAsync(loai, t, ma)) throw new InvalidOperationException("Tên \"" + t + "\" đã tồn tại.");
            return t;
        }

        public Task<List<LuaChonDTO>> LayNhaCungCapAsync() { PhienDangNhap.YeuCauQuyen(ChucNang.DanhMuc); return _repo.LayNhaCungCapAsync(); }

        private static void KiemTraNcc(LoaiDanhMuc loai, int? maNcc)
        {
            if (loai == LoaiDanhMuc.ThuongHieu && (maNcc == null || maNcc <= 0)) throw new InvalidOperationException("Vui lòng chọn nhà cung cấp của thương hiệu.");
        }

        public async Task ThemAsync(LoaiDanhMuc loai, string? ten, int? maNcc = null)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.DanhMuc);
            KiemTraNcc(loai, maNcc);
            await _repo.ThemAsync(loai, await KiemTraTenAsync(loai, ten, null), maNcc);
        }

        public async Task SuaAsync(LoaiDanhMuc loai, int ma, string? ten, int? maNcc = null)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.DanhMuc);
            KiemTraNcc(loai, maNcc);
            await _repo.SuaAsync(loai, ma, await KiemTraTenAsync(loai, ten, ma), maNcc);
        }

        public Task DoiTrangThaiAsync(LoaiDanhMuc loai, int ma, bool hoatDong)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.DanhMuc);
            return _repo.DoiTrangThaiAsync(loai, ma, hoatDong);
        }
    }
}
