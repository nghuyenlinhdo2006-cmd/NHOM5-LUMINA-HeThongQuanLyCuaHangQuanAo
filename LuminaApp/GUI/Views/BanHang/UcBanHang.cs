using System.Drawing.Drawing2D;
using System.Globalization;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.BanHang
{
    // Bán hàng / POS: chọn sản phẩm - biến thể, lập giỏ hàng, thanh toán tại quầy.
    public class UcBanHang : UserControl
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private readonly BanHangService _service;

        // Bên trái: chọn sản phẩm
        private readonly TextBox txtTim = new TextBox();
        private readonly DataGridView gridSp = new DataGridView();
        private readonly ComboBox cboMau = new ComboBox();
        private readonly ComboBox cboCo = new ComboBox();
        private readonly TextBox txtSoLuong = new TextBox { Text = "1" };
        private readonly Label lblTon = new Label();

        // Bên phải: giỏ hàng
        private readonly Label lblSoMatHang = new Label();
        private readonly DataGridView gridGio = new DataGridView();
        private readonly ComboBox cboKhach = new ComboBox();
        private readonly ComboBox cboThanhToan = new ComboBox();
        private readonly TextBox txtGiamGia = new TextBox { Text = "0" };
        private readonly TextBox txtTamTinh = new TextBox { ReadOnly = true };
        private readonly Label lblTong = new Label();

        private List<SanPhamBanDTO> _dsSp = new List<SanPhamBanDTO>();
        private List<BienTheBanDTO> _bienThe = new List<BienTheBanDTO>();
        private readonly List<DongGioDTO> _gio = new List<DongGioDTO>();
        private SanPhamBanDTO? _spChon;
        private bool _dangNap;

        public UcBanHang(BanHangService service)
        {
            _service = service;
            BackColor = GiaoDien.Nen;
            AutoScroll = true;

            var goc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                Padding = new Padding(24, 16, 24, 16), BackColor = GiaoDien.Nen
            };
            goc.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(84)));
            goc.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            goc.Controls.Add(TaoDau(), 0, 0);
            goc.Controls.Add(TaoThan(), 0, 1);
            goc.MinimumSize = new Size(LogicalToDeviceUnits(900), LogicalToDeviceUnits(660));
            Controls.Add(goc);

            Load += async (s, e) => await KhoiTao();
        }

        // ---------- Giao diện ----------
        private Control TaoDau()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = GiaoDien.Nen };
            var tieuDe = Nhan("Bán hàng tại quầy", 20f, FontStyle.Bold, GiaoDien.Text, GiaoDien.Nen);
            var phu = Nhan("Chọn biến thể, lập giỏ hàng và thanh toán tại quầy.", 10f, FontStyle.Regular, GiaoDien.Muted, GiaoDien.Nen);
            p.Controls.Add(tieuDe); p.Controls.Add(phu);
            XepDuoi(tieuDe, phu, 2);
            return p;
        }

        private Control TaoThan()
        {
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = GiaoDien.Nen };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            t.Controls.Add(TaoChonSanPham(), 0, 0);
            t.Controls.Add(TaoGioHang(), 1, 0);
            return t;
        }

        // ----- Thẻ trái: Chọn sản phẩm -----
        private Control TaoChonSanPham()
        {
            RoundedPanel card = TaoKhung();
            card.Margin = new Padding(0, 0, 14, 0);

            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, BackColor = Color.White, Padding = new Padding(16, 12, 16, 12) };
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(36)));   // tiêu đề
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(52)));   // tìm kiếm
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));                         // bảng sản phẩm
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(74)));   // màu / cỡ / số lượng
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(52)));   // nút thêm
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(26)));   // tồn khả dụng
            card.Controls.Add(t);

            t.Controls.Add(Nhan("Chọn sản phẩm", 11.5f, FontStyle.Bold, GiaoDien.Text, Color.White), 0, 0);

            // Tìm kiếm
            var hang = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White };
            hang.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(100)));
            var oTim = Hop(txtTim, "Nhập mã hoặc tên sản phẩm...");
            oTim.Margin = new Padding(0, 6, 10, 6);
            txtTim.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await TaiSanPhamAsync(); } };
            var btnTim = NutVien("Tìm");
            btnTim.Dock = DockStyle.Fill; btnTim.Margin = new Padding(0, 6, 0, 6);
            btnTim.Click += async (s, e) => await TaiSanPhamAsync();
            hang.Controls.Add(oTim, 0, 0); hang.Controls.Add(btnTim, 1, 0);
            t.Controls.Add(hang, 0, 1);

            // Bảng sản phẩm
            GiaoDien.TaoKieuLuoi(gridSp);
            gridSp.Dock = DockStyle.Fill;
            gridSp.RowTemplate.Height = LogicalToDeviceUnits(40);
            gridSp.ColumnHeadersHeight = LogicalToDeviceUnits(38);
            gridSp.AllowUserToResizeRows = false;
            gridSp.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            gridSp.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            gridSp.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            gridSp.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            gridSp.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
            gridSp.Columns.Add("Ma", "Mã SP"); gridSp.Columns.Add("Ten", "Tên sản phẩm"); gridSp.Columns.Add("Gia", "Giá bán");
            gridSp.Columns[0].FillWeight = 20; gridSp.Columns[1].FillWeight = 55; gridSp.Columns[2].FillWeight = 25;
            gridSp.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            gridSp.SelectionChanged += async (s, e) => await KhiChonSanPham();
            gridSp.CellPainting += VeVachChon;
            t.Controls.Add(gridSp, 0, 2);

            // Màu sắc / Kích cỡ / Số lượng
            var bt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, BackColor = Color.White };
            bt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            bt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            bt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            bt.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(24)));
            bt.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            bt.Controls.Add(NhanDam("Màu sắc"), 0, 0); bt.Controls.Add(NhanDam("Kích cỡ"), 1, 0); bt.Controls.Add(NhanDam("Số lượng"), 2, 0);
            var oMau = Hop(cboMau); var oCo = Hop(cboCo); var oSl = Hop(txtSoLuong, "");
            oMau.Margin = new Padding(0, 0, 10, 0); oCo.Margin = new Padding(0, 0, 10, 0); oSl.Margin = new Padding(0);
            bt.Controls.Add(oMau, 0, 1); bt.Controls.Add(oCo, 1, 1); bt.Controls.Add(oSl, 2, 1);
            cboMau.SelectedIndexChanged += (s, e) => KhiDoiMau();
            cboCo.SelectedIndexChanged += (s, e) => CapNhatTon();
            txtSoLuong.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            t.Controls.Add(bt, 0, 3);

            // Nút thêm vào giỏ
            var pnlThem = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, BackColor = Color.White, Padding = new Padding(0, 6, 0, 0) };
            var btnThem = new RoundedButton { Text = "Thêm vào giỏ", Size = new Size(LogicalToDeviceUnits(130), LogicalToDeviceUnits(38)), Radius = 8, Font = new Font(GiaoDien.Font, 9.5f, FontStyle.Bold), Margin = new Padding(0) };
            btnThem.Click += (s, e) => ThemVaoGio();
            pnlThem.Controls.Add(btnThem);
            t.Controls.Add(pnlThem, 0, 4);

            lblTon.AutoSize = true; lblTon.ForeColor = GiaoDien.Muted; lblTon.BackColor = Color.White;
            lblTon.Font = new Font(GiaoDien.Font, 8.5f); lblTon.Margin = new Padding(0, 6, 0, 0);
            t.Controls.Add(lblTon, 0, 5);
            return card;
        }

        // ----- Thẻ phải: Giỏ hàng -----
        private Control TaoGioHang()
        {
            RoundedPanel card = TaoKhung();
            card.Margin = new Padding(0);

            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, BackColor = Color.White, Padding = new Padding(16, 12, 16, 14) };
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(58)));    // tiêu đề + số mặt hàng
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));                          // bảng giỏ
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(136)));   // khách / giảm giá / thanh toán / tạm tính
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(66)));    // tổng thanh toán
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(52)));    // nút
            card.Controls.Add(t);

            var dau = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var td = Nhan("Giỏ hàng tại quầy", 11.5f, FontStyle.Bold, GiaoDien.Text, Color.White);
            lblSoMatHang.AutoSize = true; lblSoMatHang.ForeColor = GiaoDien.Muted; lblSoMatHang.BackColor = Color.White;
            lblSoMatHang.Font = new Font(GiaoDien.Font, 8.5f);
            dau.Controls.Add(td); dau.Controls.Add(lblSoMatHang);
            XepDuoi(td, lblSoMatHang, 1);
            t.Controls.Add(dau, 0, 0);

            GiaoDien.TaoKieuLuoi(gridGio);
            gridGio.Dock = DockStyle.Fill;
            gridGio.RowTemplate.Height = LogicalToDeviceUnits(42);
            gridGio.ColumnHeadersHeight = LogicalToDeviceUnits(38);
            gridGio.AllowUserToResizeRows = false;
            gridGio.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            gridGio.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            gridGio.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            gridGio.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            gridGio.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
            gridGio.Columns.Add("Ten", "Mặt hàng"); gridGio.Columns.Add("SL", "SL"); gridGio.Columns.Add("Tien", "Thành tiền");
            gridGio.Columns[0].FillWeight = 40; gridGio.Columns[1].FillWeight = 24; gridGio.Columns[2].FillWeight = 36;
            gridGio.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridGio.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridGio.CellPainting += VeVachChon;
            gridGio.CellMouseClick += GioBamSoLuong;
            gridGio.KeyDown += (s, e) => { if (e.KeyCode == Keys.Delete) XoaDongGio(); };
            t.Controls.Add(gridGio, 0, 1);

            // Khách hàng / Giảm giá / Thanh toán / Tạm tính
            var f = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, BackColor = Color.White };
            f.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            f.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            f.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(24)));
            f.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            f.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(24)));
            f.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            f.Controls.Add(NhanDam("Khách hàng"), 0, 0); f.Controls.Add(NhanDam("Giảm giá"), 1, 0);
            var oKhach = Hop(cboKhach); oKhach.Margin = new Padding(0, 0, 10, 4);
            var oGiam = Hop(txtGiamGia, ""); oGiam.Margin = new Padding(0, 0, 0, 4);
            f.Controls.Add(oKhach, 0, 1); f.Controls.Add(oGiam, 1, 1);
            f.Controls.Add(NhanDam("Thanh toán"), 0, 2); f.Controls.Add(NhanDam("Tạm tính"), 1, 2);
            cboThanhToan.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });
            cboThanhToan.SelectedIndex = 0;
            var oTt = Hop(cboThanhToan); oTt.Margin = new Padding(0, 0, 10, 0);
            txtTamTinh.BackColor = Color.FromArgb(0xF8, 0xF5, 0xF6);
            var oTam = Hop(txtTamTinh, ""); oTam.FillColor = Color.FromArgb(0xF8, 0xF5, 0xF6); oTam.Margin = new Padding(0);
            txtTamTinh.BackColor = Color.FromArgb(0xF8, 0xF5, 0xF6);
            f.Controls.Add(oTt, 0, 3); f.Controls.Add(oTam, 1, 3);
            txtGiamGia.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            txtGiamGia.TextChanged += (s, e) => CapNhatTong();
            t.Controls.Add(f, 0, 2);

            // Tổng thanh toán
            var tong = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            tong.Paint += (s, e) => { using var pen = new Pen(GiaoDien.Vien); e.Graphics.DrawLine(pen, 0, 4, tong.Width, 4); };
            var nTong = Nhan("Tổng thanh toán", 9f, FontStyle.Bold, GiaoDien.Text, Color.White);
            lblTong.AutoSize = true; lblTong.BackColor = Color.White; lblTong.ForeColor = GiaoDien.Text;
            lblTong.Font = new Font(GiaoDien.Font, 17f, FontStyle.Bold);
            tong.Controls.Add(nTong); tong.Controls.Add(lblTong);
            nTong.Top = LogicalToDeviceUnits(12);
            XepDuoi(nTong, lblTong, 0);
            t.Controls.Add(tong, 0, 3);

            // Nút
            // FlowLayoutPanel từ phải sang trái: vị trí tự tính theo kích thước thật của nút, không bao giờ chồng nhau
            var nut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, BackColor = Color.White, Padding = new Padding(0, 6, 0, 0) };
            var btnTt = NutVien("Thanh toán"); btnTt.Size = new Size(LogicalToDeviceUnits(116), LogicalToDeviceUnits(40));
            var btnXong = new RoundedButton { Text = "Hoàn tất đơn", Size = new Size(LogicalToDeviceUnits(132), LogicalToDeviceUnits(40)), Radius = 8, Font = new Font(GiaoDien.Font, 9.5f, FontStyle.Bold), Margin = new Padding(0) };
            btnTt.Margin = new Padding(0, 0, LogicalToDeviceUnits(10), 0);
            nut.Controls.Add(btnXong); nut.Controls.Add(btnTt);
            btnTt.Click += async (s, e) => await Chay(() => LuuDon(false));
            btnXong.Click += async (s, e) => await Chay(() => LuuDon(true));
            t.Controls.Add(nut, 0, 4);

            CapNhatGio();
            return card;
        }

        // ---------- Dữ liệu ----------
        private async Task KhoiTao()
        {
            await Chay(async () =>
            {
                var khach = new List<KhachBanDTO> { new KhachBanDTO { MaKhachHang = null, TenKhachHang = "Khách lẻ" } };
                khach.AddRange(await _service.LayKhachHangAsync());
                cboKhach.DataSource = khach;
                await TaiSanPhamAsync();
            });
        }

        private async Task TaiSanPhamAsync()
        {
            await Chay(async () =>
            {
                _dsSp = await _service.TimSanPhamAsync(txtTim.Text);
                _dangNap = true;
                gridSp.Rows.Clear();
                foreach (var sp in _dsSp)
                {
                    int i = gridSp.Rows.Add(sp.MaHienThi, sp.TenSanPham, Tien(sp.GiaTu));
                    gridSp.Rows[i].Tag = sp.MaSanPham;
                }
                gridSp.ClearSelection();
                _dangNap = false;
                if (gridSp.Rows.Count > 0) { gridSp.Rows[0].Selected = true; gridSp.CurrentCell = gridSp.Rows[0].Cells[0]; }
                else { _spChon = null; _bienThe.Clear(); NapMauCo(); }
            });
        }

        private async Task KhiChonSanPham()
        {
            if (_dangNap || gridSp.SelectedRows.Count == 0) return;
            int ma = (int)gridSp.SelectedRows[0].Tag!;
            _spChon = _dsSp.FirstOrDefault(s => s.MaSanPham == ma);
            await Chay(async () =>
            {
                _bienThe = await _service.LayBienTheAsync(ma);
                NapMauCo();
            });
        }

        private void NapMauCo()
        {
            _dangNap = true;
            cboMau.Items.Clear();
            foreach (var m in _bienThe.Select(b => b.TenMauSac).Distinct()) cboMau.Items.Add(m);
            if (cboMau.Items.Count > 0) cboMau.SelectedIndex = 0;
            _dangNap = false;
            KhiDoiMau();
        }

        private void KhiDoiMau()
        {
            if (_dangNap) return;
            cboCo.Items.Clear();
            string? mau = cboMau.SelectedItem as string;
            foreach (var b in _bienThe.Where(b => b.TenMauSac == mau)) cboCo.Items.Add(b.TenKichCo);
            if (cboCo.Items.Count > 0) cboCo.SelectedIndex = 0;
            CapNhatTon();
        }

        private BienTheBanDTO? BienTheChon()
        {
            string? mau = cboMau.SelectedItem as string, co = cboCo.SelectedItem as string;
            return _bienThe.FirstOrDefault(b => b.TenMauSac == mau && b.TenKichCo == co);
        }

        private int TonKhaDung(BienTheBanDTO b) => b.SoLuongTon - (_gio.FirstOrDefault(g => g.MaBienThe == b.MaBienThe)?.SoLuong ?? 0);

        private void CapNhatTon()
        {
            var b = BienTheChon();
            lblTon.Text = b == null ? "" : "Tồn khả dụng: " + TonKhaDung(b) + " sản phẩm · " + b.TenMauSac + " / " + b.TenKichCo;
        }

        // ---------- Giỏ hàng ----------
        private void ThemVaoGio()
        {
            var b = BienTheChon();
            if (_spChon == null || b == null) { GiaoDien.Loi(new InvalidOperationException("Hãy chọn sản phẩm, màu sắc và kích cỡ.")); return; }
            if (!int.TryParse(txtSoLuong.Text, out int sl) || sl <= 0) { GiaoDien.Loi(new InvalidOperationException("Số lượng phải lớn hơn 0.")); return; }
            if (sl > TonKhaDung(b)) { GiaoDien.Loi(new InvalidOperationException("Chỉ còn " + TonKhaDung(b) + " sản phẩm khả dụng.")); return; }

            var dong = _gio.FirstOrDefault(g => g.MaBienThe == b.MaBienThe);
            if (dong == null)
                _gio.Add(new DongGioDTO { MaBienThe = b.MaBienThe, Ten = _spChon.TenSanPham + " · " + b.TenMauSac + " / " + b.TenKichCo, SoLuong = sl, TonKho = b.SoLuongTon, DonGia = b.GiaBan });
            else dong.SoLuong += sl;
            txtSoLuong.Text = "1";
            CapNhatGio();
            CapNhatTon();
        }

        // Bấm "–" hoặc "+" trong cột SL để đổi số lượng
        private void GioBamSoLuong(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 1) return;
            var dong = _gio[e.RowIndex];
            int rong = gridGio.Columns[1].Width;
            if (e.X < rong / 3) dong.SoLuong--;
            else if (e.X > rong * 2 / 3) { if (dong.SoLuong < dong.TonKho) dong.SoLuong++; }
            else return;
            if (dong.SoLuong <= 0) _gio.Remove(dong);
            CapNhatGio(); CapNhatTon();
        }

        private void XoaDongGio()
        {
            if (gridGio.CurrentRow == null || gridGio.CurrentRow.Index >= _gio.Count) return;
            _gio.RemoveAt(gridGio.CurrentRow.Index);
            CapNhatGio(); CapNhatTon();
        }

        private void CapNhatGio()
        {
            gridGio.Rows.Clear();
            foreach (var g in _gio)
                gridGio.Rows.Add(g.Ten, "–    " + g.SoLuong + "    +", Tien(g.ThanhTien));
            lblSoMatHang.Text = _gio.Count + " mặt hàng";
            CapNhatTong();
        }

        private decimal DocGiamGia()
        {
            return decimal.TryParse(txtGiamGia.Text, out decimal v) ? v : 0;
        }

        private void CapNhatTong()
        {
            decimal tam = _gio.Sum(g => g.ThanhTien);
            decimal giam = Math.Min(DocGiamGia(), tam);
            txtTamTinh.Text = Tien(tam);
            lblTong.Text = Tien(tam - giam);
        }

        private async Task LuuDon(bool hoanTat)
        {
            if (_gio.Count == 0) throw new InvalidOperationException("Giỏ hàng đang trống.");
            decimal tam = _gio.Sum(g => g.ThanhTien);
            if (DocGiamGia() > tam) throw new InvalidOperationException("Giảm giá không được lớn hơn tạm tính.");

            string pt = cboThanhToan.SelectedIndex == 1 ? BanHangService.ChuyenKhoan : cboThanhToan.SelectedIndex == 2 ? BanHangService.The : BanHangService.TienMat;
            string hoi = hoanTat ? "Hoàn tất đơn và trừ kho?" : "Lưu đơn ở trạng thái chờ xác nhận (chưa trừ kho)?";
            if (MessageBox.Show(hoi + "\nTổng thanh toán: " + lblTong.Text, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int? maKhach = (cboKhach.SelectedItem as KhachBanDTO)?.MaKhachHang;
            int ma = await _service.LuuDonAsync(maKhach, _gio.ToList(), DocGiamGia(), pt, hoanTat);
            GiaoDien.ThongBao((hoanTat ? "Đã hoàn tất đơn " : "Đã lưu đơn ") + "DH-" + ma.ToString("D4") + ".");

            _gio.Clear(); txtGiamGia.Text = "0"; cboKhach.SelectedIndex = 0;
            CapNhatGio();
            await TaiSanPhamAsync();   // tải lại tồn kho
        }

        // ---------- Tiện ích giao diện ----------
        private static string Tien(decimal v) => v.ToString("N0", Vi) + " ₫";

        private static RoundedPanel TaoKhung() => new RoundedPanel
        {
            Dock = DockStyle.Fill, BackColor = GiaoDien.Nen, FillColor = Color.White, BorderColor = GiaoDien.Vien, Radius = 8
        };

        private static Label Nhan(string text, float size, FontStyle style, Color mau, Color nen) => new Label
        {
            Text = text, AutoSize = true, ForeColor = mau, BackColor = nen, Font = new Font(GiaoDien.Font, size, style)
        };

        private static Label NhanDam(string text)
        {
            var l = Nhan(text, 9f, FontStyle.Bold, GiaoDien.Text, Color.White);
            l.Anchor = AnchorStyles.Left | AnchorStyles.Bottom; l.Margin = new Padding(0, 0, 0, 3);
            return l;
        }

        // Đặt nhãn dưới ngay dưới nhãn trên theo chiều cao thật (tránh chồng chữ khi DPI lớn)
        private static void XepDuoi(Label tren, Label duoi, int cach)
        {
            void Xep() => duoi.Top = tren.Bottom + cach;
            tren.SizeChanged += (s, e) => Xep();
            tren.LocationChanged += (s, e) => Xep();
            Xep();
        }

        // Khung bo góc có viền bao quanh TextBox / ComboBox
        private static RoundedPanel Hop(Control o, string? goiY = null)
        {
            var kv = new RoundedPanel { Dock = DockStyle.Fill, BackColor = Color.White, FillColor = Color.White, BorderColor = GiaoDien.Vien, Radius = 6, Margin = new Padding(0) };
            if (o is TextBox tb)
            {
                tb.BorderStyle = BorderStyle.None; tb.BackColor = Color.White;
                if (!string.IsNullOrEmpty(goiY)) tb.PlaceholderText = goiY;
                tb.Enter += (s, e) => { kv.BorderColor = GiaoDien.Chu; kv.Invalidate(); };
                tb.Leave += (s, e) => { kv.BorderColor = GiaoDien.Vien; kv.Invalidate(); };
            }
            else if (o is ComboBox c)
            {
                c.DropDownStyle = ComboBoxStyle.DropDownList; c.FlatStyle = FlatStyle.Flat; c.BackColor = Color.White;
                c.DropDown += (s, e) => { kv.BorderColor = GiaoDien.Chu; kv.Invalidate(); };
                c.DropDownClosed += (s, e) => { kv.BorderColor = GiaoDien.Vien; kv.Invalidate(); };
            }
            o.Font = new Font(GiaoDien.Font, 10f);
            kv.Controls.Add(o);
            kv.Resize += (s, e) =>
            {
                o.Width = Math.Max(10, kv.Width - 20);
                o.Left = 10;
                o.Top = Math.Max(0, (kv.Height - o.Height) / 2);
            };
            return kv;
        }

        private static RoundedButton NutVien(string text)
        {
            return new RoundedButton
            {
                Text = text, Radius = 8, NormalColor = Color.White, HoverColor = Color.FromArgb(0xFD, 0xF1, 0xF4),
                BorderColor = GiaoDien.VienNut, ForeColor = GiaoDien.Text, Font = new Font(GiaoDien.Font, 9.5f, FontStyle.Bold)
            };
        }

        // Vạch hồng bên trái dòng đang chọn
        private static void VeVachChon(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            var g = (DataGridView)sender!;
            if (e.RowIndex < 0 || e.ColumnIndex != 0 || !g.Rows[e.RowIndex].Selected) return;
            e.Paint(e.CellBounds, DataGridViewPaintParts.All);
            using var b = new SolidBrush(GiaoDien.Chu);
            e.Graphics!.FillRectangle(b, e.CellBounds.X, e.CellBounds.Y, 3, e.CellBounds.Height);
            e.Handled = true;
        }

        private static async Task Chay(Func<Task> viec)
        {
            try { await viec(); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }
}
