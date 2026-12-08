using System.Text.RegularExpressions;
using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    // Nghiệp vụ người dùng. Lỗi nghiệp vụ -> InvalidOperationException (thông báo hiển thị được),
    // thiếu quyền -> UnauthorizedAccessException.
    public class NguoiDungService
    {
        public const string HoatDong = "Đang hoạt động";
        public const string Khoa = "Ngừng hoạt động";

        private readonly NguoiDungRepository _repo;

        public NguoiDungService(NguoiDungRepository repo)
        {
            _repo = repo;
        }

        public Task<List<VaiTroDTO>> GetVaiTroAsync() => _repo.GetVaiTroAsync();

        public Task<List<TaiKhoanDTO>> TimKiemAsync(string? tuKhoa, int? maVaiTro, string? trangThai)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);
            return _repo.TimKiemAsync(tuKhoa, maVaiTro, trangThai);
        }

        public static void KiemTraMatKhau(string matKhau)
        {
            if (matKhau == null || matKhau.Length < 6)
                throw new InvalidOperationException("Mật khẩu phải có ít nhất 6 ký tự.");
        }

        private async Task KiemTraAsync(TaiKhoanDTO u, int? boQua)
        {
            if (string.IsNullOrWhiteSpace(u.HoTen)) throw new InvalidOperationException("Họ tên không được để trống.");
            if (u.MaVaiTro <= 0) throw new InvalidOperationException("Vui lòng chọn vai trò.");
            if (!string.IsNullOrWhiteSpace(u.Sdt) && !Regex.IsMatch(u.Sdt.Trim(), @"^0\d{9,10}$"))
                throw new InvalidOperationException("Số điện thoại không hợp lệ (10-11 số, bắt đầu bằng 0).");
            if (!string.IsNullOrWhiteSpace(u.Email))
            {
                if (!Regex.IsMatch(u.Email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    throw new InvalidOperationException("Email không hợp lệ.");
                if (await _repo.EmailTonTaiAsync(u.Email.Trim(), boQua))
                    throw new InvalidOperationException("Email đã được dùng cho tài khoản khác.");
            }
        }

        private static void ChuanHoa(TaiKhoanDTO u)
        {
            u.HoTen = u.HoTen.Trim();
            u.Email = string.IsNullOrWhiteSpace(u.Email) ? null : u.Email.Trim();
            u.Sdt = string.IsNullOrWhiteSpace(u.Sdt) ? null : u.Sdt.Trim();
        }

        public async Task<int> ThemAsync(TaiKhoanDTO u, string matKhau)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);
            u.TenDangNhap = (u.TenDangNhap ?? "").Trim();
            if (!Regex.IsMatch(u.TenDangNhap, @"^[A-Za-z0-9_.]{3,50}$"))
                throw new InvalidOperationException("Tên đăng nhập 3-50 ký tự, chỉ gồm chữ không dấu, số, '_' hoặc '.'.");
            if (await _repo.TenDangNhapTonTaiAsync(u.TenDangNhap))
                throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
            KiemTraMatKhau(matKhau);
            await KiemTraAsync(u, null);
            ChuanHoa(u);
            u.TrangThai = HoatDong;
            return await _repo.ThemAsync(u, MatKhauHelper.BamMatKhau(matKhau));
        }

        public async Task SuaAsync(TaiKhoanDTO u)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);
            var cu = await _repo.GetByIdAsync(u.MaTaiKhoan) ?? throw new InvalidOperationException("Không tìm thấy tài khoản.");
            await KiemTraAsync(u, u.MaTaiKhoan);
            ChuanHoa(u);
            if (cu.TenVaiTro == VaiTro.Admin && cu.DangHoatDong && cu.MaVaiTro != u.MaVaiTro
                && await _repo.DemAdminHoatDongAsync(u.MaTaiKhoan) == 0)
                throw new InvalidOperationException("Không thể đổi vai trò của Admin duy nhất đang hoạt động.");
            await _repo.SuaAsync(u);
        }

        public async Task DatLaiMatKhauAsync(int id, string matKhauMoi)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);
            KiemTraMatKhau(matKhauMoi);
            await _repo.DatMatKhauAsync(id, MatKhauHelper.BamMatKhau(matKhauMoi));
        }

        public async Task DatKhoaAsync(int id, bool khoa)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);
            var u = await _repo.GetByIdAsync(id) ?? throw new InvalidOperationException("Không tìm thấy tài khoản.");
            if (khoa)
            {
                if (id == PhienDangNhap.NguoiDung?.MaTaiKhoan)
                    throw new InvalidOperationException("Không thể khóa chính tài khoản đang đăng nhập.");
                if (u.TenVaiTro == VaiTro.Admin && u.DangHoatDong && await _repo.DemAdminHoatDongAsync(id) == 0)
                    throw new InvalidOperationException("Không thể khóa Admin duy nhất đang hoạt động.");
            }
            await _repo.DatTrangThaiAsync(id, khoa ? Khoa : HoatDong);
        }

        // Chưa có giao dịch -> xóa hẳn; đã có -> chuyển Ngừng hoạt động (BR04). Trả về true nếu xóa thật.
        public async Task<bool> XoaHoacNgungAsync(int id)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.QuanLyTaiKhoan);
            if (id == PhienDangNhap.NguoiDung?.MaTaiKhoan)
                throw new InvalidOperationException("Không thể xóa chính tài khoản đang đăng nhập.");
            var u = await _repo.GetByIdAsync(id) ?? throw new InvalidOperationException("Không tìm thấy tài khoản.");
            if (u.TenVaiTro == VaiTro.Admin && u.DangHoatDong && await _repo.DemAdminHoatDongAsync(id) == 0)
                throw new InvalidOperationException("Không thể xóa Admin duy nhất đang hoạt động.");
            if (await _repo.DaPhatSinhGiaoDichAsync(id))
            {
                await _repo.DatTrangThaiAsync(id, Khoa);
                return false;
            }
            await _repo.XoaAsync(id);
            return true;
        }

        // Mọi vai trò đều đổi được mật khẩu của chính mình
        public async Task DoiMatKhauAsync(string? matKhauCu, string? matKhauMoi, string? xacNhan)
        {
            var toi = PhienDangNhap.NguoiDung ?? throw new UnauthorizedAccessException("Bạn chưa đăng nhập.");
            if (string.IsNullOrEmpty(matKhauCu) || string.IsNullOrEmpty(matKhauMoi))
                throw new InvalidOperationException("Vui lòng nhập đầy đủ mật khẩu.");
            if (matKhauMoi != xacNhan) throw new InvalidOperationException("Mật khẩu xác nhận không khớp.");
            KiemTraMatKhau(matKhauMoi);
            string? hash = await _repo.GetMatKhauAsync(toi.MaTaiKhoan);
            if (hash == null || !MatKhauHelper.KiemTra(matKhauCu, hash))
                throw new InvalidOperationException("Mật khẩu hiện tại không đúng.");
            await _repo.DatMatKhauAsync(toi.MaTaiKhoan, MatKhauHelper.BamMatKhau(matKhauMoi));
        }
    }
}
