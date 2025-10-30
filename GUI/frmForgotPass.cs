using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL.Models;
using TESTDOAN;

namespace GUI
{

    public partial class frmForgotPass : Form
    {
        public frmForgotPass()
        {
            InitializeComponent();
            this.btnXacNhan.Click += btnXacNhan_Click;
            this.btnThoat.Click += btnThoat_Click;
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!",
                                "Thiếu dữ liệu",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            using (var db = new PassDB())
            {
                var user = db.Users.FirstOrDefault(u => u.Username == username &&
                                                        u.Email == email &&
                                                        u.Phone == phone);
                if (user != null)
                {
                    MessageBox.Show("Xác thực thành công! Hãy đặt lại mật khẩu mới.",
                                    "Thành công",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    // Mở form đổi mật khẩu mới, truyền user vào
                    frmNewPass frm = new frmNewPass(user);
                    frm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Thông tin không trùng khớp với dữ liệu đăng ký!",
                                    "Lỗi xác thực",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close(); // ✅ chỉ đóng frmForgotPass, không mở lại frmLogin
        }




    }
}
