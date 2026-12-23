using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form quản lý thông tin khách hàng.
    /// Sinh viên tự hoàn thiện code theo Chương 6.6 của tài liệu hướng dẫn thực hành.
    /// </summary>
    public partial class FrmCustomer : Form
    {
        // TODO: Khai báo currentUser, customerService và selectedCustomerId.

        public FrmCustomer()
        {
            InitializeComponent();
        }

        public FrmCustomer(User user) : this()
        {
            // TODO: Lưu currentUser = user; khi thành viên phụ trách hoàn thiện FrmCustomer.
        }

        private void FrmCustomer_Load(object sender, EventArgs e)
        {
            // TODO 1: Tạo các cột cho lsvCustomer.
            // TODO 2: Gọi LoadCustomers() và ClearInputs().
        }

        private void lsvCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Lấy object Customer từ dòng đang chọn và hiển thị lên các TextBox.
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // TODO: Chỉ cho phép nhập chữ số và phím điều khiển.
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // TODO 1: Lấy dữ liệu từ txtFullName, txtPhone, txtEmail, txtAddress.
            // TODO 2: Tạo đối tượng Customer.
            // TODO 3: Gọi customerService.Insert(c, out err) (kiểm tra trống, SĐT trùng, Email hợp lệ).
            // TODO 4: Cập nhật lsvCustomer và xóa trắng ô nhập.
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra selectedCustomerId > 0.
            // TODO 2: Tạo đối tượng Customer với CustomerID = selectedCustomerId.
            // TODO 3: Gọi customerService.Update(c, out err).
            // TODO 4: Cập nhật danh sách và hiện thông báo.
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // TODO: Làm mới các ô nhập và đặt selectedCustomerId = 0.
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // TODO: Gọi customerService.Search(txtSearch.Text) và hiển thị lên lsvCustomer.
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Xóa từ khóa tìm kiếm và tải lại toàn bộ khách hàng.
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Gọi this.Close();
        }
    }
}
