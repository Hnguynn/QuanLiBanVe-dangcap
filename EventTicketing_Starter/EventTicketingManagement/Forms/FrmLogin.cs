using System;
using System.Windows.Forms;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form đăng nhập hệ thống (Form khởi động đầu tiên).
    /// Sinh viên tự hoàn thiện code theo Chương 6.1 của tài liệu hướng dẫn thực hành.
    /// </summary>
    public partial class FrmLogin : Form
    {
        // TODO: Khai báo biến UserService userService = new UserService();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            // TODO 1: Gọi DatabaseConnection.TestConnection(out err) để kiểm tra kết nối SQL Server.
            // TODO 2: Cập nhật thông báo kết nối lên lblStatus và cảnh báo bằng MessageBox nếu lỗi.
            // TODO 3: Đặt con trỏ vào txtUsername.Focus().
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // TODO: Đặt txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // TODO 1: Lấy username từ txtUsername.Text.Trim() và password từ txtPassword.Text.
            // TODO 2: Kiểm tra không để trống tên đăng nhập và mật khẩu.
            // TODO 3: Gọi userService.Login(username, password, out errorMessage).
            // TODO 4: Nếu null thì hiện MessageBox báo lỗi, xóa mật khẩu và return.
            // TODO 5: Nếu thành công thì ẩn FrmLogin, mở FrmMain(loggedInUser) bằng ShowDialog().
            // TODO 6: Kiểm tra nếu DialogResult == Retry (đăng xuất) thì hiện lại FrmLogin, ngược lại Close().
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // TODO: Hỏi xác nhận Yes/No bằng MessageBox trước khi gọi this.Close().
        }
    }
}
