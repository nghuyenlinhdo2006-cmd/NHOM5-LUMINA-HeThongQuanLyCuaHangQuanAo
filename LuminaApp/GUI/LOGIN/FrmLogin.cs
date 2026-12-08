using System;
using System.Drawing;
using System.Windows.Forms;
using LuminaApp.BLL;
using LuminaApp.Common;

namespace LuminaApp.GUI.LOGIN
{
    // Giao diện nằm trong FrmLogin.Designer.cs (mở tab [Design] để kéo thả).
    // File này chỉ chứa xử lý sự kiện.
    public partial class FrmLogin : Form
    {
        private readonly AuthService _authService;

        public FrmLogin(AuthService authService)
        {
            _authService = authService;
            InitializeComponent();
            GiaoDien.ApDungFont(this);   // dùng font chung của app (Inter nếu có)
        }

        private void FrmLogin_Load(object? sender, EventArgs e)
        {
            CenterPanels();
        }

        private void FrmLogin_Resize(object? sender, EventArgs e)
        {
            CenterPanels();
        }

        // Nửa trái chiếm 1/2 form; căn giữa khối đăng nhập và khối slogan
        private void CenterPanels()
        {
            pnlLeft.Width = ClientSize.Width / 2;
            pnlForm.Location = new Point((pnlRight.Width - pnlForm.Width) / 2,
                                         (pnlRight.Height - pnlForm.Height) / 2);
            pnlTagline.Location = new Point(64, (pnlLeft.Height - pnlTagline.Height) / 2);
        }

        private void btnShow_Click(object? sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !txtPass.UseSystemPasswordChar;
            btnShow.Text = txtPass.UseSystemPasswordChar ? "Hiện" : "Ẩn";
        }

        // ---------- Đăng nhập ----------
        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text;

            if (user == "" || pass == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Lumina");
                return;
            }

            Control? btn = sender as Control;
            if (btn != null) btn.Enabled = false;   // chặn bấm nhiều lần

            try
            {
                KetQuaDangNhap kq = await _authService.DangNhapAsync(user, pass);

                if (!kq.ThanhCong)
                {
                    MessageBox.Show(kq.ThongBao, "Lumina",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPass.Clear();
                    txtPass.Focus();
                    return;
                }

                PhienDangNhap.DangNhap(kq.TaiKhoan!);
                DialogResult = DialogResult.OK;   // đóng form đăng nhập, Program mở FrmMain
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối database: " + ex.Message, "Lumina",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (btn != null) btn.Enabled = true;
            }
        }
    }
}
