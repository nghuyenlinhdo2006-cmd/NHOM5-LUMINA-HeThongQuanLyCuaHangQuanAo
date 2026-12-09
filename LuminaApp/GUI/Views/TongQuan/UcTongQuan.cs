using System.Drawing.Drawing2D;
using System.Globalization;
using LuminaApp.BLL;
using LuminaApp.Common;
using LuminaApp.DTO;
using LuminaApp.GUI.Controls;

namespace LuminaApp.GUI.Views.TongQuan
{
    // Trang Tổng quan: 4 thẻ số liệu, biểu đồ doanh thu, sản phẩm bán chạy, đơn hàng gần đây.
    public class UcTongQuan : UserControl
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private static readonly Color HongNhat = Color.FromArgb(0xF8, 0xD7, 0xE1);

        private readonly TongQuanService _service;
        private int _soNgay = 7;
        private bool _dangTai;

        private readonly ComboBox cboKy = new ComboBox();
        private readonly Label lblKhoang = new Label();

        private Label lblDoanhThu = null!, lblDoanhThuPhu = null!;
        private Label lblDon = null!, lblDonPhu = null!;
        private Label lblSanPham = null!, lblSanPhamPhu = null!;
        private Label lblHetHang = null!, lblHetHangPhu = null!;

        private readonly Label lblBieuDoTieuDe = new Label();
        private readonly BieuDoCot bieuDo = new BieuDoCot();
        private readonly Panel pnlBanChay = new Panel();
        private readonly DataGridView gridDon = new DataGridView();
        private readonly Label lblNgayHomNay = new Label();

        public UcTongQuan(TongQuanService service)
        {
            _service = service;
            BackColor = GiaoDien.Nen;
            // Chiều cao tối thiểu đủ cho cả bảng "Đơn hàng gần đây"; thiếu chỗ thì trang cuộn được
            AutoScrollMinSize = new Size(LogicalToDeviceUnits(900), LogicalToDeviceUnits(880));
            AutoScrollMinSize = new Size(1000, 720);

            var goc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4,
                Padding = new Padding(24, 16, 24, 16), BackColor = GiaoDien.Nen
            };
            goc.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(76)));
            goc.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(156)));
            goc.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(270)));
            goc.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            goc.Controls.Add(TaoDau(), 0, 0);
            goc.Controls.Add(TaoHangThe(), 0, 1);
            goc.Controls.Add(TaoHangGiua(), 0, 2);
            goc.Controls.Add(TaoDonGanDay(), 0, 3);
            goc.MinimumSize = new Size(LogicalToDeviceUnits(900), LogicalToDeviceUnits(880));   // đủ chỗ cho mọi khối; thiếu thì trang cuộn
            Controls.Add(goc);

            Load += async (s, e) => await TaiDuLieuAsync();
        }

        // ---------- Tiêu đề + kỳ báo cáo ----------
        private Control TaoDau()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = GiaoDien.Nen };
            var tieuDe = Nhan("Tổng quan", 20f, FontStyle.Bold, GiaoDien.Text, 0, 0, GiaoDien.Nen);
            var moTa = Nhan("Theo dõi doanh thu, đơn hàng và tồn kho tại cửa hàng.", 10f, FontStyle.Regular, GiaoDien.Muted, 0, 0, GiaoDien.Nen);
            p.Controls.Add(tieuDe); p.Controls.Add(moTa); XepDuoi(tieuDe, moTa, 2);

            var lblKy = Nhan("KỲ BÁO CÁO", 8.5f, FontStyle.Bold, GiaoDien.Muted, 0, 0, GiaoDien.Nen);
            cboKy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKy.FlatStyle = FlatStyle.Flat;
            cboKy.Font = new Font(GiaoDien.Font, 10f);
            cboKy.Width = 190;
            cboKy.Items.AddRange(new object[] { "7 ngày gần nhất", "30 ngày gần nhất", "12 tháng gần nhất" });
            cboKy.SelectedIndex = 0;
            cboKy.SelectedIndexChanged += async (s, e) =>
            {
                _soNgay = cboKy.SelectedIndex == 0 ? 7 : cboKy.SelectedIndex == 1 ? 30 : 365;
                await TaiDuLieuAsync();
            };
            lblKhoang.AutoSize = true;
            lblKhoang.Font = new Font(GiaoDien.Font, 9f);
            lblKhoang.ForeColor = GiaoDien.Muted;
            lblKhoang.BackColor = GiaoDien.Nen;

            p.Controls.Add(lblKy); p.Controls.Add(cboKy); p.Controls.Add(lblKhoang);
            p.Resize += (s, e) =>
            {
                cboKy.Location = new Point(p.Width - cboKy.Width, 8);
                lblKy.Location = new Point(cboKy.Left - lblKy.Width - 12, 13);
                lblKhoang.Location = new Point(p.Width - lblKhoang.Width, 44);
            };
            lblKhoang.SizeChanged += (s, e) => lblKhoang.Location = new Point(p.Width - lblKhoang.Width, 44);
            return p;
        }

        // ---------- 4 thẻ số liệu ----------
        private Control TaoHangThe()
        {
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = GiaoDien.Nen };
            for (int i = 0; i < 4; i++) t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            t.Controls.Add(TaoTheSo("Doanh thu", "↗", GiaoDien.Hong, GiaoDien.Chu, out lblDoanhThu, out lblDoanhThuPhu), 0, 0);
            t.Controls.Add(TaoTheSo("Đơn hàng", "▤", GiaoDien.Hong, GiaoDien.Chu, out lblDon, out lblDonPhu), 1, 0);
            t.Controls.Add(TaoTheSo("Sản phẩm", "◈", GiaoDien.Hong, GiaoDien.Chu, out lblSanPham, out lblSanPhamPhu), 2, 0);
            t.Controls.Add(TaoTheSo("Sắp hết hàng", "!", Color.FromArgb(0xFB, 0xEF, 0xD5), Color.FromArgb(0xC2, 0x8A, 0x1E), out lblHetHang, out lblHetHangPhu), 3, 0);
            return t;
        }

        private static RoundedPanel TaoKhung()
        {
            return new RoundedPanel
            {
                Dock = DockStyle.Fill, BackColor = GiaoDien.Nen, FillColor = Color.White,
                BorderColor = GiaoDien.Vien, Radius = 8, Margin = new Padding(0, 0, 12, 14)
            };
        }

        private static RoundedPanel TaoTheSo(string tieuDe, string bieuTuong, Color nenIcon, Color mauIcon,
                                             out Label giaTri, out Label phu)
        {
            RoundedPanel card = TaoKhung();
            card.Controls.Add(Nhan(tieuDe, 9.5f, FontStyle.Regular, GiaoDien.Text, 16, 18, Color.White));
            var tdThe = (Label)card.Controls[0];
            giaTri = Nhan("–", 20f, FontStyle.Bold, GiaoDien.Text, 14, 34, Color.White);
            phu = Nhan("", 8.5f, FontStyle.Regular, GiaoDien.Muted, 16, 82, Color.White);
            card.Controls.Add(giaTri); card.Controls.Add(phu); giaTri.BackColor = Color.Transparent; XepDuoi(tdThe, giaTri, 12); XepDuoi(giaTri, phu, 6);

            var icon = new RoundedPanel { Size = new Size(32, 32), Radius = 8, FillColor = nenIcon, ShowBorder = false, BackColor = Color.White };
            icon.Controls.Add(new Label
            {
                Dock = DockStyle.Fill, Text = bieuTuong, TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = mauIcon, BackColor = nenIcon, Font = new Font("Segoe UI Symbol", 11f, FontStyle.Bold)
            });
            card.Controls.Add(icon);
            card.Resize += (s, e) => icon.Location = new Point(card.Width - icon.Width - 14, 12);
            return card;
        }

        // ---------- Biểu đồ + bán chạy ----------
        private Control TaoHangGiua()
        {
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = GiaoDien.Nen };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));

            RoundedPanel trai = TaoKhung();
            trai.Padding = new Padding(16, 12, 16, 12);
            lblBieuDoTieuDe.AutoSize = true; lblBieuDoTieuDe.Font = new Font(GiaoDien.Font, 11.5f, FontStyle.Bold);
            lblBieuDoTieuDe.ForeColor = GiaoDien.Text; lblBieuDoTieuDe.BackColor = Color.White;
            lblBieuDoTieuDe.Text = "Doanh thu theo ngày"; lblBieuDoTieuDe.Location = new Point(16, 12);
            var lblDonVi = Nhan("Đơn vị: triệu ₫", 8.5f, FontStyle.Regular, GiaoDien.Muted, 16, 36, Color.White);
            XepDuoi(lblBieuDoTieuDe, lblDonVi, 1);
            var lblChuThich = Nhan("● Doanh thu", 8.5f, FontStyle.Regular, GiaoDien.Chu, 0, 14, Color.White);
            trai.Controls.Add(lblBieuDoTieuDe); trai.Controls.Add(lblDonVi); trai.Controls.Add(lblChuThich);
            // Biểu đồ nằm trong khung Dock.Fill có đệm: luôn lấp đầy thẻ, không phụ thuộc xử lý Resize
            var khungBieuDo = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(LogicalToDeviceUnits(12), LogicalToDeviceUnits(54), LogicalToDeviceUnits(12), LogicalToDeviceUnits(8)) };
            bieuDo.Dock = DockStyle.Fill;
            khungBieuDo.Controls.Add(bieuDo);
            trai.Controls.Add(khungBieuDo);
            lblBieuDoTieuDe.BringToFront(); lblDonVi.BringToFront(); lblChuThich.BringToFront();   // nhãn nằm trên khung biểu đồ
            trai.Resize += (s, e) =>
            {
                lblChuThich.Location = new Point(trai.Width - lblChuThich.Width - 16, 14);
            };

            RoundedPanel phai = TaoKhung();
            phai.Margin = new Padding(0);
            var tdPhai = Nhan("Sản phẩm bán chạy", 11.5f, FontStyle.Bold, GiaoDien.Text, 16, 12, Color.White);
            var mtPhai = Nhan("Theo số lượng bán trong kỳ", 8.5f, FontStyle.Regular, GiaoDien.Muted, 16, 36, Color.White);
            phai.Controls.Add(tdPhai); phai.Controls.Add(mtPhai); XepDuoi(tdPhai, mtPhai, 1);
            pnlBanChay.BackColor = Color.White;
            pnlBanChay.Location = new Point(16, 66);
            pnlBanChay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            phai.Controls.Add(pnlBanChay);
            phai.Resize += (s, e) => pnlBanChay.Size = new Size(phai.Width - 32, phai.Height - 76);

            t.Controls.Add(trai, 0, 0);
            t.Controls.Add(phai, 1, 0);
            return t;
        }

        // ---------- Đơn hàng gần đây ----------
        private Control TaoDonGanDay()
        {
            RoundedPanel card = TaoKhung();
            card.Margin = new Padding(0, 12, 0, 0);
            card.Padding = new Padding(1, 52, 1, 8);

            card.Controls.Add(Nhan("Đơn hàng gần đây", 11.5f, FontStyle.Bold, GiaoDien.Text, 16, 14, Color.White));
            lblNgayHomNay.AutoSize = true; lblNgayHomNay.Font = new Font(GiaoDien.Font, 9f);
            lblNgayHomNay.ForeColor = GiaoDien.Muted; lblNgayHomNay.BackColor = Color.White;
            lblNgayHomNay.Text = DateTime.Today.ToString("dd/MM/yyyy");
            card.Controls.Add(lblNgayHomNay);
            card.Resize += (s, e) => lblNgayHomNay.Location = new Point(card.Width - lblNgayHomNay.Width - 16, 16);

            GiaoDien.TaoKieuLuoi(gridDon);
            gridDon.Dock = DockStyle.Fill;
            gridDon.RowTemplate.Height = 40;
            gridDon.ColumnHeadersHeight = 38;
            gridDon.AllowUserToResizeRows = false;
            gridDon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            gridDon.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            gridDon.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            gridDon.DefaultCellStyle.SelectionBackColor = Color.White;
            gridDon.DefaultCellStyle.SelectionForeColor = GiaoDien.Text;
            gridDon.Columns.Add("MaDon", "Mã đơn");
            gridDon.Columns.Add("KhachHang", "Khách hàng");
            gridDon.Columns.Add("ThoiGian", "Thời gian");
            gridDon.Columns.Add("TongTien", "Tổng tiền");
            gridDon.Columns.Add("TrangThai", "Trạng thái");
            gridDon.Columns["MaDon"]!.DefaultCellStyle.ForeColor = GiaoDien.Chu;
            gridDon.Columns["MaDon"]!.DefaultCellStyle.Font = new Font(GiaoDien.Font, 9.5f, FontStyle.Bold);
            gridDon.CellPainting += GridDon_CellPainting;
            card.Controls.Add(gridDon);
            return card;
        }

        // Vẽ trạng thái dạng "chip" bo tròn
        private void GridDon_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 4) return;
            e.PaintBackground(e.CellBounds, false);

            string text = Convert.ToString(e.FormattedValue) ?? "";
            (Color nen, Color chu) = MauTrangThai(text);
            Font f = new Font(GiaoDien.Font, 8.5f);
            Size sz = TextRenderer.MeasureText(text, f);
            var chip = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 24) / 2, sz.Width + 22, 24);

            var smCu = e.Graphics!.SmoothingMode;   // trả lại sau khi vẽ để không ảnh hưởng ô khác
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = Gfx.RoundRect(chip, 12))
            using (var b = new SolidBrush(nen))
                e.Graphics.FillPath(b, path);
            TextRenderer.DrawText(e.Graphics, text, f, chip, chu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            e.Graphics.SmoothingMode = smCu;
            using (var pb = new Pen(GiaoDien.Vien)) e.Graphics.DrawLine(pb, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
            f.Dispose();
            e.Handled = true;
        }

        private static (Color, Color) MauTrangThai(string text)
        {
            switch (text)
            {
                case "Hoàn tất": return (Color.FromArgb(0xE6, 0xF2, 0xEA), GiaoDien.Xanh);
                case "Chờ xác nhận": return (Color.FromArgb(0xFB, 0xEF, 0xD5), Color.FromArgb(0x9A, 0x6B, 0x12));
                default: return (Color.FromArgb(0xF1, 0xF1, 0xF3), GiaoDien.Muted);
            }
        }

        private static string TenTrangThai(string t)
        {
            switch (t)
            {
                case "DaHoanTat": return "Hoàn tất";
                case "ChoXacNhan": return "Chờ xác nhận";
                case "DaHuy": return "Đã hủy";
                default: return t;
            }
        }

        // ---------- Nạp dữ liệu ----------
        private async Task TaiDuLieuAsync()
        {
            if (_dangTai) return;
            _dangTai = true;
            try
            {
                TongQuanDTO d = await _service.LayAsync(_soNgay);
                HienThi(d);
            }
            catch (Exception ex) { GiaoDien.Loi(ex); }
            finally { _dangTai = false; }
        }

        private void HienThi(TongQuanDTO d)
        {
            lblKhoang.Text = d.TheoThang
                ? d.TuNgay.ToString("MM/yyyy") + " – " + d.DenNgay.ToString("MM/yyyy")
                : d.TuNgay.ToString("dd/MM") + " – " + d.DenNgay.ToString("dd/MM/yyyy");
            lblBieuDoTieuDe.Text = d.TheoThang ? "Doanh thu theo tháng" : "Doanh thu theo ngày";

            lblDoanhThu.Text = d.DoanhThuKy.ToString("N0", Vi) + " ₫";
            DatSoSanh(lblDoanhThuPhu, d.DoanhThuKy, d.DoanhThuKyTruoc, "so với kỳ trước", true);

            lblDon.Text = d.SoDonKy.ToString("N0", Vi);
            int chenh = d.SoDonKy - d.SoDonKyTruoc;
            lblDonPhu.Text = (chenh >= 0 ? "+" : "") + chenh + " đơn so với kỳ trước";
            lblDonPhu.ForeColor = chenh >= 0 ? GiaoDien.Xanh : GiaoDien.Do;

            lblSanPham.Text = d.SoSanPham.ToString("N0", Vi);
            lblSanPhamPhu.Text = d.SoThuongHieu + " thương hiệu đang bán";

            lblHetHang.Text = d.BienTheDuoiDinhMuc.ToString("N0", Vi);
            lblHetHangPhu.Text = "Biến thể tồn từ " + _service.DinhMucTon + " trở xuống";
            lblHetHangPhu.ForeColor = Color.FromArgb(0x9A, 0x6B, 0x12);

            bieuDo.DatDuLieu(d.BieuDo);
            DungBanChay(d.BanChay);

            gridDon.Rows.Clear();
            foreach (DonGanDayDTO x in d.DonGanDay)
            {
                gridDon.Rows.Add("DH-" + x.MaHoaDon.ToString("D4"), x.KhachHang,
                    x.NgayLap.ToString("dd/MM/yyyy HH:mm"), x.TongTien.ToString("N0", Vi) + " ₫", TenTrangThai(x.TrangThai));
            }
        }

        private static void DatSoSanh(Label lbl, decimal ky, decimal truoc, string hau, bool phanTram)
        {
            if (truoc <= 0)
            {
                lbl.Text = ky > 0 ? "Kỳ trước chưa có doanh thu" : "Chưa có doanh thu trong kỳ";
                lbl.ForeColor = GiaoDien.Muted;
                return;
            }
            decimal pct = (ky - truoc) / truoc * 100m;
            lbl.Text = (pct >= 0 ? "▲ +" : "▼ ") + pct.ToString("0.0", Vi) + "% " + hau;
            lbl.ForeColor = pct >= 0 ? GiaoDien.Xanh : GiaoDien.Do;
        }

        private void DungBanChay(List<BanChayDTO> ds)
        {
            foreach (Control c in pnlBanChay.Controls.Cast<Control>().ToList()) { pnlBanChay.Controls.Remove(c); c.Dispose(); }

            if (ds.Count == 0)
            {
                pnlBanChay.Controls.Add(Nhan("Chưa có dữ liệu bán hàng trong kỳ.", 9.5f, FontStyle.Regular, GiaoDien.Muted, 0, 8, Color.White));
                return;
            }

            for (int i = ds.Count - 1; i >= 0; i--)   // Dock Top: thêm ngược để đúng thứ tự
            {
                BanChayDTO x = ds[i];
                var hang = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Color.White };
                if (i < ds.Count - 1)
                    hang.Paint += (s, e) => { using var pen = new Pen(GiaoDien.Vien); e.Graphics.DrawLine(pen, 0, hang.Height - 1, hang.Width, hang.Height - 1); };

                var so = new RoundedPanel { Size = new Size(30, 30), Location = new Point(0, 16), Radius = 6, FillColor = GiaoDien.Hong, ShowBorder = false, BackColor = Color.White };
                so.Controls.Add(new Label
                {
                    Dock = DockStyle.Fill, Text = (i + 1).ToString("00"), TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = GiaoDien.Chu, BackColor = GiaoDien.Hong, Font = new Font(GiaoDien.Font, 8.5f)
                });
                var ten = Nhan(x.TenSanPham, 10f, FontStyle.Bold, GiaoDien.Text, 42, 10, Color.White);
                var phu = Nhan("SP-" + x.MaSanPham.ToString("D3") + " · " + x.ThuongHieu, 8.5f, FontStyle.Regular, GiaoDien.Muted, 42, 32, Color.White);
                var sl = Nhan(x.SoLuong + " SP", 9.5f, FontStyle.Bold, GiaoDien.Chu, 0, 20, Color.White);
                hang.Controls.AddRange(new Control[] { so, ten, phu, sl });
                hang.Resize += (s, e) => sl.Location = new Point(hang.Width - sl.Width, 20);
                pnlBanChay.Controls.Add(hang);
            }
        }

        // Đặt nhãn dưới ngay dưới nhãn trên theo chiều cao thật (tránh chồng chữ khi DPI/font lớn)
        private static void XepDuoi(Label tren, Label duoi, int cach)
        {
            void Xep() => duoi.Top = tren.Bottom + cach;
            tren.SizeChanged += (s, e) => Xep();
            tren.LocationChanged += (s, e) => Xep();
            Xep();
        }

        private static Label Nhan(string text, float size, FontStyle style, Color mau, int x, int y, Color nen)
        {
            return new Label
            {
                Text = text, AutoSize = true, Location = new Point(x, y), BackColor = nen, ForeColor = mau,
                Font = new Font(GiaoDien.Font, size, style)
            };
        }

        // ---------- Biểu đồ cột tự vẽ ----------
        private class BieuDoCot : Control
        {
            private List<DiemBieuDoDTO> _diem = new List<DiemBieuDoDTO>();
            private int _dangChon = -1;
            private readonly ToolTip _tip = new ToolTip();

            public BieuDoCot()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
                BackColor = Color.White;
            }

            public void DatDuLieu(List<DiemBieuDoDTO> diem)
            {
                _diem = diem;
                Invalidate();
            }

            private const int LeTrai = 40, LeDuoi = 28, LeTren = 8, LePhai = 8;

            private static decimal BuocChia(decimal maxTrieu)
            {
                decimal[] buoc = { 1, 2, 5, 10, 20, 50, 100, 200, 500, 1000, 2000, 5000 };
                foreach (decimal b in buoc) if (maxTrieu / b <= 4) return b;
                return 10000;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                decimal max = _diem.Count == 0 ? 0 : _diem.Max(x => x.GiaTri) / 1_000_000m;
                decimal buoc = max <= 0 ? 10 : BuocChia(max);
                decimal tran = max <= 0 ? 30 : Math.Ceiling(max / buoc) * buoc;
                if (max <= 0) buoc = 10;

                int rong = Width - LeTrai - LePhai, cao = Height - LeTren - LeDuoi;
                if (rong <= 0 || cao <= 0) return;

                using var penLuoi = new Pen(Color.FromArgb(0xEE, 0xE2, 0xE6));
                using var fontNho = new Font(GiaoDien.Font, 8.5f);
                using var cuMuted = new SolidBrush(GiaoDien.Muted);

                for (decimal v = 0; v <= tran; v += buoc)
                {
                    float y = LeTren + cao - (float)(v / tran) * cao;
                    g.DrawLine(penLuoi, LeTrai, y, LeTrai + rong, y);
                    string nhan = v.ToString("0");
                    SizeF kt = g.MeasureString(nhan, fontNho);
                    g.DrawString(nhan, fontNho, cuMuted, LeTrai - kt.Width - 6, y - kt.Height / 2);
                }

                if (_diem.Count == 0) return;

                float o = (float)rong / _diem.Count;
                float rongCot = Math.Min(o * 0.6f, 46f);
                int cotMax = 0;
                for (int i = 1; i < _diem.Count; i++) if (_diem[i].GiaTri > _diem[cotMax].GiaTri) cotMax = i;
                // Bước nhãn theo độ rộng chữ thật: nhãn nào rộng hơn ô thì bỏ cách để không đè nhau
                float rongNhan = 0;
                foreach (var d in _diem) rongNhan = Math.Max(rongNhan, g.MeasureString(d.Nhan, fontNho).Width);
                int buocNhan = Math.Max(1, (int)Math.Ceiling((rongNhan + 10) / o));

                for (int i = 0; i < _diem.Count; i++)
                {
                    float x = LeTrai + i * o + (o - rongCot) / 2;
                    float h = (float)((_diem[i].GiaTri / 1_000_000m) / tran) * cao;
                    if (_diem[i].GiaTri > 0 && h < 3) h = 3;
                    if (h > 0)
                    {
                        var r = new RectangleF(x, LeTren + cao - h, rongCot, h);
                        bool noiBat = _diem[i].GiaTri > 0 && i == cotMax;
                        using var b = new SolidBrush(noiBat ? GiaoDien.Chu : (i == _dangChon ? Color.FromArgb(0xF1, 0xBC, 0xCC) : HongNhat));
                        using var path = HinhCotTronDinh(r, 4);
                        g.FillPath(b, path);
                    }
                    if (i % buocNhan == 0)
                    {
                        SizeF kt = g.MeasureString(_diem[i].Nhan, fontNho);
                        g.DrawString(_diem[i].Nhan, fontNho, cuMuted, x + rongCot / 2 - kt.Width / 2, LeTren + cao + 6);
                    }
                }

                if (_diem.All(d => d.GiaTri == 0))
                {
                    const string s = "Chưa có doanh thu trong kỳ này";
                    SizeF kt = g.MeasureString(s, fontNho);
                    g.DrawString(s, fontNho, cuMuted, LeTrai + (rong - kt.Width) / 2, LeTren + cao / 2 - kt.Height / 2);
                }
            }

            private static GraphicsPath HinhCotTronDinh(RectangleF r, float bk)
            {
                var p = new GraphicsPath();
                bk = Math.Min(bk, Math.Min(r.Width, r.Height));
                p.AddArc(r.X, r.Y, bk * 2, bk * 2, 180, 90);
                p.AddArc(r.Right - bk * 2, r.Y, bk * 2, bk * 2, 270, 90);
                p.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
                p.CloseFigure();
                return p;
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                int rong = Width - LeTrai - LePhai;
                int idx = -1;
                if (_diem.Count > 0 && e.X >= LeTrai && e.X < LeTrai + rong)
                    idx = (int)((e.X - LeTrai) / ((float)rong / _diem.Count));
                if (idx == _dangChon) return;
                _dangChon = idx;
                if (idx >= 0 && idx < _diem.Count)
                    _tip.SetToolTip(this, _diem[idx].Nhan + ": " + _diem[idx].GiaTri.ToString("N0", Vi) + " ₫");
                else
                    _tip.SetToolTip(this, "");
                Invalidate();
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                _dangChon = -1;
                Invalidate();
            }
        }
    }
}
