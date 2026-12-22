using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form quản lý tài khoản người dùng (chỉ dành cho Admin).
    /// </summary>
    public partial class FrmUser : Form
    {
        private User currentUser;
        private UserService userService = new UserService();
        private int selectedUserId = 0;

        public FrmUser(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void FrmUser_Load(object sender, EventArgs e)
        {
            if (currentUser == null || !currentUser.IsAdmin())
            {
                MessageBox.Show("Chỉ Admin mới có quyền truy cập chức năng này.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            cbxRole.Items.AddRange(new object[] { "Admin", "Staff" });
            cbxRole.SelectedIndex = 1;

            cbxFilterRole.Items.AddRange(new object[] { "All", "Admin", "Staff" });
            cbxFilterRole.SelectedIndex = 0;

            SetupListView();
            LoadUsers();
            ClearInputs();
        }

        private void SetupListView()
        {
            lsvUser.Columns.Clear();
            lsvUser.Columns.Add("ID", 50);
            lsvUser.Columns.Add("Tên đăng nhập", 130);
            lsvUser.Columns.Add("Họ tên", 200);
            lsvUser.Columns.Add("Quyền", 90);
            lsvUser.Columns.Add("Trạng thái", 110);
            lsvUser.Columns.Add("Ngày tạo", 130);
        }

        private void LoadUsers(List<User> list = null)
        {
            try
            {
                if (list == null)
                {
                    list = userService.GetAll();
                }

                lsvUser.Items.Clear();
                foreach (User u in list)
                {
                    ListViewItem item = new ListViewItem(u.UserID.ToString());
                    item.SubItems.Add(u.Username);
                    item.SubItems.Add(u.FullName);
                    item.SubItems.Add(u.Role);
                    item.SubItems.Add(u.IsActive ? "Hoạt động" : "Đã khóa");
                    item.SubItems.Add(u.CreatedDate.ToString("dd/MM/yyyy HH:mm"));
                    item.Tag = u;
                    lsvUser.Items.Add(item);
                }

                lblTotalCount.Text = "Tổng số tài khoản: " + list.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            selectedUserId = 0;
            txtUserID.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtFullName.Text = "";
            cbxRole.SelectedIndex = 1;
            chkIsActive.Checked = true;
            lblPasswordNote.Text = "(Bắt buộc khi thêm mới; để trống nếu giữ mật khẩu cũ khi sửa)";
            txtUsername.Focus();
        }

        private void lsvUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvUser.SelectedItems.Count == 0)
            {
                return;
            }

            User u = lsvUser.SelectedItems[0].Tag as User;
            if (u == null)
            {
                return;
            }

            selectedUserId = u.UserID;
            txtUserID.Text = u.UserID.ToString();
            txtUsername.Text = u.Username;
            txtPassword.Text = ""; // Không hiển thị mật khẩu cũ
            txtFullName.Text = u.FullName;
            cbxRole.SelectedItem = u.Role;
            chkIsActive.Checked = u.IsActive;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                User u = new User();
                u.Username = txtUsername.Text.Trim();
                u.Password = txtPassword.Text;
                u.FullName = txtFullName.Text.Trim();
                u.Role = cbxRole.Text;
                u.IsActive = chkIsActive.Checked;

                string err;
                if (userService.Insert(u, out err))
                {
                    MessageBox.Show("Thêm tài khoản thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(err, "Không thể thêm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                User u = new User();
                u.UserID = selectedUserId;
                u.Username = txtUsername.Text.Trim();
                u.Password = txtPassword.Text;
                u.FullName = txtFullName.Text.Trim();
                u.Role = cbxRole.Text;
                u.IsActive = chkIsActive.Checked;

                string err;
                if (userService.Update(u, currentUser.UserID, out err))
                {
                    MessageBox.Show("Cập nhật tài khoản thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(err, "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string msg;
                if (userService.ToggleActive(selectedUserId, currentUser.UserID, out msg))
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(msg, "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thao tác tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                List<User> list = userService.Search(txtSearch.Text, cbxFilterRole.Text);
                LoadUsers(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cbxFilterRole.SelectedIndex = 0;
            LoadUsers();
            ClearInputs();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
