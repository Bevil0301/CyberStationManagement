using CyberStationManagement.BLL;
using CyberStationManagement.DAL;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmReport : Form
    {
        private readonly ReportBLL _reportBLL;

        private static readonly string[] _kpiTitles = {
            "Phien hom nay", "Doanh thu hom nay",
            "May dang dung",  "May trong",
            "May bao tri",    "SP sap het",
            "DT thang nay",   "KH moi thang"
        };
        private static readonly Color[] _kpiColors = {
            Color.FromArgb(55,138,221),  Color.FromArgb(40,167,69),
            Color.FromArgb(220,53,69),   Color.FromArgb(23,162,184),
            Color.FromArgb(255,140,0),   Color.FromArgb(102,16,242),
            Color.FromArgb(32,201,151),  Color.FromArgb(253,126,20)
        };

        public frmReport(ReportBLL reportBLL)
        {
            InitializeComponent();
            _reportBLL = reportBLL;
            BuildKpiCards();
        }

        private void frmReport_Load(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        // ================================================================
        // KPI CARDS — tạo trong code, không trong Designer
        // ================================================================
        private void BuildKpiCards()
        {
            Label[] valueLabels = {
                lblKpi0, lblKpi1, lblKpi2, lblKpi3,
                lblKpi4, lblKpi5, lblKpi6, lblKpi7
            };

            pnlKpiCards.Controls.Clear();
            for (int i = 0; i < 8; i++)
            {
                int col = i % 4;
                int row = i / 4;

                var card = new Panel
                {
                    Location = new Point(10 + col * 215, 10 + row * 95),
                    Size = new Size(200, 80),
                    BackColor = _kpiColors[i]
                };

                var title = new Label
                {
                    Text = _kpiTitles[i],
                    Location = new Point(10, 8),
                    Size = new Size(180, 18),
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = Color.FromArgb(220, 240, 255)
                };

                valueLabels[i].Location = new Point(10, 30);
                valueLabels[i].Size = new Size(180, 36);
                valueLabels[i].Font = new Font("Segoe UI", 16f, FontStyle.Bold);
                valueLabels[i].ForeColor = Color.White;
                valueLabels[i].Text = "—";

                card.Controls.Add(title);
                card.Controls.Add(valueLabels[i]);
                pnlKpiCards.Controls.Add(card);
            }
        }

        // ================================================================
        // TAB 1: DASHBOARD
        // ================================================================
        private void LoadDashboard()
        {
            try
            {
                var dt = _reportBLL.GetDashboardKPI(DateTime.Today);
                if (dt.Rows.Count == 0) return;
                var r = dt.Rows[0];

                lblKpi0.Text = r["PhienHomNay"].ToString();
                lblKpi1.Text = $"{Convert.ToDecimal(r["DoanhThuHomNay"]):N0}d";
                lblKpi2.Text = r["MayDangDung"].ToString();
                lblKpi3.Text = r["MayTrong"].ToString();
                lblKpi4.Text = r["MayBaoTri"].ToString();
                lblKpi5.Text = r["SPSapHet"].ToString();
                lblKpi6.Text = $"{Convert.ToDecimal(r["DoanhThuThangNay"]):N0}d";
                lblKpi7.Text = r["KHMoiThangNay"].ToString();

                lblKpiDate.Text = $"Cap nhat: {DateTime.Now:HH:mm dd/MM/yyyy}";
            }
            catch (Exception ex)
            {
                lblKpiDate.Text = "Loi: " + ex.Message;
            }
        }

        private void btnRefreshKpi_Click(object sender, EventArgs e) => LoadDashboard();

        // ================================================================
        // TAB 2: DOANH THU NGÀY
        // ================================================================
        private void btnLoadDaily_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = _reportBLL.GetDailyRevenue(dtpDailyFrom.Value, dtpDailyTo.Value);
                dgvDaily.DataSource = dt;
                dgvDaily.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                lblDailyCount.Text = $"{dt.Rows.Count} ngay";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // TAB 3: DOANH THU THÁNG
        // ================================================================
        private void btnLoadMonthly_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = _reportBLL.GetMonthlyRevenue((int)numYear.Value);
                dgvMonthly.DataSource = dt;
                dgvMonthly.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // TAB 4: TOP SẢN PHẨM
        // ================================================================
        private void btnLoadProducts_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = _reportBLL.GetTopProducts(dtpProdFrom.Value, dtpProdTo.Value);
                dgvProducts.DataSource = dt;
                dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // TAB 5: TOP KHÁCH HÀNG
        // ================================================================
        private void btnLoadCustomers_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = _reportBLL.GetTopCustomers(dtpCustFrom.Value, dtpCustTo.Value);
                dgvTopCustomers.DataSource = dt;
                dgvTopCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // TAB 6: TÌM KIẾM PHIÊN
        // ================================================================
        private void btnSearchSession_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = _reportBLL.GetSessionHistory(
                    dtpSessionFrom.Value, dtpSessionTo.Value,
                    txtSessionKw.Text.Trim());
                dgvSessions.DataSource = dt;
                dgvSessions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                lblSessionCount.Text = $"Tim thay {dt.Rows.Count} phien";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // XUẤT CSV
        // ================================================================
        private void btnExportDaily_Click(object sender, EventArgs e) => ExportGrid(dgvDaily, "DoanhThuNgay");
        private void btnExportMonthly_Click(object sender, EventArgs e) => ExportGrid(dgvMonthly, "DoanhThuThang");
        private void btnExportSession_Click(object sender, EventArgs e) => ExportGrid(dgvSessions, "LichSuPhien");

        private void ExportGrid(DataGridView dgv, string baseName)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Khong co du lieu de xuat!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var dlg = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"{baseName}_{DateTime.Today:yyyyMMdd}.csv"
            })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                var sb = new StringBuilder();
                // Header
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    sb.Append(dgv.Columns[i].HeaderText);
                    if (i < dgv.Columns.Count - 1) sb.Append(",");
                }
                sb.AppendLine();
                // Data
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        sb.Append($"\"{row.Cells[i].Value}\"");
                        if (i < dgv.Columns.Count - 1) sb.Append(",");
                    }
                    sb.AppendLine();
                }
                File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Xuat CSV thanh cong!\n" + dlg.FileName, "Xong",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tabReport_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}