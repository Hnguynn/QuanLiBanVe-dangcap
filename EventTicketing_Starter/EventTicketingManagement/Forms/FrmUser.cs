using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    public partial class FrmUser : Form
    {
        private User loggedInUser;
        private UserService accountService = new UserService();
        private int selectedUserId = 0;

        public FrmUser()
        {
            InitializeComponent();
        }

        public FrmUser(User user) : this()
        {
            loggedInUser = user;
        }

        private void FrmUser_Load(object sender, EventArgs e)
        {
            // kiem tra quyen va nap du lieu
            if (loggedInUser == null || !loggedInUser.IsAdmin())
            {
                MessageBox.Show("Chỉ Admin mới được quản lý tài khoản.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            cbxRole.Items.Add("Admin");
            cbxRole.Items.Add("Staff");
            cbxRole.SelectedIndex = 1;

            cbxFilterRole.Items.Add("All");
            cbxFilterRole.Items.Add("Admin");
            cbxFilterRole.Items.Add("Staff");
            cbxFilterRole.SelectedIndex = 0;

            SetupColumns();
            LoadUsers();
            ClearInputs();
        }

        private void SetupColumns()
        {
            lsvUser.Columns.Clear();
            lsvUser.Columns.Add("ID", 50);
            lsvUser.Columns.Add("Tên đăng nhập", 130);
            lsvUser.Columns.Add("Họ tên", 200);
            lsvUser.Columns.Add("Quyền", 90);
            lsvUser.Columns.Add("Trạng thái", 110);
            lsvUser.Columns.Add("Ngày tạo", 130);
        }

        private void LoadUsers(List<User> users = null)
        {
            // tai danh sach tai khoan
            if (users == null)
            {
                users = accountService.GetAll();
            }

            lsvUser.Items.Clear();
            foreach (User user in users)
            {
                ListViewItem item = new ListViewItem(user.UserID.ToString());
                item.SubItems.Add(user.Username);
                item.SubItems.Add(user.FullName);
                item.SubItems.Add(user.Role);
                item.SubItems.Add(user.IsActive ? "Hoạt động" : "Đã khóa");
                item.SubItems.Add(user.CreatedDate.ToString("dd/MM/yyyy HH:mm"));
                item.Tag = user;
                lsvUser.Items.Add(item);
            }
            lblTotalCount.Text = "Tổng số tài khoản: " + users.Count;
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
            txtUsername.Focus();
        }

        private void lsvUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            // hien thi thong tin tai khoan dang chon
            if (lsvUser.SelectedItems.Count == 0)
            {
                return;
            }

            User user = lsvUser.SelectedItems[0].Tag as User;
            if (user == null)
            {
                return;
            }

            selectedUserId = user.UserID;
            txtUserID.Text = user.UserID.ToString();
            txtUsername.Text = user.Username;
            txtPassword.Text = "";
            txtFullName.Text = user.FullName;
            cbxRole.SelectedItem = user.Role;
            chkIsActive.Checked = user.IsActive;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // them tai khoan
            User user = new User();
            user.Username = txtUsername.Text.Trim();
            user.Password = txtPassword.Text;
            user.FullName = txtFullName.Text.Trim();
            user.Role = cbxRole.Text;
            user.IsActive = chkIsActive.Checked;

            string errorMessage;
            if (accountService.Insert(user, out errorMessage))
            {
                MessageBox.Show("Thêm tài khoản thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
                ClearInputs();
            }
            else
            {
                MessageBox.Show(errorMessage, "Không thể thêm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // cap nhat tai khoan
            if (selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user = new User();
            user.UserID = selectedUserId;
            user.Username = txtUsername.Text.Trim();
            user.Password = txtPassword.Text;
            user.FullName = txtFullName.Text.Trim();
            user.Role = cbxRole.Text;
            user.IsActive = chkIsActive.Checked;

            string errorMessage;
            if (accountService.Update(user, loggedInUser.UserID, out errorMessage))
            {
                MessageBox.Show("Cập nhật tài khoản thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
                ClearInputs();
            }
            else
            {
                MessageBox.Show(errorMessage, "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            // khoa hoac mo khoa tai khoan
            if (selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string message;
            if (accountService.ToggleActive(selectedUserId, loggedInUser.UserID, out message))
            {
                MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
                ClearInputs();
            }
            else
            {
                MessageBox.Show(message, "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            List<User> users = accountService.Search(txtSearch.Text, cbxFilterRole.Text);
            LoadUsers(users);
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
