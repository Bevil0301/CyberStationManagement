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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderRight = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlHeaderLeft = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabProfile = new System.Windows.Forms.TabPage();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblCodeL = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblBalanceL = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.lblLevelL = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblPointsL = new System.Windows.Forms.Label();
            this.lblPoints = new System.Windows.Forms.Label();
            this.lblSpentL = new System.Windows.Forms.Label();
            this.lblSpent = new System.Windows.Forms.Label();
            this.lblPhoneL = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblEmailL = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblRegDateL = new System.Windows.Forms.Label();
            this.lblRegDate = new System.Windows.Forms.Label();
            this.pbLevel = new System.Windows.Forms.ProgressBar();
            this.lblNextLevel = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.tabMenu = new System.Windows.Forms.TabPage();
            this.flpProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlMenuTop = new System.Windows.Forms.Panel();
            this.lblMenuTitle = new System.Windows.Forms.Label();
            this.tabCart = new System.Windows.Forms.TabPage();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.colCN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCQ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCartBottom = new System.Windows.Forms.Panel();
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            this.lblOrderTotal = new System.Windows.Forms.Label();
            this.pnlCartTop = new System.Windows.Forms.Panel();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.btnRemoveRow = new System.Windows.Forms.Button();
            this.lblCartHeader = new System.Windows.Forms.Label();
            this.tabTopUp = new System.Windows.Forms.TabPage();
            this.dgvTopUp = new System.Windows.Forms.DataGridView();
            this.lblTopUpInfo = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlHeaderRight.SuspendLayout();
            this.pnlHeaderLeft.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabProfile.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.tabMenu.SuspendLayout();
            this.pnlMenuTop.SuspendLayout();
            this.tabCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.pnlCartBottom.SuspendLayout();
            this.pnlCartTop.SuspendLayout();
            this.tabTopUp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopUp)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.pnlHeader.Controls.Add(this.pnlHeaderRight);
            this.pnlHeader.Controls.Add(this.pnlHeaderLeft);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 70);
            this.pnlHeader.TabIndex = 1;
            // 
            // pnlHeaderRight
            // 
            this.pnlHeaderRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.pnlHeaderRight.Controls.Add(this.btnLogout);
            this.pnlHeaderRight.Controls.Add(this.btnRefresh);
            this.pnlHeaderRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlHeaderRight.Location = new System.Drawing.Point(870, 0);
            this.pnlHeaderRight.Name = "pnlHeaderRight";
            this.pnlHeaderRight.Size = new System.Drawing.Size(230, 70);
            this.pnlHeaderRight.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(-7, 0);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(130, 70);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(110)))), ((int)(((byte)(200)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(123, 0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(107, 70);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlHeaderLeft
            // 
            this.pnlHeaderLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.pnlHeaderLeft.Controls.Add(this.lblSubtitle);
            this.pnlHeaderLeft.Controls.Add(this.lblWelcome);
            this.pnlHeaderLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeaderLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlHeaderLeft.Name = "pnlHeaderLeft";
            this.pnlHeaderLeft.Size = new System.Drawing.Size(1100, 70);
            this.pnlHeaderLeft.TabIndex = 1;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(160)))), ((int)(((byte)(200)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 44);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(320, 17);
            this.lblSubtitle.TabIndex = 0;
            this.lblSubtitle.Text = "Cổng thông tin khách hàng  -  CYBER NET";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(18, 10);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(109, 23);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Xin chào!";
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabProfile);
            this.tabMain.Controls.Add(this.tabMenu);
            this.tabMain.Controls.Add(this.tabCart);
            this.tabMain.Controls.Add(this.tabTopUp);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.tabMain.ItemSize = new System.Drawing.Size(160, 32);
            this.tabMain.Location = new System.Drawing.Point(0, 70);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1100, 610);
            this.tabMain.TabIndex = 0;
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);
            // 
            // tabProfile
            // 
            this.tabProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.tabProfile.Controls.Add(this.pnlCard);
            this.tabProfile.Location = new System.Drawing.Point(4, 36);
            this.tabProfile.Name = "tabProfile";
            this.tabProfile.Size = new System.Drawing.Size(1092, 570);
            this.tabProfile.TabIndex = 0;
            this.tabProfile.Text = "Tai khoan";
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.lblCodeL);
            this.pnlCard.Controls.Add(this.lblCode);
            this.pnlCard.Controls.Add(this.lblBalanceL);
            this.pnlCard.Controls.Add(this.lblBalance);
            this.pnlCard.Controls.Add(this.lblLevelL);
            this.pnlCard.Controls.Add(this.lblLevel);
            this.pnlCard.Controls.Add(this.lblPointsL);
            this.pnlCard.Controls.Add(this.lblPoints);
            this.pnlCard.Controls.Add(this.lblSpentL);
            this.pnlCard.Controls.Add(this.lblSpent);
            this.pnlCard.Controls.Add(this.lblPhoneL);
            this.pnlCard.Controls.Add(this.lblPhone);
            this.pnlCard.Controls.Add(this.lblEmailL);
            this.pnlCard.Controls.Add(this.lblEmail);
            this.pnlCard.Controls.Add(this.lblRegDateL);
            this.pnlCard.Controls.Add(this.lblRegDate);
            this.pnlCard.Controls.Add(this.pbLevel);
            this.pnlCard.Controls.Add(this.lblNextLevel);
            this.pnlCard.Controls.Add(this.lblHint);
            this.pnlCard.Location = new System.Drawing.Point(20, 16);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(560, 420);
            this.pnlCard.TabIndex = 0;
            // 
            // lblCodeL
            // 
            this.lblCodeL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblCodeL.ForeColor = System.Drawing.Color.Gray;
            this.lblCodeL.Location = new System.Drawing.Point(18, 18);
            this.lblCodeL.Name = "lblCodeL";
            this.lblCodeL.Size = new System.Drawing.Size(140, 24);
            this.lblCodeL.TabIndex = 0;
            this.lblCodeL.Text = "Ma khach hang:";
            // 
            // lblCode
            // 
            this.lblCode.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblCode.Location = new System.Drawing.Point(162, 18);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(380, 24);
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "—";
            // 
            // lblBalanceL
            // 
            this.lblBalanceL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblBalanceL.ForeColor = System.Drawing.Color.Gray;
            this.lblBalanceL.Location = new System.Drawing.Point(18, 33);
            this.lblBalanceL.Name = "lblBalanceL";
            this.lblBalanceL.Size = new System.Drawing.Size(140, 52);
            this.lblBalanceL.TabIndex = 2;
            this.lblBalanceL.Text = "So du hien tai:";
            this.lblBalanceL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBalance
            // 
            this.lblBalance.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(160)))), ((int)(((byte)(30)))));
            this.lblBalance.Location = new System.Drawing.Point(162, 52);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(380, 56);
            this.lblBalance.TabIndex = 3;
            this.lblBalance.Text = "—";
            // 
            // lblLevelL
            // 
            this.lblLevelL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblLevelL.ForeColor = System.Drawing.Color.Gray;
            this.lblLevelL.Location = new System.Drawing.Point(18, 112);
            this.lblLevelL.Name = "lblLevelL";
            this.lblLevelL.Size = new System.Drawing.Size(140, 24);
            this.lblLevelL.TabIndex = 4;
            this.lblLevelL.Text = "Hang thanh vien:";
            // 
            // lblLevel
            // 
            this.lblLevel.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblLevel.Location = new System.Drawing.Point(162, 112);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(380, 24);
            this.lblLevel.TabIndex = 5;
            this.lblLevel.Text = "—";
            // 
            // lblPointsL
            // 
            this.lblPointsL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblPointsL.ForeColor = System.Drawing.Color.Gray;
            this.lblPointsL.Location = new System.Drawing.Point(18, 146);
            this.lblPointsL.Name = "lblPointsL";
            this.lblPointsL.Size = new System.Drawing.Size(140, 22);
            this.lblPointsL.TabIndex = 6;
            this.lblPointsL.Text = "Diem tich luy:";
            // 
            // lblPoints
            // 
            this.lblPoints.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblPoints.Location = new System.Drawing.Point(162, 146);
            this.lblPoints.Name = "lblPoints";
            this.lblPoints.Size = new System.Drawing.Size(380, 22);
            this.lblPoints.TabIndex = 7;
            this.lblPoints.Text = "—";
            // 
            // lblSpentL
            // 
            this.lblSpentL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblSpentL.ForeColor = System.Drawing.Color.Gray;
            this.lblSpentL.Location = new System.Drawing.Point(18, 176);
            this.lblSpentL.Name = "lblSpentL";
            this.lblSpentL.Size = new System.Drawing.Size(140, 22);
            this.lblSpentL.TabIndex = 8;
            this.lblSpentL.Text = "Tong chi tieu:";
            // 
            // lblSpent
            // 
            this.lblSpent.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblSpent.Location = new System.Drawing.Point(162, 176);
            this.lblSpent.Name = "lblSpent";
            this.lblSpent.Size = new System.Drawing.Size(380, 22);
            this.lblSpent.TabIndex = 9;
            this.lblSpent.Text = "—";
            // 
            // lblPhoneL
            // 
            this.lblPhoneL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhoneL.ForeColor = System.Drawing.Color.Gray;
            this.lblPhoneL.Location = new System.Drawing.Point(18, 206);
            this.lblPhoneL.Name = "lblPhoneL";
            this.lblPhoneL.Size = new System.Drawing.Size(140, 22);
            this.lblPhoneL.TabIndex = 10;
            this.lblPhoneL.Text = "Dien thoai:";
            // 
            // lblPhone
            // 
            this.lblPhone.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhone.Location = new System.Drawing.Point(162, 206);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(380, 22);
            this.lblPhone.TabIndex = 11;
            this.lblPhone.Text = "—";
            // 
            // lblEmailL
            // 
            this.lblEmailL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmailL.ForeColor = System.Drawing.Color.Gray;
            this.lblEmailL.Location = new System.Drawing.Point(18, 236);
            this.lblEmailL.Name = "lblEmailL";
            this.lblEmailL.Size = new System.Drawing.Size(140, 22);
            this.lblEmailL.TabIndex = 12;
            this.lblEmailL.Text = "Email:";
            // 
            // lblEmail
            // 
            this.lblEmail.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(162, 236);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(380, 22);
            this.lblEmail.TabIndex = 13;
            this.lblEmail.Text = "—";
            // 
            // lblRegDateL
            // 
            this.lblRegDateL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblRegDateL.ForeColor = System.Drawing.Color.Gray;
            this.lblRegDateL.Location = new System.Drawing.Point(18, 266);
            this.lblRegDateL.Name = "lblRegDateL";
            this.lblRegDateL.Size = new System.Drawing.Size(140, 22);
            this.lblRegDateL.TabIndex = 14;
            this.lblRegDateL.Text = "Ngay dang ky:";
            // 
            // lblRegDate
            // 
            this.lblRegDate.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblRegDate.Location = new System.Drawing.Point(162, 266);
            this.lblRegDate.Name = "lblRegDate";
            this.lblRegDate.Size = new System.Drawing.Size(380, 22);
            this.lblRegDate.TabIndex = 15;
            this.lblRegDate.Text = "—";
            // 
            // pbLevel
            // 
            this.pbLevel.Location = new System.Drawing.Point(18, 308);
            this.pbLevel.Name = "pbLevel";
            this.pbLevel.Size = new System.Drawing.Size(516, 16);
            this.pbLevel.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.pbLevel.TabIndex = 16;
            // 
            // lblNextLevel
            // 
            this.lblNextLevel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblNextLevel.ForeColor = System.Drawing.Color.Gray;
            this.lblNextLevel.Location = new System.Drawing.Point(18, 330);
            this.lblNextLevel.Name = "lblNextLevel";
            this.lblNextLevel.Size = new System.Drawing.Size(516, 20);
            this.lblNextLevel.TabIndex = 17;
            // 
            // lblHint
            // 
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.lblHint.Location = new System.Drawing.Point(18, 365);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(516, 22);
            this.lblHint.TabIndex = 18;
            this.lblHint.Text = "Để nạp tiền, vui lòng liên hệ nhân viên quầy lễ tân";
            // 
            // tabMenu
            // 
            this.tabMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.tabMenu.Controls.Add(this.flpProducts);
            this.tabMenu.Controls.Add(this.pnlMenuTop);
            this.tabMenu.Location = new System.Drawing.Point(4, 36);
            this.tabMenu.Name = "tabMenu";
            this.tabMenu.Size = new System.Drawing.Size(1092, 570);
            this.tabMenu.TabIndex = 1;
            this.tabMenu.Text = "Menu dat mon";
            // 
            // flpProducts
            // 
            this.flpProducts.AutoScroll = true;
            this.flpProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.flpProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpProducts.Location = new System.Drawing.Point(0, 44);
            this.flpProducts.Name = "flpProducts";
            this.flpProducts.Padding = new System.Windows.Forms.Padding(10);
            this.flpProducts.Size = new System.Drawing.Size(1092, 526);
            this.flpProducts.TabIndex = 0;
            // 
            // pnlMenuTop
            // 
            this.pnlMenuTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.pnlMenuTop.Controls.Add(this.lblMenuTitle);
            this.pnlMenuTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuTop.Location = new System.Drawing.Point(0, 0);
            this.pnlMenuTop.Name = "pnlMenuTop";
            this.pnlMenuTop.Size = new System.Drawing.Size(1092, 44);
            this.pnlMenuTop.TabIndex = 1;
            // 
            // lblMenuTitle
            // 
            this.lblMenuTitle.AutoSize = true;
            this.lblMenuTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMenuTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(80)))));
            this.lblMenuTitle.Location = new System.Drawing.Point(14, 11);
            this.lblMenuTitle.Name = "lblMenuTitle";
            this.lblMenuTitle.Size = new System.Drawing.Size(340, 19);
            this.lblMenuTitle.TabIndex = 0;
            this.lblMenuTitle.Text = "Thuc don - Chon san pham va them vao gio hang:";
            // 
            // tabCart
            // 
            this.tabCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.tabCart.Controls.Add(this.dgvCart);
            this.tabCart.Controls.Add(this.pnlCartBottom);
            this.tabCart.Controls.Add(this.pnlCartTop);
            this.tabCart.Location = new System.Drawing.Point(4, 36);
            this.tabCart.Name = "tabCart";
            this.tabCart.Size = new System.Drawing.Size(192, 60);
            this.tabCart.TabIndex = 2;
            this.tabCart.Text = "Gio hang";
            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCN,
            this.colCP,
            this.colCQ,
            this.colCS});
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvCart.Location = new System.Drawing.Point(0, 48);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.RowTemplate.Height = 36;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(192, 0);
            this.dgvCart.TabIndex = 0;
            // 
            // colCN
            // 
            this.colCN.HeaderText = "San pham";
            this.colCN.Name = "colCN";
            this.colCN.ReadOnly = true;
            this.colCN.Width = 300;
            // 
            // colCP
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N0";
            this.colCP.DefaultCellStyle = dataGridViewCellStyle4;
            this.colCP.HeaderText = "Don gia (d)";
            this.colCP.Name = "colCP";
            this.colCP.ReadOnly = true;
            this.colCP.Width = 130;
            // 
            // colCQ
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colCQ.DefaultCellStyle = dataGridViewCellStyle5;
            this.colCQ.HeaderText = "SL";
            this.colCQ.Name = "colCQ";
            this.colCQ.ReadOnly = true;
            this.colCQ.Width = 60;
            // 
            // colCS
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            this.colCS.DefaultCellStyle = dataGridViewCellStyle6;
            this.colCS.HeaderText = "Thanh tien (d)";
            this.colCS.Name = "colCS";
            this.colCS.ReadOnly = true;
            this.colCS.Width = 150;
            // 
            // pnlCartBottom
            // 
            this.pnlCartBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.pnlCartBottom.Controls.Add(this.btnPlaceOrder);
            this.pnlCartBottom.Controls.Add(this.lblOrderTotal);
            this.pnlCartBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCartBottom.Location = new System.Drawing.Point(0, -4);
            this.pnlCartBottom.Name = "pnlCartBottom";
            this.pnlCartBottom.Size = new System.Drawing.Size(192, 64);
            this.pnlCartBottom.TabIndex = 1;
            // 
            // btnPlaceOrder
            // 
            this.btnPlaceOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.btnPlaceOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlaceOrder.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnPlaceOrder.Enabled = false;
            this.btnPlaceOrder.FlatAppearance.BorderSize = 0;
            this.btnPlaceOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlaceOrder.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnPlaceOrder.ForeColor = System.Drawing.Color.White;
            this.btnPlaceOrder.Location = new System.Drawing.Point(-68, 0);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(260, 64);
            this.btnPlaceOrder.TabIndex = 0;
            this.btnPlaceOrder.Text = "DAT HANG & THANH TOAN";
            this.btnPlaceOrder.UseVisualStyleBackColor = false;
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);
            // 
            // lblOrderTotal
            // 
            this.lblOrderTotal.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblOrderTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblOrderTotal.ForeColor = System.Drawing.Color.Gray;
            this.lblOrderTotal.Location = new System.Drawing.Point(0, 0);
            this.lblOrderTotal.Name = "lblOrderTotal";
            this.lblOrderTotal.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblOrderTotal.Size = new System.Drawing.Size(400, 64);
            this.lblOrderTotal.TabIndex = 1;
            this.lblOrderTotal.Text = "Tong don hang: 0d";
            this.lblOrderTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCartTop
            // 
            this.pnlCartTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.pnlCartTop.Controls.Add(this.btnClearCart);
            this.pnlCartTop.Controls.Add(this.btnRemoveRow);
            this.pnlCartTop.Controls.Add(this.lblCartHeader);
            this.pnlCartTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCartTop.Location = new System.Drawing.Point(0, 0);
            this.pnlCartTop.Name = "pnlCartTop";
            this.pnlCartTop.Size = new System.Drawing.Size(192, 48);
            this.pnlCartTop.TabIndex = 2;
            // 
            // btnClearCart
            // 
            this.btnClearCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnClearCart.FlatAppearance.BorderSize = 0;
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearCart.ForeColor = System.Drawing.Color.White;
            this.btnClearCart.Location = new System.Drawing.Point(510, 9);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(100, 30);
            this.btnClearCart.TabIndex = 0;
            this.btnClearCart.Text = "Xoa het";
            this.btnClearCart.UseVisualStyleBackColor = false;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);
            // 
            // btnRemoveRow
            // 
            this.btnRemoveRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnRemoveRow.FlatAppearance.BorderSize = 0;
            this.btnRemoveRow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveRow.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemoveRow.ForeColor = System.Drawing.Color.White;
            this.btnRemoveRow.Location = new System.Drawing.Point(400, 9);
            this.btnRemoveRow.Name = "btnRemoveRow";
            this.btnRemoveRow.Size = new System.Drawing.Size(100, 30);
            this.btnRemoveRow.TabIndex = 1;
            this.btnRemoveRow.Text = "Xoa dong";
            this.btnRemoveRow.UseVisualStyleBackColor = false;
            this.btnRemoveRow.Click += new System.EventHandler(this.btnRemoveRow_Click);
            // 
            // lblCartHeader
            // 
            this.lblCartHeader.AutoSize = true;
            this.lblCartHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCartHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(80)))));
            this.lblCartHeader.Location = new System.Drawing.Point(14, 13);
            this.lblCartHeader.Name = "lblCartHeader";
            this.lblCartHeader.Size = new System.Drawing.Size(129, 19);
            this.lblCartHeader.TabIndex = 2;
            this.lblCartHeader.Text = "Gio hang cua ban:";
            // 
            // tabTopUp
            // 
            this.tabTopUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.tabTopUp.Controls.Add(this.dgvTopUp);
            this.tabTopUp.Controls.Add(this.lblTopUpInfo);
            this.tabTopUp.Location = new System.Drawing.Point(4, 36);
            this.tabTopUp.Name = "tabTopUp";
            this.tabTopUp.Size = new System.Drawing.Size(192, 60);
            this.tabTopUp.TabIndex = 3;
            this.tabTopUp.Text = "Lich su nap tien";
            // 
            // dgvTopUp
            // 
            this.dgvTopUp.AllowUserToAddRows = false;
            this.dgvTopUp.AllowUserToDeleteRows = false;
            this.dgvTopUp.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopUp.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopUp.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTopUp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopUp.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvTopUp.Location = new System.Drawing.Point(0, 0);
            this.dgvTopUp.Name = "dgvTopUp";
            this.dgvTopUp.ReadOnly = true;
            this.dgvTopUp.RowHeadersVisible = false;
            this.dgvTopUp.RowTemplate.Height = 30;
            this.dgvTopUp.Size = new System.Drawing.Size(192, 60);
            this.dgvTopUp.TabIndex = 0;
            // 
            // lblTopUpInfo
            // 
            this.lblTopUpInfo.AutoSize = true;
            this.lblTopUpInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblTopUpInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblTopUpInfo.Location = new System.Drawing.Point(10, 8);
            this.lblTopUpInfo.Name = "lblTopUpInfo";
            this.lblTopUpInfo.Size = new System.Drawing.Size(145, 15);
            this.lblTopUpInfo.TabIndex = 1;
            this.lblTopUpInfo.Text = "Lich su nap tien gan nhat:";
            // 
            // frmCustomerHome
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "frmCustomerHome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cong thong tin - CYBER NET";
            this.Load += new System.EventHandler(this.frmCustomerHome_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeaderRight.ResumeLayout(false);
            this.pnlHeaderLeft.ResumeLayout(false);
            this.pnlHeaderLeft.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabProfile.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.tabMenu.ResumeLayout(false);
            this.pnlMenuTop.ResumeLayout(false);
            this.pnlMenuTop.PerformLayout();
            this.tabCart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.pnlCartBottom.ResumeLayout(false);
            this.pnlCartTop.ResumeLayout(false);
            this.pnlCartTop.PerformLayout();
            this.tabTopUp.ResumeLayout(false);
            this.tabTopUp.PerformLayout();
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colCN;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCQ;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCS;
    }
}