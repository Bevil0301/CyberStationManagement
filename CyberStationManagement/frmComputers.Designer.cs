namespace CyberStationManagement.Forms
{
    partial class frmComputers
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnOrderFood = new System.Windows.Forms.Button();
            this.btnMaintain = new System.Windows.Forms.Button();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboFilter = new System.Windows.Forms.ComboBox();
            this.dgvComputers = new System.Windows.Forms.DataGridView();
            this.timerRefresh = new System.Windows.Forms.Timer(this.components);

            this.pnlToolbar.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComputers)).BeginInit();
            this.SuspendLayout();

            // ── pnlToolbar ────────────────────────────────────────────────
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(235, 240, 248);
            this.pnlToolbar.Controls.Add(this.btnAdd);
            this.pnlToolbar.Controls.Add(this.btnEdit);
            this.pnlToolbar.Controls.Add(this.btnOpen);
            this.pnlToolbar.Controls.Add(this.btnClose);
            this.pnlToolbar.Controls.Add(this.btnOrderFood);
            this.pnlToolbar.Controls.Add(this.btnMaintain);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Height = 50;

            // btnAdd
            this.btnAdd.Text = "Them may";
            this.btnAdd.Location = new System.Drawing.Point(8, 8);
            this.btnAdd.Size = new System.Drawing.Size(100, 32);
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnEdit
            this.btnEdit.Text = "Sua may";
            this.btnEdit.Location = new System.Drawing.Point(116, 8);
            this.btnEdit.Size = new System.Drawing.Size(100, 32);
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(23, 162, 184);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // btnOpen
            this.btnOpen.Text = "Mo phien";
            this.btnOpen.Location = new System.Drawing.Point(224, 8);
            this.btnOpen.Size = new System.Drawing.Size(100, 32);
            this.btnOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpen.FlatAppearance.BorderSize = 0;
            this.btnOpen.BackColor = System.Drawing.Color.FromArgb(55, 138, 221);
            this.btnOpen.ForeColor = System.Drawing.Color.White;
            this.btnOpen.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);

            // btnClose
            this.btnClose.Text = "Ket thuc";
            this.btnClose.Location = new System.Drawing.Point(332, 8);
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(102, 16, 242);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // btnOrderFood
            this.btnOrderFood.Text = "Dat do an";
            this.btnOrderFood.Location = new System.Drawing.Point(440, 8);
            this.btnOrderFood.Size = new System.Drawing.Size(110, 32);
            this.btnOrderFood.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrderFood.FlatAppearance.BorderSize = 0;
            this.btnOrderFood.BackColor = System.Drawing.Color.FromArgb(255, 140, 0);
            this.btnOrderFood.ForeColor = System.Drawing.Color.White;
            this.btnOrderFood.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnOrderFood.Click += new System.EventHandler(this.btnOrderFood_Click);

            // btnMaintain
            this.btnMaintain.Text = "Bao tri";
            this.btnMaintain.Location = new System.Drawing.Point(558, 8);
            this.btnMaintain.Size = new System.Drawing.Size(90, 32);
            this.btnMaintain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaintain.FlatAppearance.BorderSize = 0;
            this.btnMaintain.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnMaintain.ForeColor = System.Drawing.Color.White;
            this.btnMaintain.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnMaintain.Click += new System.EventHandler(this.btnMaintain_Click);

            // ── pnlFilter ─────────────────────────────────────────────────
            this.pnlFilter.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlFilter.Controls.Add(this.cboFilter);
            this.pnlFilter.Controls.Add(this.txtSearch);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Height = 44;

            this.txtSearch.Location = new System.Drawing.Point(8, 10);
            this.txtSearch.Size = new System.Drawing.Size(220, 26);
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.cboFilter.Location = new System.Drawing.Point(238, 10);
            this.cboFilter.Size = new System.Drawing.Size(160, 26);
            this.cboFilter.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.cboFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilter.SelectedIndexChanged += new System.EventHandler(this.cboFilter_SelectedIndexChanged);

            // ── dgvComputers ──────────────────────────────────────────────
            this.dgvComputers.AllowUserToAddRows = false;
            this.dgvComputers.AllowUserToDeleteRows = false;
            this.dgvComputers.BackgroundColor = System.Drawing.Color.White;
            this.dgvComputers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvComputers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvComputers.ReadOnly = true;
            this.dgvComputers.RowHeadersVisible = false;
            this.dgvComputers.MultiSelect = false;
            this.dgvComputers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvComputers.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvComputers_CellDoubleClick);

            // ── Timer ─────────────────────────────────────────────────────
            this.timerRefresh.Interval = 1000;
            this.timerRefresh.Tick += new System.EventHandler(this.timerRefresh_Tick);

            // ── Form ──────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.dgvComputers);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlToolbar);
            this.Name = "frmComputers";
            this.Text = "Quan ly may tinh";
            this.Load += new System.EventHandler(this.frmComputers_Load);

            this.pnlToolbar.ResumeLayout(false);
            this.pnlFilter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvComputers)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlToolbar, pnlFilter;
        private System.Windows.Forms.Button btnAdd, btnEdit, btnOpen, btnClose, btnOrderFood, btnMaintain;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboFilter;
        private System.Windows.Forms.DataGridView dgvComputers;
        private System.Windows.Forms.Timer timerRefresh;
    }
}