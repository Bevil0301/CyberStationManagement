using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CyberStationManagement.BLL;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace CyberStationManagement.Forms
{
    public partial class frmAddEditProduct : Form
    {
        private readonly ProductBLL _productBLL;
        private readonly Product _product;
        private readonly bool _isEditMode;
        private string _selectedImagePath = null;
        private string _currentImagePath = null;

        public frmAddEditProduct(ProductBLL bll, Product product)
        {
            InitializeComponent();
            _productBLL = bll;
            _product = product;
            _isEditMode = (product != null);
            InitCustomUI();
        }

        private void InitCustomUI()
        {
            lblTitle.Text = _isEditMode ? "CHINH SUA SAN PHAM" : "THEM SAN PHAM MOI";
            this.Text = _isEditMode ? "Chinh sua san pham" : "Them san pham moi";

            foreach (var c in _productBLL.GetCategories()) cboCategory.Items.Add(c);
            if (cboCategory.Items.Count == 0)
                cboCategory.Items.AddRange(new[] { "Do uong", "Mi/Chao", "Snack", "Khac" });

            if (_isEditMode)
            {
                txtCode.Text = _product.ProductCode;
                txtCode.ReadOnly = true;
                txtName.Text = _product.ProductName;
                cboCategory.Text = _product.CategoryName;
                numCost.Value = (decimal)_product.CostPrice;
                numSale.Value = (decimal)_product.SalePrice;
                numStock.Value = _product.StockQuantity;
                numMinStock.Value = _product.MinStockLevel;
                txtUnit.Text = _product.Unit;
                chkAvailable.Checked = _product.IsAvailable;
                _currentImagePath = _product.ImagePath;
                lblImageName.Text = string.IsNullOrEmpty(_currentImagePath)
                    ? "Chua co anh" : Path.GetFileName(_currentImagePath);
                LoadPreview(_currentImagePath);
                UpdateProfit();
            }
            else
            {
                txtCode.Text = _productBLL.GenerateCode();
                txtCode.ReadOnly = true;
                chkAvailable.Checked = true;
                if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
                lblImageName.Text = "Chua co anh";
                LoadPreview(null);
            }
        }

        private void LoadPreview(string path)
        {
            if (pbPreview.Image != null) { pbPreview.Image.Dispose(); pbPreview.Image = null; }
            pbPreview.Image = ImageHelper.LoadProductImage(path, pbPreview.Width, pbPreview.Height);
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            string path = ImageHelper.BrowseImageFile();
            if (path == null) return;
            _selectedImagePath = path;
            lblImageName.Text = Path.GetFileName(path);
            LoadPreview(path);
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            _selectedImagePath = null;
            _currentImagePath = null;
            lblImageName.Text = "Chua co anh";
            LoadPreview(null);
        }

        private void numCost_ValueChanged(object sender, EventArgs e) => UpdateProfit();
        private void numSale_ValueChanged(object sender, EventArgs e) => UpdateProfit();

        private void UpdateProfit()
        {
            decimal profit = numSale.Value - numCost.Value;
            decimal margin = numSale.Value > 0 ? (profit / numSale.Value) * 100 : 0;
            lblProfit.Text = $"Loi nhuan: {profit:N0} d  ({margin:N1}%)";
            lblProfit.ForeColor = profit >= 0 ? Color.DarkGreen : Color.Red;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var p = _isEditMode ? _product : new Product();
            p.ProductCode = txtCode.Text.Trim();
            p.ProductName = txtName.Text.Trim();
            p.CategoryName = cboCategory.Text.Trim();
            p.CostPrice = numCost.Value;
            p.SalePrice = numSale.Value;
            p.StockQuantity = (int)numStock.Value;
            p.MinStockLevel = (int)numMinStock.Value;
            p.Unit = txtUnit.Text.Trim();
            p.IsAvailable = chkAvailable.Checked;

            // Xử lý ảnh
            if (_selectedImagePath != null)
                p.ImagePath = ImageHelper.SaveProductImage(_selectedImagePath, p.ProductCode);
            else if (_currentImagePath == null)
                p.ImagePath = null;
            else
                p.ImagePath = _currentImagePath;

            var (ok, msg) = _isEditMode ? _productBLL.Update(p) : _productBLL.Add(p);
            if (ok)
            {
                MessageBox.Show(msg, "Thanh cong", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else MessageBox.Show(msg, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}