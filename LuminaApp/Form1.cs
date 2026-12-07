using LuminaApp.BLL;
using LuminaApp.GUI;

namespace LuminaApp
{
    public partial class Form1 : Form
    {
        // ------------------------------------------------------------------
        //  ĐĂNG KÝ MÀN HÌNH: key = Name của mục menu trong Form1.Designer.cs.
        //  Làm xong UserControl nào thì thêm một dòng vào đây.
        //  Mục chưa đăng ký sẽ hiện trang tạm "(đang xây dựng)".
        // ------------------------------------------------------------------
        private readonly Dictionary<string, Func<Control>> pageFactories;

        // Giữ lại các trang đã mở để chuyển qua lại không bị mất dữ liệu đang nhập
        private readonly Dictionary<string, Control> pageCache = new Dictionary<string, Control>();
        private readonly SupplierService _supplierService;
        //public Form1(SupplierService supplierService)
        //{
        //    InitializeComponent();
        //    _supplierService = supplierService;

        //    // Bo góc ô logo (Designer không bo góc được nên làm bằng code)
        //    lblLogoIcon.SizeChanged += (s, e) => Gfx.RoundCorners(lblLogoIcon, 8);
        //    Gfx.RoundCorners(lblLogoIcon, 8);

        //    NavigateTo(mnuTongQuan);   // trang mở đầu
        //}
        public Form1(SupplierService supplierService)
        {
            InitializeComponent();

            _supplierService = supplierService;

            pageFactories = new Dictionary<string, Func<Control>>
    {
        { "mnuNhaCungCap", () => new ucSuppliers(_supplierService) },
    };

            lblLogoIcon.SizeChanged += (s, e) => Gfx.RoundCorners(lblLogoIcon, 8);
            Gfx.RoundCorners(lblLogoIcon, 8);

            NavigateTo(mnuTongQuan);
        }
        // Dùng sau khi đăng nhập để hiện đúng tên người dùng / chi nhánh
        public void SetUserInfo(string userName, string branchName)
        {
            lblNguoiDung.Text = userName;
            lblChiNhanh.Text = branchName;
        }

        // Tất cả mục menu (trừ Đăng xuất) dùng chung một sự kiện Click
        private void mnu_Click(object sender, EventArgs e)
        {
            if (sender is SidebarItem item)
                NavigateTo(item);
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "LUMINA",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Close();
        }

        // =====================================================================
        //  ĐIỀU HƯỚNG: bấm menu -> đổi nội dung vùng Màn hình chính
        // =====================================================================
        public void NavigateTo(SidebarItem item)
        {
            // Tô sáng mục đang chọn
            foreach (Control c in flpMenu.Controls)
            {
                if (c is SidebarItem mi)
                    mi.Selected = (mi == item);
            }

            lblDuongDan.Text = item.Section + " / " + item.Text;

            // Lấy trang từ cache, chưa có thì tạo mới
            if (!pageCache.TryGetValue(item.Name, out Control page))
            {
                page = pageFactories.TryGetValue(item.Name, out Func<Control> factory)
                    ? factory()
                    : new PlaceholderPage(item.Text);
                page.Dock = DockStyle.Fill;
                pageCache[item.Name] = page;
            }

            pnlManHinhChinh.SuspendLayout();
            pnlManHinhChinh.Controls.Clear();    // không Dispose -> giữ trạng thái trang
            pnlManHinhChinh.Controls.Add(page);
            pnlManHinhChinh.ResumeLayout(true);
        }

        private void pnlManHinhChinh_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}