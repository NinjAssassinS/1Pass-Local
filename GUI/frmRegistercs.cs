using System;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DAL.Models;
using TESTDOAN.Utils; // nếu bạn dùng EncryptionHelper cho password

namespace TESTDOAN
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
            this.btnSave.Click += btnSave_Click;
            this.btnThoat.Click += btnThoat_Click;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 🧩 1️⃣ Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtUser.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tất cả thông tin!", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🧩 2️⃣ Kiểm tra mật khẩu
            if (txtPass.Text.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự!", "Mật khẩu yếu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🧩 3️⃣ Kiểm tra định dạng email
            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Email không hợp lệ!", "Lỗi định dạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🧩 4️⃣ Kiểm tra định dạng số điện thoại
            if (!Regex.IsMatch(txtPhone.Text, @"^\d{9,11}$"))
            {
                MessageBox.Show("Số điện thoại phải gồm 9–11 chữ số!", "Lỗi định dạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🧩 5️⃣ Lưu dữ liệu vào database bằng Entity Framework
            try
            {
                using (var db = new PassDB())
                {
                    string username = txtUser.Text.Trim();
                    string password = txtPass.Text.Trim();
                    string email = txtEmail.Text.Trim();
                    string phone = txtPhone.Text.Trim();

                    // Kiểm tra username trùng
                    if (db.Users.Any(u => u.Username == username))
                    {
                        MessageBox.Show("Tên người dùng đã tồn tại!", "Trùng tên đăng nhập",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // ⚙️ Mã hóa mật khẩu trước khi lưu (tùy bạn)
                    // Nếu bạn có EncryptionHelper, bật dòng này:
                    // password = EncryptionHelper.Encode(password);

                    var user = new Users
                    {
                        Username = username,
                        Password = password,
                        Email = email,
                        Phone = phone,
                        RegisterDate = DateTime.Now
                    };

                    db.Users.Add(user);
                    db.SaveChanges();

                    MessageBox.Show("Đăng ký thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng ký: " + (ex.InnerException?.Message ?? ex.Message),
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            //this.Hide();
            //frmLogin loginForm = new frmLogin();
            // loginForm.ShowDialog();
            this.Close();

        }
    }
}
