using System;
using System.Windows.Forms;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Forms
{
    public partial class FrmMain : Form
    {
        private User loggedInUser;

        public FrmMain()
        {
            InitializeComponent();
        }

        public FrmMain(User user) : this()
        {
            loggedInUser = user;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // hien thi thong tin va phan quyen
            if (loggedInUser == null)
            {
                MessageBox.Show("Chưa có thông tin đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblWelcome.Text = "Xin chào: " + loggedInUser.FullName + " (" + loggedInUser.Username + ")";
            lblRoleInfo.Text = "Quyền: " + loggedInUser.Role;
            lblStatusUser.Text = "Người dùng: " + loggedInUser.Username + " - Quyền: " + loggedInUser.Role;
            lblStatusTime.Text = "Đăng nhập lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            if (!loggedInUser.IsAdmin())
            {
                btnUser.Enabled = false;
                btnStatistics.Enabled = false;
                btnUser.Visible = false;
                btnStatistics.Visible = false;
                lblPermissionNote.Text = "Chế độ Staff: không được quản lý tài khoản và thống kê.";
            }
            else
            {
                lblPermissionNote.Text = "Chế độ Admin: toàn quyền sử dụng các chức năng.";
            }
        }

        private void btnEvent_Click(object sender, EventArgs e)
        {
            FrmEvent form = new FrmEvent(loggedInUser);
            form.ShowDialog();
        }

        private void btnTicket_Click(object sender, EventArgs e)
        {
            FrmTicket form = new FrmTicket(loggedInUser);
            form.ShowDialog();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            FrmCustomer form = new FrmCustomer(loggedInUser);
            form.ShowDialog();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            FrmOrder form = new FrmOrder(loggedInUser);
            form.ShowDialog();
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            FrmPayment form = new FrmPayment(loggedInUser);
            form.ShowDialog();
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            // chi admin duoc xem thong ke
            if (!loggedInUser.IsAdmin())
            {
                MessageBox.Show("Chỉ Admin mới được xem thống kê.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FrmStatistics form = new FrmStatistics(loggedInUser);
            form.ShowDialog();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            // chi admin duoc quan ly tai khoan
            if (!loggedInUser.IsAdmin())
            {
                MessageBox.Show("Chỉ Admin mới được quản lý tài khoản.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FrmUser form = new FrmUser(loggedInUser);
            form.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
