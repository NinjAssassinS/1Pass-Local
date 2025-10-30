using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using DAL.Models;

namespace TESTDOAN
{
    public partial class frmInactiveAccounts : Form
    {
        private int userId;

        public frmInactiveAccounts(int uid)
        {
            InitializeComponent();
            userId = uid;
            this.Load += FrmInactiveAccounts_Load;
        }

        private void FrmInactiveAccounts_Load(object sender, EventArgs e)
        {
            LoadInactiveAccounts();
        }

        private void LoadInactiveAccounts()
        {
            using (var db = new PassDB())
            {
                // Các mốc thời gian
                DateTime threshold90 = DateTime.Now.AddDays(-90);   // mật khẩu quá hạn 90 ngày
                DateTime threshold180 = DateTime.Now.AddDays(-180); // tài khoản không hoạt động 180 ngày
                DateTime threshold365 = DateTime.Now.AddDays(-365); // tài khoản quá 1 năm

                var allAccounts = db.Accounts
                    .Where(a => a.UserId == userId)
                    .ToList();

                // Lọc tài khoản không hoạt động trên 180 ngày
                var list = allAccounts
                    .Where(a => a.CreatedDate < threshold180)
                    .Select(a => new
                    {
                        a.Website,
                        a.Username,
                        a.CreatedDate,
                        DaysInactive = (DateTime.Now - a.CreatedDate).Days,
                        PasswordExpired = a.CreatedDate < threshold90,
                        IsExpired = a.CreatedDate < threshold365
                    })
                    .OrderByDescending(a => a.DaysInactive)
                    .ToList();

                dgvInactiveAccounts.DataSource = list;
                dgvInactiveAccounts.AutoGenerateColumns = true;
                dgvInactiveAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Thống kê
                int inactiveCount = list.Count;
                int passwordExpiredCount = list.Count(a => a.PasswordExpired);
                int expiredCount = list.Count(a => a.IsExpired);

                lblCount.Text = $"🟡 {inactiveCount} tài khoản không hoạt động trong 180 ngày qua.";
                lblExpired.Text = $"🔴 {passwordExpiredCount} tài khoản có mật khẩu quá hạn trên 90 ngày.";
                lblSummary.Text = $"⏰ {expiredCount} tài khoản đã quá 1 năm kể từ ngày tạo.";

                // Tô màu dòng
                foreach (DataGridViewRow row in dgvInactiveAccounts.Rows)
                {
                    bool passExpired = Convert.ToBoolean(row.Cells["PasswordExpired"].Value);
                    bool isExpired = Convert.ToBoolean(row.Cells["IsExpired"].Value);

                    if (isExpired)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightPink;
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                    }
                    else if (passExpired)
                    {
                        row.DefaultCellStyle.BackColor = Color.MistyRose;
                        row.DefaultCellStyle.ForeColor = Color.Maroon;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }
    }
}
