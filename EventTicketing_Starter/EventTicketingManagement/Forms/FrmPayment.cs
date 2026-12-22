using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form Thanh toán tiền mặt (Admin) và Kiểm tra thanh toán qua HTTP GET API.
    /// Sinh viên tự hoàn thiện code theo Chương 6.8 và Chương 8 của tài liệu hướng dẫn thực hành.
    /// </summary>
    public partial class FrmPayment : Form
    {
        // TODO: Khai báo currentUser, initialOrderId, selectedOrderId, orderService, paymentService.

        public FrmPayment()
        {
            InitializeComponent();
        }

        // TODO: Viết thêm 2 Constructor Overloading:
        // public FrmPayment(User user) : this(user, 0) { }
        // public FrmPayment(User user, int orderIdToSelect) : this() { ... }

        private void FrmPayment_Load(object sender, EventArgs e)
        {
            // TODO 1: Nạp cbxFilterStatus (All, Pending, Confirmed, Cancelled).
            // TODO 2: Nạp cbxDemoScenario (SUCCESS, PENDING, FAILED, AMOUNT_MISMATCH, ORDER_MISMATCH, INVALID_JSON).
            // TODO 3: Đọc chế độ mặc định từ paymentService.GetApiMode() để chọn rdbDemoMode / rdbRealMode.
            // TODO 4: Nếu không phải Admin thì khóa btnConfirmCash.
            // TODO 5: Tạo cột cho lsvOrders, lsvPayments và gọi LoadOrders().
            // TODO 6: Nếu initialOrderId > 0 thì tự chọn sẵn đơn hàng đó trong lsvOrders.
        }

        private void lsvOrders_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Hiển thị thông tin đơn đang chọn lên txtOrderCode, txtCustomerName, txtAmount, txtOrderStatus
            //       và gọi LoadPaymentsForOrder(o.OrderID) để đổ lsvPayments.
        }

        private void rdbDemoMode_CheckedChanged(object sender, EventArgs e)
        {
            // TODO: Bật/tắt cbxDemoScenario.Enabled = rdbDemoMode.Checked;
        }

        private void rdbRealMode_CheckedChanged(object sender, EventArgs e)
        {
            // TODO: Bật/tắt cbxDemoScenario.Enabled = rdbDemoMode.Checked;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // TODO: Gọi orderService.SearchOrders(txtSearch.Text, cbxFilterStatus.Text).
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Tải lại danh sách đơn hàng và giữ lại dòng đang chọn nếu có.
        }

        private void btnConfirmCash_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra selectedOrderId > 0 và hỏi xác nhận Yes/No.
            // TODO 2: Gọi paymentService.ConfirmCashPayment(selectedOrderId, currentUser, out message).
            // TODO 3: Hiện thông báo và tải lại lsvOrders + lsvPayments.
        }

        private void btnCheckApi_Click(object sender, EventArgs e)
        {
            // TODO: Đổi chữ ký hàm thành: private async void btnCheckApi_Click(object sender, EventArgs e)
            // TODO 1: Kiểm tra selectedOrderId > 0.
            // TODO 2: Tạm khóa btnCheckApi.Enabled = false; và cập nhật lblStatus.
            // TODO 3: Gọi PaymentCheckResult result = await paymentService.CheckAndProcessApiPaymentAsync(selectedOrderId, rdbDemoMode.Checked, cbxDemoScenario.Text);
            // TODO 4: Hiển thị result.RawJson vào txtRawJson và hiện result.Message bằng MessageBox.
            // TODO 5: Tải lại lsvOrders + lsvPayments và mở lại btnCheckApi.Enabled = true trong finally.
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra selectedOrderId > 0 và hỏi xác nhận Yes/No.
            // TODO 2: Gọi orderService.CancelOrder(selectedOrderId, out message).
            // TODO 3: Tải lại lsvOrders và lsvPayments.
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Gọi this.Close();
        }
    }
}
