namespace LuminaApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlPhai = new Panel();
            pnlManHinhChinh = new Panel();
            pnlTieuDe = new Panel();
            lblDuongDan = new Label();
            flpThongTin = new FlowLayoutPanel();
            lblIconChiNhanh = new Label();
            lblChiNhanh = new Label();
            pnlGachDoc = new Panel();
            lblIconNguoiDung = new Label();
            lblNguoiDung = new Label();
            pnlVienDuoi = new Panel();
            pnlDanhMuc = new Panel();
            flpMenu = new FlowLayoutPanel();
            lblNhomCuaHang = new Label();
            mnuTongQuan = new SidebarItem();
            mnuSanPham = new SidebarItem();
            mnuDanhMuc = new SidebarItem();
            mnuKhachHang = new SidebarItem();
            mnuNhaCungCap = new SidebarItem();
            lblNhomGiaoDich = new Label();
            mnuNhapKho = new SidebarItem();
            mnuBanHang = new SidebarItem();
            mnuDonHang = new SidebarItem();
            mnuDoiTra = new SidebarItem();
            lblNhomVanHanh = new Label();
            mnuTonKho = new SidebarItem();
            mnuBaoCao = new SidebarItem();
            mnuNguoiDung = new SidebarItem();
            pnlDangXuat = new Panel();
            mnuDangXuat = new SidebarItem();
            pnlGachNgang = new Panel();
            pnlLogo = new Panel();
            lblMoTaPhanMem = new Label();
            lblTenPhanMem = new Label();
            lblLogoIcon = new Label();
            pnlVienPhai = new Panel();
            pnlPhai.SuspendLayout();
            pnlTieuDe.SuspendLayout();
            flpThongTin.SuspendLayout();
            pnlDanhMuc.SuspendLayout();
            flpMenu.SuspendLayout();
            pnlDangXuat.SuspendLayout();
            pnlLogo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlPhai
            // 
            pnlPhai.BackColor = Color.FromArgb(253, 245, 248);
            pnlPhai.Controls.Add(pnlManHinhChinh);
            pnlPhai.Controls.Add(pnlTieuDe);
            pnlPhai.Dock = DockStyle.Fill;
            pnlPhai.Location = new Point(300, 0);
            pnlPhai.Margin = new Padding(0);
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Size = new Size(1440, 940);
            pnlPhai.TabIndex = 1;
            // 
            // pnlManHinhChinh
            // 
            pnlManHinhChinh.BackColor = Color.FromArgb(253, 245, 248);
            pnlManHinhChinh.Dock = DockStyle.Fill;
            pnlManHinhChinh.Location = new Point(0, 96);
            pnlManHinhChinh.Margin = new Padding(0);
            pnlManHinhChinh.Name = "pnlManHinhChinh";
            pnlManHinhChinh.Size = new Size(1440, 844);
            pnlManHinhChinh.TabIndex = 1;
            pnlManHinhChinh.Paint += pnlManHinhChinh_Paint;
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.BackColor = Color.White;
            pnlTieuDe.Controls.Add(lblDuongDan);
            pnlTieuDe.Controls.Add(flpThongTin);
            pnlTieuDe.Controls.Add(pnlVienDuoi);
            pnlTieuDe.Dock = DockStyle.Top;
            pnlTieuDe.Location = new Point(0, 0);
            pnlTieuDe.Margin = new Padding(0);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(1440, 96);
            pnlTieuDe.TabIndex = 0;
            // 
            // lblDuongDan
            // 
            lblDuongDan.AutoSize = true;
            lblDuongDan.ForeColor = Color.FromArgb(130, 120, 125);
            lblDuongDan.Location = new Point(36, 35);
            lblDuongDan.Name = "lblDuongDan";
            lblDuongDan.Size = new Size(207, 28);
            lblDuongDan.TabIndex = 0;
            lblDuongDan.Text = "Cửa hàng / Tổng quan";
            // 
            // flpThongTin
            // 
            flpThongTin.AutoSize = true;
            flpThongTin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpThongTin.BackColor = Color.White;
            flpThongTin.Controls.Add(lblIconChiNhanh);
            flpThongTin.Controls.Add(lblChiNhanh);
            flpThongTin.Controls.Add(pnlGachDoc);
            flpThongTin.Controls.Add(lblIconNguoiDung);
            flpThongTin.Controls.Add(lblNguoiDung);
            flpThongTin.Dock = DockStyle.Right;
            flpThongTin.Location = new Point(982, 0);
            flpThongTin.Name = "flpThongTin";
            flpThongTin.Padding = new Padding(0, 28, 36, 0);
            flpThongTin.Size = new Size(458, 95);
            flpThongTin.TabIndex = 1;
            flpThongTin.WrapContents = false;
            // 
            // lblIconChiNhanh
            // 
            lblIconChiNhanh.AutoSize = true;
            lblIconChiNhanh.Font = new Font("Segoe MDL2 Assets", 11F);
            lblIconChiNhanh.ForeColor = Color.FromArgb(160, 82, 111);
            lblIconChiNhanh.Location = new Point(0, 34);
            lblIconChiNhanh.Margin = new Padding(0, 6, 9, 0);
            lblIconChiNhanh.Name = "lblIconChiNhanh";
            lblIconChiNhanh.Size = new Size(32, 22);
            lblIconChiNhanh.TabIndex = 0;
            lblIconChiNhanh.Text = "";
            // 
            // lblChiNhanh
            // 
            lblChiNhanh.AutoSize = true;
            lblChiNhanh.ForeColor = Color.FromArgb(40, 33, 37);
            lblChiNhanh.Location = new Point(41, 32);
            lblChiNhanh.Margin = new Padding(0, 4, 0, 0);
            lblChiNhanh.Name = "lblChiNhanh";
            lblChiNhanh.Size = new Size(167, 28);
            lblChiNhanh.TabIndex = 1;
            lblChiNhanh.Text = "Chi nhánh Quận 3";
            // 
            // pnlGachDoc
            // 
            pnlGachDoc.BackColor = Color.FromArgb(233, 226, 229);
            pnlGachDoc.Location = new Point(229, 28);
            pnlGachDoc.Margin = new Padding(21, 0, 21, 0);
            pnlGachDoc.Name = "pnlGachDoc";
            pnlGachDoc.Size = new Size(1, 39);
            pnlGachDoc.TabIndex = 2;
            // 
            // lblIconNguoiDung
            // 
            lblIconNguoiDung.AutoSize = true;
            lblIconNguoiDung.Font = new Font("Segoe MDL2 Assets", 11F);
            lblIconNguoiDung.ForeColor = Color.FromArgb(160, 82, 111);
            lblIconNguoiDung.Location = new Point(251, 34);
            lblIconNguoiDung.Margin = new Padding(0, 6, 9, 0);
            lblIconNguoiDung.Name = "lblIconNguoiDung";
            lblIconNguoiDung.Size = new Size(32, 22);
            lblIconNguoiDung.TabIndex = 3;
            lblIconNguoiDung.Text = "";
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.AutoSize = true;
            lblNguoiDung.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblNguoiDung.ForeColor = Color.FromArgb(40, 33, 37);
            lblNguoiDung.Location = new Point(292, 32);
            lblNguoiDung.Margin = new Padding(0, 4, 0, 0);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(130, 28);
            lblNguoiDung.TabIndex = 4;
            lblNguoiDung.Text = "Quản trị viên";
            // 
            // pnlVienDuoi
            // 
            pnlVienDuoi.BackColor = Color.FromArgb(233, 226, 229);
            pnlVienDuoi.Dock = DockStyle.Bottom;
            pnlVienDuoi.Location = new Point(0, 95);
            pnlVienDuoi.Margin = new Padding(0);
            pnlVienDuoi.Name = "pnlVienDuoi";
            pnlVienDuoi.Size = new Size(1440, 1);
            pnlVienDuoi.TabIndex = 2;
            // 
            // pnlDanhMuc
            // 
            pnlDanhMuc.BackColor = Color.White;
            pnlDanhMuc.Controls.Add(flpMenu);
            pnlDanhMuc.Controls.Add(pnlDangXuat);
            pnlDanhMuc.Controls.Add(pnlLogo);
            pnlDanhMuc.Controls.Add(pnlVienPhai);
            pnlDanhMuc.Dock = DockStyle.Left;
            pnlDanhMuc.Location = new Point(0, 0);
            pnlDanhMuc.Margin = new Padding(0);
            pnlDanhMuc.Name = "pnlDanhMuc";
            pnlDanhMuc.Size = new Size(300, 940);
            pnlDanhMuc.TabIndex = 0;
            // 
            // flpMenu
            // 
            flpMenu.BackColor = Color.White;
            flpMenu.Controls.Add(lblNhomCuaHang);
            flpMenu.Controls.Add(mnuTongQuan);
            flpMenu.Controls.Add(mnuSanPham);
            flpMenu.Controls.Add(mnuDanhMuc);
            flpMenu.Controls.Add(mnuKhachHang);
            flpMenu.Controls.Add(mnuNhaCungCap);
            flpMenu.Controls.Add(lblNhomGiaoDich);
            flpMenu.Controls.Add(mnuNhapKho);
            flpMenu.Controls.Add(mnuBanHang);
            flpMenu.Controls.Add(mnuDonHang);
            flpMenu.Controls.Add(mnuDoiTra);
            flpMenu.Controls.Add(lblNhomVanHanh);
            flpMenu.Controls.Add(mnuTonKho);
            flpMenu.Controls.Add(mnuBaoCao);
            flpMenu.Controls.Add(mnuNguoiDung);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Location = new Point(0, 96);
            flpMenu.Margin = new Padding(0);
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(0, 6, 0, 0);
            flpMenu.Size = new Size(299, 748);
            flpMenu.TabIndex = 1;
            flpMenu.WrapContents = false;
            // 
            // lblNhomCuaHang
            // 
            lblNhomCuaHang.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            lblNhomCuaHang.ForeColor = Color.FromArgb(130, 120, 125);
            lblNhomCuaHang.Location = new Point(0, 6);
            lblNhomCuaHang.Margin = new Padding(0);
            lblNhomCuaHang.Name = "lblNhomCuaHang";
            lblNhomCuaHang.Padding = new Padding(36, 21, 0, 0);
            lblNhomCuaHang.Size = new Size(299, 51);
            lblNhomCuaHang.TabIndex = 0;
            lblNhomCuaHang.Text = "CỬA HÀNG";
            // 
            // mnuTongQuan
            // 
            mnuTongQuan.Glyph = "";
            mnuTongQuan.Location = new Point(0, 57);
            mnuTongQuan.Margin = new Padding(0);
            mnuTongQuan.Name = "mnuTongQuan";
            mnuTongQuan.Section = "Cửa hàng";
            mnuTongQuan.Size = new Size(299, 54);
            mnuTongQuan.TabIndex = 1;
            mnuTongQuan.Text = "Tổng quan";
            mnuTongQuan.Click += mnu_Click;
            // 
            // mnuSanPham
            // 
            mnuSanPham.Glyph = "";
            mnuSanPham.Location = new Point(0, 111);
            mnuSanPham.Margin = new Padding(0);
            mnuSanPham.Name = "mnuSanPham";
            mnuSanPham.Section = "Cửa hàng";
            mnuSanPham.Size = new Size(299, 54);
            mnuSanPham.TabIndex = 2;
            mnuSanPham.Text = "Sản phẩm";
            mnuSanPham.Click += mnu_Click;
            // 
            // mnuDanhMuc
            // 
            mnuDanhMuc.Glyph = "";
            mnuDanhMuc.Location = new Point(0, 165);
            mnuDanhMuc.Margin = new Padding(0);
            mnuDanhMuc.Name = "mnuDanhMuc";
            mnuDanhMuc.Section = "Cửa hàng";
            mnuDanhMuc.Size = new Size(299, 54);
            mnuDanhMuc.TabIndex = 3;
            mnuDanhMuc.Text = "Danh mục";
            mnuDanhMuc.Click += mnu_Click;
            // 
            // mnuKhachHang
            // 
            mnuKhachHang.Glyph = "";
            mnuKhachHang.Location = new Point(0, 219);
            mnuKhachHang.Margin = new Padding(0);
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Section = "Cửa hàng";
            mnuKhachHang.Size = new Size(299, 54);
            mnuKhachHang.TabIndex = 4;
            mnuKhachHang.Text = "Khách hàng";
            mnuKhachHang.Click += mnu_Click;
            // 
            // mnuNhaCungCap
            // 
            mnuNhaCungCap.Glyph = "";
            mnuNhaCungCap.Location = new Point(0, 273);
            mnuNhaCungCap.Margin = new Padding(0);
            mnuNhaCungCap.Name = "mnuNhaCungCap";
            mnuNhaCungCap.Section = "Cửa hàng";
            mnuNhaCungCap.Size = new Size(299, 54);
            mnuNhaCungCap.TabIndex = 5;
            mnuNhaCungCap.Text = "Nhà cung cấp";
            mnuNhaCungCap.Click += mnu_Click;
            // 
            // lblNhomGiaoDich
            // 
            lblNhomGiaoDich.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            lblNhomGiaoDich.ForeColor = Color.FromArgb(130, 120, 125);
            lblNhomGiaoDich.Location = new Point(0, 327);
            lblNhomGiaoDich.Margin = new Padding(0);
            lblNhomGiaoDich.Name = "lblNhomGiaoDich";
            lblNhomGiaoDich.Padding = new Padding(36, 21, 0, 0);
            lblNhomGiaoDich.Size = new Size(299, 51);
            lblNhomGiaoDich.TabIndex = 6;
            lblNhomGiaoDich.Text = "GIAO DỊCH";
            // 
            // mnuNhapKho
            // 
            mnuNhapKho.Glyph = "";
            mnuNhapKho.Location = new Point(0, 378);
            mnuNhapKho.Margin = new Padding(0);
            mnuNhapKho.Name = "mnuNhapKho";
            mnuNhapKho.Section = "Giao dịch";
            mnuNhapKho.Size = new Size(299, 54);
            mnuNhapKho.TabIndex = 7;
            mnuNhapKho.Text = "Nhập kho / Phiếu nhập";
            mnuNhapKho.Click += mnu_Click;
            // 
            // mnuBanHang
            // 
            mnuBanHang.Glyph = "";
            mnuBanHang.Location = new Point(0, 432);
            mnuBanHang.Margin = new Padding(0);
            mnuBanHang.Name = "mnuBanHang";
            mnuBanHang.Section = "Giao dịch";
            mnuBanHang.Size = new Size(299, 54);
            mnuBanHang.TabIndex = 8;
            mnuBanHang.Text = "Bán hàng / POS";
            mnuBanHang.Click += mnu_Click;
            // 
            // mnuDonHang
            // 
            mnuDonHang.Glyph = "";
            mnuDonHang.Location = new Point(0, 486);
            mnuDonHang.Margin = new Padding(0);
            mnuDonHang.Name = "mnuDonHang";
            mnuDonHang.Section = "Giao dịch";
            mnuDonHang.Size = new Size(299, 54);
            mnuDonHang.TabIndex = 9;
            mnuDonHang.Text = "Đơn hàng";
            mnuDonHang.Click += mnu_Click;
            // 
            // mnuDoiTra
            // 
            mnuDoiTra.Glyph = "";
            mnuDoiTra.Location = new Point(0, 540);
            mnuDoiTra.Margin = new Padding(0);
            mnuDoiTra.Name = "mnuDoiTra";
            mnuDoiTra.Section = "Giao dịch";
            mnuDoiTra.Size = new Size(299, 54);
            mnuDoiTra.TabIndex = 10;
            mnuDoiTra.Text = "Đổi / Trả hàng";
            mnuDoiTra.Click += mnu_Click;
            // 
            // lblNhomVanHanh
            // 
            lblNhomVanHanh.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            lblNhomVanHanh.ForeColor = Color.FromArgb(130, 120, 125);
            lblNhomVanHanh.Location = new Point(0, 594);
            lblNhomVanHanh.Margin = new Padding(0);
            lblNhomVanHanh.Name = "lblNhomVanHanh";
            lblNhomVanHanh.Padding = new Padding(36, 21, 0, 0);
            lblNhomVanHanh.Size = new Size(299, 51);
            lblNhomVanHanh.TabIndex = 11;
            lblNhomVanHanh.Text = "VẬN HÀNH";
            // 
            // mnuTonKho
            // 
            mnuTonKho.Glyph = "";
            mnuTonKho.Location = new Point(0, 645);
            mnuTonKho.Margin = new Padding(0);
            mnuTonKho.Name = "mnuTonKho";
            mnuTonKho.Section = "Vận hành";
            mnuTonKho.Size = new Size(299, 54);
            mnuTonKho.TabIndex = 12;
            mnuTonKho.Text = "Tồn kho";
            mnuTonKho.Click += mnu_Click;
            // 
            // mnuBaoCao
            // 
            mnuBaoCao.Glyph = "";
            mnuBaoCao.Location = new Point(0, 699);
            mnuBaoCao.Margin = new Padding(0);
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.Section = "Vận hành";
            mnuBaoCao.Size = new Size(299, 54);
            mnuBaoCao.TabIndex = 13;
            mnuBaoCao.Text = "Báo cáo";
            mnuBaoCao.Click += mnu_Click;
            // 
            // mnuNguoiDung
            // 
            mnuNguoiDung.Glyph = "";
            mnuNguoiDung.Location = new Point(0, 753);
            mnuNguoiDung.Margin = new Padding(0);
            mnuNguoiDung.Name = "mnuNguoiDung";
            mnuNguoiDung.Section = "Vận hành";
            mnuNguoiDung.Size = new Size(299, 54);
            mnuNguoiDung.TabIndex = 14;
            mnuNguoiDung.Text = "Quản lý người dùng";
            mnuNguoiDung.Click += mnu_Click;
            // 
            // pnlDangXuat
            // 
            pnlDangXuat.BackColor = Color.White;
            pnlDangXuat.Controls.Add(mnuDangXuat);
            pnlDangXuat.Controls.Add(pnlGachNgang);
            pnlDangXuat.Dock = DockStyle.Bottom;
            pnlDangXuat.Location = new Point(0, 844);
            pnlDangXuat.Margin = new Padding(0);
            pnlDangXuat.Name = "pnlDangXuat";
            pnlDangXuat.Size = new Size(299, 96);
            pnlDangXuat.TabIndex = 2;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Dock = DockStyle.Fill;
            mnuDangXuat.Glyph = "";
            mnuDangXuat.Location = new Point(0, 1);
            mnuDangXuat.Margin = new Padding(0);
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(299, 95);
            mnuDangXuat.TabIndex = 1;
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // pnlGachNgang
            // 
            pnlGachNgang.BackColor = Color.FromArgb(233, 226, 229);
            pnlGachNgang.Dock = DockStyle.Top;
            pnlGachNgang.Location = new Point(0, 0);
            pnlGachNgang.Margin = new Padding(0);
            pnlGachNgang.Name = "pnlGachNgang";
            pnlGachNgang.Size = new Size(299, 1);
            pnlGachNgang.TabIndex = 0;
            // 
            // pnlLogo
            // 
            pnlLogo.BackColor = Color.White;
            pnlLogo.Controls.Add(lblMoTaPhanMem);
            pnlLogo.Controls.Add(lblTenPhanMem);
            pnlLogo.Controls.Add(lblLogoIcon);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Margin = new Padding(0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(299, 96);
            pnlLogo.TabIndex = 0;
            // 
            // lblMoTaPhanMem
            // 
            lblMoTaPhanMem.AutoSize = true;
            lblMoTaPhanMem.Font = new Font("Segoe UI", 8.25F);
            lblMoTaPhanMem.ForeColor = Color.FromArgb(130, 120, 125);
            lblMoTaPhanMem.Location = new Point(105, 57);
            lblMoTaPhanMem.Name = "lblMoTaPhanMem";
            lblMoTaPhanMem.Size = new Size(165, 23);
            lblMoTaPhanMem.TabIndex = 2;
            lblMoTaPhanMem.Text = "Cửa hàng thời trang";
            // 
            // lblTenPhanMem
            // 
            lblTenPhanMem.AutoSize = true;
            lblTenPhanMem.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblTenPhanMem.ForeColor = Color.FromArgb(40, 33, 37);
            lblTenPhanMem.Location = new Point(105, 18);
            lblTenPhanMem.Name = "lblTenPhanMem";
            lblTenPhanMem.Size = new Size(106, 32);
            lblTenPhanMem.TabIndex = 1;
            lblTenPhanMem.Text = "LUMINA";
            // 
            // lblLogoIcon
            // 
            lblLogoIcon.BackColor = Color.FromArgb(160, 82, 111);
            lblLogoIcon.Font = new Font("Segoe UI Symbol", 14F);
            lblLogoIcon.ForeColor = Color.White;
            lblLogoIcon.Location = new Point(30, 18);
            lblLogoIcon.Name = "lblLogoIcon";
            lblLogoIcon.Size = new Size(60, 60);
            lblLogoIcon.TabIndex = 0;
            lblLogoIcon.Text = "✦";
            lblLogoIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlVienPhai
            // 
            pnlVienPhai.BackColor = Color.FromArgb(233, 226, 229);
            pnlVienPhai.Dock = DockStyle.Right;
            pnlVienPhai.Location = new Point(299, 0);
            pnlVienPhai.Margin = new Padding(0);
            pnlVienPhai.Name = "pnlVienPhai";
            pnlVienPhai.Size = new Size(1, 940);
            pnlVienPhai.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(253, 245, 248);
            ClientSize = new Size(1740, 940);
            Controls.Add(pnlPhai);
            Controls.Add(pnlDanhMuc);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1380, 820);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LUMINA - Quản lý cửa hàng thời trang";
            pnlPhai.ResumeLayout(false);
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            flpThongTin.ResumeLayout(false);
            flpThongTin.PerformLayout();
            pnlDanhMuc.ResumeLayout(false);
            flpMenu.ResumeLayout(false);
            pnlDangXuat.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Panel pnlManHinhChinh;
        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblDuongDan;
        private System.Windows.Forms.FlowLayoutPanel flpThongTin;
        private System.Windows.Forms.Label lblIconChiNhanh;
        private System.Windows.Forms.Label lblChiNhanh;
        private System.Windows.Forms.Panel pnlGachDoc;
        private System.Windows.Forms.Label lblIconNguoiDung;
        private System.Windows.Forms.Label lblNguoiDung;
        private System.Windows.Forms.Panel pnlVienDuoi;
        private System.Windows.Forms.Panel pnlDanhMuc;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private System.Windows.Forms.Label lblNhomCuaHang;
        private SidebarItem mnuTongQuan;
        private SidebarItem mnuSanPham;
        private SidebarItem mnuDanhMuc;
        private SidebarItem mnuKhachHang;
        private SidebarItem mnuNhaCungCap;
        private System.Windows.Forms.Label lblNhomGiaoDich;
        private SidebarItem mnuNhapKho;
        private SidebarItem mnuBanHang;
        private SidebarItem mnuDonHang;
        private SidebarItem mnuDoiTra;
        private System.Windows.Forms.Label lblNhomVanHanh;
        private SidebarItem mnuTonKho;
        private SidebarItem mnuBaoCao;
        private SidebarItem mnuNguoiDung;
        private System.Windows.Forms.Panel pnlDangXuat;
        private SidebarItem mnuDangXuat;
        private System.Windows.Forms.Panel pnlGachNgang;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblMoTaPhanMem;
        private System.Windows.Forms.Label lblTenPhanMem;
        private System.Windows.Forms.Label lblLogoIcon;
        private System.Windows.Forms.Panel pnlVienPhai;
    }
}