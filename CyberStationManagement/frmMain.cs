using BLL;
using CyberStationManagement.BLL; // Thêm using BLL
using CyberStationManagement.DAL; // Thêm using DAL
using CyberStationManagement.Forms;
using CyberStationManagement.Utils;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CyberStationManagement
{
    public partial class frmMain : Form
    {
        // ✅ KHỞI TẠO TẬP TRUNG: 
        // Sau này muốn đổi sang bản EF, bạn chỉ cần sửa dòng "new ComputerDAL()" thành "new ComputerDAL_EF()" tại đây.
        private readonly  ComputerBLL _computerBLL = new ComputerBLL(new ComputerDAL());
        private readonly CustomerBLL _customerBLL = new CustomerBLL(new CustomerDAL());
        private readonly ProductBLL _productBLL = new ProductBLL(new ProductDAL());

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Hiển thị tên người dùng đang đăng nhập (Staff)
            if (SessionManager.CurrentUser != null)
            {
                this.Text = "Hệ thống quản lý tiệm Net - Xin chào: " + SessionManager.CurrentUser.FullName;
            }

            // Mặc định mở quản lý máy tính
            OpenChildForm(new frmComputers(_computerBLL)); // Truyền BLL vào
            HighlightButton(btnComputers);
        }

        private void btnComputers_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmComputers(_computerBLL));
            HighlightButton((Button)sender);
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            // ✅ KẾT NỐI FORM KHÁCH HÀNG (Nội dung 3 & 4)
            // Giả sử bạn đã có frmCustomers, hãy truyền _customerBLL vào
            // OpenChildForm(new frmCustomers(_customerBLL)); 

            MessageBox.Show("Đang mở quản lý khách hàng...", "Thông báo",
               MessageBoxButtons.OK, MessageBoxIcon.Information);
            HighlightButton((Button)sender);
        }
        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            // ✅ KẾT NỐI FORM SẢN PHẨM/DỊCH VỤ (Nội dung 5)
            // OpenChildForm(new frmProducts(_productBLL));

            MessageBox.Show("Đang mở quản lý dịch vụ...", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            HighlightButton((Button)sender);
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            // Chức năng báo cáo/thống kê
            MessageBox.Show("Chức năng báo cáo đang được cập nhật!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            HighlightButton((Button)sender);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất khỏi hệ thống?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                SessionManager.Logout();
                // Quay lại màn hình đăng nhập
                frmLogin login = new frmLogin();
                login.Show();
                this.Hide(); // Ẩn Main thay vì Close để tránh tắt toàn bộ App ngay lập tức
            }
        }

        private void OpenChildForm(Form childForm)
        {
            // Dọn dẹp bộ nhớ các form cũ
            foreach (Control c in pnlContent.Controls)
            {
                if (c is Form f)
                {
                    f.Close();
                    f.Dispose();
                }
            }
            pnlContent.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void HighlightButton(Button active)
        {
            Button[] all = { btnComputers, btnCustomers, btnProducts, btnReport, btnLogout };

            foreach (var btn in all)
            {
                btn.BackColor = Color.Transparent;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
            }

            active.BackColor = Color.FromArgb(55, 138, 221);
            active.ForeColor = Color.White;
        }
    }
}