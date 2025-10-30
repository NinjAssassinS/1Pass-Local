using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GUI.Properties;
using DAL.Models;

namespace TESTDOAN
{
    public partial class frmSettings : Form
    {
        public frmSettings()
        {
            InitializeComponent();
            LoadSettings();
        }

        private Label lblAutoLogout;
        private NumericUpDown numAutoLogout;
        private Label lblSeconds;
        private Label lblBossKey;
        private TextBox txtBossKey;
        private Button btnChangeBossKey;
        private Label lblTheme;
        private ComboBox cbTheme;
        private Button btnSave;
        private Button btnManageAccount;
        private Button btnRemoveDuplicates;

        private void InitializeComponent()
        {
            this.Text = "Cài đặt hệ thống";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(400, 420);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            lblAutoLogout = new Label()
            {
                Text = "⏱ Thời gian tự động đăng xuất:",
                Left = 20,
                Top = 30,
                Width = 230
            };

            numAutoLogout = new NumericUpDown()
            {
                Left = 260,
                Top = 27,
                Width = 80,
                Minimum = 60,
                Maximum = 3600,
                Increment = 60
            };

            lblSeconds = new Label()
            {
                Text = "giây",
                Left = 345,
                Top = 30,
                Width = 40
            };

            lblBossKey = new Label()
            {
                Text = "🖱 Tổ hợp phím Boss Key:",
                Left = 20,
                Top = 80,
                Width = 230
            };

            txtBossKey = new TextBox()
            {
                Left = 260,
                Top = 77,
                Width = 100,
                ReadOnly = true
            };

            btnChangeBossKey = new Button()
            {
                Text = "Đổi",
                Left = 265,
                Top = 110,
                Width = 60
            };
            btnChangeBossKey.Click += BtnChangeBossKey_Click;

            lblTheme = new Label()
            {
                Text = "🎨 Giao diện:",
                Left = 20,
                Top = 160,
                Width = 230
            };

            cbTheme = new ComboBox()
            {
                Left = 260,
                Top = 157,
                Width = 100,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cbTheme.Items.AddRange(new string[] { "Cơ bản", "Sáng", "Tối" });

            btnManageAccount = new Button()
            {
                Text = "👤 Quản lý tài khoản",
                Left = 20,
                Top = 210,
                Width = 340,
                Height = 35
            };
            btnManageAccount.Click += BtnManageAccount_Click;

            btnSave = new Button()
            {
                Text = "💾 Lưu cài đặt",
                Left = 20,
                Top = 270,
                Width = 340,
                Height = 40
            };
            btnSave.Click += BtnSave_Click;

            btnRemoveDuplicates = new Button()
            {
                Text = "🧹 Xóa tài khoản trùng lặp",
                Left = 20,
                Top = 330,
                Width = 340,
                Height = 40
            };
            btnRemoveDuplicates.Click += BtnRemoveDuplicates_Click;

            this.Controls.AddRange(new Control[]
            {
                lblAutoLogout, numAutoLogout, lblSeconds,
                lblBossKey, txtBossKey, btnChangeBossKey,
                lblTheme, cbTheme,
                btnManageAccount, btnSave, btnRemoveDuplicates
            });
        }

        private void LoadSettings()
        {
            numAutoLogout.Value = Settings.Default.AutoLogoutSeconds > 0
                ? Settings.Default.AutoLogoutSeconds
                : 300;

            txtBossKey.Text = Settings.Default.BossKeyCombination ?? "Alt+Q";
            string theme = string.IsNullOrEmpty(Settings.Default.Theme) ? "Cơ bản" : Settings.Default.Theme;

            if (cbTheme.Items.Contains(theme))
                cbTheme.SelectedItem = theme;
            else
                cbTheme.SelectedItem = "Cơ bản";
        }

        private void BtnChangeBossKey_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập tổ hợp phím Boss Key (ví dụ: Ctrl+Alt+Z):",
                "Cài đặt Boss Key",
                txtBossKey.Text
            );

            if (!string.IsNullOrWhiteSpace(input))
                txtBossKey.Text = input.Trim();
        }

        private void BtnManageAccount_Click(object sender, EventArgs e)
        {
            Form frmCloud = new Form()
            {
                Text = "Cấu hình Cloud API",
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(420, 280),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };

            Label lblUrl = new Label() { Text = "🌐 Project URL:", Left = 20, Top = 30, Width = 120 };
            TextBox txtUrl = new TextBox() { Left = 150, Top = 27, Width = 230, Text = Settings.Default.ProjectURL ?? "" };

            Label lblKey = new Label() { Text = "🔑 Anon/Public Key:", Left = 20, Top = 80, Width = 120 };
            TextBox txtKey = new TextBox() { Left = 150, Top = 77, Width = 230, Text = Settings.Default.PublicKey ?? "" };

            Label lblNote = new Label()
            {
                Text = "💡 Mỗi người dùng nên dùng key riêng để đảm bảo an toàn dữ liệu.",
                Left = 20,
                Top = 130,
                Width = 360,
                Height = 40,
                ForeColor = Color.DimGray
            };

            Button btnSaveCloud = new Button()
            {
                Text = "💾 Lưu cấu hình",
                Left = 20,
                Top = 190,
                Width = 360,
                Height = 35
            };

            btnSaveCloud.Click += (s, ev) =>
            {
                string url = txtUrl.Text.Trim();
                string key = txtKey.Text.Trim();

                if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(key))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ Project URL và Public Key.", "Thiếu thông tin",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Settings.Default.ProjectURL = url;
                Settings.Default.PublicKey = key;
                Settings.Default.Save();

                MessageBox.Show("✅ Đã lưu cấu hình Cloud API thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                frmCloud.Close();
            };

            frmCloud.Controls.AddRange(new Control[] { lblUrl, txtUrl, lblKey, txtKey, lblNote, btnSaveCloud });
            frmCloud.ShowDialog();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            Settings.Default.AutoLogoutSeconds = (int)numAutoLogout.Value;
            Settings.Default.BossKeyCombination = txtBossKey.Text;
            Settings.Default.Theme = cbTheme.SelectedItem?.ToString() ?? "Cơ bản";
            Settings.Default.Save();

            MessageBox.Show("✅ Đã lưu cài đặt thành công!", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }

        private void BtnRemoveDuplicates_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Bạn có chắc muốn xóa các tài khoản trùng lặp (Website + Username)?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int currentUserId = Settings.Default.CurrentUserId;

                    if (currentUserId <= 0)
                    {
                        MessageBox.Show("Không tìm thấy ID người dùng hiện tại. Vui lòng đăng nhập lại!",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (var db = new PassDB())
                    {
                        var accounts = db.Accounts
                            .Where(a => a.UserId == currentUserId)
                            .ToList();

                        if (accounts.Count == 0)
                        {
                            MessageBox.Show("Không có tài khoản nào để kiểm tra.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        // Tìm trùng theo Website + Username (không phân biệt hoa/thường)
                        var duplicateGroups = accounts
                            .GroupBy(a => new
                            {
                                Site = a.Website.ToLower(),
                                User = a.Username.ToLower()
                            })
                            .Where(g => g.Count() > 1)
                            .ToList();

                        int removedCount = 0;

                        foreach (var group in duplicateGroups)
                        {
                            // Giữ lại bản đầu tiên (ví dụ theo Id nhỏ nhất)
                            var keep = group.OrderBy(a => a.Id).First();
                            var toDelete = group.Where(a => a.Id != keep.Id).ToList();

                            db.Accounts.RemoveRange(toDelete);
                            removedCount += toDelete.Count;
                        }

                        db.SaveChanges();

                        MessageBox.Show(
                            removedCount > 0
                                ? $"🧹 Đã xóa {removedCount} tài khoản trùng lặp thành công!"
                                : "✅ Không có tài khoản trùng lặp nào được phát hiện.",
                            "Hoàn tất",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Lỗi khi xóa trùng lặp: {ex.Message}",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }


    }
}
