using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using CyberStationManagement.DAL;
using CyberStationManagement.Utils;
using CyberStationManagement.Models;
using CyberStationManagement.Forms;

namespace CyberStationManagement
{
    public partial class frmLogin : Form
    {
        private readonly UserDAL _userDAL = new UserDAL();

        public frmLogin()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Vui lòng nhập đầy đủ thông tin!";
                lblError.Visible = true;
                return;
            }

            // ✅ SHA-256 hash
            string hash = HashPassword(password);
            var user = _userDAL.Login(username, hash);

            if (user == null)
            {
                lblError.Text = "Sai tên đăng nhập hoặc mật khẩu!";
                lblError.Visible = true;
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            if (user.IsLocked)
            {
                lblError.Text = "Tài khoản đã bị khóa. Liên hệ Admin!";
                lblError.Visible = true;
                return;
            }

            if (!user.IsActive)
            {
                lblError.Text = "Tài khoản chưa được kích hoạt!";
                lblError.Visible = true;
                return;
            }

            // Đăng nhập thành công
            SessionManager.CurrentUser = user;
            _userDAL.UpdateFailedLogin(user.UserID, 0);
            lblError.Visible = false;

            // ✅ PHÂN QUYỀN ROLE
            OpenFormByRole(user.Role);
        }

        /// <summary>
        /// Mở form tương ứng với Role của user.
        /// Admin / Staff  → frmMain (toàn quyền)
        /// Customer       → frmCustomerHome (hạn chế)
        /// </summary>
        private void OpenFormByRole(string role)
        {
            Form nextForm;
            switch (role)
            {
                case "Admin":
                case "Staff":
                    nextForm = new frmMain();
                    break;
                case "Customer":
                    nextForm = new frmCustomerHome();
                    break;
                default:
                    lblError.Text = $"Role '{role}' không được hỗ trợ!";
                    lblError.Visible = true;
                    SessionManager.Logout();
                    return;
            }

            nextForm.FormClosed += (s, ev) =>
            {
                if (SessionManager.CurrentUser == null)
                    this.Show();
            };
            nextForm.Show();
            this.Hide();
        }

        // ✅ SHA-256
        private string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPass.Checked ? '\0' : '*';
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) txtPassword.Focus();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnLogin_Click(sender, e);
        }

        private void txtUsername_Enter(object sender, EventArgs e)
        {
            pnlUserWrapper.BackColor = Color.FromArgb(255, 192, 203);
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            pnlUserWrapper.BackColor = Color.FromArgb(245, 165, 185);
        }

        private void frmLogin_Load(object sender, EventArgs e) { }
        private void pnlMain_Paint(object sender, PaintEventArgs e) { }
        private void lblPassword_Click(object sender, EventArgs e) { }
        private void pnlUserWrapper_Paint(object sender, PaintEventArgs e) { }
        private void txtUsername_TextChanged(object sender, EventArgs e) { }
        private void lblUsername_Click(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
    }
}