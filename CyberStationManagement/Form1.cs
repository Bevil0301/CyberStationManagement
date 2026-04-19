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
                lblError.Text = "Vui long nhap day du thong tin!";
                lblError.Visible = true;
                return;
            }

            string hash = HashPassword(password);
            var user = _userDAL.Login(username, hash);

            if (user == null)
            {
                lblError.Text = "Sai ten dang nhap hoac mat khau!";
                lblError.Visible = true;
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            if (user.IsLocked)
            {
                lblError.Text = "Tai khoan bi khoa. Lien he Admin!";
                lblError.Visible = true;
                return;
            }

            if (!user.IsActive)
            {
                lblError.Text = "Tai khoan chua duoc kich hoat!";
                lblError.Visible = true;
                return;
            }

            SessionManager.CurrentUser = user;
            _userDAL.UpdateFailedLogin(user.UserID, 0);
            lblError.Visible = false;

            OpenFormByRole(user.Role);
        }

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
                    lblError.Text = "Role khong hop le!";
                    lblError.Visible = true;
                    SessionManager.Logout();
                    return;
            }

            nextForm.FormClosed += (s, ev) =>
            {
                if (SessionManager.CurrentUser == null) this.Show();
            };
            nextForm.Show();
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

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) txtPassword.Focus();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnLogin_Click(sender, e);
        }

        private void txtUsername_Enter(object sender, EventArgs e) { pnlUserWrapper.BackColor = Color.FromArgb(255, 192, 203); }
        private void txtUsername_Leave(object sender, EventArgs e) { pnlUserWrapper.BackColor = Color.FromArgb(245, 165, 185); }
        private void frmLogin_Load(object sender, EventArgs e) { }
        private void pnlMain_Paint(object sender, PaintEventArgs e) { }
        private void lblPassword_Click(object sender, EventArgs e) { }
        private void pnlUserWrapper_Paint(object sender, PaintEventArgs e) { }
        private void txtUsername_TextChanged(object sender, EventArgs e) { }
        private void lblUsername_Click(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
    }
}
