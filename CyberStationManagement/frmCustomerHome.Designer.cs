namespace CyberStationManagement.Forms
{
    partial class frmCustomerHome
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // Header
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderRight = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlHeaderLeft = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();

            // Tabs
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabProfile = new System.Windows.Forms.TabPage();
            this.tabMenu = new System.Windows.Forms.TabPage();
            this.tabCart = new System.Windows.Forms.TabPage();
            this.tabTopUp = new System.Windows.Forms.TabPage();

            // Profile tab
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblCodeL = new System.Windows.Forms.Label(); this.lblCode = new System.Windows.Forms.Label();
            this.lblBalanceL = new System.Windows.Forms.Label(); this.lblBalance = new System.Windows.Forms.Label();
            this.lblLevelL = new System.Windows.Forms.Label(); this.lblLevel = new System.Windows.Forms.Label();
            this.lblPointsL = new System.Windows.Forms.Label(); this.lblPoints = new System.Windows.Forms.Label();
            this.lblSpentL = new System.Windows.Forms.Label(); this.lblSpent = new System.Windows.Forms.Label();
            this.lblPhoneL = new System.Windows.Forms.Label(); this.lblPhone = new System.Windows.Forms.Label();
            this.lblEmailL = new System.Windows.Forms.Label(); this.lblEmail = new System.Windows.Forms.Label();
            this.lblRegDateL = new System.Windows.Forms.Label(); this.lblRegDate = new System.Windows.Forms.Label();
            this.pbLevel = new System.Windows.Forms.ProgressBar();
            this.lblNextLevel = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();

            // Menu tab
            this.pnlMenuTop = new System.Windows.Forms.Panel();
            this.lblMenuTitle = new System.Windows.Forms.Label();
            this.flpProducts = new System.Windows.Forms.FlowLayoutPanel();

            // Cart tab
            this.pnlCartTop = new System.Windows.Forms.Panel();
            this.lblCartHeader = new System.Windows.Forms.Label();
            this.btnRemoveRow = new System.Windows.Forms.Button();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.pnlCartBottom = new System.Windows.Forms.Panel();
            this.lblOrderTotal = new System.Windows.Forms.Label();
            this.btnPlaceOrder = new System.Windows.Forms.Button();

            // TopUp tab
            this.lblTopUpInfo = new System.Windows.Forms.Label();
            this.dgvTopUp = new System.Windows.Forms.DataGridView();

            this.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopUp)).BeginInit();

            // ============================================================
            // HEADER — dùng Dock để không bao giờ bị lệch
            // ============================================================
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(22, 22, 40);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 70;
            this.pnlHeader.Controls.Add(this.pnlHeaderRight);
            this.pnlHeader.Controls.Add(this.pnlHeaderLeft);

            // Panel phải — chứa 2 nút ĐĂNG XUẤT + LÀM MỚI
            this.pnlHeaderRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlHeaderRight.Width = 230;
            this.pnlHeaderRight.BackColor = System.Drawing.Color.FromArgb(22, 22, 40);
            this.pnlHeaderRight.Controls.Add(this.btnLogout);
            this.pnlHeaderRight.Controls.Add(this.btnRefresh);

            // ✅ NÚT ĐĂNG XUẤT — Dock=Right, luôn hiển thị
            this.btnLogout.Text = "Dang xuat";
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnLogout.Width = 110;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(192, 30, 30);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // Nút làm mới
            this.btnRefresh.Text = "Lam moi";
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnRefresh.Width = 100;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(55, 110, 200);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // Panel trái — chứa tên và subtitle
            this.pnlHeaderLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeaderLeft.BackColor = System.Drawing.Color.FromArgb(22, 22, 40);
            this.pnlHeaderLeft.Controls.Add(this.lblSubtitle);
            this.pnlHeaderLeft.Controls.Add(this.lblWelcome);

            this.lblWelcome.Text = "Xin chao!";
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 15f, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(18, 10);
            this.lblWelcome.AutoSize = true;

            this.lblSubtitle.Text = "Cong thong tin khach hang  -  CYBER NET";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(140, 160, 200);
            this.lblSubtitle.Location = new System.Drawing.Point(20, 44);
            this.lblSubtitle.AutoSize = true;

            // ============================================================
            // TABS
            // ============================================================
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.tabMain.ItemSize = new System.Drawing.Size(160, 32);
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);

            this.tabProfile.Text = "Tai khoan"; this.tabProfile.BackColor = System.Drawing.Color.FromArgb(248, 249, 252); this.tabProfile.UseVisualStyleBackColor = false;
            this.tabMenu.Text = "Menu dat mon"; this.tabMenu.BackColor = System.Drawing.Color.FromArgb(245, 246, 250); this.tabMenu.UseVisualStyleBackColor = false;
            this.tabCart.Text = "Gio hang"; this.tabCart.BackColor = System.Drawing.Color.FromArgb(248, 249, 252); this.tabCart.UseVisualStyleBackColor = false;
            this.tabTopUp.Text = "Lich su nap tien"; this.tabTopUp.BackColor = System.Drawing.Color.FromArgb(248, 249, 252); this.tabTopUp.UseVisualStyleBackColor = false;

            // ============================================================
            // TAB 1 — TÀI KHOẢN
            // ============================================================
            this.pnlCard.Location = new System.Drawing.Point(20, 16);
            this.pnlCard.Size = new System.Drawing.Size(560, 420);
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Ma KH
            this.lblCodeL.Text = "Ma khach hang:"; this.lblCodeL.Location = new System.Drawing.Point(18, 18); this.lblCodeL.Size = new System.Drawing.Size(140, 24); this.lblCodeL.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.lblCodeL.ForeColor = System.Drawing.Color.Gray;
            this.lblCode.Text = "—"; this.lblCode.Location = new System.Drawing.Point(162, 18); this.lblCode.Size = new System.Drawing.Size(380, 24); this.lblCode.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            // So du
            this.lblBalanceL.Text = "So du hien tai:"; this.lblBalanceL.Location = new System.Drawing.Point(18, 52); this.lblBalanceL.Size = new System.Drawing.Size(140, 52); this.lblBalanceL.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.lblBalanceL.ForeColor = System.Drawing.Color.Gray; this.lblBalanceL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBalance.Text = "—"; this.lblBalance.Location = new System.Drawing.Point(162, 46); this.lblBalance.Size = new System.Drawing.Size(380, 56); this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 22f, System.Drawing.FontStyle.Bold); this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(30, 160, 30);
            // Hang TV
            this.lblLevelL.Text = "Hang thanh vien:"; this.lblLevelL.Location = new System.Drawing.Point(18, 112); this.lblLevelL.Size = new System.Drawing.Size(140, 24); this.lblLevelL.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.lblLevelL.ForeColor = System.Drawing.Color.Gray;
            this.lblLevel.Text = "—"; this.lblLevel.Location = new System.Drawing.Point(162, 112); this.lblLevel.Size = new System.Drawing.Size(380, 24); this.lblLevel.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
            // Diem
            this.lblPointsL.Text = "Diem tich luy:"; this.lblPointsL.Location = new System.Drawing.Point(18, 146); this.lblPointsL.Size = new System.Drawing.Size(140, 22); this.lblPointsL.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.lblPointsL.ForeColor = System.Drawing.Color.Gray;
            this.lblPoints.Text = "—"; this.lblPoints.Location = new System.Drawing.Point(162, 146); this.lblPoints.Size = new System.Drawing.Size(380, 22); this.lblPoints.Font = new System.Drawing.Font("Segoe UI", 10f);
            // Tong chi
            this.lblSpentL.Text = "Tong chi tieu:"; this.lblSpentL.Location = new System.Drawing.Point(18, 176); this.lblSpentL.Size = new System.Drawing.Size(140, 22); this.lblSpentL.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.lblSpentL.ForeColor = System.Drawing.Color.Gray;
            this.lblSpent.Text = "—"; this.lblSpent.Location = new System.Drawing.Point(162, 176); this.lblSpent.Size = new System.Drawing.Size(380, 22); this.lblSpent.Font = new System.Drawing.Font("Segoe UI", 10f);
            // SDT
            this.lblPhoneL.Text = "Dien thoai:"; this.lblPhoneL.Location = new System.Drawing.Point(18, 206); this.lblPhoneL.Size = new System.Drawing.Size(140, 22); this.lblPhoneL.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.lblPhoneL.ForeColor = System.Drawing.Color.Gray;
            this.lblPhone.Text = "—"; this.lblPhone.Location = new System.Drawing.Point(162, 206); this.lblPhone.Size = new System.Drawing.Size(380, 22); this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10f);
            // Email
            this.lblEmailL.Text = "Email:"; this.lblEmailL.Location = new System.Drawing.Point(18, 236); this.lblEmailL.Size = new System.Drawing.Size(140, 22); this.lblEmailL.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.lblEmailL.ForeColor = System.Drawing.Color.Gray;
            this.lblEmail.Text = "—"; this.lblEmail.Location = new System.Drawing.Point(162, 236); this.lblEmail.Size = new System.Drawing.Size(380, 22); this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10f);
            // Ngay DK
            this.lblRegDateL.Text = "Ngay dang ky:"; this.lblRegDateL.Location = new System.Drawing.Point(18, 266); this.lblRegDateL.Size = new System.Drawing.Size(140, 22); this.lblRegDateL.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.lblRegDateL.ForeColor = System.Drawing.Color.Gray;
            this.lblRegDate.Text = "—"; this.lblRegDate.Location = new System.Drawing.Point(162, 266); this.lblRegDate.Size = new System.Drawing.Size(380, 22); this.lblRegDate.Font = new System.Drawing.Font("Segoe UI", 10f);
            // Progress
            this.pbLevel.Location = new System.Drawing.Point(18, 308); this.pbLevel.Size = new System.Drawing.Size(516, 16); this.pbLevel.Style = System.Windows.Forms.ProgressBarStyle.Continuous; this.pbLevel.Maximum = 100;
            this.lblNextLevel.Text = ""; this.lblNextLevel.Location = new System.Drawing.Point(18, 330); this.lblNextLevel.Size = new System.Drawing.Size(516, 20); this.lblNextLevel.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Italic); this.lblNextLevel.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Text = "De nap tien, lien he nhan vien quay le."; this.lblHint.Location = new System.Drawing.Point(18, 365); this.lblHint.Size = new System.Drawing.Size(516, 22); this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Italic); this.lblHint.ForeColor = System.Drawing.Color.FromArgb(80, 100, 180);

            this.pnlCard.Controls.Add(this.lblCodeL); this.pnlCard.Controls.Add(this.lblCode);
            this.pnlCard.Controls.Add(this.lblBalanceL); this.pnlCard.Controls.Add(this.lblBalance);
            this.pnlCard.Controls.Add(this.lblLevelL); this.pnlCard.Controls.Add(this.lblLevel);
            this.pnlCard.Controls.Add(this.lblPointsL); this.pnlCard.Controls.Add(this.lblPoints);
            this.pnlCard.Controls.Add(this.lblSpentL); this.pnlCard.Controls.Add(this.lblSpent);
            this.pnlCard.Controls.Add(this.lblPhoneL); this.pnlCard.Controls.Add(this.lblPhone);
            this.pnlCard.Controls.Add(this.lblEmailL); this.pnlCard.Controls.Add(this.lblEmail);
            this.pnlCard.Controls.Add(this.lblRegDateL); this.pnlCard.Controls.Add(this.lblRegDate);
            this.pnlCard.Controls.Add(this.pbLevel); this.pnlCard.Controls.Add(this.lblNextLevel);
            this.pnlCard.Controls.Add(this.lblHint);
            this.tabProfile.Controls.Add(this.pnlCard);

            // ============================================================
            // TAB 2 — MENU
            // ============================================================
            this.pnlMenuTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuTop.Height = 44;
            this.pnlMenuTop.BackColor = System.Drawing.Color.FromArgb(238, 240, 248);
            this.pnlMenuTop.Controls.Add(this.lblMenuTitle);

            this.lblMenuTitle.Text = "Thuc don - Chon san pham va them vao gio hang:";
            this.lblMenuTitle.Location = new System.Drawing.Point(14, 11);
            this.lblMenuTitle.AutoSize = true;
            this.lblMenuTitle.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.lblMenuTitle.ForeColor = System.Drawing.Color.FromArgb(30, 40, 80);

            this.flpProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpProducts.AutoScroll = true;
            this.flpProducts.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.flpProducts.Padding = new System.Windows.Forms.Padding(10);

            this.tabMenu.Controls.Add(this.flpProducts);
            this.tabMenu.Controls.Add(this.pnlMenuTop);

            // ============================================================
            // TAB 3 — GIỎ HÀNG
            // ============================================================

            // Top toolbar
            this.pnlCartTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCartTop.Height = 48;
            this.pnlCartTop.BackColor = System.Drawing.Color.FromArgb(238, 240, 248);
            this.pnlCartTop.Controls.Add(this.btnClearCart);
            this.pnlCartTop.Controls.Add(this.btnRemoveRow);
            this.pnlCartTop.Controls.Add(this.lblCartHeader);

            this.lblCartHeader.Text = "Gio hang cua ban:";
            this.lblCartHeader.Location = new System.Drawing.Point(14, 13);
            this.lblCartHeader.AutoSize = true;
            this.lblCartHeader.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.lblCartHeader.ForeColor = System.Drawing.Color.FromArgb(30, 40, 80);

            this.btnRemoveRow.Text = "Xoa dong";
            this.btnRemoveRow.Location = new System.Drawing.Point(400, 9);
            this.btnRemoveRow.Size = new System.Drawing.Size(100, 30);
            this.btnRemoveRow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveRow.FlatAppearance.BorderSize = 0;
            this.btnRemoveRow.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnRemoveRow.ForeColor = System.Drawing.Color.White;
            this.btnRemoveRow.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnRemoveRow.Click += new System.EventHandler(this.btnRemoveRow_Click);

            this.btnClearCart.Text = "Xoa het";
            this.btnClearCart.Location = new System.Drawing.Point(510, 9);
            this.btnClearCart.Size = new System.Drawing.Size(100, 30);
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.FlatAppearance.BorderSize = 0;
            this.btnClearCart.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnClearCart.ForeColor = System.Drawing.Color.White;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);

            // DataGridView
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.dgvCart.RowTemplate.Height = 36;
            this.dgvCart.AutoGenerateColumns = false;
            this.dgvCart.ReadOnly = true;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // dgvCart la ReadOnly nen khong can CellValueChanged event

            var colN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colN.Name = "colCN"; colN.HeaderText = "San pham"; colN.Width = 300; colN.ReadOnly = true;
            var colP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colP.Name = "colCP"; colP.HeaderText = "Don gia (d)"; colP.Width = 130; colP.ReadOnly = true;
            colP.DefaultCellStyle.Format = "N0"; colP.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            var colQ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colQ.Name = "colCQ"; colQ.HeaderText = "SL"; colQ.Width = 60;
            colQ.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            var colS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colS.Name = "colCS"; colS.HeaderText = "Thanh tien (d)"; colS.Width = 150; colS.ReadOnly = true;
            colS.DefaultCellStyle.Format = "N0"; colS.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.dgvCart.Columns.Add(colN);
            this.dgvCart.Columns.Add(colP);
            this.dgvCart.Columns.Add(colQ);
            this.dgvCart.Columns.Add(colS);

            // ✅ BOTTOM PANEL — Dock=Bottom, luôn hiển thị ở đáy tab
            this.pnlCartBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCartBottom.Height = 64;
            this.pnlCartBottom.BackColor = System.Drawing.Color.FromArgb(238, 240, 248);
            this.pnlCartBottom.Controls.Add(this.btnPlaceOrder);
            this.pnlCartBottom.Controls.Add(this.lblOrderTotal);

            // Tổng tiền — bên trái
            this.lblOrderTotal.Text = "Tong don hang: 0d";
            this.lblOrderTotal.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblOrderTotal.Width = 400;
            this.lblOrderTotal.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            this.lblOrderTotal.ForeColor = System.Drawing.Color.Gray;
            this.lblOrderTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOrderTotal.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);

            // ✅ NÚT ĐẶT HÀNG — Dock=Right, luôn hiển thị bên phải
            this.btnPlaceOrder.Text = "DAT HANG & THANH TOAN";
            this.btnPlaceOrder.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnPlaceOrder.Width = 260;
            this.btnPlaceOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlaceOrder.FlatAppearance.BorderSize = 0;
            this.btnPlaceOrder.BackColor = System.Drawing.Color.FromArgb(160, 160, 160);
            this.btnPlaceOrder.ForeColor = System.Drawing.Color.White;
            this.btnPlaceOrder.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            this.btnPlaceOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlaceOrder.Enabled = false;
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);

            this.tabCart.Controls.Add(this.dgvCart);
            this.tabCart.Controls.Add(this.pnlCartBottom);
            this.tabCart.Controls.Add(this.pnlCartTop);

            // ============================================================
            // TAB 4 — NẠP TIỀN
            // ============================================================
            this.lblTopUpInfo.Text = "Lich su nap tien gan nhat:";
            this.lblTopUpInfo.Location = new System.Drawing.Point(10, 8);
            this.lblTopUpInfo.AutoSize = true;
            this.lblTopUpInfo.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Italic);
            this.lblTopUpInfo.ForeColor = System.Drawing.Color.Gray;

            this.dgvTopUp.AllowUserToAddRows = false; this.dgvTopUp.AllowUserToDeleteRows = false;
            this.dgvTopUp.ReadOnly = true; this.dgvTopUp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopUp.BackgroundColor = System.Drawing.Color.White; this.dgvTopUp.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTopUp.RowHeadersVisible = false; this.dgvTopUp.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.dgvTopUp.RowTemplate.Height = 30;
            this.dgvTopUp.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.tabTopUp.Controls.Add(this.dgvTopUp);
            this.tabTopUp.Controls.Add(this.lblTopUpInfo);

            // ============================================================
            // ADD TABS
            // ============================================================
            this.tabMain.TabPages.Add(this.tabProfile);
            this.tabMain.TabPages.Add(this.tabMenu);
            this.tabMain.TabPages.Add(this.tabCart);
            this.tabMain.TabPages.Add(this.tabTopUp);

            // ============================================================
            // FORM
            // ============================================================
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cong thong tin - CYBER NET";
            this.BackColor = System.Drawing.Color.White;
            this.Load += new System.EventHandler(this.frmCustomerHome_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopUp)).EndInit();
            this.ResumeLayout(false);
        }

        // ── Control declarations ──────────────────────────────────────────
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderRight;
        private System.Windows.Forms.Panel pnlHeaderLeft;
        private System.Windows.Forms.Label lblWelcome, lblSubtitle;
        private System.Windows.Forms.Button btnLogout, btnRefresh;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabProfile, tabMenu, tabCart, tabTopUp;
        // Profile
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblCodeL, lblCode;
        private System.Windows.Forms.Label lblBalanceL, lblBalance;
        private System.Windows.Forms.Label lblLevelL, lblLevel;
        private System.Windows.Forms.Label lblPointsL, lblPoints;
        private System.Windows.Forms.Label lblSpentL, lblSpent;
        private System.Windows.Forms.Label lblPhoneL, lblPhone;
        private System.Windows.Forms.Label lblEmailL, lblEmail;
        private System.Windows.Forms.Label lblRegDateL, lblRegDate;
        private System.Windows.Forms.ProgressBar pbLevel;
        private System.Windows.Forms.Label lblNextLevel, lblHint;
        // Menu
        private System.Windows.Forms.Panel pnlMenuTop;
        private System.Windows.Forms.Label lblMenuTitle;
        private System.Windows.Forms.FlowLayoutPanel flpProducts;
        // Cart
        private System.Windows.Forms.Panel pnlCartTop;
        private System.Windows.Forms.Label lblCartHeader;
        private System.Windows.Forms.Button btnRemoveRow, btnClearCart;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Panel pnlCartBottom;
        private System.Windows.Forms.Label lblOrderTotal;
        private System.Windows.Forms.Button btnPlaceOrder;
        // TopUp
        private System.Windows.Forms.Label lblTopUpInfo;
        private System.Windows.Forms.DataGridView dgvTopUp;
    }
}