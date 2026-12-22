using System;
using System.Windows.Forms;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form menu chính và phân quyền Admin / Staff.
    /// Sinh viên tự hoàn thiện code theo Chương 6.2 của tài liệu hướng dẫn thực hành.
    /// </summary>
    public partial class FrmMain : Form
    {
        // TODO: Khai báo biến private User currentUser;

        public FrmMain()
        {
            InitializeComponent();
        }

        // TODO: Viết thêm Constructor nhận đối tượng User từ FrmLogin:
        // public FrmMain(User user) : this() { currentUser = user; }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra currentUser != null.
            // TODO 2: Hiển thị tên, username, quyền hạn và thời gian đăng nhập lên Label và StatusStrip.
            // TODO 3: Phân quyền: nếu !currentUser.IsAdmin() thì ẩn và khóa btnUser, btnStatistics.
        }

        private void btnEvent_Click(object sender, EventArgs e)
        {
            // TODO: Mở FrmEvent(currentUser) bằng ShowDialog().
        }

        private void btnTicket_Click(object sender, EventArgs e)
        {
            // TODO: Mở FrmTicket(currentUser) bằng ShowDialog().
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            // TODO: Mở FrmCustomer(currentUser) bằng ShowDialog().
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            // TODO: Mở FrmOrder(currentUser) bằng ShowDialog().
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            // TODO: Mở FrmPayment(currentUser) bằng ShowDialog().
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra quyền Admin.
            // TODO 2: Mở FrmStatistics(currentUser) bằng ShowDialog().
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra quyền Admin.
            // TODO 2: Mở FrmUser(currentUser) bằng ShowDialog().
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // TODO: Hỏi xác nhận, gán this.DialogResult = DialogResult.Retry; rồi gọi this.Close().
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // TODO: Hỏi xác nhận, gán this.DialogResult = DialogResult.OK; rồi gọi this.Close().
        }
    }
}
