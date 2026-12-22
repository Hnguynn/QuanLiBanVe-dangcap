using System;
using System.Windows.Forms;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form menu chính của chương trình.
    /// Nhận đối tượng User từ FrmLogin để hiển thị thông tin và phân quyền Admin / Staff.
    /// </summary>
    public partial class FrmMain : Form
    {
        private User currentUser;

        public FrmMain(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                MessageBox.Show("Chưa có thông tin đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblWelcome.Text = "Xin chào: " + currentUser.FullName + " (" + currentUser.Username + ")";
            lblRoleInfo.Text = "Quyền: " + currentUser.Role;
            lblStatusUser.Text = "Người dùng: " + currentUser.Username + " - Quyền: " + currentUser.Role;
            lblStatusTime.Text = "Đăng nhập lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            // Phân quyền theo vai trò Admin / Staff
            if (!currentUser.IsAdmin())
            {
                // Nhân viên (Staff) không được quản lý tài khoản và không được xem thống kê doanh thu
                btnUser.Enabled = false;
                btnStatistics.Enabled = false;
                btnUser.Visible = false;
                btnStatistics.Visible = false;

                lblPermissionNote.Text = "Chế độ Staff: Xem sự kiện/vé, quản lý khách hàng, tạo đơn hàng và kiểm tra thanh toán API.";
            }
            else
            {
                lblPermissionNote.Text = "Chế độ Admin: Toàn quyền quản lý tài khoản, sự kiện, loại vé, thanh toán tiền mặt và thống kê doanh thu.";
            }
        }

        private void btnEvent_Click(object sender, EventArgs e)
        {
            FrmEvent f = new FrmEvent(currentUser);
            f.ShowDialog();
        }

        private void btnTicket_Click(object sender, EventArgs e)
        {
            FrmTicket f = new FrmTicket(currentUser);
            f.ShowDialog();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            FrmCustomer f = new FrmCustomer(currentUser);
            f.ShowDialog();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            FrmOrder f = new FrmOrder(currentUser);
            f.ShowDialog();
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            FrmPayment f = new FrmPayment(currentUser);
            f.ShowDialog();
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            if (!currentUser.IsAdmin())
            {
                MessageBox.Show("Chỉ Admin mới được phép xem thống kê doanh thu.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FrmStatistics f = new FrmStatistics(currentUser);
            f.ShowDialog();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            if (!currentUser.IsAdmin())
            {
                MessageBox.Show("Chỉ Admin mới được phép quản lý tài khoản.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FrmUser f = new FrmUser(currentUser);
            f.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất khỏi tài khoản hiện tại?", "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Trả DialogResult.Retry để FrmLogin biết là người dùng đăng xuất (hiển thị lại Form đăng nhập)
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
