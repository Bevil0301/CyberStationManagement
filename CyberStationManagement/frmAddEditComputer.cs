using BLL;
using CyberStationManagement.BLL;
using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using System;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmAddEditComputer : Form
    {
        private readonly Computer _pc;
        private readonly ComputerBLL _computerBLL;

        public frmAddEditComputer(ComputerBLL bll, Computer pc = null)
        {
            InitializeComponent();
            _computerBLL = bll;
            _pc = pc;

            // ✅ 7 khu vực khớp đúng với CHK_Computers_Area trong DB
            cboArea.Items.Clear();
            cboArea.Items.AddRange(new object[]
            {
                "VIP", "Gaming", "Thuong", "Pro", "Standard", "Basic", "Cabin"
            });
            cboArea.SelectedIndex = 0;

            if (_pc != null)
            {
                this.Text = "Sửa thông tin máy";
                txtCode.Text = _pc.ComputerCode;
                txtCode.Enabled = false;
                cboArea.Text = _pc.AreaName;
                txtPrice.Text = _pc.PricePerHour.ToString();
                txtCPU.Text = _pc.CPU;
                txtRAM.Text = _pc.RAM;
                txtGPU.Text = _pc.GPU;
                txtNote.Text = _pc.Note;
            }
            else
            {
                this.Text = "Thêm máy tính mới";
                // Auto-generate mã máy theo khu vực
                UpdateAutoCode();
                cboArea.SelectedIndexChanged += (s, e) => UpdateAutoCode();
            }
        }

        /// <summary>
        /// Tự động tạo mã máy theo pattern: [KhuVuc]-[STT]
        /// Ví dụ: VIP-04, Gaming-02, Pro-01
        /// </summary>
        private void UpdateAutoCode()
        {
            try
            {
                string area = cboArea.Text;
                if (string.IsNullOrEmpty(area)) return;

                // Đếm số máy cùng khu vực đang có
                var all = _computerBLL.GetAllComputers();
                int cnt = 0;
                foreach (var c in all)
                    if (c.AreaName.Equals(area, StringComparison.OrdinalIgnoreCase)) cnt++;

                string prefix = area.Length >= 3 ? area.Substring(0, 3).ToUpper() : area.ToUpper();
                txtCode.Text = $"PC-{prefix}-{(cnt + 1):D2}";
            }
            catch { /* không quan trọng nếu lỗi */ }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã máy và Giá/giờ!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Replace(",", "").Replace(".", ""),
                    out decimal price) || price <= 0)
            {
                MessageBox.Show("Giá/giờ không hợp lệ!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var computer = new Computer
            {
                ComputerID = _pc != null ? _pc.ComputerID : 0,
                ComputerCode = txtCode.Text.Trim().ToUpper(),
                AreaName = cboArea.Text,
                PricePerHour = price,
                CPU = txtCPU.Text.Trim(),
                RAM = txtRAM.Text.Trim(),
                GPU = txtGPU.Text.Trim(),
                Note = txtNote.Text.Trim()
            };

            bool ok = _pc == null
                ? _computerBLL.AddComputer(computer)
                : _computerBLL.UpdateComputer(computer);

            if (ok)
            {
                MessageBox.Show(_pc == null ? "Thêm máy thành công!" : "Cập nhật thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra, vui lòng thử lại!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmAddEditComputer_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}