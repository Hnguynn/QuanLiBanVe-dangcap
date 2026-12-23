using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form Đặt vé, Tạo đơn hàng (dùng SQL Transaction) và Tra cứu đơn hàng.
    /// Đây là nghiệp vụ quan trọng nhất của đồ án.
    /// </summary>
    public partial class FrmOrder : Form
    {
        private User currentUser;
        private EventService eventService = new EventService();
        private TicketService ticketService = new TicketService();
        private CustomerService customerService = new CustomerService();
        private OrderService orderService = new OrderService();

        // Giỏ vé tạm trước khi lưu xuống Database
        private List<OrderDetail> cartItems = new List<OrderDetail>();
        private int selectedOrderId = 0;

        public FrmOrder()
        {
            InitializeComponent();
        }

        public FrmOrder(User user) : this()
        {
            currentUser = user;
        }

        private void FrmOrder_Load(object sender, EventArgs e)
        {
            cbxFilterStatus.Items.AddRange(new object[] { "All", "Pending", "Confirmed", "Cancelled" });
            cbxFilterStatus.SelectedIndex = 0;

            SetupListViews();
            LoadEventsForSale();
            LoadCustomers();
            LoadOrders();
            RefreshCartDisplay();
        }

        private void SetupListViews()
        {
            // Bảng giỏ vé tạm
            lsvCart.Columns.Clear();
            lsvCart.Columns.Add("Sự kiện", 170);
            lsvCart.Columns.Add("Loại vé", 85);
            lsvCart.Columns.Add("Đơn giá", 95);
            lsvCart.Columns.Add("SL", 45);
            lsvCart.Columns.Add("Thành tiền", 105);

            // Bảng danh sách đơn hàng
            lsvOrders.Columns.Clear();
            lsvOrders.Columns.Add("Mã đơn", 78);
            lsvOrders.Columns.Add("Khách hàng", 130);
            lsvOrders.Columns.Add("SĐT", 95);
            lsvOrders.Columns.Add("Ngày tạo", 115);
            lsvOrders.Columns.Add("Tổng tiền", 100);
            lsvOrders.Columns.Add("Trạng thái", 85);

            // Bảng chi tiết của đơn hàng đang chọn
            lsvOrderDetails.Columns.Clear();
            lsvOrderDetails.Columns.Add("Sự kiện", 190);
            lsvOrderDetails.Columns.Add("Loại vé", 100);
            lsvOrderDetails.Columns.Add("Số lượng", 65);
            lsvOrderDetails.Columns.Add("Đơn giá", 110);
            lsvOrderDetails.Columns.Add("Thành tiền", 120);
        }

        private void LoadEventsForSale()
        {
            try
            {
                // Chỉ lấy các sự kiện Upcoming hoặc Ongoing (không cho bán vé sự kiện Completed / Cancelled)
                List<Event> events = eventService.GetAvailableForSale();
                cbxEvent.Items.Clear();
                foreach (Event ev in events)
                {
                    cbxEvent.Items.Add(ev);
                }

                if (cbxEvent.Items.Count > 0)
                {
                    cbxEvent.SelectedIndex = 0;
                }
                else
                {
                    cbxTicketType.Items.Clear();
                    lblPriceInfo.Text = "Đơn giá: 0 đ";
                    lblRemainingInfo.Text = "Còn lại: 0 vé";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải sự kiện: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCustomers()
        {
            try
            {
                List<Customer> customers = customerService.GetAll();
                cbxCustomer.Items.Clear();
                foreach (Customer c in customers)
                {
                    cbxCustomer.Items.Add(c);
                }

                if (cbxCustomer.Items.Count > 0)
                {
                    cbxCustomer.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbxEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            Event ev = cbxEvent.SelectedItem as Event;
            cbxTicketType.Items.Clear();
            lblPriceInfo.Text = "Đơn giá: 0 đ";
            lblRemainingInfo.Text = "Còn lại: 0 vé";

            if (ev == null)
            {
                return;
            }

            try
            {
                List<TicketType> tickets = ticketService.GetByEventId(ev.EventID);
                foreach (TicketType t in tickets)
                {
                    cbxTicketType.Items.Add(t);
                }

                if (cbxTicketType.Items.Count > 0)
                {
                    cbxTicketType.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải loại vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbxTicketType_SelectedIndexChanged(object sender, EventArgs e)
        {
            TicketType t = cbxTicketType.SelectedItem as TicketType;
            if (t == null)
            {
                lblPriceInfo.Text = "Đơn giá: 0 đ";
                lblRemainingInfo.Text = "Còn lại: 0 vé";
                return;
            }

            lblPriceInfo.Text = "Đơn giá: " + t.UnitPrice.ToString("N0") + " đ";
            lblRemainingInfo.Text = "Còn lại: " + t.RemainingQuantity + " vé";
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            Event ev = cbxEvent.SelectedItem as Event;
            TicketType ticket = cbxTicketType.SelectedItem as TicketType;

            if (ev == null || ticket == null)
            {
                MessageBox.Show("Vui lòng chọn sự kiện và loại vé.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text.Trim(), out quantity) || quantity <= 0)
            {
                MessageBox.Show("Số lượng vé phải là số nguyên lớn hơn 0.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return;
            }

            // Kiểm tra tổng số lượng của loại vé này (kể cả phần đã nằm trong giỏ tạm)
            int qtyInCart = 0;
            OrderDetail existingLine = null;
            foreach (OrderDetail item in cartItems)
            {
                if (item.TicketTypeID == ticket.TicketTypeID)
                {
                    qtyInCart = item.Quantity;
                    existingLine = item;
                    break;
                }
            }

            if (qtyInCart + quantity > ticket.RemainingQuantity)
            {
                MessageBox.Show(
                    "Không đủ tồn kho!\nLoại vé '" + ticket.TicketName + "' chỉ còn " + ticket.RemainingQuantity
                    + " vé (trong giỏ đã có " + qtyInCart + " vé).",
                    "Vượt tồn kho",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (existingLine != null)
            {
                existingLine.Quantity += quantity;
                existingLine.SubTotal = existingLine.Quantity * existingLine.UnitPrice;
            }
            else
            {
                OrderDetail detail = new OrderDetail();
                detail.EventID = ev.EventID;
                detail.EventName = ev.EventName;
                detail.TicketTypeID = ticket.TicketTypeID;
                detail.TicketName = ticket.TicketName;
                detail.Quantity = quantity;
                detail.UnitPrice = ticket.UnitPrice;
                detail.SubTotal = ticket.UnitPrice * quantity;
                cartItems.Add(detail);
            }

            txtQuantity.Text = "1";
            RefreshCartDisplay();
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (lsvCart.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng vé trong giỏ cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OrderDetail item = lsvCart.SelectedItems[0].Tag as OrderDetail;
            if (item != null)
            {
                cartItems.Remove(item);
                RefreshCartDisplay();
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            cartItems.Clear();
            RefreshCartDisplay();
        }

        private void RefreshCartDisplay()
        {
            lsvCart.Items.Clear();
            decimal total = 0;

            foreach (OrderDetail d in cartItems)
            {
                ListViewItem item = new ListViewItem(d.EventName);
                item.SubItems.Add(d.TicketName);
                item.SubItems.Add(d.UnitPrice.ToString("N0"));
                item.SubItems.Add(d.Quantity.ToString());
                item.SubItems.Add(d.SubTotal.ToString("N0"));
                item.Tag = d;
                lsvCart.Items.Add(item);

                total += d.SubTotal;
            }

            lblCartTotal.Text = "Tổng tiền dự kiến: " + total.ToString("N0") + " đ";
        }

        private void btnManageCustomer_Click(object sender, EventArgs e)
        {
            FrmCustomer f = new FrmCustomer(currentUser);
            f.ShowDialog();
            LoadCustomers();
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            Customer selectedCustomer = cbxCustomer.SelectedItem as Customer;
            if (selectedCustomer == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng mua vé.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cartItems.Count == 0)
            {
                MessageBox.Show("Giỏ vé đang trống. Vui lòng thêm vé trước khi tạo đơn hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Order createdOrder;
                string errorMessage;
                int? createdById = currentUser != null ? (int?)currentUser.UserID : null;

                // Gọi OrderService.CreateOrder() - sử dụng SQL Transaction để trừ tồn kho, tạo Order & OrderDetail an toàn
                bool ok = orderService.CreateOrder(selectedCustomer.CustomerID, createdById, cartItems, out createdOrder, out errorMessage);
                if (!ok)
                {
                    MessageBox.Show(errorMessage, "Không thể tạo đơn hàng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(
                    "Tạo đơn hàng thành công!\n"
                    + "Mã đơn: " + createdOrder.OrderCode + "\n"
                    + "Tổng tiền (tính theo giá Database): " + createdOrder.TotalAmount.ToString("N0") + " đ\n"
                    + "Trạng thái: " + createdOrder.OrderStatus + "\n\n"
                    + "Chương trình sẽ chuyển sang màn hình thanh toán.",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                cartItems.Clear();
                RefreshCartDisplay();
                LoadEventsForSale();
                LoadOrders();

                // Chuyển sang Form thanh toán và truyền mã đơn hàng vừa tạo
                FrmPayment frmPayment = new FrmPayment(currentUser, createdOrder.OrderID);
                frmPayment.ShowDialog();

                // Tải lại tồn kho và danh sách đơn sau khi đóng Form thanh toán
                LoadEventsForSale();
                LoadOrders();
                lsvOrderDetails.Items.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                    item.SubItems.Add(o.CustomerPhone);
                    item.SubItems.Add(o.CreatedDate.ToString("dd/MM/yyyy HH:mm"));
                    item.SubItems.Add(o.TotalAmount.ToString("N0"));
                    item.SubItems.Add(o.OrderStatus);
                    item.Tag = o;
                    lsvOrders.Items.Add(item);
                }

                lblTotalOrders.Text = "Tổng số đơn hàng: " + list.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lsvOrders_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvOrders.SelectedItems.Count == 0)
            {
                selectedOrderId = 0;
                lsvOrderDetails.Items.Clear();
                return;
            }

            Order o = lsvOrders.SelectedItems[0].Tag as Order;
            if (o == null)
            {
                return;
            }

            selectedOrderId = o.OrderID;
            LoadOrderDetails(o.OrderID);
        }

        private void LoadOrderDetails(int orderId)
        {
            try
            {
                List<OrderDetail> details = orderService.GetOrderDetails(orderId);
                lsvOrderDetails.Items.Clear();

                foreach (OrderDetail d in details)
                {
                    ListViewItem item = new ListViewItem(d.EventName);
                    item.SubItems.Add(d.TicketName);
                    item.SubItems.Add(d.Quantity.ToString());
                    item.SubItems.Add(d.UnitPrice.ToString("N0"));
                    item.SubItems.Add(d.SubTotal.ToString("N0"));
                    lsvOrderDetails.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchOrder_Click(object sender, EventArgs e)
        {
            try
            {
                List<Order> list = orderService.SearchOrders(txtSearchOrder.Text, cbxFilterStatus.Text);
                LoadOrders(list);
                lsvOrderDetails.Items.Clear();
                selectedOrderId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefreshOrder_Click(object sender, EventArgs e)
        {
            txtSearchOrder.Clear();
            cbxFilterStatus.SelectedIndex = 0;
            selectedOrderId = 0;
            LoadEventsForSale();
            LoadOrders();
            lsvOrderDetails.Items.Clear();
        }

        private void btnOpenPayment_Click(object sender, EventArgs e)
        {
            if (selectedOrderId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng trong danh sách để mở thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FrmPayment f = new FrmPayment(currentUser, selectedOrderId);
            f.ShowDialog();
            LoadEventsForSale();
            LoadOrders();
            LoadOrderDetails(selectedOrderId);
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (selectedOrderId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng cần hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn hủy đơn hàng này và hoàn trả số vé về kho?",
                "Xác nhận hủy đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string msg;
                if (orderService.CancelOrder(selectedOrderId, out msg))
                {
                    MessageBox.Show(msg, "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEventsForSale();
                    LoadOrders();
                    LoadOrderDetails(selectedOrderId);
                }
                else
                {
                    MessageBox.Show(msg, "Không thể hủy đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
