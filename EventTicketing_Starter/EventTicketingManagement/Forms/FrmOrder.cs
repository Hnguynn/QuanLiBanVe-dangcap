using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form Đặt vé, Tạo đơn hàng (SQL Transaction) và Tra cứu đơn hàng.
    /// Sinh viên tự hoàn thiện code theo Chương 6.7 và Chương 7 của tài liệu hướng dẫn thực hành.
    /// </summary>
    public partial class FrmOrder : Form
    {
        // TODO: Khai báo currentUser, eventService, ticketService, customerService, orderService,
        //       List<OrderDetail> cartItems = new List<OrderDetail>(), và selectedOrderId.

        public FrmOrder()
        {
            InitializeComponent();
        }

        // TODO: Viết thêm Constructor public FrmOrder(User user) : this().

        private void FrmOrder_Load(object sender, EventArgs e)
        {
            // TODO 1: Nạp cbxFilterStatus (All, Pending, Confirmed, Cancelled).
            // TODO 2: Tạo các cột cho 3 ListView: lsvCart, lsvOrders, lsvOrderDetails.
            // TODO 3: Gọi LoadEventsForSale(), LoadCustomers(), LoadOrders(), RefreshCartDisplay().
        }

        private void cbxEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Lấy Event đang chọn và nạp các loại vé của sự kiện đó vào cbxTicketType.
        }

        private void cbxTicketType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Hiển thị đơn giá (lblPriceInfo) và số vé còn lại (lblRemainingInfo).
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            // TODO: Chỉ cho phép nhập số nguyên dương.
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra đã chọn sự kiện, loại vé và số lượng (int.TryParse > 0).
            // TODO 2: Kiểm tra tổng số lượng (cả phần đã có trong giỏ) <= ticket.RemainingQuantity.
            // TODO 3: Thêm hoặc cộng dồn dòng OrderDetail vào cartItems.
            // TODO 4: Gọi RefreshCartDisplay() để cập nhật lsvCart và lblCartTotal.
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            // TODO: Xóa dòng đang chọn khỏi cartItems và gọi RefreshCartDisplay().
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            // TODO: Gọi cartItems.Clear() và RefreshCartDisplay().
        }

        private void btnManageCustomer_Click(object sender, EventArgs e)
        {
            // TODO: Mở FrmCustomer(currentUser) bằng ShowDialog(), sau khi đóng thì gọi LoadCustomers().
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra đã chọn khách hàng và cartItems.Count > 0.
            // TODO 2: Gọi orderService.CreateOrder(customerId, createdById, cartItems, out createdOrder, out errorMessage).
            // TODO 3: Nếu thành công, xóa giỏ tạm, tải lại tồn kho & danh sách đơn,
            //         sau đó mở FrmPayment(currentUser, createdOrder.OrderID).ShowDialog().
        }

        private void lsvOrders_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Lấy Order đang chọn và gọi LoadOrderDetails(order.OrderID) đổ lên lsvOrderDetails.
        }

        private void btnSearchOrder_Click(object sender, EventArgs e)
        {
            // TODO: Gọi orderService.SearchOrders(txtSearchOrder.Text, cbxFilterStatus.Text).
        }

        private void btnRefreshOrder_Click(object sender, EventArgs e)
        {
            // TODO: Xóa bộ lọc tìm kiếm và tải lại LoadEventsForSale(), LoadOrders().
        }

        private void btnOpenPayment_Click(object sender, EventArgs e)
        {
            // TODO: Kiểm tra selectedOrderId > 0 rồi mở FrmPayment(currentUser, selectedOrderId).ShowDialog().
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra selectedOrderId > 0 và hỏi xác nhận Yes/No.
            // TODO 2: Gọi orderService.CancelOrder(selectedOrderId, out msg).
            // TODO 3: Hiện thông báo và tải lại tồn kho, đơn hàng, chi tiết đơn.
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Gọi this.Close();
        }
    }
}
