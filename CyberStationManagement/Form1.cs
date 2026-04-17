using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using CyberStationManagement.DAL;
using CyberStationManagement.Utils;

namespace CyberStationManagement
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void lblPassword_Click(object sender, EventArgs e)
        {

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

            // Hash password SHA256 trước khi so sánh
            string hash = HashPassword(password);
            var user = UserDAL.Login(username, hash);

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
            UserDAL.UpdateFailedLogin(user.UserID, 0); // reset đếm sai

            var main = new frmMain();
            main.Show();
            this.Hide();
        }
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

        // Ấn Enter trong txtUsername nhảy sang txtPassword
        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtPassword.Focus();
        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void pnlUserWrapper_Paint(object sender, PaintEventArgs e)
        {
            
        }
        private void txtUsername_Enter(object sender, EventArgs e)
        {
            pnlUserWrapper.BackColor = Color.FromArgb(255, 192, 203); // Hồng nhạt hơn một chút
        }

        // Khi người dùng click ra ngoài
        private void txtUsername_Leave(object sender, EventArgs e)
        {
            pnlUserWrapper.BackColor = Color.FromArgb(245, 165, 185); // Trở về màu cũ
        }
    }
}
