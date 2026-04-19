using CyberStationManagement.BLL;
using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmCustomerHome : Form
    {
        private readonly CustomerBLL _customerBLL;
        private readonly ProductBLL _productBLL;
        private Customer _me;

        // Giỏ hàng: ProductID → (product, qty)
        private readonly Dictionary<int, (Product p, int qty)> _cart
            = new Dictionary<int, (Product, int)>();

        public frmCustomerHome()
        {
            InitializeComponent();
            _customerBLL = new CustomerBLL(new CustomerDAL());
            _productBLL = new ProductBLL(new ProductDAL());
        }

        private void frmCustomerHome_Load(object sender, EventArgs e)
        {
            try
            {
                LoadCustomer();
                LoadProfile();
                LoadProductCards();
                LoadTopUpHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi tai du lieu: " + ex.Message, "Loi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // LOAD CUSTOMER
        // ================================================================
        private void LoadCustomer()
        {
            var all = _customerBLL.GetAll();
            _me = all.Find(c => c.UserID == SessionManager.CurrentUser.UserID);
            if (_me == null)
                throw new Exception("Khong tim thay ho so khach hang!");
        }

        // ================================================================
        // TAB 1 — THÔNG TIN
        // ================================================================
        private void LoadProfile()
        {
            lblWelcome.Text = $"Xin chao, {_me.FullName}!";
            lblCode.Text = _me.CustomerCode;
            lblBalance.Text = $"{_me.Balance:N0}d";
            lblLevel.Text = LevelVn(_me.MembershipLevel);
            lblPoints.Text = $"{_me.LoyaltyPoints} diem";
            lblSpent.Text = $"{_me.TotalSpent:N0}d";
            lblPhone.Text = _me.PhoneNumber ?? "—";
            lblEmail.Text = _me.Email ?? "—";
            lblRegDate.Text = _me.RegisteredAt.ToString("dd/MM/yyyy");

            switch (_me.MembershipLevel)
            {
                case "Platinum": lblLevel.ForeColor = Color.FromArgb(120, 80, 220); break;
                case "Gold": lblLevel.ForeColor = Color.FromArgb(200, 150, 0); break;
                case "Silver": lblLevel.ForeColor = Color.DimGray; break;
                default: lblLevel.ForeColor = Color.FromArgb(160, 90, 30); break;
            }

            int target = _me.MembershipLevel == "Bronze" ? 100
                       : _me.MembershipLevel == "Silver" ? 300
                       : _me.MembershipLevel == "Gold" ? 1000 : 0;
            if (target > 0)
            {
                pbLevel.Maximum = target;
                pbLevel.Value = Math.Min(_me.LoyaltyPoints, target);
                lblNextLevel.Text = $"{_me.LoyaltyPoints}/{target} diem len hang tiep";
            }
            else
            {
                pbLevel.Value = pbLevel.Maximum;
                lblNextLevel.Text = "Ban da dat hang cao nhat!";
            }
        }

        private string LevelVn(string l)
        {
            switch (l)
            {
                case "Bronze": return "Hang Dong";
                case "Silver": return "Hang Bac";
                case "Gold": return "Hang Vang";
                case "Platinum": return "Hang Bach Kim";
                default: return l;
            }
        }

        // ================================================================
        // TAB 2 — MENU — PRODUCT CARDS
        // ================================================================
        private void LoadProductCards()
        {
            flpProducts.Controls.Clear();
            var products = _productBLL.GetAvailable();

            if (products.Count == 0)
            {
                flpProducts.Controls.Add(new Label
                {
                    Text = "Hien chua co san pham nao.",
                    Font = new Font("Segoe UI", 11f),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Margin = new Padding(20)
                });
                return;
            }

            foreach (var p in products)
                flpProducts.Controls.Add(MakeCard(p));

            UpdateCartUI();
        }

        private Panel MakeCard(Product p)
        {
            var card = new Panel
            {
                Size = new Size(172, 244),
                BackColor = Color.White,
                Margin = new Padding(8),
                Cursor = Cursors.Hand,
                Tag = p
            };
            card.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(Color.FromArgb(210, 215, 225), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            // Ảnh
            var pb = new PictureBox
            {
                Location = new Point(0, 0),
                Size = new Size(172, 108),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = CategoryColor(p.CategoryName)
            };
            pb.Image = ImageHelper.LoadProductImage(p.ImagePath, 172, 108);
            card.Controls.Add(pb);

            // Tên
            var lName = new Label
            {
                Text = p.ProductName,
                Location = new Point(8, 114),
                Size = new Size(156, 36),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                AutoEllipsis = true
            };
            card.Controls.Add(lName);

            // Danh mục
            var lCat = new Label
            {
                Text = p.CategoryName,
                Location = new Point(8, 148),
                Size = new Size(156, 18),
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.Gray
            };
            card.Controls.Add(lCat);

            // Giá
            var lPrice = new Label
            {
                Text = $"{p.SalePrice:N0}d",
                Location = new Point(8, 166),
                Size = new Size(156, 24),
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 60, 30)
            };
            card.Controls.Add(lPrice);

            // Nút thêm
            var btn = new Button
            {
                Text = "+ Them",
                Location = new Point(8, 196),
                Size = new Size(156, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(38, 38, 58),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Tag = p
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += BtnAddToCart_Click;
            card.Controls.Add(btn);
            RefreshCardBtn(btn, p);

            return card;
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            var p = btn?.Tag as Product;
            if (p == null) return;

            if (_cart.ContainsKey(p.ProductID))
                _cart[p.ProductID] = (p, _cart[p.ProductID].qty + 1);
            else
                _cart[p.ProductID] = (p, 1);

            RefreshCardBtn(btn, p);
            UpdateCartUI();

            // Flash sang tab giỏ hàng
            tabMain.SelectedIndex = 2;
        }

        private void RefreshCardBtn(Button btn, Product p)
        {
            if (_cart.TryGetValue(p.ProductID, out var val) && val.qty > 0)
            {
                btn.Text = $"Da them ({val.qty})";
                btn.BackColor = Color.FromArgb(34, 130, 60);
            }
            else
            {
                btn.Text = "+ Them";
                btn.BackColor = Color.FromArgb(38, 38, 58);
            }
        }

        private Color CategoryColor(string cat)
        {
            switch (cat)
            {
                case "Do uong": return Color.FromArgb(255, 228, 228);
                case "Mi/Chao": return Color.FromArgb(255, 245, 210);
                case "Snack": return Color.FromArgb(226, 255, 226);
                default: return Color.FromArgb(228, 232, 255);
            }
        }

        // ================================================================
        // TAB 3 — GIỎ HÀNG + ĐẶT HÀNG
        // ================================================================
        private void UpdateCartUI()
        {
            // Cập nhật badge số lượng
            int total = 0;
            foreach (var kv in _cart) total += kv.Value.qty;
            tabMain.TabPages[2].Text = total > 0 ? $"Gio hang ({total})" : "Gio hang";

            // Refresh bảng giỏ hàng
            dgvCart.Rows.Clear();
            decimal sum = 0;
            foreach (var kv in _cart)
            {
                var (p, qty) = kv.Value;
                decimal sub = p.SalePrice * qty;
                sum += sub;
                int idx = dgvCart.Rows.Add(p.ProductName, p.SalePrice, qty, sub);
                dgvCart.Rows[idx].Tag = p.ProductID;
            }

            lblOrderTotal.Text = $"Tong don hang: {sum:N0}d";
            lblOrderTotal.ForeColor = sum > 0
                ? Color.FromArgb(220, 60, 30)
                : Color.Gray;

            // Enable/disable nút đặt hàng
            btnPlaceOrder.Enabled = sum > 0;
            btnPlaceOrder.BackColor = sum > 0
                ? Color.FromArgb(34, 130, 60)
                : Color.FromArgb(160, 160, 160);
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null) return;
            int pid = (int)(dgvCart.CurrentRow.Tag ?? 0);
            if (pid > 0) _cart.Remove(pid);
            UpdateCartUI();
            LoadProductCards();
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0) return;
            if (MessageBox.Show("Xoa toan bo gio hang?", "Xac nhan",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _cart.Clear();
            UpdateCartUI();
            LoadProductCards();
        }

        // ================================================================
        // ĐẶT HÀNG — TRỪ TIỀN
        // ================================================================
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Gio hang dang trong!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal total = 0;
            var items = new List<(int productID, int qty, decimal unitPrice)>();
            foreach (var kv in _cart)
            {
                items.Add((kv.Key, kv.Value.qty, kv.Value.p.SalePrice));
                total += kv.Value.p.SalePrice * kv.Value.qty;
            }

            // Kiểm tra số dư
            if (_me.Balance < total)
            {
                MessageBox.Show(
                    $"So du khong du!\nSo du hien tai: {_me.Balance:N0}d\nCan thanh toan: {total:N0}d",
                    "Khong du tien", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xác nhận
            var cf = MessageBox.Show(
                $"Xac nhan dat hang?\nTong: {total:N0}d\nSo du sau: {_me.Balance - total:N0}d",
                "Xac nhan", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cf != DialogResult.Yes) return;

            var placeResult = _productBLL.PlaceOrder(
                sessionID: null,
                customerID: _me.CustomerID,
                staffID: null,
                items: items,
                discount: 0,
                paymentMethod: "Balance");
            bool ok = placeResult.ok;
            string msg = placeResult.msg;
            int orderID = placeResult.orderID;

            if (ok)
            {
                // Trừ tiền khách
                _customerBLL.DeductBalance(_me.CustomerID, total);

                MessageBox.Show(
                    $"Dat hang thanh cong!\nMa don: #{orderID}\nTong: {total:N0}d\n\nNhan vien se mang do den cho ban.",
                    "Thanh cong", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _cart.Clear();

                // Reload thông tin số dư mới
                LoadCustomer();
                LoadProfile();
                UpdateCartUI();
                LoadProductCards();
            }
            else
                MessageBox.Show(msg, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ================================================================
        // TAB 4 — LỊCH SỬ NẠP TIỀN
        // ================================================================
        private void LoadTopUpHistory()
        {
            try
            {
                dgvTopUp.DataSource = _customerBLL.GetTopUpHistory(_me.CustomerID);
                dgvTopUp.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch { lblTopUpInfo.Text = "Chua co lich su nap tien."; }
        }

        // ================================================================
        // EVENTS
        // ================================================================
        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ban co chac muon dang xuat?", "Xac nhan",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SessionManager.Logout();
                new frmLogin().Show();
                this.Close();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadCustomer();
                LoadProfile();
                LoadProductCards();
                LoadTopUpHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_me == null) return;
            if (tabMain.SelectedIndex == 3) LoadTopUpHistory();
        }
    }
}