using CyberStationManagement.BLL;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmProducts : Form
    {
        private readonly ProductBLL _productBLL;
        private List<Product> _products = new List<Product>();

        // ImageList cho thumbnail trong DataGridView
        private ImageList _imageList;

        public frmProducts(ProductBLL productBLL)
        {
            InitializeComponent();
            _productBLL = productBLL;
            InitCustomUI();
        }

        private void InitCustomUI()
        {
            SetupImageList();
            SetupGrid();
            SetupCategoryFilter();
        }

        // ================================================================
        // SETUP IMAGELIST
        // ================================================================
        private void SetupImageList()
        {
            _imageList = new ImageList
            {
                ImageSize = new Size(56, 56),
                ColorDepth = ColorDepth.Depth32Bit
            };
        }

        // ================================================================
        // SETUP GRID — cột đầu tiên là ảnh
        // ================================================================
        private void SetupGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Font = new Font("Segoe UI", 9.5f);
            dgvProducts.RowTemplate.Height = 62;  // cao hơn để chứa ảnh
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.RowHeadersVisible = false;

            dgvProducts.Columns.Clear();

            // Cột ảnh dùng DataGridViewImageColumn
            var colImg = new DataGridViewImageColumn
            {
                Name = "colImg",
                HeaderText = "",
                Width = 70,
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                DefaultCellStyle = { NullValue = null, Padding = new Padding(4) }
            };

            dgvProducts.Columns.AddRange(new DataGridViewColumn[]
            {
                colImg,
                new DataGridViewTextBoxColumn { Name="colCode",  HeaderText="Ma SP",        DataPropertyName="ProductCode",   Width=80  },
                new DataGridViewTextBoxColumn { Name="colCat",   HeaderText="Danh muc",     DataPropertyName="CategoryName",  Width=100 },
                new DataGridViewTextBoxColumn { Name="colName",  HeaderText="Ten san pham", DataPropertyName="ProductName",   Width=200 },
                new DataGridViewTextBoxColumn { Name="colCost",  HeaderText="Gia von (d)",  DataPropertyName="CostPrice",     Width=110 },
                new DataGridViewTextBoxColumn { Name="colSale",  HeaderText="Gia ban (d)",  DataPropertyName="SalePrice",     Width=110 },
                new DataGridViewTextBoxColumn { Name="colStock", HeaderText="Ton kho",      DataPropertyName="StockQuantity", Width=80  },
                new DataGridViewTextBoxColumn { Name="colUnit",  HeaderText="Don vi",       DataPropertyName="Unit",          Width=70  },
                new DataGridViewTextBoxColumn { Name="colAvail", HeaderText="Trang thai",   Width=90 },
            });

            dgvProducts.Columns["colCost"].DefaultCellStyle.Format = "N0";
            dgvProducts.Columns["colSale"].DefaultCellStyle.Format = "N0";
            dgvProducts.Columns["colCost"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns["colSale"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns["colStock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn col in dgvProducts.Columns)
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void SetupCategoryFilter()
        {
            cboCategory.Items.Add("Tat ca");
            var cats = _productBLL.GetCategories();
            foreach (var c in cats) cboCategory.Items.Add(c);
            cboCategory.SelectedIndex = 0;
        }

        // ================================================================
        // LOAD
        // ================================================================
        private void frmProducts_Load(object sender, EventArgs e) => LoadData();

        private void LoadData()
        {
            _products = _productBLL.GetAll();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string kw = txtSearch.Text.Trim().ToLower();
            string cat = cboCategory.SelectedItem?.ToString();
            dgvProducts.Rows.Clear();
            int lowStockCount = 0;

            foreach (var p in _products)
            {
                bool matchKw = string.IsNullOrEmpty(kw)
                    || p.ProductCode.ToLower().Contains(kw)
                    || p.ProductName.ToLower().Contains(kw)
                    || p.CategoryName.ToLower().Contains(kw);
                bool matchCat = cat == "Tat ca" || p.CategoryName == cat;
                if (!matchKw || !matchCat) continue;

                // Load thumbnail
                Image thumb = ImageHelper.LoadProductImage(p.ImagePath, 56, 56);

                int idx = dgvProducts.Rows.Add(
                    thumb,
                    p.ProductCode, p.CategoryName, p.ProductName,
                    p.CostPrice, p.SalePrice, p.StockQuantity,
                    p.Unit,
                    p.IsAvailable ? "Dang ban" : "Ngung ban"
                );

                var row = dgvProducts.Rows[idx];
                row.Tag = p;

                if (p.IsLowStock)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
                    row.Cells["colStock"].Style.ForeColor = Color.DarkOrange;
                    row.Cells["colStock"].Style.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                    lowStockCount++;
                }
                if (!p.IsAvailable)
                    row.DefaultCellStyle.ForeColor = Color.Gray;
            }

            lblCount.Text = $"Tong: {dgvProducts.Rows.Count} san pham";
            lblLowStock.Text = lowStockCount > 0 ? $"⚠ {lowStockCount} sp sap het hang" : "";
            lblLowStock.ForeColor = Color.DarkOrange;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();
        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilter();

        private Product GetSelectedProduct()
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Vui long chon mot san pham!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return dgvProducts.CurrentRow.Tag as Product;
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnEdit_Click(sender, e);
        }

        // ================================================================
        // CRUD
        // ================================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new frmAddEditProduct(_productBLL, null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
                RefreshCategories();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var p = GetSelectedProduct(); if (p == null) return;
            var form = new frmAddEditProduct(_productBLL, p);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var p = GetSelectedProduct(); if (p == null) return;
            if (MessageBox.Show($"Xoa san pham \"{p.ProductName}\"?", "Xac nhan",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            var (ok, msg) = _productBLL.Delete(p.ProductID);
            if (ok) { MessageBox.Show(msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadData(); }
            else MessageBox.Show(msg, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnRestock_Click(object sender, EventArgs e)
        {
            var p = GetSelectedProduct(); if (p == null) return;
            using (var dlg = new Form
            {
                Text = $"Nhap kho - {p.ProductName}",
                Size = new Size(360, 180),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false
            })
            {
                var lbl = new Label { Text = $"Ton kho hien tai: {p.StockQuantity}\nNhap them so luong:", Location = new Point(16, 14), AutoSize = true, Font = new Font("Segoe UI", 10f) };
                var num = new NumericUpDown { Location = new Point(16, 64), Size = new Size(120, 28), Minimum = 1, Maximum = 10000, Value = 1, Font = new Font("Segoe UI", 11f), ThousandsSeparator = true };
                var btnOk = new Button { Text = "Nhap kho", Location = new Point(152, 64), Size = new Size(90, 30), DialogResult = DialogResult.OK, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
                btnOk.FlatAppearance.BorderSize = 0;
                dlg.Controls.AddRange(new System.Windows.Forms.Control[] { lbl, num, btnOk });
                dlg.AcceptButton = btnOk;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    p.StockQuantity += (int)num.Value;
                    var (ok, msg) = _productBLL.Update(p);
                    if (ok) { MessageBox.Show($"Da nhap them {num.Value} don vi.", "Thanh cong", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadData(); }
                    else MessageBox.Show(msg, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cboCategory.SelectedIndex = 0;
            LoadData();
        }

        private void RefreshCategories()
        {
            string prev = cboCategory.SelectedItem?.ToString();
            cboCategory.Items.Clear();
            cboCategory.Items.Add("Tat ca");
            foreach (var c in _productBLL.GetCategories()) cboCategory.Items.Add(c);
            int idx = cboCategory.Items.IndexOf(prev);
            cboCategory.SelectedIndex = idx >= 0 ? idx : 0;
        }
    }
}