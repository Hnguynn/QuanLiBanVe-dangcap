using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form quản lý tài khoản người dùng (chỉ dành cho Admin).
    /// Sinh viên tự hoàn thiện code theo Chương 6.3 của tài liệu hướng dẫn thực hành.
    /// </summary>
    public partial class FrmUser : Form
    {
        // TODO: Khai báo currentUser, userService và selectedUserId.

        public FrmUser()
        {
            InitializeComponent();
        }

        // TODO: Viết thêm Constructor public FrmUser(User user) : this().

        private void FrmUser_Load(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra quyền Admin (nếu không phải Admin thì cảnh báo và đóng Form).
            // TODO 2: Nạp dữ liệu cho cbxRole ("Admin", "Staff") và cbxFilterRole ("All", "Admin", "Staff").
            // TODO 3: Tạo các cột cho lsvUser (SetupListView).
            // TODO 4: Gọi LoadUsers() để hiển thị danh sách từ Database.
        }

        private void lsvUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Lấy object User từ lsvUser.SelectedItems[0].Tag và hiển thị lên các TextBox/ComboBox/CheckBox.
            //       Lưu ý: không hiển thị mật khẩu cũ lên txtPassword.
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // TODO 1: Lấy dữ liệu từ txtUsername, txtPassword, txtFullName, cbxRole, chkIsActive.
            // TODO 2: Tạo đối tượng User.
            // TODO 3: Gọi userService.Insert(u, out err).
            // TODO 4: Hiện thông báo, tải lại LoadUsers() và xóa trắng ô nhập.
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra selectedUserId > 0.
            // TODO 2: Tạo đối tượng User với UserID = selectedUserId.
            // TODO 3: Gọi userService.Update(u, currentUser.UserID, out err).
            // TODO 4: Hiện thông báo và tải lại danh sách.
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra selectedUserId > 0.
            // TODO 2: Gọi userService.ToggleActive(selectedUserId, currentUser.UserID, out msg).
            // TODO 3: Hiện thông báo và tải lại danh sách.
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // TODO: Gọi hàm ClearInputs() để làm mới các ô nhập và đặt selectedUserId = 0.
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // TODO: Gọi userService.Search(txtSearch.Text, cbxFilterRole.Text) và hiển thị lên lsvUser.
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Xóa từ khóa tìm kiếm, đặt lại bộ lọc và gọi LoadUsers().
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Gọi this.Close();
        }
    }
}
