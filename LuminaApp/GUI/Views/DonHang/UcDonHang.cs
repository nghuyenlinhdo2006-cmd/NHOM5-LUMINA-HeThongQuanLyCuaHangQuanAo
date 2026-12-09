using System.Drawing.Drawing2D;
using System.Globalization;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.DonHang
{
    // Quản lý đơn hàng: tra cứu, xem chi tiết, hủy đơn chưa thanh toán.
    public class UcDonHang : UserControl
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private readonly DonHangService _service;

        private readonly TextBox txtTim = new TextBox();
        private readonly DateTimePicker dtpNgay = new DateTimePicker();
        private readonly ComboBox cboTrangThai = new ComboBox();

        private readonly DataGridView grid = new DataGridView();
        private readonly Label lblDem = new Label();

        private readonly Label lblTieuDeCT = new Label();
        private readonly Label lblPhuCT = new Label();
        private readonly DataGridView gridCT = new DataGridView();
        private readonly TextBox txtTrangThai = new TextBox { ReadOnly = true };
        private readonly TextBox txtGiam = new TextBox { ReadOnly = true };
        private readonly Label lblTong = new Label();
        private readonly RoundedButton btnHuy = new RoundedButton();

        private List<DonHangDTO> _ds = new List<DonHangDTO>();
        private DonHangDTO? _chon;
        private bool _dangNap;

        public UcDonHang(DonHangService service)
        {
            _service = service;
            BackColor = GiaoDien.Nen;
            AutoScroll = true;

            var goc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                Padding = new Padding(24, 16, 24, 16), BackColor = GiaoDien.Nen
            };
            goc.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(84)));
            goc.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(72)));
            goc.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            goc.Controls.Add(TaoDau(), 0, 0);
            goc.Controls.Add(TaoTimKiem(), 0, 1);
            goc.Controls.Add(TaoThan(), 0, 2);
            goc.MinimumSize = new Size(LogicalToDeviceUnits(900), LogicalToDeviceUnits(620));
            Controls.Add(goc);

            Load += async (s, e) => await TaiAsync();
        }

        // ---------- Giao diện ----------
        private Control TaoDau()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = GiaoDien.Nen };
            var tieuDe = Nhan("Quản lý đơn hàng", 20f, FontStyle.Bold, GiaoDien.Text, GiaoDien.Nen);
            var phu = Nhan("Tra cứu đơn bán, xem chi tiết hoặc hủy đơn chưa thanh toán.", 10f, FontStyle.Regular, GiaoDien.Muted, GiaoDien.Nen);
            p.Controls.Add(tieuDe); p.Controls.Add(phu);
            XepDuoi(tieuDe, phu, 2);
            return p;
        }

        private Control TaoTimKiem()
        {
            RoundedPanel card = TaoKhung();
            card.Margin = new Padding(0, 0, 0, 12);

            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = Color.White, Padding = new Padding(12, 10, 12, 10) };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(180)));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(190)));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(116)));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var oTim = Hop(txtTim, "Nhập mã đơn hoặc khách hàng...");
            oTim.Margin = new Padding(0, 0, 10, 0);
            txtTim.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await TaiAsync(); } };

            dtpNgay.Format = DateTimePickerFormat.Custom; dtpNgay.CustomFormat = "dd/MM/yyyy";
            dtpNgay.ShowCheckBox = true; dtpNgay.Checked = false;    // bỏ chọn = xem mọi ngày
            var oNgay = Hop(dtpNgay); oNgay.Margin = new Padding(0, 0, 10, 0);

            cboTrangThai.Items.AddRange(new object[] { "Mọi trạng thái", "Hoàn tất", "Chờ xác nhận", "Đã hủy" });
            cboTrangThai.SelectedIndex = 0;
            var oTt = Hop(cboTrangThai); oTt.Margin = new Padding(0, 0, 10, 0);

            var btn = new RoundedButton { Text = "Tìm kiếm", Dock = DockStyle.Fill, Radius = 8, Font = new Font(GiaoDien.Font, 9.5f, FontStyle.Bold) };
            btn.Click += async (s, e) => await TaiAsync();

            t.Controls.Add(oTim, 0, 0); t.Controls.Add(oNgay, 1, 0); t.Controls.Add(oTt, 2, 0); t.Controls.Add(btn, 3, 0);
            card.Controls.Add(t);
            return card;
        }

        private Control TaoThan()
        {
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = GiaoDien.Nen };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            t.Controls.Add(TaoDanhSach(), 0, 0);
            t.Controls.Add(TaoChiTiet(), 1, 0);
            return t;
        }

        private Control TaoDanhSach()
        {
            RoundedPanel card = TaoKhung();
            card.Margin = new Padding(0, 0, 14, 0);

            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.White, Padding = new Padding(16, 12, 16, 8) };
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(36)));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(30)));
            card.Controls.Add(t);

            t.Controls.Add(Nhan("Danh sách đơn hàng", 11.5f, FontStyle.Bold, GiaoDien.Text, Color.White), 0, 0);

            KieuLuoi(grid, 46);
            grid.Columns.Add("Ma", "Mã đơn"); grid.Columns.Add("Khach", "Khách hàng"); grid.Columns.Add("Gio", "Thời gian");
            grid.Columns.Add("Tien", "Tổng tiền"); grid.Columns.Add("TT", "Trạng thái");
            grid.Columns[0].FillWeight = 14; grid.Columns[1].FillWeight = 20; grid.Columns[2].FillWeight = 28;
            grid.Columns[3].FillWeight = 19; grid.Columns[4].FillWeight = 19;
            grid.Columns[0].DefaultCellStyle.SelectionForeColor = GiaoDien.ChuDam;
            grid.SelectionChanged += async (s, e) => await KhiChon();
            grid.CellPainting += Grid_CellPainting;
            t.Controls.Add(grid, 0, 1);

            lblDem.AutoSize = true; lblDem.ForeColor = GiaoDien.Muted; lblDem.BackColor = Color.White;
            lblDem.Font = new Font(GiaoDien.Font, 8.5f); lblDem.Margin = new Padding(0, 8, 0, 0);
            t.Controls.Add(lblDem, 0, 2);
            return card;
        }

        private Control TaoChiTiet()
        {
            RoundedPanel card = TaoKhung();
            card.Margin = new Padding(0);

            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, BackColor = Color.White, Padding = new Padding(16, 12, 16, 14) };
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(60)));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(84)));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(64)));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(52)));
            card.Controls.Add(t);

            // Tiêu đề chi tiết
            var dau = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            lblTieuDeCT.AutoSize = true; lblTieuDeCT.BackColor = Color.White; lblTieuDeCT.ForeColor = GiaoDien.Text;
            lblTieuDeCT.Font = new Font(GiaoDien.Font, 11.5f, FontStyle.Bold);
            lblPhuCT.AutoSize = true; lblPhuCT.BackColor = Color.White; lblPhuCT.ForeColor = GiaoDien.Muted;
            lblPhuCT.Font = new Font(GiaoDien.Font, 8.5f);
            dau.Controls.Add(lblTieuDeCT); dau.Controls.Add(lblPhuCT);
            XepDuoi(lblTieuDeCT, lblPhuCT, 1);
            t.Controls.Add(dau, 0, 0);

            KieuLuoi(gridCT, 42);
            gridCT.Columns.Add("Ten", "Mặt hàng"); gridCT.Columns.Add("SL", "SL"); gridCT.Columns.Add("Tien", "Thành tiền");
            gridCT.Columns[0].FillWeight = 52; gridCT.Columns[1].FillWeight = 14; gridCT.Columns[2].FillWeight = 34;
            gridCT.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridCT.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridCT.DefaultCellStyle.SelectionBackColor = Color.White;
            gridCT.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
            t.Controls.Add(gridCT, 0, 1);

            // Trạng thái / Giảm giá
            var f = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Color.White };
            f.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            f.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            f.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(26)));
            f.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            f.Controls.Add(NhanDam("Trạng thái"), 0, 0); f.Controls.Add(NhanDam("Giảm giá"), 1, 0);
            var oTt = Hop(txtTrangThai); oTt.FillColor = Color.FromArgb(0xF8, 0xF5, 0xF6); oTt.Margin = new Padding(0, 0, 10, 8);
            var oGiam = Hop(txtGiam); oGiam.FillColor = Color.FromArgb(0xF8, 0xF5, 0xF6); oGiam.Margin = new Padding(0, 0, 0, 8);
            txtTrangThai.BackColor = txtGiam.BackColor = Color.FromArgb(0xF8, 0xF5, 0xF6);
            txtTrangThai.ForeColor = txtGiam.ForeColor = GiaoDien.Muted;
            f.Controls.Add(oTt, 0, 1); f.Controls.Add(oGiam, 1, 1);
            t.Controls.Add(f, 0, 2);

            // Tổng đơn
            var tong = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var nTong = Nhan("Tổng đơn", 9f, FontStyle.Bold, GiaoDien.Text, Color.White);
            lblTong.AutoSize = true; lblTong.BackColor = Color.White; lblTong.ForeColor = GiaoDien.Text;
            lblTong.Font = new Font(GiaoDien.Font, 17f, FontStyle.Bold);
            tong.Controls.Add(nTong); tong.Controls.Add(lblTong);
            nTong.Top = LogicalToDeviceUnits(4);
            XepDuoi(nTong, lblTong, 0);
            t.Controls.Add(tong, 0, 3);

            // Hủy đơn
            var nut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, BackColor = Color.White, Padding = new Padding(0, 6, 0, 0) };
            btnHuy.Text = "Hủy đơn"; btnHuy.Radius = 8; btnHuy.NormalColor = Color.White; btnHuy.HoverColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            btnHuy.BorderColor = GiaoDien.VienNut; btnHuy.ForeColor = GiaoDien.Chu;
            btnHuy.Font = new Font(GiaoDien.Font, 9.5f, FontStyle.Bold);
            btnHuy.Size = new Size(LogicalToDeviceUnits(110), LogicalToDeviceUnits(40)); btnHuy.Margin = new Padding(0);
            nut.Controls.Add(btnHuy);
            btnHuy.Click += async (s, e) => await Chay(Huy);
            t.Controls.Add(nut, 0, 4);

            HienChiTiet(null, new List<DongDonHangDTO>());
            return card;
        }

        private void KieuLuoi(DataGridView g, int caoDong)
        {
            GiaoDien.TaoKieuLuoi(g);
            g.Dock = DockStyle.Fill;
            g.RowTemplate.Height = LogicalToDeviceUnits(caoDong);
            g.ColumnHeadersHeight = LogicalToDeviceUnits(38);
            g.AllowUserToResizeRows = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            g.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xFD, 0xF1, 0xF4);
            g.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
        }

        // Vạch chọn bên trái và chip trạng thái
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
            else if (e.ColumnIndex == 4)
            {
                e.PaintBackground(e.CellBounds, chon);
                string text = Convert.ToString(e.FormattedValue) ?? "";
                var (nen, chu) = MauChip(text);
                using var f = new Font(GiaoDien.Font, 8.5f);
                Size sz = TextRenderer.MeasureText(text, f);
                int rong = Math.Min(sz.Width + 24, e.CellBounds.Width - 12);
                var chip = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 26) / 2, rong, 26);
                var smCu = e.Graphics!.SmoothingMode;   // trả lại sau khi vẽ để không ảnh hưởng ô khác
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = Gfx.RoundRect(chip, 13))
                using (var b = new SolidBrush(nen))
                    e.Graphics.FillPath(b, path);
                TextRenderer.DrawText(e.Graphics, text, f, chip, chu, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                e.Graphics.SmoothingMode = smCu;
                using (var pb = new Pen(GiaoDien.Vien)) e.Graphics.DrawLine(pb, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
                e.Handled = true;
            }
        }

        private static (Color nen, Color chu) MauChip(string tenTrangThai)
        {
            switch (tenTrangThai)
            {
                case "Hoàn tất": return (Color.FromArgb(0xE6, 0xF2, 0xEA), GiaoDien.Xanh);
                case "Chờ xác nhận": return (Color.FromArgb(0xFB, 0xEF, 0xD5), Color.FromArgb(0x9A, 0x6B, 0x12));
                default: return (Color.FromArgb(0xF3, 0xF1, 0xF2), GiaoDien.Muted);
            }
        }

        private static string TenTrangThai(string ma)
        {
            switch (ma)
            {
                case DonHangRepository.HoanTat: return "Hoàn tất";
                case DonHangRepository.ChoXacNhan: return "Chờ xác nhận";
                case DonHangRepository.DaHuy: return "Đã hủy";
                default: return ma;
            }
        }

        // ---------- Dữ liệu ----------
        private async Task TaiAsync(int? chonLai = null)
        {
            string? tt = cboTrangThai.SelectedIndex switch
            {
                1 => DonHangRepository.HoanTat,
                2 => DonHangRepository.ChoXacNhan,
                3 => DonHangRepository.DaHuy,
                _ => null
            };
            DateTime? ngay = dtpNgay.Checked ? dtpNgay.Value.Date : null;
            try { _ds = await _service.TimAsync(txtTim.Text, ngay, tt); }
            catch (Exception ex) { GiaoDien.Loi(ex); return; }

            _dangNap = true;
            grid.Rows.Clear();
            foreach (var d in _ds)
            {
                int i = grid.Rows.Add(d.MaHienThi, d.TenKhach, d.NgayLap.ToString("dd/MM/yy HH:mm"), Tien(d.TongTien), TenTrangThai(d.TrangThai));
                grid.Rows[i].Tag = d.MaHoaDon;
            }
            grid.ClearSelection();
            _dangNap = false;
            lblDem.Text = _ds.Count + " đơn hàng";

            DataGridViewRow? dong = null;
            if (chonLai != null) dong = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (int)r.Tag! == chonLai);
            dong ??= grid.Rows.Count > 0 ? grid.Rows[0] : null;
            if (dong != null) { dong.Selected = true; grid.CurrentCell = dong.Cells[0]; }
            else await KhiChon();
        }

        private async Task KhiChon()
        {
            if (_dangNap) return;
            _chon = grid.SelectedRows.Count > 0
                ? _ds.FirstOrDefault(d => d.MaHoaDon == (int)grid.SelectedRows[0].Tag!) : null;
            if (_chon == null) { HienChiTiet(null, new List<DongDonHangDTO>()); return; }
            try
            {
                var ct = await _service.LayChiTietAsync(_chon.MaHoaDon);
                HienChiTiet(_chon, ct);
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }

        private void HienChiTiet(DonHangDTO? d, List<DongDonHangDTO> ct)
        {
            gridCT.Rows.Clear();
            foreach (var c in ct) gridCT.Rows.Add(c.MatHang, c.SoLuong, Tien(c.ThanhTien));
            gridCT.ClearSelection();

            if (d == null)
            {
                lblTieuDeCT.Text = "Chi tiết đơn hàng"; lblPhuCT.Text = "Chọn một đơn ở danh sách bên trái.";
                txtTrangThai.Text = ""; txtGiam.Text = ""; lblTong.Text = Tien(0);
                btnHuy.Enabled = false;
                return;
            }
            lblTieuDeCT.Text = "Chi tiết · " + d.MaHienThi;
            lblPhuCT.Text = d.TenKhach + " · " + d.NgayLap.ToString("dd/MM/yyyy 'lúc' HH:mm");
            txtTrangThai.Text = TenTrangThai(d.TrangThai);
            txtGiam.Text = Tien(d.GiamGia);
            lblTong.Text = Tien(d.TongTien);
            btnHuy.Enabled = d.TrangThai == DonHangRepository.ChoXacNhan;
        }

        private async Task Huy()
        {
            if (_chon == null) return;
            if (MessageBox.Show("Hủy đơn " + _chon.MaHienThi + "? Thao tác này không thể hoàn lại.", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int ma = _chon.MaHoaDon;
            await _service.HuyAsync(ma);
            GiaoDien.ThongBao("Đã hủy đơn " + _chon.MaHienThi + ".");
            await TaiAsync(ma);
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

        private static void XepDuoi(Label tren, Label duoi, int cach)
        {
            void Xep() => duoi.Top = tren.Bottom + cach;
            tren.SizeChanged += (s, e) => Xep();
            tren.LocationChanged += (s, e) => Xep();
            Xep();
        }

        // Khung bo góc có viền bao quanh TextBox / ComboBox / DateTimePicker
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

        private static async Task Chay(Func<Task> viec)
        {
            try { await viec(); }
            catch (Exception ex) { GiaoDien.Loi(ex); }
        }
    }
}
