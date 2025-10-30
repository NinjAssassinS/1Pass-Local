using DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmNewPass : Form
    {
     
        
            private Users _user;

            public frmNewPass(Users user)
            {
                InitializeComponent();
                _user = user;
                    this.btnSave.Click += btnSave_Click;
          //  this.btnCancel.Click += btnCancel_Click;
        }

            private void btnSave_Click(object sender, EventArgs e)
            {
                string newPass = txtNewPass.Text.Trim();
                string confirmPass = txtConfirmPass.Text.Trim();

                if (string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!",
                                    "Thiếu dữ liệu",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                if (newPass != confirmPass)
                {
                    MessageBox.Show("Mật khẩu xác nhận không trùng khớp!",
                                    "Lỗi",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    return;
                }

                using (var db = new PassDB())
                {
                    var user = db.Users.FirstOrDefault(u => u.Id == _user.Id);
                    if (user != null)
                    {
                        user.Password = newPass;
                        db.SaveChanges();

                        MessageBox.Show("Đổi mật khẩu thành công!",
                                        "Thành công",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy người dùng!",
                                        "Lỗi",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }
            }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();

        }

    }
}
