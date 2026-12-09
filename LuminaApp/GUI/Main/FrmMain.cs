using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DAL;
using LuminaApp.DAL.Repositories;
using LuminaApp.GUI.Controls;
using LuminaApp.GUI.Views.BanHang;
using LuminaApp.GUI.Views.DonHang;
using LuminaApp.GUI.Views.NguoiDung;
using LuminaApp.GUI.Views.TongQuan;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LuminaApp.GUI.Main
{
    // Giao diện nằm trong FrmMain.Designer.cs (mở tab [Design] để kéo thả).
    // File này chỉ chứa xử lý: ẩn/hiện menu theo vai trò, mở màn hình chức năng.
    public partial class FrmMain : Form
    {
        private readonly Dictionary<ChucNang, MucMenu> _nutMenu = new Dictionary<ChucNang, MucMenu>();

        // Dịch vụ của Linh (tổng quan, người dùng). Tạo từ DbContextOptions đã đăng ký sẵn
        // nên không cần sửa Program.cs.
        private readonly NguoiDungService _nguoiDungService;
        private readonly TongQuanService _tongQuanService;
        private readonly BanHangService _banHangService;
        private readonly DonHangService _donHangService;

        public FrmMain(IServiceProvider services)
        {
            var options = services.GetRequiredService<DbContextOptions<AppDbContext>>();
            _nguoiDungService = new NguoiDungService(new NguoiDungRepository(options));
            _tongQuanService = new TongQuanService(new TongQuanRepository(options));
            _banHangService = new BanHangService(new BanHangRepository(options));
            _donHangService = new DonHangService(new DonHangRepository(options));

            var user = PhienDangNhap.NguoiDung
                ?? throw new InvalidOperationException("Chưa đăng nhập.");

            InitializeComponent();
            GiaoDien.ApDungFont(this);   // dùng font chung của app (Inter nếu có)

            Text = "Lumina - " + user.TenVaiTro;
            lblNguoiDung.Text = user.HoTen + "  ·  " + user.TenVaiTro;

            // Logo: nới rộng thanh menu, đặt dòng mô tả ngay dưới tên (tránh chồng chữ khi DPI/font lớn)
            pnlMenu.Width = 252;
            pnlLogo.Height = 88;
            lblLogoIcon.Top = 24;
            lblLogoTen.Top = 20;
            lblLogoMoTa.Top = lblLogoTen.Bottom;
            lblLogoTen.SizeChanged += (s, e) => lblLogoMoTa.Top = lblLogoTen.Bottom;
            foreach (Control c in flpMenu.Controls) c.Width = 224;

            // Kẻ đường viền mảnh giữa các khu vực (Designer không vẽ được đường kẻ)
            VeVien(pnlMenu, (g, p) => g.DrawLine(p, pnlMenu.Width - 1, 0, pnlMenu.Width - 1, pnlMenu.Height));
            VeVien(pnlChan, (g, p) => g.DrawLine(p, 12, 0, pnlChan.Width - 12, 0));
            VeVien(pnlLogo, (g, p) => g.DrawLine(p, 16, pnlLogo.Height - 1, pnlLogo.Width - 16, pnlLogo.Height - 1));
            // Chia nhóm rõ ràng: mỗi nhóm có đường kẻ ngăn cách phía trên (trừ nhóm đầu)
            foreach (var nhom in new[] { lblNhomGiaoDich, lblNhomVanHanh })
            {
                nhom.Margin = new Padding(0, 14, 0, 2);
                nhom.Height = 40;
                var n = nhom;
                VeVien(n, (g, p) => g.DrawLine(p, 0, 6, n.Width, 6));
            }
            lblNhomCuaHang.Margin = new Padding(0, 6, 0, 2);
            VeVien(pnlTop, (g, p) => g.DrawLine(p, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1));
            VeVien(pnlTrangThai, (g, p) => g.DrawLine(p, 0, 0, pnlTrangThai.Width, 0));
            pnlTop.Resize += (s, e) => XepThanhTren();
            lblNguoiDung.SizeChanged += (s, e) => XepThanhTren();
            XepThanhTren();

            GanMenu();
            Load += (s, e) => { MoChucNang(ChucNang.TongQuan); _ = KiemTraKetNoiAsync(services); };
        }

        private static void VeVien(Control c, Action<Graphics, Pen> ve)
        {
            c.Paint += (s, e) =>
            {
                using var pen = new Pen(GiaoDien.Vien);
                ve(e.Graphics, pen);
            };
        }

        // Giữ tên người dùng nằm sát bên trái nút Đổi mật khẩu
        private void XepThanhTren()
        {
            lblNguoiDung.Location = new Point(btnDoiMatKhau.Left - lblNguoiDung.Width - 20, 17);
        }

        // Gắn mục menu với chức năng, ẩn mục không đúng vai trò, ẩn nhóm không còn mục nào
        private void GanMenu()
        {
            _nutMenu[ChucNang.TongQuan] = mnuTongQuan;
            _nutMenu[ChucNang.QuanLySanPham] = mnuSanPham;
            _nutMenu[ChucNang.KhachHang] = mnuKhachHang;
            _nutMenu[ChucNang.NhaCungCap] = mnuNhaCungCap;
            _nutMenu[ChucNang.NhapKho] = mnuNhapKho;
            _nutMenu[ChucNang.BanHang] = mnuBanHang;
            _nutMenu[ChucNang.DonHang] = mnuDonHang;
            _nutMenu[ChucNang.DoiTra] = mnuDoiTra;
            _nutMenu[ChucNang.TonKho] = mnuTonKho;
            _nutMenu[ChucNang.BaoCao] = mnuBaoCao;
            _nutMenu[ChucNang.QuanLyTaiKhoan] = mnuNguoiDung;

            foreach (var (chucNang, nut) in _nutMenu)
            {
                ChucNang cn = chucNang;
                nut.Visible = PhienDangNhap.CoQuyen(cn);
                nut.Click += (s, e) => MoChucNang(cn);
            }

            // Lưu ý: không đọc nut.Visible ở đây (form chưa hiện nên luôn trả về false)
            bool Co(params ChucNang[] ds) => ds.Any(PhienDangNhap.CoQuyen);
            lblNhomCuaHang.Visible = Co(ChucNang.TongQuan, ChucNang.QuanLySanPham, ChucNang.KhachHang, ChucNang.NhaCungCap);
            lblNhomGiaoDich.Visible = Co(ChucNang.NhapKho, ChucNang.BanHang, ChucNang.DonHang, ChucNang.DoiTra);
            lblNhomVanHanh.Visible = Co(ChucNang.TonKho, ChucNang.BaoCao, ChucNang.QuanLyTaiKhoan);
        }

        // Kiểm tra kết nối thật tới SQL Server và hiện kết quả ở thanh trạng thái
        private async Task KiemTraKetNoiAsync(IServiceProvider services)
        {
            lblKetNoi.ForeColor = GiaoDien.Muted;
            lblKetNoi.Text = "●  Đang kết nối cơ sở dữ liệu...";
            try
            {
                var options = services.GetRequiredService<DbContextOptions<AppDbContext>>();
                using var db = new AppDbContext(options);
                bool ok = await db.Database.CanConnectAsync();
                string ten = db.Database.GetDbConnection().Database;
                lblKetNoi.ForeColor = ok ? GiaoDien.Xanh : GiaoDien.Do;
                lblKetNoi.Text = ok ? "●  Đã kết nối SQL Server  •  CSDL " + ten : "●  Không kết nối được cơ sở dữ liệu";
            }
            catch
            {
                lblKetNoi.ForeColor = GiaoDien.Do;
                lblKetNoi.Text = "●  Không kết nối được cơ sở dữ liệu";
            }
        }

        private void btnDoiMatKhau_Click(object? sender, EventArgs e)
        {
            using (var dlg = new DlgDoiMatKhau(_nguoiDungService)) dlg.ShowDialog(this);
        }

        private void btnDangXuat_Click(object? sender, EventArgs e)
        {
            PhienDangNhap.DangXuat();
            Application.Restart();   // mở lại từ màn hình đăng nhập
        }

        // Đưa một UserControl vào vùng nội dung (thay màn hình cũ)
        private void HienThi(Control view)
        {
            foreach (Control c in pnlNoiDung.Controls.Cast<Control>().ToList())
            {
                pnlNoiDung.Controls.Remove(c);
                c.Dispose();
            }
            view.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(view);
        }

        private void HienThiThongBao(string noiDung)
        {
            HienThi(new Label
            {
                TextAlign = ContentAlignment.MiddleCenter, ForeColor = GiaoDien.Muted, BackColor = GiaoDien.Nen,
                Font = new Font(GiaoDien.Font, 12), Text = noiDung
            });
        }

        // Đánh dấu mục menu đang mở và cập nhật đường dẫn "Cửa hàng / ..."
        private void DanhDauMenu(ChucNang chucNang)
        {
            foreach (var (cn, nut) in _nutMenu)
            {
                nut.DangChon = cn == chucNang;
                nut.Invalidate();
            }
            lblDuongDan.Text = "Cửa hàng  /  " + PhanQuyen.TenHienThi(chucNang);
        }

        // Nơi mỗi thành viên gắn form chức năng của mình.
        // Luôn kiểm tra quyền trước khi mở (phòng trường hợp gọi từ nơi khác).
        private void MoChucNang(ChucNang chucNang)
        {
            if (!PhienDangNhap.CoQuyen(chucNang))
            {
                MessageBox.Show("Bạn không có quyền sử dụng chức năng này.", "Lumina",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DanhDauMenu(chucNang);

            switch (chucNang)
            {
                case ChucNang.TongQuan:
                    HienThi(new UcTongQuan(_tongQuanService));
                    break;

                case ChucNang.DonHang:
                    HienThi(new UcDonHang(_donHangService));
                    break;

                case ChucNang.BanHang:
                    HienThi(new UcBanHang(_banHangService));
                    break;

                case ChucNang.QuanLyTaiKhoan:
                    HienThi(new UcNguoiDung(_nguoiDungService));
                    break;

                // Ví dụ khi có form nhà cung cấp:
                // case ChucNang.NhaCungCap:
                //     HienThi(new UcNhaCungCap(...));
                //     break;

                default:
                    HienThiThongBao("Chức năng \"" + PhanQuyen.TenHienThi(chucNang)
                                    + "\" đang được phát triển.");
                    break;
            }
        }
    }
}
