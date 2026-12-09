using System.Drawing.Drawing2D;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.NguoiDung
{
    // Quản lý người dùng (chỉ Admin): tìm kiếm, xem danh sách, thêm / cập nhật / ngừng hoạt động,
    // đặt lại mật khẩu, xóa tài khoản.
    public class UcNguoiDung : UserControl
    {
        private readonly NguoiDungService _service;

        // Tìm kiếm
        private readonly TextBox txtTim = new TextBox();
        private readonly ComboBox cboLocVaiTro = new ComboBox();
        private readonly ComboBox cboLocTrangThai = new ComboBox();

        // Danh sách
        private readonly DataGridView grid = new DataGridView();
        private readonly Label lblDemTaiKhoan = new Label();

        // Form thông tin
        private readonly TextBox txtHoTen = new TextBox();
        private readonly TextBox txtTenDangNhap = new TextBox();
        private readonly TextBox txtMatKhau = new TextBox { UseSystemPasswordChar = true };
        private readonly ComboBox cboVaiTro = new ComboBox();
        private readonly ComboBox cboTrangThai = new ComboBox();
        private readonly Label lblMatKhau = new Label();
        private RoundedPanel boMatKhau = null!, boTenDangNhap = null!;
        private readonly RoundedButton btnThem = new RoundedButton();
        private readonly RoundedButton btnCapNhat = new RoundedButton();
        private readonly RoundedButton btnNgung = new RoundedButton();
        private readonly LinkLabel lnkDatLai = new LinkLabel();
        private readonly LinkLabel lnkXoa = new LinkLabel();

        private static float _k = 1f;                       // hệ số DPI (các tọa độ tuyệt đối trong form nhập nhân theo hệ số này)
        private static int K(int v) => (int)Math.Round(v * _k);
        private List<TaiKhoanDTO> _ds = new List<TaiKhoanDTO>();
        private TaiKhoanDTO? _chon;
        private bool _dangNap;

        public UcNguoiDung(NguoiDungService service)
        {
            _service = service;
            _k = DeviceDpi / 96f;
            BackColor = GiaoDien.Nen;
            AutoScroll = true;
            AutoScrollMinSize = new Size(1060, 700);

            var goc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                Padding = new Padding(24, 16, 24, 16), BackColor = GiaoDien.Nen
            };
            goc.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(84)));
            goc.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(68)));
            goc.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            goc.Controls.Add(TaoDau(), 0, 0);
            goc.Controls.Add(TaoTimKiem(), 0, 1);
            goc.Controls.Add(TaoThan(), 0, 2);
            goc.MinimumSize = new Size(LogicalToDeviceUnits(1000), LogicalToDeviceUnits(700));   // đủ chỗ cho mọi khối; thiếu thì trang cuộn
            Controls.Add(goc);

            Load += async (s, e) => await KhoiTao();
        }

        // ---------- Giao diện ----------
        private Control TaoDau()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = GiaoDien.Nen };
            var tieuDe = Nhan("Quản lý người dùng", 20f, FontStyle.Bold, GiaoDien.Text, 0, 0, GiaoDien.Nen);
            var phu = Nhan("Quản lý tài khoản, vai trò và quyền truy cập cửa hàng.", 10f, FontStyle.Regular, GiaoDien.Muted, 0, 0, GiaoDien.Nen);
            p.Controls.Add(tieuDe);
            p.Controls.Add(phu);
            // Đặt phụ đề ngay dưới tiêu đề theo chiều cao thật (tránh chồng chữ khi DPI cao)
            tieuDe.SizeChanged += (s, e) => phu.Top = tieuDe.Bottom + 2;
            phu.Top = tieuDe.Bottom + 2;
            return p;
        }

        private Control TaoTimKiem()
        {
            RoundedPanel card = TaoKhung();
            card.Margin = new Padding(0, 0, 0, 12);

            // Ô tìm kiếm có icon kính lúp
            var o = new RoundedPanel
            {
                Location = new Point(12, 10), Size = new Size(330, 36), BackColor = Color.White,
                FillColor = Color.White, BorderColor = GiaoDien.Vien, Radius = 6
            };
            o.Controls.Add(new Label
            {
                Text = "⌕", Location = new Point(8, 5), AutoSize = true, ForeColor = GiaoDien.Muted,
                BackColor = Color.White, Font = new Font("Segoe UI Symbol", 11f)
            });
            DinhDangO(txtTim, o, 42, "Nhập họ tên hoặc tên đăng nhập...");
            txtTim.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await TaiAsync(); } };
            card.Controls.Add(o);

            DinhDangCombo(cboLocVaiTro, 190);
            DinhDangCombo(cboLocTrangThai, 170);
            var kvt = Khung(cboLocVaiTro); kvt.Location = new Point(352, 10); kvt.Width = 190;
            var ktt = Khung(cboLocTrangThai); ktt.Location = new Point(552, 10); ktt.Width = 170;
            card.Controls.Add(kvt);
            card.Controls.Add(ktt);

            var btnTim = new RoundedButton
            {
                Text = "Tìm kiếm", Location = new Point(732, 10), Size = new Size(108, 36),
                Font = new Font(GiaoDien.Font, 9.5f, FontStyle.Bold)
            };
            btnTim.Click += async (s, e) => await TaiAsync();
            card.Controls.Add(btnTim);
            return card;
        }

        private Control TaoThan()
        {
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = GiaoDien.Nen };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(520)));
            t.Controls.Add(TaoDanhSach(), 0, 0);
            t.Controls.Add(TaoFormThongTin(), 1, 0);
            return t;
        }

        private Control TaoDanhSach()
        {
            RoundedPanel card = TaoKhung();
            card.Margin = new Padding(0, 0, 14, 0);
            card.Padding = new Padding(16, 54, 16, 0);
            card.Controls.Add(Nhan("Danh sách tài khoản", 11.5f, FontStyle.Bold, GiaoDien.Text, 16, 16, Color.White));

            GiaoDien.TaoKieuLuoi(grid);
            grid.Dock = DockStyle.Fill;
            grid.RowTemplate.Height = 52;
            grid.ColumnHeadersHeight = 40;
            grid.AllowUserToResizeRows = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            grid.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
            grid.Columns.Add("HoTen", "Họ và tên");
            grid.Columns.Add("TenDangNhap", "Tên đăng nhập");
            grid.Columns.Add("VaiTro", "Vai trò");
            grid.Columns.Add("TrangThai", "Trạng thái");
            grid.Columns[0].FillWeight = 28; grid.Columns[1].FillWeight = 22;
            grid.Columns[2].FillWeight = 22; grid.Columns[3].FillWeight = 28;
            grid.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            grid.SelectionChanged += (s, e) => KhiChon();
            grid.CellPainting += Grid_CellPainting;
            card.Controls.Add(grid);

            var chan = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = Color.White };
            lblDemTaiKhoan.AutoSize = true; lblDemTaiKhoan.Location = new Point(16, 14);
            lblDemTaiKhoan.ForeColor = GiaoDien.Muted; lblDemTaiKhoan.BackColor = Color.White;
            lblDemTaiKhoan.Font = new Font(GiaoDien.Font, 9f);
            chan.Controls.Add(lblDemTaiKhoan);
            card.Controls.Add(chan);
            return card;
        }

        private Control TaoFormThongTin()
        {
            RoundedPanel card = TaoKhung();
            card.Margin = new Padding(0);
            card.Controls.Add(Nhan("Thông tin tài khoản", 11.5f, FontStyle.Bold, GiaoDien.Text, 16, 16, Color.White));

            ThemTruong(card, "Họ và tên *", 52, TaoO(txtHoTen, "Nhập họ và tên"));
            boTenDangNhap = TaoO(txtTenDangNhap, "Nhập tên đăng nhập");
            ThemTruong(card, "Tên đăng nhập *", 116, boTenDangNhap);

            DinhDangCombo(cboVaiTro, 300);
            ThemTruong(card, "Vai trò", 180, Khung(cboVaiTro));
            DinhDangCombo(cboTrangThai, 300);
            cboTrangThai.Items.AddRange(new object[] { NguoiDungService.HoatDong, NguoiDungService.Khoa });
            cboTrangThai.SelectedIndex = 0;
            ThemTruong(card, "Trạng thái", 244, Khung(cboTrangThai));
            // Mật khẩu: chỉ hiện khi thêm mới
            boMatKhau = TaoO(txtMatKhau, "Từ 6 ký tự");
            lblMatKhau.Text = "Mật khẩu *";
            ThemTruong(card, lblMatKhau, 308, boMatKhau);

            // Liên kết phụ khi đang chọn một tài khoản
            foreach (var (lnk, text, x) in new[] { (lnkDatLai, "Đặt lại mật khẩu", 16), (lnkXoa, "Xóa tài khoản", 150) })
            {
                lnk.Text = text; lnk.AutoSize = true; lnk.Location = new Point(K(x), K(316));
                lnk.BackColor = Color.White; lnk.LinkColor = GiaoDien.Chu; lnk.ActiveLinkColor = GiaoDien.ChuDam;
                lnk.Font = new Font(GiaoDien.Font, 9f); lnk.LinkBehavior = LinkBehavior.HoverUnderline;
                card.Controls.Add(lnk);
            }
            lnkXoa.LinkColor = GiaoDien.Do;

            // Ba nút ở chân form
            btnThem.Text = "Thêm mới"; btnThem.Size = new Size(112, 40); btnThem.Radius = 8;
            btnThem.Font = new Font(GiaoDien.Font, 9.5f, FontStyle.Bold);
            KieuNutVien(btnCapNhat, "Cập nhật", 112, GiaoDien.Text);
            KieuNutVien(btnNgung, "Ngừng hoạt động", 160, GiaoDien.Chu);
            // Hàng nút dán đáy thẻ, xếp tự động theo kích thước thật (không chồng / không bị cắt)
            btnThem.Size = new Size(LogicalToDeviceUnits(112), LogicalToDeviceUnits(40));
            btnCapNhat.Size = new Size(LogicalToDeviceUnits(112), LogicalToDeviceUnits(40));
            btnNgung.Size = new Size(LogicalToDeviceUnits(160), LogicalToDeviceUnits(40));
            btnThem.Margin = btnCapNhat.Margin = new Padding(0, 0, LogicalToDeviceUnits(8), 0);
            btnNgung.Margin = new Padding(0);
            var hangNut = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = LogicalToDeviceUnits(64), WrapContents = false, BackColor = Color.White, Padding = new Padding(LogicalToDeviceUnits(16), 0, 0, LogicalToDeviceUnits(14)) };
            hangNut.Controls.Add(btnThem); hangNut.Controls.Add(btnCapNhat); hangNut.Controls.Add(btnNgung);
            card.Controls.Add(hangNut);
            card.Resize += (s, e) =>
            {
                foreach (Control c in card.Controls) if (c.Tag as string == "truong") c.Width = card.ClientSize.Width - K(32);
            };

            btnThem.Click += async (s, e) => await Chay(ThemMoi);
            btnCapNhat.Click += async (s, e) => await Chay(CapNhat);
            btnNgung.Click += async (s, e) => await Chay(DoiTrangThai);
            lnkDatLai.LinkClicked += async (s, e) => await Chay(DatLaiMatKhau);
            lnkXoa.LinkClicked += async (s, e) => await Chay(Xoa);

            ApDungTrangThaiForm();
            return card;
        }

        private static void ThemTruong(Control card, string nhan, int y, Control o)
        {
            ThemTruong(card, new Label { Text = nhan }, y, o);
        }

        private static void ThemTruong(Control card, Label lbl, int y, Control o)
        {
            lbl.AutoSize = true; lbl.Location = new Point(K(16), K(y));
            lbl.Font = new Font(GiaoDien.Font, 9f, FontStyle.Bold); lbl.ForeColor = GiaoDien.Text; lbl.BackColor = Color.White;
            o.Location = new Point(K(16), K(y + 22));
            o.Tag = "truong";
            card.Controls.Add(lbl); card.Controls.Add(o);
        }

private static void KieuNutVien(RoundedButton b, string text, int rong, Color chu)        {            b.Text = text; b.Size = new Size(rong, 40); b.Radius = 8;            b.NormalColor = Color.White; b.HoverColor = Color.FromArgb(0xFD, 0xF1, 0xF4);            b.BorderColor = GiaoDien.VienNut; b.ForeColor = chu;            b.Font = new Font(GiaoDien.Font, 9.5f, FontStyle.Bold);        }

        private static RoundedPanel TaoKhung()
        {
            return new RoundedPanel
            {
                Dock = DockStyle.Fill, BackColor = GiaoDien.Nen, FillColor = Color.White,
                BorderColor = GiaoDien.Vien, Radius = 8
            };
        }

        // Ô nhập bo góc (khung hồng nhạt, viền đậm khi đang gõ) bọc quanh một TextBox
        private static RoundedPanel TaoO(TextBox tb, string goiY)
        {
            var o = new RoundedPanel { Size = new Size(K(328), K(36)), BackColor = Color.White, FillColor = Color.White, BorderColor = GiaoDien.Vien, Radius = 6 };
            DinhDangO(tb, o, 10, goiY);
            return o;
        }

        private static void DinhDangO(TextBox tb, RoundedPanel o, int trai, string goiY)
        {
            tb.BorderStyle = BorderStyle.None;
            tb.Font = new Font(GiaoDien.Font, 10f);
            tb.BackColor = Color.White;
            tb.PlaceholderText = goiY;
            tb.Location = new Point(trai, 0);
            tb.Width = o.Width - trai - 10;
            tb.Top = (o.Height - tb.Height) / 2;
            tb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tb.Enter += (s, e) => { o.BorderColor = GiaoDien.Chu; o.Invalidate(); };
            tb.Leave += (s, e) => { o.BorderColor = GiaoDien.Vien; o.Invalidate(); };
            o.Controls.Add(tb);
        }

        // Khung bo góc có viền bao quanh ComboBox (giống ô nhập liệu)
        private static RoundedPanel Khung(ComboBox c)
        {
            var o = new RoundedPanel { Size = new Size(K(328), K(36)), BackColor = Color.White, FillColor = Color.White, BorderColor = GiaoDien.Vien, Radius = 6 };
            c.Location = new Point(6, 0);
            c.Width = o.Width - 12;
            c.Top = (o.Height - c.Height) / 2;
            c.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.FlatStyle = FlatStyle.Flat; c.BackColor = Color.White;
            c.Font = new Font(GiaoDien.Font, 10f);
            c.DropDown += (s, e) => { o.BorderColor = GiaoDien.Chu; o.Invalidate(); };
            c.DropDownClosed += (s, e) => { o.BorderColor = GiaoDien.Vien; o.Invalidate(); };
            o.Controls.Add(c);
            return o;
        }

        private static void DinhDangCombo(ComboBox c, int rong)
        {
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.FlatStyle = FlatStyle.Flat;
            c.BackColor = Color.White;
            c.Font = new Font(GiaoDien.Font, 10f);
            c.Width = rong;
        }

        private static Label Nhan(string text, float size, FontStyle style, Color mau, int x, int y, Color nen)
        {
            return new Label
            {
                Text = text, AutoSize = true, Location = new Point(x, y), BackColor = nen, ForeColor = mau,
                Font = new Font(GiaoDien.Font, size, style)
            };
        }

        // Vạch chọn bên trái và chip trạng thái trong bảng
        private void Grid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            bool chon = grid.Rows[e.RowIndex].Selected;

            if (e.ColumnIndex == 0 && chon)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);
                using var b = new SolidBrush(GiaoDien.Chu);
                e.Graphics!.FillRectangle(b, e.CellBounds.X, e.CellBounds.Y, 3, e.CellBounds.Height);
                e.Handled = true;
            }
            else if (e.ColumnIndex == 3)
            {
                e.PaintBackground(e.CellBounds, chon);
                string text = Convert.ToString(e.FormattedValue) ?? "";
                bool hoatDong = text == "Hoạt động";
                Color nen = hoatDong ? Color.FromArgb(0xE6, 0xF2, 0xEA) : Color.FromArgb(0xF3, 0xF1, 0xF2);
                Color chu = hoatDong ? GiaoDien.Xanh : GiaoDien.Muted;
                using var f = new Font(GiaoDien.Font, 8.5f);
                Size sz = TextRenderer.MeasureText(text, f);
                var chip = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 26) / 2, sz.Width + 24, 26);
                var smCu = e.Graphics!.SmoothingMode;   // trả lại sau khi vẽ để không ảnh hưởng ô khác
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = Gfx.RoundRect(chip, 13))
                using (var b = new SolidBrush(nen))
                    e.Graphics.FillPath(b, path);
                TextRenderer.DrawText(e.Graphics, text, f, chip, chu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                e.Graphics.SmoothingMode = smCu;
                using (var pb = new Pen(GiaoDien.Vien)) e.Graphics.DrawLine(pb, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
                e.Handled = true;
            }
        }

        // ---------- Nạp dữ liệu ----------
        private async Task KhoiTao()
        {
            await Chay(async () =>
            {
                var vaiTro = await _service.GetVaiTroAsync();
                cboVaiTro.DataSource = vaiTro.ToList(); cboVaiTro.DisplayMember = "TenVaiTro"; cboVaiTro.ValueMember = "MaVaiTro";
                cboLocVaiTro.Items.Add("Mọi vai trò"); cboLocVaiTro.Items.AddRange(vaiTro.Cast<object>().ToArray()); cboLocVaiTro.SelectedIndex = 0;
                cboLocTrangThai.Items.AddRange(new object[] { "Mọi trạng thái", NguoiDungService.HoatDong, NguoiDungService.Khoa });
                cboLocTrangThai.SelectedIndex = 0;
                cboLocVaiTro.SelectedIndexChanged += async (s, e) => await TaiAsync();
                cboLocTrangThai.SelectedIndexChanged += async (s, e) => await TaiAsync();
                await TaiAsync();
            });
        }

        private static string TenTrangThai(string t) => t == NguoiDungService.HoatDong ? "Hoạt động" : t;

        private async Task TaiAsync(int? chonLai = null)
        {
            int? vaiTro = (cboLocVaiTro.SelectedItem as VaiTroDTO)?.MaVaiTro;
            string? tt = cboLocTrangThai.SelectedIndex > 0 ? cboLocTrangThai.SelectedItem!.ToString() : null;
            try { _ds = await _service.TimKiemAsync(txtTim.Text, vaiTro, tt); }
            catch (Exception ex) { GiaoDien.Loi(ex); return; }

            _dangNap = true;
            grid.Rows.Clear();
            foreach (TaiKhoanDTO u in _ds)
            {
                int i = grid.Rows.Add(u.HoTen, u.TenDangNhap, u.TenVaiTro, TenTrangThai(u.TrangThai));
                grid.Rows[i].Tag = u.MaTaiKhoan;
            }
            grid.ClearSelection();
            _dangNap = false;

            if (chonLai != null)
                foreach (DataGridViewRow r in grid.Rows)
                    if ((int)r.Tag! == chonLai) { r.Selected = true; grid.CurrentCell = r.Cells[0]; break; }
            KhiChon();
        }

        private void KhiChon()
        {
            if (_dangNap) return;
            _chon = grid.SelectedRows.Count > 0
                ? _ds.FirstOrDefault(u => u.MaTaiKhoan == (int)grid.SelectedRows[0].Tag!) : null;

            if (_chon != null)
            {
                txtHoTen.Text = _chon.HoTen; txtTenDangNhap.Text = _chon.TenDangNhap;
                cboVaiTro.SelectedValue = _chon.MaVaiTro;
                cboTrangThai.SelectedItem = _chon.DangHoatDong ? NguoiDungService.HoatDong : NguoiDungService.Khoa;
                txtMatKhau.Clear();
            }
            ApDungTrangThaiForm();
            lblDemTaiKhoan.Text = _ds.Count + " tài khoản" + (_chon != null ? "  ·  Đang chọn " + _chon.TenDangNhap : "");
        }

        // Có tài khoản đang chọn -> chế độ sửa; không có -> chế độ thêm mới
        private void ApDungTrangThaiForm()
        {
            bool sua = _chon != null;
            lblMatKhau.Visible = boMatKhau.Visible = !sua;
            lnkDatLai.Visible = lnkXoa.Visible = sua;
            btnCapNhat.Enabled = btnNgung.Enabled = sua;
            txtTenDangNhap.ReadOnly = sua;
            boTenDangNhap.FillColor = txtTenDangNhap.BackColor = sua ? Color.FromArgb(0xF8, 0xF5, 0xF6) : Color.White;
            boTenDangNhap.Invalidate();
            btnNgung.Text = sua && !_chon!.DangHoatDong ? "Kích hoạt lại" : "Ngừng hoạt động";
            btnNgung.ForeColor = sua && !_chon!.DangHoatDong ? GiaoDien.Xanh : GiaoDien.Chu;
        }

        // ---------- Thao tác ----------
        private TaiKhoanDTO DocForm() => new TaiKhoanDTO
        {
            TenDangNhap = txtTenDangNhap.Text, HoTen = txtHoTen.Text,
            Email = _chon?.Email, Sdt = _chon?.Sdt,          // form không có 2 ô này nên giữ nguyên giá trị cũ
            MaVaiTro = cboVaiTro.SelectedValue is int v ? v : 0
        };

        private void XoaForm()
        {
            txtHoTen.Clear(); txtTenDangNhap.Clear(); txtMatKhau.Clear();
            if (cboVaiTro.Items.Count > 0) cboVaiTro.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
        }

        private async Task ThemMoi()
        {
            if (_chon != null)
            {
                // Đang xem một tài khoản: bấm "Thêm mới" để chuyển sang nhập tài khoản mới
                grid.ClearSelection();
                XoaForm();
                ApDungTrangThaiForm();
                txtHoTen.Focus();
                return;
            }
            int id = await _service.ThemAsync(DocForm(), txtMatKhau.Text);
            GiaoDien.ThongBao("Đã thêm tài khoản.");
            XoaForm();
            await TaiAsync(id);
        }

        private async Task CapNhat()
        {
            TaiKhoanDTO u = DocForm(); u.MaTaiKhoan = _chon!.MaTaiKhoan;
            string ttMoi = cboTrangThai.SelectedItem!.ToString()!;
            bool doiTrangThai = ttMoi != _chon.TrangThai;
            await _service.SuaAsync(u);
            if (doiTrangThai) await _service.DatKhoaAsync(u.MaTaiKhoan, ttMoi == NguoiDungService.Khoa);
            GiaoDien.ThongBao("Đã cập nhật tài khoản.");
            await TaiAsync(u.MaTaiKhoan);
        }

        private async Task DoiTrangThai()
        {
            await _service.DatKhoaAsync(_chon!.MaTaiKhoan, _chon.DangHoatDong);
            await TaiAsync(_chon.MaTaiKhoan);
        }

        private async Task DatLaiMatKhau()
        {
            string? mk = HoiMatKhau("Nhập mật khẩu mới cho \"" + _chon!.TenDangNhap + "\" (≥ 6 ký tự):");
            if (mk == null) return;
            await _service.DatLaiMatKhauAsync(_chon.MaTaiKhoan, mk);
            GiaoDien.ThongBao("Đã đặt lại mật khẩu.");
        }

        private async Task Xoa()
        {
            var u = _chon!;
            if (MessageBox.Show("Xóa tài khoản \"" + u.TenDangNhap + "\"?\nNếu đã phát sinh giao dịch, tài khoản sẽ chuyển sang Ngừng hoạt động.",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            bool daXoa = await _service.XoaHoacNgungAsync(u.MaTaiKhoan);
            GiaoDien.ThongBao(daXoa ? "Đã xóa tài khoản." : "Tài khoản đã có giao dịch nên được chuyển sang Ngừng hoạt động.");
            XoaForm();
            await TaiAsync();
        }

        private static string? HoiMatKhau(string noiDung)
        {
            using var f = new Form
            {
                Text = "Đặt lại mật khẩu", ClientSize = new Size(380, 130), StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false
            };
            var tb = new TextBox { Left = 16, Top = 40, Width = 348, UseSystemPasswordChar = true };
            var ok = new Button { Text = "OK", Left = 190, Top = 82, Width = 80, DialogResult = DialogResult.OK };
            var huy = new Button { Text = "Hủy", Left = 284, Top = 82, Width = 80, DialogResult = DialogResult.Cancel };
            f.Controls.AddRange(new Control[] { new Label { Text = noiDung, Left = 16, Top = 14, Width = 350, Height = 22 }, tb, ok, huy });
            f.AcceptButton = ok; f.CancelButton = huy;
            return f.ShowDialog() == DialogResult.OK ? tb.Text : null;
        }

        private static async Task Chay(Func<Task> viec)
        {
            try { await viec(); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }
}
