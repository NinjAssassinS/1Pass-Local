using System;
using System.Linq;
using System.Windows.Forms;
using DAL.Models;

namespace TESTDOAN
{
    public partial class frmActivityLog : Form
    {
        private int userId;

        // ✅ Constructor nhận userId
        public frmActivityLog(int uid)
        {
            InitializeComponent();
            userId = uid;
            this.Load += FrmActivityLog_Load;
        }

        private void FrmActivityLog_Load(object sender, EventArgs e)
        {
            LoadActivityLogs();
        }

        private void LoadActivityLogs()
        {
            using (var context = new PassDB())
            {
                var logs = context.ActivityLogs
                    .Where(l => l.UserId == userId)
                    .OrderByDescending(l => l.ActionDate)
                    .AsEnumerable()
                    .Select((l, index) => new
                    {
                        STT = index + 1,
                        Hành_động = l.Action,
                        Mô_tả = l.Description,
                        Ngày_thực_hiện = l.ActionDate.ToString("dd/MM/yyyy HH:mm:ss")
                    })
                    .ToList();

                dgvLogs.DataSource = logs;
                dgvLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }
    }
}
