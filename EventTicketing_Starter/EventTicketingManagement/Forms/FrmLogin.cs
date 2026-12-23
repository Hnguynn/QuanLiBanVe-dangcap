using System;
using System.Windows.Forms;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    public partial class FrmLogin : Form
    {
        private UserService accountService = new UserService();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            // kiem tra ket noi sql server
            string connectionError;
            if (DatabaseConnection.TestConnection(out connectionError))
            {
                lblStatus.Text = "Đã sẵn sàng kết nối SQL Server.";
            }
            else
            {
                lblStatus.Text = "Chưa kết nối được SQL Server.";
                MessageBox.Show("Không thể kết nối SQL Server. Chi tiết: " + connectionError, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // xu ly dang nhap
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (password == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            string errorMessage;
            User loggedInUser = accountService.Login(username, password, out errorMessage);

            if (loggedInUser == null)
            {
                MessageBox.Show(errorMessage, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            this.Hide();
            FrmMain mainForm = new FrmMain(loggedInUser);
            DialogResult result = mainForm.ShowDialog();

            if (result == DialogResult.Retry)
            {
                txtPassword.Clear();
                chkShowPassword.Checked = false;
                this.Show();
                txtUsername.Focus();
            }
            else
            {
                this.Close();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
