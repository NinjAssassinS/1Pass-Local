using System;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using DAL.Models;

namespace TESTDOAN
{
    public partial class frmAdmin : Form
    {
        public frmAdmin()
        {
            InitializeComponent();
            LoadUsers();
            this.btnReload.Click += btnReload_Click;
            this.btnExit.Click += btnExit_Click;
        }

        private void LoadUsers()
        {
            using (var db = new PassDB())
            {
                var list = db.Users
                    .Select(u => new
                    {
                        u.Id,
                        u.Username,
                        u.Email,
                        u.Phone,
                        u.RegisterDate
                    })
                    .ToList();

                dgvUsers.DataSource = list;
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadUsers();
            MessageBox.Show("Đã tải lại danh sách người dùng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLogin loginForm = new frmLogin();
            loginForm.Show();

        }

        private void frmAdmin_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }
    }
}
