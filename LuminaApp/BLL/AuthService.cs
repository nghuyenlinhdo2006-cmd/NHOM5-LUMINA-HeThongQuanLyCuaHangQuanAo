using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class KetQuaDangNhap
    {
        public bool ThanhCong { get; private set; }
        public string ThongBao { get; private set; } = "";
        public TaiKhoanDTO? TaiKhoan { get; private set; }

        public static KetQuaDangNhap Ok(TaiKhoanDTO tk)
        {
            return new KetQuaDangNhap { ThanhCong = true, TaiKhoan = tk };
        }

        public static KetQuaDangNhap That(string thongBao)
        {
            return new KetQuaDangNhap { ThanhCong = false, ThongBao = thongBao };
        }
    }

    public class AuthService
    {
        // Mật khẩu tạm cho các tài khoản mẫu trong LuminaData.sql.
        // Mọi người phải đổi sau khi đăng nhập lần đầu.
        public const string MatKhauMacDinh = "Lumina@123";

        private const string TrangThaiHoatDong = "Đang hoạt động";

        private readonly TaiKhoanRepository _taiKhoanRepository;

        public AuthService(TaiKhoanRepository taiKhoanRepository)
        {
            _taiKhoanRepository = taiKhoanRepository;
        }

        // Gọi 1 lần khi khởi động: tài khoản mẫu còn mật khẩu giữ chỗ
        // sẽ được gán mật khẩu mặc định (đã băm).
        public async Task ThietLapMatKhauMacDinhAsync()
        {
            var danhSach = await _taiKhoanRepository
                .GetChuaThietLapMatKhauAsync(MatKhauHelper.MatKhauChuaThietLap);

            if (danhSach.Count == 0) return;

            foreach (var tk in danhSach)
            {
                tk.MatKhau = MatKhauHelper.BamMatKhau(MatKhauMacDinh);
            }

            await _taiKhoanRepository.SaveChangesAsync();
        }

        public async Task<KetQuaDangNhap> DangNhapAsync(string tenDangNhap, string matKhau)
        {
            const string sai = "Sai tên đăng nhập hoặc mật khẩu.";

            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrEmpty(matKhau)) return KetQuaDangNhap.That(sai);
            var tk = await _taiKhoanRepository.GetByTenDangNhapAsync(tenDangNhap.Trim());

            // Không tiết lộ là sai tên hay sai mật khẩu
            if (tk == null || !MatKhauHelper.KiemTra(matKhau, tk.MatKhau))
            {
                return KetQuaDangNhap.That(sai);
            }

            if (PhanQuyen.ChuanHoa(tk.TrangThai) != PhanQuyen.ChuanHoa(TrangThaiHoatDong))
            {
                return KetQuaDangNhap.That("Tài khoản đang bị khóa hoặc ngừng hoạt động.");
            }

            string tenVaiTro = tk.MaVaiTroNavigation.TenVaiTro;
            if (!PhanQuyen.VaiTroHopLe(tenVaiTro))
            {
                return KetQuaDangNhap.That("Vai trò của tài khoản chưa được phân quyền trong hệ thống.");
            }

            return KetQuaDangNhap.Ok(new TaiKhoanDTO
            {
                MaTaiKhoan = tk.MaTaiKhoan,
                TenDangNhap = tk.TenDangNhap,
                HoTen = tk.HoTen,
                MaVaiTro = tk.MaVaiTro,
                TenVaiTro = tenVaiTro
            });
        }
    }
}
