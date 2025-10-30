using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL.Models;
using GUI;
using GUI.Properties;
using Microsoft.VisualBasic;
using TESTDOAN.Utils;




namespace TESTDOAN
{
    public partial class frmMain : Form
    {
        bool isMenuExpanded = true;
        private Users currentUser;
        private int logoutCountdown = 300; // Thời gian còn lại (tính bằng giây), ví dụ 300 = 5 phút
        private Timer logoutTimer;

        private const int WM_HOTKEY = 0x0312;
        private const int HOTKEY_ID = 9000;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_ALT = 0x0001;

        private bool isBossHidden = false;
        private FormWindowState previousWindowState;
        private NotifyIcon bossNotifyIcon;



        //BOSS KEY
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);



        public frmMain(Users user)
        {
            InitializeComponent();
            currentUser = user;


            LoadData();

            ApplyTheme();

            // ✅ Cho phép form bắt phím dù control con đang focus
            this.KeyPreview = true;

            // ✅ Gắn sự kiện ResetLogoutTimer cho toàn bộ control trong form
            this.MouseMove += ResetLogoutTimer;
            this.KeyDown += ResetLogoutTimer;

            foreach (Control control in this.Controls)
            {
                control.MouseMove += ResetLogoutTimer;
                control.KeyDown += ResetLogoutTimer;
                control.Click += ResetLogoutTimer;

                foreach (Control sub in control.Controls)
                {
                    sub.MouseMove += ResetLogoutTimer;
                    sub.KeyDown += ResetLogoutTimer;
                    sub.Click += ResetLogoutTimer;
                }
            }

        // Khởi tạo timer đếm ngược đăng xuất
        logoutTimer = new Timer();
            logoutTimer.Interval = 1000; // 1 giây
            logoutTimer.Tick += LogoutTimer_Tick;
            logoutTimer.Start();

            // Hiển thị ban đầu
            toolStripStatusLabelTime.Text = $"Tự động đăng xuất sau: {logoutCountdown / 60:D2}:{logoutCountdown % 60:D2}";


            this.btnAdd.Click += btnAdd_Click;
            this.btnImport.Click += btnImport_Click;
            this.btnExport.Click += btnExport_Click;
            this.btnSignout.Click += btnSignout_Click;

            this.MouseMove += ResetLogoutTimer;
            this.KeyDown += ResetLogoutTimer;







            this.panelMenu.Controls.Add(this.btnSyncCloud);


            if (!string.IsNullOrEmpty(Settings.Default.LastSyncTime))
            {
                toolStripStatusLabelLastSync.Text = $"Đồng bộ lần cuối: {Settings.Default.LastSyncTime}";
            }
            else
            {
                toolStripStatusLabelLastSync.Text = "Đồng bộ lần cuối: Chưa thực hiện";
            }




        }

        private void LoadData()
        {
            using (var db = new PassDB())
            {
                // Lấy dữ liệu thô từ EF trước (chưa decode)
                var accounts = db.Accounts
                    .Where(a => a.UserId == currentUser.Id)
                    .ToList();

                // Sau đó xử lý decode bằng C# (an toàn)
                var list = accounts.Select(a => new
                {
                    a.Website,
                    a.Username,
                    Password = SafeDecode(a.Password), // decode sau khi đã lấy xong dữ liệu
                    Notes = a.Notes ?? "",
                    Category = db.Categories
                                 .Where(c => c.Id == a.CategoryId)
                                 .Select(c => c.CategoryName)
                                 .FirstOrDefault() ?? "(Chưa phân loại)",
                    a.CreatedDate
                }).ToList();

                dgvAccounts.DataSource = list;
                dgvAccounts.AutoGenerateColumns = true;
                dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvAccounts.ReadOnly = true;
                dgvAccounts.AllowUserToAddRows = false;

                dgvAccounts.Columns["Website"].HeaderText = "Website";
                dgvAccounts.Columns["Username"].HeaderText = "Tên đăng nhập";
                dgvAccounts.Columns["Password"].HeaderText = "Mật khẩu";
                dgvAccounts.Columns["Notes"].HeaderText = "Ghi chú";
                dgvAccounts.Columns["Category"].HeaderText = "Phân loại";
                dgvAccounts.Columns["CreatedDate"].HeaderText = "Ngày tạo";

                toolStripStatusLabelCount.Text = $"Tổng số tài khoản: {list.Count}";
            }
        }







        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new frmAddAccount(currentUser.Id);
            addForm.ShowDialog();
            LoadData();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new PassDB())
                {
                    var list = db.Accounts
                        .Where(a => a.UserId == currentUser.Id)
                        .ToList();

                    if (!list.Any())
                    {
                        MessageBox.Show("Không có tài khoản nào để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    using (SaveFileDialog sfd = new SaveFileDialog()
                    {
                        Filter = "CSV Files (*.csv)|*.csv",
                        FileName = $"passwords_{currentUser.Username}.csv"
                    })
                    {
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            using (var sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                            {
                                // Chrome / Edge format header
                                sw.WriteLine("name,url,username,password,note");

                                foreach (var a in list)
                                {
                                    string website = a.Website ?? "";
                                    string username = a.Username ?? "";
                                    //string password = EncryptionHelper.Decode(a.Password);
                                    string password = SafeDecode(a.Password);
                                    string note = a.Notes ?? "";

                                    // Chrome cần cả name và url (ở đây dùng cùng một giá trị)
                                    sw.WriteLine($"\"{website}\",\"{website}\",\"{username}\",\"{password}\",\"{note}\"");
                                }
                            }

                            MessageBox.Show($"Xuất file CSV thành công!\nĐường dẫn:\n{sfd.FileName}\n\nBạn có thể nhập file này vào Chrome/Edge.",
                                "Export thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất file:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void thôngTinCáNhânToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"Tên: {currentUser.Username}\n" +
                $"Email: {currentUser.Email}\n" +
                $"SĐT: {currentUser.Phone}\n" +
                $"Ngày đăng ký: {currentUser.RegisterDate}",
                "Thông tin tài khoản",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnSignout_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất khỏi hệ thống không?",
                "Xác nhận Đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                this.Hide();
                this.Close();
                frmLogin loginForm = new frmLogin();
                loginForm.Show();
            }
        }

        private string SafeDecode(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "";

            try
            {
                return EncryptionHelper.Decode(input);
            }
            catch
            {
                // Nếu lỗi (chuỗi không phải Base64), trả về bản gốc
                return input;
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            timerMenu.Start();
        }



        private void timerMenu_Tick(object sender, EventArgs e)
        {
            int minWidth = 0;   // Chiều rộng khi thu gọn
            int maxWidth = 200;  // Chiều rộng khi mở ra

            int step = 1;

            // Lưu text gốc của các nút nếu chưa có
            foreach (Button btn in panelMenu.Controls.OfType<Button>())
            {
                if (btn.Tag == null)
                    btn.Tag = btn.Text;
            }

            if (isMenuExpanded)
            {
                panelMenu.Width -= 10;
                if (panelMenu.Width <= minWidth)
                {
                    timerMenu.Stop();
                    isMenuExpanded = false;

                    // Ẩn text (chỉ để lại icon)
                    foreach (Button btn in panelMenu.Controls.OfType<Button>())
                    {
                        btn.Text = "";
                    }
                }
            }
            else
            {
                panelMenu.Width += 10;
                if (panelMenu.Width >= maxWidth)
                {
                    timerMenu.Stop();
                    isMenuExpanded = true;

                    // Khôi phục text gốc từ Tag
                    foreach (Button btn in panelMenu.Controls.OfType<Button>())
                    {
                        if (btn.Tag != null)
                            btn.Text = btn.Tag.ToString();
                    }
                }
            }
        }




        private void LogoutTimer_Tick(object sender, EventArgs e)
        {
            logoutCountdown--;

            // Cập nhật label
            toolStripStatusLabelTime.Text = $"Tự động đăng xuất sau: {logoutCountdown / 60:D2}:{logoutCountdown % 60:D2}";

            if (logoutCountdown <= 0)
            {
                logoutTimer.Stop();
                MessageBox.Show("Hết thời gian! Hệ thống sẽ tự động đăng xuất.", "Tự động đăng xuất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void ResetLogoutTimer(object sender, EventArgs e)
        {
            // Đặt lại thời gian đếm ngược (ví dụ 5 phút = 300 giây)
            logoutCountdown = 300;

            // Cập nhật ngay text hiển thị trên thanh trạng thái
            toolStripStatusLabelTime.Text = $"Tự động đăng xuất sau: {logoutCountdown / 60:D2}:{logoutCountdown % 60:D2}";
        }


        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog()
                {
                    Filter = "CSV Files (*.csv)|*.csv",
                    Title = "Chọn file CSV để nhập"
                })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        var lines = System.IO.File.ReadAllLines(ofd.FileName, System.Text.Encoding.UTF8);

                        if (lines.Length <= 1)
                        {
                            MessageBox.Show("File CSV không có dữ liệu hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        using (var db = new PassDB())
                        {
                            int importedCount = 0;

                            // Bỏ dòng tiêu đề
                            for (int i = 1; i < lines.Length; i++)
                            {
                                string line = lines[i];
                                if (string.IsNullOrWhiteSpace(line)) continue;

                                // Tách cột CSV — loại bỏ dấu ngoặc kép "
                                var parts = line.Split(',').Select(p => p.Trim('"')).ToArray();

                                if (parts.Length < 5)
                                    continue;

                                string website = parts[0];
                                string username = parts[2];
                                string password = parts[3];
                                string note = parts[4];

                                // Mã hóa lại mật khẩu trước khi lưu
                                string encodedPassword = EncryptionHelper.Encode(password);

                                // Tạo mới account
                                var acc = new Accounts
                                {
                                    Website = website,
                                    Username = username,
                                    Password = encodedPassword,
                                    Notes = note,
                                    CreatedDate = DateTime.Now,
                                    UserId = currentUser.Id
                                };

                                db.Accounts.Add(acc);
                                importedCount++;
                            }

                            db.SaveChanges();

                            MessageBox.Show($"Nhập thành công {importedCount} tài khoản từ file CSV!", "Import thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nhập file:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private async void btnSyncCloud_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new PassDB())
                {
                    var list = db.Accounts.Where(a => a.UserId == currentUser.Id).ToList();

                    if (!list.Any())
                    {
                        MessageBox.Show("Không có dữ liệu để đồng bộ.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // 🔹 Hiển thị ProgressBar & Label
                    progressBarSync.Visible = true;
                    progressBarSync.Value = 0;
                    progressBarSync.Maximum = list.Count;

                    lblSyncStatus.Visible = true;
                    lblSyncStatus.Text = "Đang bắt đầu đồng bộ...";

                    int successCount = 0;

                    foreach (var a in list)
                    {
                        var cloudData = new
                        {
                            website = a.Website,
                            username = a.Username,
                            password = a.Password,
                            notes = a.Notes,
                            userid = a.UserId,
                            createddate = a.CreatedDate
                        };

                        var result = await CloudService.UploadAccountAsync(cloudData);

                        if (result.success)
                            successCount++;

                        // 🔹 Cập nhật tiến trình và trạng thái
                        progressBarSync.Value++;
                        lblSyncStatus.Text = $"Đang đồng bộ {progressBarSync.Value}/{progressBarSync.Maximum}...";
                        Application.DoEvents(); // cập nhật UI ngay
                    }

                    // ✅ Sau khi xong
                    lblSyncStatus.Text = $"Đã đồng bộ {successCount}/{list.Count} tài khoản thành công!";
                    await Task.Delay(1000); // hiển thị kết quả 1s

                    progressBarSync.Visible = false;
                    lblSyncStatus.Visible = false;

                    MessageBox.Show($"✅ Đồng bộ thành công {successCount}/{list.Count} tài khoản.",
                        "Hoàn tất đồng bộ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 🔹 Lưu thời gian đồng bộ
                    string syncTime = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
                    toolStripStatusLabelLastSync.Text = $"Đồng bộ lần cuối: {syncTime}";
                    Settings.Default.LastSyncTime = syncTime;
                    Settings.Default.Save();
                }
            }
            catch (Exception ex)
            {
                progressBarSync.Visible = false;
                lblSyncStatus.Visible = false;

                MessageBox.Show("❌ Lỗi đồng bộ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnInactiveAccounts_Click(object sender, EventArgs e)
        {
            var warnForm = new frmInactiveAccounts(currentUser.Id);
            warnForm.ShowDialog();
        }

        private void btnLoginHistory_Click(object sender, EventArgs e)
        {

        }

        private void btnActivityLog_Click(object sender, EventArgs e)
        {
            frmActivityLog logForm = new frmActivityLog(currentUser.Id);
            logForm.ShowDialog();
        }


        private async void btnCheckAllLeaks_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new PassDB())
                {
                    var accounts = db.Accounts.Where(a => a.UserId == currentUser.Id).ToList();
                    if (!accounts.Any())
                    {
                        MessageBox.Show("Không có tài khoản nào để kiểm tra.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    progressBarLeakCheck.Visible = true;
                    progressBarLeakCheck.Value = 0;
                    progressBarLeakCheck.Maximum = accounts.Count;

                    int leakedCount = 0;
                    var leakedList = new System.Text.StringBuilder();

                    foreach (var a in accounts)
                    {
                        string decodedPassword = SafeDecode(a.Password);
                        if (string.IsNullOrWhiteSpace(decodedPassword))
                        {
                            progressBarLeakCheck.Value++;
                            continue;
                        }

                        int leakTimes = await PasswordBreachChecker.CheckPasswordAsync(decodedPassword);
                        if (leakTimes > 0)
                        {
                            leakedCount++;
                            leakedList.AppendLine($"{a.Website} - {a.Username} ({leakTimes:N0} lần)");
                        }

                        progressBarLeakCheck.Value++;
                        Application.DoEvents(); // cập nhật UI
                    }

                    progressBarLeakCheck.Visible = false;

                    if (leakedCount > 0)
                    {
                        MessageBox.Show(
                            $"⚠️ Phát hiện {leakedCount}/{accounts.Count} mật khẩu đã bị rò rỉ!\n\n" +
                            $"{leakedList}",
                            "Kết quả kiểm tra", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("✅ Tất cả mật khẩu của bạn đều an toàn (chưa bị rò rỉ).",
                            "Kết quả kiểm tra", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                progressBarLeakCheck.Visible = false;
                MessageBox.Show("❌ Lỗi khi kiểm tra: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Đăng ký phím Ctrl + Alt + B
            RegisterCustomBossKey();

            bool isMenuExpanded = false;





            // Khởi tạo icon khay hệ thống
            bossNotifyIcon = new NotifyIcon();
            bossNotifyIcon.Icon = SystemIcons.Shield;
            bossNotifyIcon.Text = "1Pass - Bấm đúp để phục hồi";
            bossNotifyIcon.Visible = false;

            var menu = new ContextMenuStrip();
            menu.Items.Add("Phục hồi", null, (s, ev) => RestoreFromBossKey());
            menu.Items.Add("Thoát", null, (s, ev) => Application.Exit());
            bossNotifyIcon.ContextMenuStrip = menu;

            bossNotifyIcon.DoubleClick += (s, ev) => RestoreFromBossKey();
        }


        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                ToggleBossKey();
            }
        }


        private void ToggleBossKey()
        {
            if (!isBossHidden)
            {
                // Ẩn tất cả cửa sổ
                previousWindowState = this.WindowState;
                foreach (Form f in Application.OpenForms)
                {
                    if (f.Visible)
                        f.Hide();
                }

                bossNotifyIcon.Visible = true;
                bossNotifyIcon.ShowBalloonTip(800, "1Pass", "Đã ẩn toàn bộ cửa sổ. Bấm đúp icon để phục hồi.", ToolTipIcon.Info);
                isBossHidden = true;
            }
            else
            {
                RestoreFromBossKey();
            }
        }

        private void RestoreFromBossKey()
        {
            if (!isBossHidden) return;

            foreach (Form f in Application.OpenForms)
            {
                f.Show();
                f.WindowState = FormWindowState.Normal;
            }

            bossNotifyIcon.Visible = false;
            isBossHidden = false;
        }


        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            UnregisterHotKey(this.Handle, HOTKEY_ID);
        }


        private void btnChangeBossKey_Click(object sender, EventArgs e)
        {
            // Cho phép người dùng nhập phím (ví dụ: "Ctrl+Alt+Z")
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập tổ hợp phím Boss Key (ví dụ: Ctrl+Alt+Z):",
                "Cài đặt Boss Key",
                "Alt+Q"
            );

            if (string.IsNullOrWhiteSpace(input)) return;

            try
            {
                // Lưu lại vào Settings
                Settings.Default.BossKeyCombination = input;
                Settings.Default.Save();

                // Huỷ đăng ký cũ
                UnregisterHotKey(this.Handle, HOTKEY_ID);

                // Đăng ký lại phím mới
                RegisterCustomBossKey();

                MessageBox.Show($"✅ Đã cập nhật Boss Key thành: {input}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi khi cập nhật phím Boss Key: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void RegisterCustomBossKey()
        {
            string combo = Settings.Default.BossKeyCombination ?? "Alt+Q";
            uint modifiers = 0;
            Keys key = Keys.Q;

            // Tách tổ hợp phím
            var parts = combo.Split('+').Select(p => p.Trim().ToUpper()).ToArray();
            foreach (var part in parts)
            {
                switch (part)
                {
                    case "CTRL": modifiers |= MOD_CONTROL; break;
                    case "ALT": modifiers |= MOD_ALT; break;
                    case "SHIFT": modifiers |= 0x0004; break;
                    default:
                        if (Enum.TryParse(part, out Keys parsedKey))
                            key = parsedKey;
                        break;
                }
            }

            RegisterHotKey(this.Handle, HOTKEY_ID, modifiers, (uint)key);
        }

        private void dgvAccounts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            frmSettings settingsForm = new frmSettings();
            settingsForm.StartPosition = FormStartPosition.CenterParent;
            settingsForm.ShowDialog();
        }


        private void ApplyTheme()
        {
            string theme = GUI.Properties.Settings.Default.Theme ?? "Cơ bản";

            if (theme == "Tối")
            {
                // 🌙 Chế độ tối dịu mắt
                this.BackColor = Color.FromArgb(45, 47, 59);
                panelMenu.BackColor = Color.FromArgb(55, 58, 70);

                foreach (Button btn in panelMenu.Controls.OfType<Button>())
                {
                    btn.BackColor = Color.FromArgb(65, 68, 80);
                    btn.ForeColor = Color.WhiteSmoke;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatStyle = FlatStyle.Flat;
                }

                dgvAccounts.BackgroundColor = Color.FromArgb(55, 58, 70);
                dgvAccounts.DefaultCellStyle.BackColor = Color.FromArgb(60, 63, 75);
                dgvAccounts.DefaultCellStyle.ForeColor = Color.WhiteSmoke;
                dgvAccounts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(85, 88, 100);
                dgvAccounts.DefaultCellStyle.SelectionForeColor = Color.White;
                dgvAccounts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(70, 73, 85);
                dgvAccounts.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gainsboro;

                this.ForeColor = Color.WhiteSmoke;
            }
            else if (theme == "Sáng")
            {
                // 🌞 Chế độ sáng nhẹ, tránh chói
                this.BackColor = Color.FromArgb(240, 245, 250);
                panelMenu.BackColor = Color.FromArgb(220, 230, 240);

                foreach (Button btn in panelMenu.Controls.OfType<Button>())
                {
                    btn.BackColor = Color.FromArgb(200, 220, 240);
                    btn.ForeColor = Color.Black;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatStyle = FlatStyle.Flat;
                }

                dgvAccounts.BackgroundColor = Color.White;
                dgvAccounts.DefaultCellStyle.BackColor = Color.FromArgb(250, 250, 252);
                dgvAccounts.DefaultCellStyle.ForeColor = Color.Black;
                dgvAccounts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 200, 220);
                dgvAccounts.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvAccounts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(210, 220, 230);
                dgvAccounts.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

                this.ForeColor = Color.Black;
            }
            else
            {
                // ⚪ Cơ bản (Default Windows-like)
                this.BackColor = SystemColors.Control;
                panelMenu.BackColor = SystemColors.ControlLight;
                foreach (Button btn in panelMenu.Controls.OfType<Button>())
                {
                    btn.BackColor = SystemColors.Control;
                    btn.ForeColor = SystemColors.ControlText;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatStyle = FlatStyle.Standard;
                }

                dgvAccounts.BackgroundColor = SystemColors.Window;
                dgvAccounts.DefaultCellStyle.BackColor = SystemColors.Window;
                dgvAccounts.DefaultCellStyle.ForeColor = SystemColors.ControlText;
                dgvAccounts.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
                dgvAccounts.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
                dgvAccounts.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
                dgvAccounts.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;

                this.ForeColor = SystemColors.ControlText;
            }
        }




    }

}
