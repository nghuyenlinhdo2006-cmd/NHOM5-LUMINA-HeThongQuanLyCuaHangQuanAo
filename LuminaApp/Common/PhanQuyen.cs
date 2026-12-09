using System.Text;

namespace LuminaApp.Common
{
    // Tên vai trò phải khớp đúng với cột TenVaiTro trong bảng tblVaiTro
    public static class VaiTro
    {
        public const string Admin = "Admin";
        public const string NhanVienKho = "Nhân viên kho";
        public const string NhanVienBanHang = "Nhân viên bán hàng";
        public const string KeToan = "Kế toán";
    }

    // Danh sách chức năng của hệ thống. Thêm chức năng mới thì thêm vào đây
    // rồi khai báo quyền trong PhanQuyen bên dưới.
    public enum ChucNang
    {
        TongQuan,
        QuanLyTaiKhoan,
        QuanLySanPham,
        NhaCungCap,
        NhapKho,
        TonKho,
        BanHang,
        DonHang,
        DoiTra,
        KhachHang,
        BaoCao
    }

    public static class PhanQuyen
    {
        // Chuẩn hóa chuỗi tiếng Việt để so sánh không bị lệch dạng Unicode
        public static string ChuanHoa(string? s)
        {
            return (s ?? "").Trim().Normalize(NormalizationForm.FormC);
        }

        private static readonly Dictionary<string, HashSet<ChucNang>> _quyen =
            new Dictionary<string, HashSet<ChucNang>>(StringComparer.OrdinalIgnoreCase)
            {
                // Admin: toàn quyền
                [ChuanHoa(VaiTro.Admin)] = new HashSet<ChucNang>((ChucNang[])Enum.GetValues(typeof(ChucNang))),

                // Nhân viên kho: nhập hàng và tồn kho
                [ChuanHoa(VaiTro.NhanVienKho)] = new HashSet<ChucNang>
                {
                    ChucNang.TongQuan,
                    ChucNang.QuanLySanPham,
                    ChucNang.NhaCungCap,
                    ChucNang.NhapKho,
                    ChucNang.TonKho
                },

                // Nhân viên bán hàng: đặt hàng, bán hàng, đổi trả
                [ChuanHoa(VaiTro.NhanVienBanHang)] = new HashSet<ChucNang>
                {
                    ChucNang.TongQuan,
                    ChucNang.BanHang,
                    ChucNang.DonHang,
                    ChucNang.DoiTra,
                    ChucNang.KhachHang
                },

                // Kế toán: doanh thu và thống kê
                [ChuanHoa(VaiTro.KeToan)] = new HashSet<ChucNang>
                {
                    ChucNang.TongQuan,
                    ChucNang.BaoCao
                }
            };

        public static bool CoQuyen(string? tenVaiTro, ChucNang chucNang)
        {
            return _quyen.TryGetValue(ChuanHoa(tenVaiTro), out var ds) && ds.Contains(chucNang);
        }

        public static bool VaiTroHopLe(string? tenVaiTro)
        {
            return _quyen.ContainsKey(ChuanHoa(tenVaiTro));
        }

        public static IEnumerable<ChucNang> LayDanhSach(string? tenVaiTro)
        {
            if (_quyen.TryGetValue(ChuanHoa(tenVaiTro), out var ds))
            {
                foreach (ChucNang cn in Enum.GetValues(typeof(ChucNang)))
                {
                    if (ds.Contains(cn)) yield return cn;
                }
            }
        }

        public static string TenHienThi(ChucNang chucNang)
        {
            switch (chucNang)
            {
                case ChucNang.TongQuan: return "Tổng quan";
                case ChucNang.QuanLyTaiKhoan: return "Quản lý người dùng";
                case ChucNang.QuanLySanPham: return "Sản phẩm";
                case ChucNang.NhaCungCap: return "Nhà cung cấp";
                case ChucNang.NhapKho: return "Nhập kho";
                case ChucNang.TonKho: return "Tồn kho";
                case ChucNang.BanHang: return "Bán hàng";
                case ChucNang.DonHang: return "Đơn hàng";
                case ChucNang.DoiTra: return "Đổi trả";
                case ChucNang.KhachHang: return "Khách hàng";
                case ChucNang.BaoCao: return "Báo cáo / thống kê";
                default: return chucNang.ToString();
            }
        }
    }
}
