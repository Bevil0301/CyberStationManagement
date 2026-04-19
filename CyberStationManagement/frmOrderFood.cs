using CyberStationManagement.BLL;
using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    /// <summary>
    /// Form đặt đồ ăn/uống cho một phiên đang hoạt động.
    /// Có thể mở độc lập từ frmComputers hoặc tích hợp vào frmCloseSession.
    /// </summary>
    public partial class frmOrderFood : Form
    {
        private readonly ProductBLL _productBLL;
        private readonly Session _session;

        // Giỏ hàng: key = ProductID, value = (Product, quantity)
        private readonly Dictionary<int, (Product product, int qty)> _cart
            = new Dictionary<int, (Product, int)>();

        public frmOrderFood(Session session, ProductBLL productBLL)
        {
            InitializeComponent();
            _session = session;
            _productBLL = productBLL;
            InitCustomUI();
        }

        // ================================================================
        // KHỞI TẠO UI
        // ================================================================
        private void InitCustomUI()
        {
            SetupProductGrid();
            SetupCartGrid();
            LoadCategories();
        }

        private void SetupProductGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.Font = new Font("Segoe UI", 9.5f);
            dgvProducts.RowTemplate.Height = 32;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.RowHeadersVisible = false;

            dgvProducts.Columns.Clear();
            dgvProducts.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name="colPCode",  HeaderText="Mã SP",    DataPropertyName="ProductCode", Width=80 },
                new DataGridViewTextBoxColumn { Name="colPName",  HeaderText="Tên SP",   DataPropertyName="ProductName", Width=180 },
                new DataGridViewTextBoxColumn { Name="colPPrice", HeaderText="Giá (đ)",  DataPropertyName="SalePrice",   Width=90 },
                new DataGridViewTextBoxColumn { Name="colPStock", HeaderText="Còn lại",  DataPropertyName="StockQuantity", Width=70 },
                new DataGridViewTextBoxColumn { Name="colPUnit",  HeaderText="ĐV",       DataPropertyName="Unit",        Width=50 },
            });
            dgvProducts.Columns["colPPrice"].DefaultCellStyle.Format = "N0";
            dgvProducts.Columns["colPPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns["colPStock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.MultiSelect = false;
            dgvCart.ReadOnly = true;
            dgvCart.Font = new Font("Segoe UI", 9.5f);
            dgvCart.RowTemplate.Height = 30;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.RowHeadersVisible = false;

            dgvCart.Columns.Clear();
            dgvCart.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name="colCName",     HeaderText="Sản phẩm",  Width=160 },
                new DataGridViewTextBoxColumn { Name="colCQty",      HeaderText="SL",        Width=50  },
                new DataGridViewTextBoxColumn { Name="colCPrice",    HeaderText="Đơn giá",   Width=90  },
                new DataGridViewTextBoxColumn { Name="colCSubtotal", HeaderText="Thành tiền",Width=100 },
            });
            dgvCart.Columns["colCPrice"].DefaultCellStyle.Format = "N0";
            dgvCart.Columns["colCSubtotal"].DefaultCellStyle.Format = "N0";
            dgvCart.Columns["colCPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvCart.Columns["colCSubtotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvCart.Columns["colCQty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void LoadCategories()
        {
            cboCategory.Items.Add("Tat ca");
            var cats = _productBLL.GetCategories();
            foreach (var c in cats) cboCategory.Items.Add(c);
            cboCategory.SelectedIndex = 0;

            lblSession.Text = $"May: {_session.ComputerCode}  |  Khach: {(_session.CustomerName ?? "Vang lai")}";
        }

        // ================================================================
        // LOAD SẢN PHẨM
        // ================================================================
        private void frmOrderFood_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            string kw = txtSearch.Text.Trim().ToLower();
            string cat = cboCategory.SelectedItem?.ToString();

            dgvProducts.Rows.Clear();
            var list = _productBLL.GetAvailable();

            foreach (var p in list)
            {
                if (p.StockQuantity <= 0) continue;

                bool matchKw = string.IsNullOrEmpty(kw)
                    || p.ProductName.ToLower().Contains(kw)
                    || p.ProductCode.ToLower().Contains(kw);
                bool matchCat = cat == "Tat ca" || p.CategoryName == cat;
                if (!matchKw || !matchCat) continue;

                int idx = dgvProducts.Rows.Add(
                    p.ProductCode, p.ProductName, p.SalePrice, p.StockQuantity, p.Unit);
                dgvProducts.Rows[idx].Tag = p;

                if (p.StockQuantity <= 5)
                    dgvProducts.Rows[idx].DefaultCellStyle.ForeColor = Color.OrangeRed;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadProducts();
        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e) => LoadProducts();

        // ================================================================
        // THÊM VÀO GIỎ HÀNG
        // ================================================================
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            var p = dgvProducts.CurrentRow.Tag as Product;
            if (p == null) return;

            int qty = (int)numQty.Value;

            if (_cart.ContainsKey(p.ProductID))
            {
                int newQty = _cart[p.ProductID].qty + qty;
                if (newQty > p.StockQuantity)
                {
                    MessageBox.Show($"Chi con {p.StockQuantity} {p.Unit} trong kho!",
                        "Khong du hang", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _cart[p.ProductID] = (p, newQty);
            }
            else
            {
                if (qty > p.StockQuantity)
                {
                    MessageBox.Show($"Chi con {p.StockQuantity} {p.Unit} trong kho!",
                        "Khong du hang", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _cart[p.ProductID] = (p, qty);
            }

            RefreshCart();
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnAddToCart_Click(sender, e);
        }

        // ================================================================
        // XÓA KHỎI GIỎ HÀNG
        // ================================================================
        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null) return;
            int pid = (int)(dgvCart.CurrentRow.Tag ?? 0);
            if (pid > 0 && _cart.ContainsKey(pid))
            {
                _cart.Remove(pid);
                RefreshCart();
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0) return;
            if (MessageBox.Show("Xoa toan bo gio hang?", "Xac nhan",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _cart.Clear();
                RefreshCart();
            }
        }

        // ================================================================
        // CẬP NHẬT HIỂN THỊ GIỎ HÀNG
        // ================================================================
        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            decimal total = 0;

            foreach (var kv in _cart)
            {
                var (p, qty) = kv.Value;
                decimal subtotal = p.SalePrice * qty;
                total += subtotal;

                int idx = dgvCart.Rows.Add(p.ProductName, qty, p.SalePrice, subtotal);
                dgvCart.Rows[idx].Tag = p.ProductID;
            }

            lblCartTotal.Text = $"Tong: {total:N0} d";
        }

        private decimal GetCartTotal()
        {
            decimal total = 0;
            foreach (var kv in _cart) total += kv.Value.product.SalePrice * kv.Value.qty;
            return total;
        }

        // ================================================================
        // ĐẶT HÀNG
        // ================================================================
        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Gio hang trong!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var items = new List<(int productID, int qty, decimal unitPrice)>();
            foreach (var kv in _cart)
                items.Add((kv.Key, kv.Value.qty, kv.Value.product.SalePrice));

            // ✅ FIX: Truyen null thay vi UserID
            // Orders.StaffID la FK -> Staff, UserID cua admin/khach khong co trong Staff
            int? staffID = null;

            var (ok, msg, orderID) = _productBLL.PlaceOrder(
                sessionID: _session.SessionID,
                customerID: _session.CustomerID,
                staffID: staffID,
                items: items,
                discount: 0,
                paymentMethod: "Balance"
            );

            if (ok)
            {
                MessageBox.Show($"Dat hang thanh cong!\nMa don #{orderID}\nTong: {GetCartTotal():N0} d",
                    "Thanh cong", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _cart.Clear();
                RefreshCart();
                LoadProducts(); // Refresh tồn kho
            }
            else
            {
                MessageBox.Show(msg, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}