using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DAL.Models;
using TESTDOAN.Utils;

namespace TESTDOAN
{
    public partial class frmAddAccount : Form
    {
        private int userId;
        private int selectedId = -1;
        private bool isPasswordVisible = false;


        public frmAddAccount(int uid)
        {
            InitializeComponent();
            userId = uid;

            // Sự kiện nút
            this.btnSave.Click += btnSave_Click;
            this.btnDelete.Click += btnDelete_Click;
            this.btnUpdate.Click += btnUpdate_Click;
            this.btnFind.Click += btnFind_Click;
            this.btnExit.Click += btnExit_Click;
            this.dgvAccounts.CellClick += dgvAccounts_CellClick;

            


            LoadCategories();
            LoadAccounts();
        }

        // ========== HỖ TRỢ ==========

        private void ClearTextBoxes()
        {
            txtWebsite.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtNotes.Clear();
            cboCategory.SelectedIndex = -1;
            selectedId = -1;
            txtWebsite.Focus();


        }

        private void LoadCategories()
        {
            using (var context = new PassDB())
            {
                var cats = context.Categories.ToList();
                cboCategory.DataSource = cats;
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "Id";
                cboCategory.SelectedIndex = -1;
            }
        }

        // ========== TẢI DỮ LIỆU ==========

        private void LoadAccounts()
        {
            try
            {
                using (var context = new PassDB())
                {
                    var accountsFromDb = context.Accounts
                        .Where(a => a.UserId == userId)
                        .ToList();

                    var displayData = accountsFromDb
                        .Select((account, index) => new
                        {
                            STT = index + 1,
                            Id = account.Id,
                            Website = account.Website,
                            Username = account.Username,
                            Password = EncryptionHelper.Decode(account.Password),
                            Notes = account.Notes,
                            Category = context.Categories
                                .Where(c => c.Id == account.CategoryId)
                                .Select(c => c.CategoryName)
                                .FirstOrDefault() ?? "Không phân loại"
                        })
                        .ToList();


                    dgvAccounts.DataSource = displayData;
                    SetupDataGridViewColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDataGridViewColumns()
        {
            if (dgvAccounts.DataSource == null) return;

            if (dgvAccounts.Columns.Contains("Id"))
                dgvAccounts.Columns["Id"].Visible = false;

            dgvAccounts.Columns["STT"].HeaderText = "STT";
            dgvAccounts.Columns["STT"].Width = 50;

            if (dgvAccounts.Columns.Contains("Website")) dgvAccounts.Columns["Website"].HeaderText = "Trang Web";
            if (dgvAccounts.Columns.Contains("Username")) dgvAccounts.Columns["Username"].HeaderText = "Tên Đăng Nhập";
            if (dgvAccounts.Columns.Contains("Password")) dgvAccounts.Columns["Password"].HeaderText = "Mật Khẩu";
            if (dgvAccounts.Columns.Contains("Notes")) dgvAccounts.Columns["Notes"].HeaderText = "Ghi chú";
            if (dgvAccounts.Columns.Contains("Category")) dgvAccounts.Columns["Category"].HeaderText = "Danh mục";

            ClearTextBoxes();
        }

        // ========== SỰ KIỆN NÚT ==========

        private void btnSave_Click(object sender, EventArgs e)
        {
            string website = txtWebsite.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string notes = txtNotes.Text.Trim();
            int? categoryId = cboCategory.SelectedValue != null
    ? Convert.ToInt32(cboCategory.SelectedValue)
    : (int?)null;


            if (string.IsNullOrEmpty(website) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var acc = new Accounts
            {
                Website = website,
                Username = username,
                Password = EncryptionHelper.Encode(password),
                Notes = notes,
                UserId = userId,
                CategoryId = categoryId,
                CreatedDate = DateTime.Now  // 👈 Thêm dòng này
            };



            try
            {
                using (var context = new PassDB())
                {
                    context.Accounts.Add(acc);

                    // Ghi log hoạt động
                    context.ActivityLogs.Add(new ActivityLogs
                    {
                        UserId = userId,
                        Action = "Thêm tài khoản",
                        Description = $"Thêm tài khoản {website}",
                        ActionDate = DateTime.Now   // ✅ thêm dòng này
                    });

                    context.SaveChanges();
                    ActivityLogger.Log($"UserID:{userId}", "Thêm tài khoản", $"Website: {website}");

                }

                MessageBox.Show("Đã lưu tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAccounts();
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                if (ex.InnerException != null)
                    errorMessage += "\n\nInner Exception: " + ex.InnerException.Message;
                if (ex.InnerException?.InnerException != null)
                    errorMessage += "\n\nRoot Cause: " + ex.InnerException.InnerException.Message;

                MessageBox.Show("Lỗi khi lưu tài khoản:\n" + errorMessage,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string website = txtWebsite.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string notes = txtNotes.Text.Trim();
            int? categoryId = cboCategory.SelectedValue != null
                ? Convert.ToInt32(cboCategory.SelectedValue)
                : (int?)null;

            if (string.IsNullOrEmpty(website) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new PassDB())
                {
                    var acc = context.Accounts.Find(selectedId);
                    if (acc == null)
                    {
                        MessageBox.Show("Không tìm thấy tài khoản!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Ghi lại lịch sử nếu mật khẩu thay đổi
                    if (acc.Password != EncryptionHelper.Encode(password))
                    {
                        context.PasswordHistory.Add(new PasswordHistory
                        {
                            AccountId = acc.Id,
                            OldPassword = acc.Password,
                            ChangedDate = DateTime.Now   // ✅ thêm dòng này nếu có cột này trong DB
                        });

                    }

                    acc.Website = website;
                    acc.Username = username;
                    acc.Password = EncryptionHelper.Encode(password);
                    acc.Notes = notes;
                    acc.CategoryId = categoryId;

                    // Ghi log
                    context.ActivityLogs.Add(new ActivityLogs
                    {
                        UserId = userId,
                        Action = "Cập nhật tài khoản",
                        Description = $"Cập nhật tài khoản {website}",
                        ActionDate = DateTime.Now   // ✅ thêm dòng này
                    });

                    context.SaveChanges();
                    ActivityLogger.Log($"UserID:{userId}", "Cập nhật tài khoản", $"Website: {website}");

                }

                MessageBox.Show("Đã cập nhật tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tài khoản:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn tài khoản để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa tài khoản '{txtWebsite.Text}' không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var context = new PassDB())
                {
                    var acc = context.Accounts.Find(selectedId);
                    if (acc == null)
                    {
                        MessageBox.Show("Không tìm thấy tài khoản để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    context.Accounts.Remove(acc);

                    context.ActivityLogs.Add(new ActivityLogs
                    {
                        UserId = userId,
                        Action = "Xóa tài khoản",
                        Description = $"Đã xóa tài khoản {acc.Website}",
                        ActionDate = DateTime.Now   // ✅ thêm dòng này
                    });

                    context.SaveChanges();
                    ActivityLogger.Log($"UserID:{userId}", "Xóa tài khoản", $"Website: {acc.Website}");

                }

                MessageBox.Show("Đã xóa tài khoản thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa tài khoản:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string keyword = txtWebsite.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                LoadAccounts();
                return;
            }

            try
            {
                using (var context = new PassDB())
                {
                    var searchResults = context.Accounts
                        .Where(a => a.UserId == userId &&
                               (a.Website.Contains(keyword) ||
                                a.Username.Contains(keyword)))
                        .ToList();

                    if (searchResults.Any())
                    {
                        var displayData = searchResults
                            .Select((account, index) => new
                            {
                                STT = index + 1,
                                Id = account.Id,
                                Website = account.Website,
                                Username = account.Username,
                                Password = EncryptionHelper.Decode(account.Password),
                                Notes = account.Notes,
                                Category = context.Categories
                                    .Where(c => c.Id == account.CategoryId)
                                    .Select(c => c.CategoryName)
                                    .FirstOrDefault() ?? "Không phân loại"
                            })
                            .ToList();

                        dgvAccounts.DataSource = displayData;
                        SetupDataGridViewColumns();
                        MessageBox.Show($"Tìm thấy {displayData.Count} kết quả.", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        dgvAccounts.DataSource = null;
                        MessageBox.Show("Không tìm thấy tài khoản phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm tài khoản:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ========== CLICK DGV ==========

        private void dgvAccounts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvAccounts.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            selectedId = (int)row.Cells["Id"].Value;
            txtWebsite.Text = row.Cells["Website"].Value?.ToString() ?? "";
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
            txtPassword.Text = row.Cells["Password"].Value?.ToString() ?? "";
            txtNotes.Text = row.Cells["Notes"].Value?.ToString() ?? "";

            string categoryName = row.Cells["Category"].Value?.ToString();
            if (!string.IsNullOrEmpty(categoryName))
            {
                cboCategory.SelectedIndex = cboCategory.FindStringExact(categoryName);
            }
            else
            {
                cboCategory.SelectedIndex = -1;
            }
        }

        private void btnShowHide_Click(object sender, EventArgs e)
        {
            // Nếu hiện đang che mật khẩu
            if (txtPassword.UseSystemPasswordChar)
            {
                txtPassword.UseSystemPasswordChar = false;
                btnShowHide.Text = "🔒"; // đổi biểu tượng sang "ẩn"
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                btnShowHide.Text = "👁"; // đổi biểu tượng sang "hiện"
            }
        }

        private void frmAddAccount_Load(object sender, EventArgs e)
        {
            txtPassword.TextChanged += TxtPassword_TextChanged;
        }


        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            string password = txtPassword.Text;
            int score = CalculatePasswordStrength(password);

            progressPasswordStrength.Value = score;

            if (score < 30)
            {
                progressPasswordStrength.ForeColor = Color.Red;
                lblPasswordStrength.Text = "Yếu";
                lblPasswordStrength.ForeColor = Color.Red;
            }
            else if (score < 60)
            {
                progressPasswordStrength.ForeColor = Color.Orange;
                lblPasswordStrength.Text = "Trung bình";
                lblPasswordStrength.ForeColor = Color.Orange;
            }
            else
            {
                progressPasswordStrength.ForeColor = Color.Green;
                lblPasswordStrength.Text = "Mạnh";
                lblPasswordStrength.ForeColor = Color.Green;
            }
        }

        private int CalculatePasswordStrength(string password)
        {
            if (string.IsNullOrEmpty(password))
                return 0;

            int score = 0;
            if (password.Length >= 8) score += 20;
            if (password.Any(char.IsLower)) score += 20;
            if (password.Any(char.IsUpper)) score += 20;
            if (password.Any(char.IsDigit)) score += 20;
            if (password.Any(ch => !char.IsLetterOrDigit(ch))) score += 20;

            return Math.Min(score, 100);
        }


    }
}
