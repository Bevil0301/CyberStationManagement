namespace CyberStationManagement
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.btnComputers = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnStaff = new System.Windows.Forms.Button();
            this.btnMaintenance = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();

            this.pnlSidebar.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.SuspendLayout();

            // ── pnlSidebar ────────────────────────────────────────────────
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(26, 26, 46);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnMaintenance);
            this.pnlSidebar.Controls.Add(this.btnStaff);
            this.pnlSidebar.Controls.Add(this.btnReport);
            this.pnlSidebar.Controls.Add(this.btnProducts);
            this.pnlSidebar.Controls.Add(this.btnCustomers);
            this.pnlSidebar.Controls.Add(this.btnComputers);
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Width = 160;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);

            // ── pnlLogo ───────────────────────────────────────────────────
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(15, 15, 35);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Height = 60;
            this.pnlLogo.Controls.Add(this.lblAppName);

            this.lblAppName.Text = "CYBER NET";
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.FromArgb(55, 138, 221);
            this.lblAppName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ── btnComputers ──────────────────────────────────────────────
            this.btnComputers.Text = "May tinh";
            this.btnComputers.Location = new System.Drawing.Point(0, 60);
            this.btnComputers.Size = new System.Drawing.Size(160, 44);
            this.btnComputers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComputers.FlatAppearance.BorderSize = 0;
            this.btnComputers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 44, 70);
            this.btnComputers.BackColor = System.Drawing.Color.Transparent;
            this.btnComputers.ForeColor = System.Drawing.Color.White;
            this.btnComputers.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.btnComputers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnComputers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnComputers.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnComputers.Click += new System.EventHandler(this.btnComputers_Click);

            // ── btnCustomers ──────────────────────────────────────────────
            this.btnCustomers.Text = "Khach hang";
            this.btnCustomers.Location = new System.Drawing.Point(0, 104);
            this.btnCustomers.Size = new System.Drawing.Size(160, 44);
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 44, 70);
            this.btnCustomers.BackColor = System.Drawing.Color.Transparent;
            this.btnCustomers.ForeColor = System.Drawing.Color.White;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.btnCustomers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomers.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);

            // ── btnProducts ───────────────────────────────────────────────
            this.btnProducts.Text = "San pham";
            this.btnProducts.Location = new System.Drawing.Point(0, 148);
            this.btnProducts.Size = new System.Drawing.Size(160, 44);
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 44, 70);
            this.btnProducts.BackColor = System.Drawing.Color.Transparent;
            this.btnProducts.ForeColor = System.Drawing.Color.White;
            this.btnProducts.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.btnProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProducts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProducts.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);

            // ── btnStaff ──────────────────────────────────────────────────
            this.btnStaff.Text = "Nhan vien";
            this.btnStaff.Location = new System.Drawing.Point(0, 192);
            this.btnStaff.Size = new System.Drawing.Size(160, 44);
            this.btnStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStaff.FlatAppearance.BorderSize = 0;
            this.btnStaff.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 44, 70);
            this.btnStaff.BackColor = System.Drawing.Color.Transparent;
            this.btnStaff.ForeColor = System.Drawing.Color.White;
            this.btnStaff.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.btnStaff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStaff.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnStaff.Click += new System.EventHandler(this.btnStaff_Click);

            // ── btnMaintenance ────────────────────────────────────────────
            this.btnMaintenance.Text = "Bao tri";
            this.btnMaintenance.Location = new System.Drawing.Point(0, 236);
            this.btnMaintenance.Size = new System.Drawing.Size(160, 44);
            this.btnMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaintenance.FlatAppearance.BorderSize = 0;
            this.btnMaintenance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 44, 70);
            this.btnMaintenance.BackColor = System.Drawing.Color.Transparent;
            this.btnMaintenance.ForeColor = System.Drawing.Color.White;
            this.btnMaintenance.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.btnMaintenance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMaintenance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMaintenance.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnMaintenance.Click += new System.EventHandler(this.btnMaintenance_Click);

            // ── btnReport ─────────────────────────────────────────────────
            this.btnReport.Text = "Bao cao";
            this.btnReport.Location = new System.Drawing.Point(0, 280);
            this.btnReport.Size = new System.Drawing.Size(160, 44);
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReport.FlatAppearance.BorderSize = 0;
            this.btnReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 44, 70);
            this.btnReport.BackColor = System.Drawing.Color.Transparent;
            this.btnReport.ForeColor = System.Drawing.Color.White;
            this.btnReport.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.btnReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReport.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);

            // ── btnLogout ─────────────────────────────────────────────────
            this.btnLogout.Text = "Dang xuat";
            this.btnLogout.Location = new System.Drawing.Point(0, 460);
            this.btnLogout.Size = new System.Drawing.Size(160, 44);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(80, 20, 20);
            this.btnLogout.BackColor = System.Drawing.Color.Transparent;
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(255, 120, 120);
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // ── pnlContent ────────────────────────────────────────────────
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlContent_Paint);

            // ── Form ──────────────────────────────────────────────────────
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "He thong quan ly tiem Net";
            this.Load += new System.EventHandler(this.frmMain_Load);

            this.pnlSidebar.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Button btnComputers;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnStaff;
        private System.Windows.Forms.Button btnMaintenance;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnLogout;
    }
}