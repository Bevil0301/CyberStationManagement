using CyberStationManagement.BLL;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmTopUp : Form
    {
        private readonly CustomerBLL _customerBLL;
        private readonly Customer _customer;

        public frmTopUp(CustomerBLL bll, Customer customer)
        {
            InitializeComponent();
            _customerBLL = bll;
            _customer = customer;
            InitCustomUI();
        }

        private void InitCustomUI()
        {
            lblCustomerName.Text = _customer.FullName;
            lblCustomerCode.Text = _customer.CustomerCode;
            lblCurrentBalance.Text = $"{_customer.Balance:N0} đ";
            lblBonus.Text = "";
            numAmount.Minimum = 1000;
            numAmount.Maximum = 50000000;
            numAmount.Increment = 10000;
            numAmount.Value = 100000;
            numAmount.ThousandsSeparator = true;

            cboPayment.Items.AddRange(new[] { "Cash", "Transfer", "Card" });
            cboPayment.SelectedIndex = 0;

            UpdateBonusLabel();
        }

        private void numAmount_ValueChanged(object sender, EventArgs e) => UpdateBonusLabel();

        private void UpdateBonusLabel()
        {
            decimal amt = numAmount.Value;
            decimal bonus = 0;
            string tier = "";
            if (amt >= 500000) { bonus = Math.Round(amt * 0.10m); tier = "Nạp ≥500k: thưởng 10%"; }
            else if (amt >= 200000) { bonus = Math.Round(amt * 0.05m); tier = "Nạp ≥200k: thưởng 5%"; }
            else if (amt >= 100000) { bonus = Math.Round(amt * 0.02m); tier = "Nạp ≥100k: thưởng 2%"; }

            if (bonus > 0)
            {
                lblBonus.Text = $"🎁 {tier} → +{bonus:N0} đ";
                lblBonus.ForeColor = Color.DarkGreen;
                lblNewBalance.Text = $"{_customer.Balance + amt + bonus:N0} đ";
            }
            else
            {
                lblBonus.Text = "Nạp từ 100.000đ để nhận thưởng!";
                lblBonus.ForeColor = Color.Gray;
                lblNewBalance.Text = $"{_customer.Balance + amt:N0} đ";
            }
        }

        private void btnQuick_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag?.ToString(), out int val))
            {
                numAmount.Value = val;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            decimal amount = numAmount.Value;
            string payment = cboPayment.SelectedItem?.ToString() ?? "Cash";
            string note = txtNote.Text.Trim();
            // ✅ FIX: TopUpTransactions.StaffID là FK → Staff table (không phải Users)
            // Admin có UserID=1 nhưng không có record trong Staff → FK violation
            // Truyền 0 → CustomerDAL.TopUp xử lý thành DBNull.Value
            int staffID = 0;

            var (ok, msg) = _customerBLL.TopUp(_customer.CustomerID, staffID, amount, payment, note);
            if (ok)
            {
                MessageBox.Show(msg, "Nạp tiền thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}