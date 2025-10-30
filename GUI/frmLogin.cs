using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DAL.Models;
using GUI;
using TESTDOAN.Utils;





namespace TESTDOAN
{
    public partial class frmLogin : Form
    {

        List<Image> avatarFrames = new List<Image>();
        string imageFolder = @"C:\Users\ASA\Source\Repos\1Pass Local\Animation";


        public frmLogin()
        {
            InitializeComponent();

            this.txtUser.TextChanged += new System.EventHandler(this.txtUser_TextChanged);

            MakePictureBoxCircular(pictureBox1);

            this.btnLogin.Click += btnLogin_Click;
            this.btnRegister.Click += btnRegister_Click;
            //this.klbForgotPassword.Click += klbForgotPassword_Click;


            LoadAvatarFrames();
            pictureBox1.Image = Image.FromFile(Path.Combine(imageFolder, "debut.jpg"));
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

            txtUser.TextChanged += txtUser_TextChanged;
            txtUser.Click += txtUser_Click;
            txtPass.Click += txtPass_Click;

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!",
                                "Thiếu thông tin",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            using (var context = new PassDB())
            {
                var user = context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

                if (user != null)
                {
                    // 🔹 Ghi log
                    ActivityLogger.Log(user.Username, "Đăng nhập thành công");
                    SaveLoginHistory(username, true);

                    // 🔹 Lưu ID người dùng vào Settings để các form khác dùng
                    GUI.Properties.Settings.Default.CurrentUserId = user.Id;
                    GUI.Properties.Settings.Default.Save();

                    // 🔹 Chuyển sang frmMain
                    frmMain main = new frmMain(user);
                    main.Show();
                    this.Hide();
                }
                else
                {
                    ActivityLogger.Log(username, "Đăng nhập thất bại");
                    SaveLoginHistory(username, false);
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (username == "admin" && password == "admin123")
            {
                MessageBox.Show("Đăng nhập quản lý thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmAdmin adminForm = new frmAdmin();
                adminForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Sai tài khoản quản lý!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearInputFields();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            this.Hide();
            //this.Close();
            frmRegister frmRegister = new frmRegister();
            frmRegister.ShowDialog();
            this.Show();

        }

        private void klbForgotPassword_Click(object sender, EventArgs e)
        {
            //this.Close();
            this.Hide();
            frmForgotPass forgotForm = new frmForgotPass();
            forgotForm.ShowDialog();
            this.Show();
        }

        private void ClearInputFields()
        {
            txtUser.Clear();
            txtPass.Clear();
            txtUser.Focus();
        }

        private void SaveLoginHistory(string username, bool success)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "login_history.txt");

            string statusIcon = success ? "✅" : "❌";
            string statusText = success ? "Đăng nhập thành công" : "Đăng nhập thất bại";
            string machine = Environment.MachineName;
            string os = Environment.OSVersion.VersionString;

            string log =
                $"{statusIcon} {statusText}\n" +
                $"👤 Người dùng: {username}\n" +
                $"🖥️ Máy: {machine}\n" +
                $"💻 Hệ điều hành: {os}\n" +
                $"⏰ Thời gian: {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n" +
                $"----------------------------------------------------";

            File.AppendAllText(path, log + Environment.NewLine + Environment.NewLine);
        }


        private void LoadAvatarFrames()
        {
            try
            {
                avatarFrames.Clear();
                for (int i = 1; i <= 24; i++)
                {
                    string path = Path.Combine(imageFolder, $"textbox_user_{i}.jpg");
                    if (File.Exists(path))
                        avatarFrames.Add(new Bitmap(path));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải ảnh animation: " + ex.Message);
            }
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {
            int len = txtUser.Text.Length;

            if (len > 0 && len <= avatarFrames.Count)
            {
                pictureBox1.Image = MakeTransparentWhite(new Bitmap(avatarFrames[len - 1]));
            }
            else if (len == 0)
            {
                // Nếu ảnh debut nằm trong thư mục ảnh
                string debutPath = Path.Combine(imageFolder, "debut.jpg");
                if (File.Exists(debutPath))
                    pictureBox1.Image = MakeTransparentWhite(new Bitmap(debutPath));
                else
                    pictureBox1.Image = null; // tránh crash nếu chưa có ảnh
            }
            else
            {
                pictureBox1.Image = MakeTransparentWhite(new Bitmap(avatarFrames.Last()));
            }

            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }


        private void txtUser_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Length > 0)
            {
                int index = Math.Min(txtUser.Text.Length - 1, avatarFrames.Count - 1);
                pictureBox1.Image = MakeTransparentWhite(new Bitmap(avatarFrames[index]));
            }
            else
            {
                string debutPath = Path.Combine(imageFolder, "debut.jpg");
                if (File.Exists(debutPath))
                    pictureBox1.Image = MakeTransparentWhite(new Bitmap(debutPath));
                else
                    pictureBox1.Image = null; // tránh lỗi nếu ảnh không tồn tại
            }

            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }


        private void txtPass_Click(object sender, EventArgs e)
        {
            string passPath = Path.Combine(imageFolder, "textbox_password.png");

            if (File.Exists(passPath))
            {
                pictureBox1.Image = MakeTransparentWhite(new Bitmap(passPath));
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                MessageBox.Show("Không tìm thấy ảnh textbox_password.png trong thư mục " + imageFolder,
                                "Lỗi hình ảnh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private Bitmap MakeTransparentWhite(Bitmap original)
        {
            Bitmap bmp = new Bitmap(original);
            bmp.MakeTransparent(Color.White);

            // Bo tròn ảnh sau khi làm trong suốt
            int size = Math.Min(bmp.Width, bmp.Height);
            Bitmap circular = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(circular))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath gp = new GraphicsPath())
                {
                    gp.AddEllipse(0, 0, size - 1, size - 1);
                    g.SetClip(gp);
                    g.DrawImage(bmp, 0, 0, size, size);
                }
            }

            return circular;
        }


        private void MakePictureBoxCircular(PictureBox pic)
        {
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, pic.Width - 20, pic.Height - 1); 
            pic.Region = new Region(gp);
        }



    }
}
