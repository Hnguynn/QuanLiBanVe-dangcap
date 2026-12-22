using System;
using System.Windows.Forms;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form đăng nhập hệ thống (Form khởi động đầu tiên).
    /// Cho phép Admin và Staff đăng nhập để vào FrmMain.
    /// </summary>
    public partial class FrmLogin : Form
    {
        private UserService userService = new UserService();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            // Kiểm tra kết nối SQL Server ngay khi mở Form để báo sớm nếu cấu hình sai
            string err;
            if (!DatabaseConnection.TestConnection(out err))
            {
                lblStatus.Text = "Chưa kết nối được SQL Server!";
                MessageBox.Show(
                    "Không thể kết nối đến SQL Server.\nVui lòng kiểm tra SQL Server đã chạy chưa và đã thực thi file Database.sql chưa.\n\nChi tiết: " + err,
                    "Lỗi kết nối Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                lblStatus.Text = "Đã sẵn sàng kết nối SQL Server.";
            }

            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Hiện hoặc ẩn ký tự mật khẩu
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                string errorMessage;
                User loggedInUser = userService.Login(username, password, out errorMessage);

                if (loggedInUser == null)
                {
                    MessageBox.Show(errorMessage, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // Truyền đối tượng User vừa đăng nhập sang FrmMain thông qua constructor
                this.Hide();
                FrmMain frmMain = new FrmMain(loggedInUser);
                DialogResult result = frmMain.ShowDialog();

                // Nếu người dùng bấm Đăng xuất ở FrmMain -> quay lại màn hình đăng nhập
                if (result == DialogResult.Retry)
                {
                    txtPassword.Clear();
                    chkShowPassword.Checked = false;
                    txtUsername.Focus();
                    this.Show();
                }
                else
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng nhập: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
