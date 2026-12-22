using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form xử lý Thanh toán tiền mặt (Admin xác nhận) và Kiểm tra thanh toán qua API (HttpClient + JSON).
    /// Hỗ trợ 2 chế độ: Demo Mode (giả lập để kiểm thử) và Real API Mode (đọc URL từ App.config).
    /// </summary>
    public partial class FrmPayment : Form
    {
        private User currentUser;
        private int initialOrderId = 0;
        private int selectedOrderId = 0;

        private OrderService orderService = new OrderService();
        private PaymentService paymentService = new PaymentService();

        public FrmPayment(User user) : this(user, 0)
        {
        }

        public FrmPayment(User user, int orderIdToSelect)
        {
            InitializeComponent();
            currentUser = user;
            initialOrderId = orderIdToSelect;
        }

        private void FrmPayment_Load(object sender, EventArgs e)
        {
            cbxFilterStatus.Items.AddRange(new object[] { "All", "Pending", "Confirmed", "Cancelled" });
            cbxFilterStatus.SelectedIndex = 0;

            cbxDemoScenario.Items.AddRange(new object[]
            {
                "SUCCESS",
                "PENDING",
                "FAILED",
                "AMOUNT_MISMATCH",
                "ORDER_MISMATCH",
                "INVALID_JSON"
            });
            cbxDemoScenario.SelectedIndex = 0;

            // Mặc định đọc chế độ cấu hình trong App.config
            string configMode = paymentService.GetApiMode();
            if (string.Equals(configMode, "Real", StringComparison.OrdinalIgnoreCase))
            {
                rdbRealMode.Checked = true;
            }
            else
            {
                rdbDemoMode.Checked = true;
            }

            lblRealApiConfig.Text = "URL cấu hình (App.config): " + paymentService.GetApiBaseUrl() + paymentService.GetApiCheckEndpoint();

            // Chỉ Admin mới được bấm xác nhận thu tiền mặt
            if (currentUser == null || !currentUser.IsAdmin())
            {
                btnConfirmCash.Enabled = false;
                lblCashNote.Text = "(Chỉ Admin mới có quyền xác nhận thu tiền mặt.)";
            }
            else
            {
                lblCashNote.Text = "(Admin xác nhận đã nhận đủ tiền mặt từ khách hàng.)";
            }

            SetupListViews();
            LoadOrders();

            if (initialOrderId > 0)
            {
                SelectOrderInList(initialOrderId);
            }

            UpdateModeControls();
        }

        private void SetupListViews()
        {
            lsvOrders.Columns.Clear();
            lsvOrders.Columns.Add("Mã đơn", 76);
            lsvOrders.Columns.Add("Khách hàng", 130);
            lsvOrders.Columns.Add("Tổng tiền", 100);
            lsvOrders.Columns.Add("Trạng thái", 85);

            lsvPayments.Columns.Clear();
            lsvPayments.Columns.Add("ID", 40);
            lsvPayments.Columns.Add("Phương thức", 85);
            lsvPayments.Columns.Add("Số tiền", 100);
            lsvPayments.Columns.Add("Trạng thái", 85);
            lsvPayments.Columns.Add("Mã GD", 110);
            lsvPayments.Columns.Add("Ngày GD", 115);
            lsvPayments.Columns.Add("Ghi chú", 170);
        }

        private void LoadOrders(List<Order> list = null)
        {
            try
            {
                if (list == null)
                {
                    list = orderService.GetAllOrders();
                }

                lsvOrders.Items.Clear();
                foreach (Order o in list)
                {
                    ListViewItem item = new ListViewItem(o.OrderCode);
                    item.SubItems.Add(o.CustomerName);
                    item.SubItems.Add(o.TotalAmount.ToString("N0"));
                    item.SubItems.Add(o.OrderStatus);
                    item.Tag = o;
                    lsvOrders.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectOrderInList(int orderId)
        {
            for (int i = 0; i < lsvOrders.Items.Count; i++)
            {
                Order o = lsvOrders.Items[i].Tag as Order;
                if (o != null && o.OrderID == orderId)
                {
                    lsvOrders.Items[i].Selected = true;
                    lsvOrders.Items[i].EnsureVisible();
                    break;
                }
            }
        }

        private void lsvOrders_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvOrders.SelectedItems.Count == 0)
            {
                selectedOrderId = 0;
                ClearOrderInfo();
                return;
            }

            Order o = lsvOrders.SelectedItems[0].Tag as Order;
            if (o == null)
            {
                return;
            }

            selectedOrderId = o.OrderID;
            txtOrderCode.Text = o.OrderCode;
            txtCustomerName.Text = o.CustomerName + " (" + o.CustomerPhone + ")";
            txtAmount.Text = o.TotalAmount.ToString("N0") + " đ";
            txtOrderStatus.Text = o.OrderStatus;

            LoadPaymentsForOrder(o.OrderID);
        }

        private void ClearOrderInfo()
        {
            txtOrderCode.Text = "";
            txtCustomerName.Text = "";
            txtAmount.Text = "";
            txtOrderStatus.Text = "";
            lsvPayments.Items.Clear();
        }

        private void LoadPaymentsForOrder(int orderId)
        {
            try
            {
                List<Payment> payments = paymentService.GetPaymentsByOrderId(orderId);
                lsvPayments.Items.Clear();

                foreach (Payment p in payments)
                {
                    ListViewItem item = new ListViewItem(p.PaymentID.ToString());
                    item.SubItems.Add(p.PaymentMethod);
                    item.SubItems.Add(p.Amount.ToString("N0"));
                    item.SubItems.Add(p.PaymentStatus);
                    item.SubItems.Add(p.TransactionID);
                    item.SubItems.Add(p.PaymentDate.ToString("dd/MM/yyyy HH:mm"));
                    item.SubItems.Add(p.Note);
                    lsvPayments.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateModeControls()
        {
            cbxDemoScenario.Enabled = rdbDemoMode.Checked;
        }

        private void rdbDemoMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateModeControls();
        }

        private void rdbRealMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateModeControls();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                List<Order> list = orderService.SearchOrders(txtSearch.Text, cbxFilterStatus.Text);
                LoadOrders(list);
                ClearOrderInfo();
                selectedOrderId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            int keepId = selectedOrderId;
            txtSearch.Clear();
            cbxFilterStatus.SelectedIndex = 0;
            LoadOrders();
            if (keepId > 0)
            {
                SelectOrderInList(keepId);
            }
        }

        // Phương thức 1: Admin xác nhận đã thu tiền mặt
        private void btnConfirmCash_Click(object sender, EventArgs e)
        {
            if (selectedOrderId <= 0)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần xác nhận thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Xác nhận đã thu đủ tiền mặt cho đơn hàng " + txtOrderCode.Text + "?",
                "Xác nhận thanh toán tiền mặt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string message;
                bool ok = paymentService.ConfirmCashPayment(selectedOrderId, currentUser, out message);
                if (ok)
                {
                    MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                    SelectOrderInList(selectedOrderId);
                    LoadPaymentsForOrder(selectedOrderId);
                }
                else
                {
                    MessageBox.Show(message, "Không thể xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xác nhận tiền mặt: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức 2: Gọi API kiểm tra thanh toán (async/await giúp giao diện không bị đứng khi chờ mạng)
        private async void btnCheckApi_Click(object sender, EventArgs e)
        {
            if (selectedOrderId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng để kiểm tra thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool useDemoMode = rdbDemoMode.Checked;
            string demoScenario = cbxDemoScenario.Text;

            btnCheckApi.Enabled = false;
            lblStatus.Text = "Đang gọi API kiểm tra thanh toán...";

            try
            {
                PaymentCheckResult result = await paymentService.CheckAndProcessApiPaymentAsync(selectedOrderId, useDemoMode, demoScenario);

                txtRawJson.Text = result.RawJson;

                if (result.IsSuccess)
                {
                    lblStatus.Text = "Kết quả API: SUCCESS - Đã xác nhận đơn hàng.";
                    MessageBox.Show(result.Message, "Thanh toán thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblStatus.Text = "Kết quả API: " + result.Status;
                    MessageBox.Show(result.Message, "Kết quả kiểm tra API", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                int keepId = selectedOrderId;
                LoadOrders();
                SelectOrderInList(keepId);
                LoadPaymentsForOrder(keepId);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Lỗi khi kiểm tra API.";
                MessageBox.Show("Lỗi không mong muốn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckApi.Enabled = true;
            }
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (selectedOrderId <= 0)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn hủy đơn hàng " + txtOrderCode.Text + " và hoàn vé về kho?",
                "Xác nhận hủy đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string message;
                bool ok = orderService.CancelOrder(selectedOrderId, out message);
                if (ok)
                {
                    MessageBox.Show(message, "Đã hủy đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    int keepId = selectedOrderId;
                    LoadOrders();
                    SelectOrderInList(keepId);
                    LoadPaymentsForOrder(keepId);
                }
                else
                {
                    MessageBox.Show(message, "Không thể hủy đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hủy đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
