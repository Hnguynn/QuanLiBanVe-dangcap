namespace EventTicketingManagement.Forms
{
    partial class FrmOrder
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpCreateOrder = new System.Windows.Forms.GroupBox();
            this.lblEvent = new System.Windows.Forms.Label();
            this.cbxEvent = new System.Windows.Forms.ComboBox();
            this.lblTicketType = new System.Windows.Forms.Label();
            this.cbxTicketType = new System.Windows.Forms.ComboBox();
            this.lblPriceInfo = new System.Windows.Forms.Label();
            this.lblRemainingInfo = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.lsvCart = new System.Windows.Forms.ListView();
            this.btnRemoveFromCart = new System.Windows.Forms.Button();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cbxCustomer = new System.Windows.Forms.ComboBox();
            this.btnManageCustomer = new System.Windows.Forms.Button();
            this.lblCartTotal = new System.Windows.Forms.Label();
            this.btnCreateOrder = new System.Windows.Forms.Button();
            this.grpOrderList = new System.Windows.Forms.GroupBox();
            this.lblSearchOrder = new System.Windows.Forms.Label();
            this.txtSearchOrder = new System.Windows.Forms.TextBox();
            this.lblFilterStatus = new System.Windows.Forms.Label();
            this.cbxFilterStatus = new System.Windows.Forms.ComboBox();
            this.btnSearchOrder = new System.Windows.Forms.Button();
            this.btnRefreshOrder = new System.Windows.Forms.Button();
            this.lsvOrders = new System.Windows.Forms.ListView();
            this.lblOrderDetails = new System.Windows.Forms.Label();
            this.lsvOrderDetails = new System.Windows.Forms.ListView();
            this.btnOpenPayment = new System.Windows.Forms.Button();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblTotalOrders = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpCreateOrder.SuspendLayout();
            this.grpOrderList.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(12, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1136, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ĐẶT VÉ & QUẢN LÝ ĐƠN HÀNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpCreateOrder
            // 
            this.grpCreateOrder.Controls.Add(this.lblEvent);
            this.grpCreateOrder.Controls.Add(this.cbxEvent);
            this.grpCreateOrder.Controls.Add(this.lblTicketType);
            this.grpCreateOrder.Controls.Add(this.cbxTicketType);
            this.grpCreateOrder.Controls.Add(this.lblPriceInfo);
            this.grpCreateOrder.Controls.Add(this.lblRemainingInfo);
            this.grpCreateOrder.Controls.Add(this.lblQuantity);
            this.grpCreateOrder.Controls.Add(this.txtQuantity);
            this.grpCreateOrder.Controls.Add(this.btnAddToCart);
            this.grpCreateOrder.Controls.Add(this.lsvCart);
            this.grpCreateOrder.Controls.Add(this.btnRemoveFromCart);
            this.grpCreateOrder.Controls.Add(this.btnClearCart);
            this.grpCreateOrder.Controls.Add(this.lblCustomer);
            this.grpCreateOrder.Controls.Add(this.cbxCustomer);
            this.grpCreateOrder.Controls.Add(this.btnManageCustomer);
            this.grpCreateOrder.Controls.Add(this.lblCartTotal);
            this.grpCreateOrder.Controls.Add(this.btnCreateOrder);
            this.grpCreateOrder.Location = new System.Drawing.Point(16, 46);
            this.grpCreateOrder.Name = "grpCreateOrder";
            this.grpCreateOrder.Size = new System.Drawing.Size(526, 512);
            this.grpCreateOrder.TabIndex = 1;
            this.grpCreateOrder.TabStop = false;
            this.grpCreateOrder.Text = "1. Tạo đơn hàng mới (bán vé)";
            // 
            // lblEvent
            // 
            this.lblEvent.AutoSize = true;
            this.lblEvent.Location = new System.Drawing.Point(14, 28);
            this.lblEvent.Name = "lblEvent";
            this.lblEvent.Size = new System.Drawing.Size(47, 13);
            this.lblEvent.TabIndex = 0;
            this.lblEvent.Text = "Sự kiện:";
            // 
            // cbxEvent
            // 
            this.cbxEvent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxEvent.FormattingEnabled = true;
            this.cbxEvent.Location = new System.Drawing.Point(92, 24);
            this.cbxEvent.Name = "cbxEvent";
            this.cbxEvent.Size = new System.Drawing.Size(418, 21);
            this.cbxEvent.TabIndex = 1;
            this.cbxEvent.SelectedIndexChanged += new System.EventHandler(this.cbxEvent_SelectedIndexChanged);
            // 
            // lblTicketType
            // 
            this.lblTicketType.AutoSize = true;
            this.lblTicketType.Location = new System.Drawing.Point(14, 60);
            this.lblTicketType.Name = "lblTicketType";
            this.lblTicketType.Size = new System.Drawing.Size(44, 13);
            this.lblTicketType.TabIndex = 2;
            this.lblTicketType.Text = "Loại vé:";
            // 
            // cbxTicketType
            // 
            this.cbxTicketType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxTicketType.FormattingEnabled = true;
            this.cbxTicketType.Location = new System.Drawing.Point(92, 56);
            this.cbxTicketType.Name = "cbxTicketType";
            this.cbxTicketType.Size = new System.Drawing.Size(418, 21);
            this.cbxTicketType.TabIndex = 3;
            this.cbxTicketType.SelectedIndexChanged += new System.EventHandler(this.cbxTicketType_SelectedIndexChanged);
            // 
            // lblPriceInfo
            // 
            this.lblPriceInfo.AutoSize = true;
            this.lblPriceInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriceInfo.Location = new System.Drawing.Point(92, 88);
            this.lblPriceInfo.Name = "lblPriceInfo";
            this.lblPriceInfo.Size = new System.Drawing.Size(80, 13);
            this.lblPriceInfo.TabIndex = 4;
            this.lblPriceInfo.Text = "Đơn giá: 0 đ";
            // 
            // lblRemainingInfo
            // 
            this.lblRemainingInfo.AutoSize = true;
            this.lblRemainingInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemainingInfo.Location = new System.Drawing.Point(290, 88);
            this.lblRemainingInfo.Name = "lblRemainingInfo";
            this.lblRemainingInfo.Size = new System.Drawing.Size(82, 13);
            this.lblRemainingInfo.TabIndex = 5;
            this.lblRemainingInfo.Text = "Còn lại: 0 vé";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(14, 118);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(52, 13);
            this.lblQuantity.TabIndex = 6;
            this.lblQuantity.Text = "Số lượng:";
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(92, 115);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(90, 20);
            this.txtQuantity.TabIndex = 7;
            this.txtQuantity.Text = "1";
            this.txtQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQuantity_KeyPress);
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.Location = new System.Drawing.Point(198, 112);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(140, 26);
            this.btnAddToCart.TabIndex = 8;
            this.btnAddToCart.Text = "Thêm vào giỏ vé";
            this.btnAddToCart.UseVisualStyleBackColor = true;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // lsvCart
            // 
            this.lsvCart.FullRowSelect = true;
            this.lsvCart.GridLines = true;
            this.lsvCart.HideSelection = false;
            this.lsvCart.Location = new System.Drawing.Point(14, 148);
            this.lsvCart.MultiSelect = false;
            this.lsvCart.Name = "lsvCart";
            this.lsvCart.Size = new System.Drawing.Size(496, 198);
            this.lsvCart.TabIndex = 9;
            this.lsvCart.UseCompatibleStateImageBehavior = false;
            this.lsvCart.View = System.Windows.Forms.View.Details;
            // 
            // btnRemoveFromCart
            // 
            this.btnRemoveFromCart.Location = new System.Drawing.Point(14, 354);
            this.btnRemoveFromCart.Name = "btnRemoveFromCart";
            this.btnRemoveFromCart.Size = new System.Drawing.Size(124, 26);
            this.btnRemoveFromCart.TabIndex = 10;
            this.btnRemoveFromCart.Text = "Xóa dòng đang chọn";
            this.btnRemoveFromCart.UseVisualStyleBackColor = true;
            this.btnRemoveFromCart.Click += new System.EventHandler(this.btnRemoveFromCart_Click);
            // 
            // btnClearCart
            // 
            this.btnClearCart.Location = new System.Drawing.Point(146, 354);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(100, 26);
            this.btnClearCart.TabIndex = 11;
            this.btnClearCart.Text = "Xóa giỏ vé";
            this.btnClearCart.UseVisualStyleBackColor = true;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(14, 396);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 13);
            this.lblCustomer.TabIndex = 12;
            this.lblCustomer.Text = "Khách hàng:";
            // 
            // cbxCustomer
            // 
            this.cbxCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCustomer.FormattingEnabled = true;
            this.cbxCustomer.Location = new System.Drawing.Point(92, 392);
            this.cbxCustomer.Name = "cbxCustomer";
            this.cbxCustomer.Size = new System.Drawing.Size(320, 21);
            this.cbxCustomer.TabIndex = 13;
            // 
            // btnManageCustomer
            // 
            this.btnManageCustomer.Location = new System.Drawing.Point(420, 390);
            this.btnManageCustomer.Name = "btnManageCustomer";
            this.btnManageCustomer.Size = new System.Drawing.Size(90, 25);
            this.btnManageCustomer.TabIndex = 14;
            this.btnManageCustomer.Text = "Thêm KH...";
            this.btnManageCustomer.UseVisualStyleBackColor = true;
            this.btnManageCustomer.Click += new System.EventHandler(this.btnManageCustomer_Click);
            // 
            // lblCartTotal
            // 
            this.lblCartTotal.AutoSize = false;
            this.lblCartTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartTotal.Location = new System.Drawing.Point(14, 428);
            this.lblCartTotal.Name = "lblCartTotal";
            this.lblCartTotal.Size = new System.Drawing.Size(496, 26);
            this.lblCartTotal.TabIndex = 15;
            this.lblCartTotal.Text = "Tổng tiền dự kiến: 0 đ";
            // 
            // btnCreateOrder
            // 
            this.btnCreateOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateOrder.Location = new System.Drawing.Point(14, 460);
            this.btnCreateOrder.Name = "btnCreateOrder";
            this.btnCreateOrder.Size = new System.Drawing.Size(496, 38);
            this.btnCreateOrder.TabIndex = 16;
            this.btnCreateOrder.Text = "Tạo đơn hàng (Pending) & Chuyển sang Thanh toán";
            this.btnCreateOrder.UseVisualStyleBackColor = true;
            this.btnCreateOrder.Click += new System.EventHandler(this.btnCreateOrder_Click);
            // 
            // grpOrderList
            // 
            this.grpOrderList.Controls.Add(this.lblSearchOrder);
            this.grpOrderList.Controls.Add(this.txtSearchOrder);
            this.grpOrderList.Controls.Add(this.lblFilterStatus);
            this.grpOrderList.Controls.Add(this.cbxFilterStatus);
            this.grpOrderList.Controls.Add(this.btnSearchOrder);
            this.grpOrderList.Controls.Add(this.btnRefreshOrder);
            this.grpOrderList.Controls.Add(this.lsvOrders);
            this.grpOrderList.Controls.Add(this.lblOrderDetails);
            this.grpOrderList.Controls.Add(this.lsvOrderDetails);
            this.grpOrderList.Controls.Add(this.btnOpenPayment);
            this.grpOrderList.Controls.Add(this.btnCancelOrder);
            this.grpOrderList.Location = new System.Drawing.Point(554, 46);
            this.grpOrderList.Name = "grpOrderList";
            this.grpOrderList.Size = new System.Drawing.Size(590, 512);
            this.grpOrderList.TabIndex = 2;
            this.grpOrderList.TabStop = false;
            this.grpOrderList.Text = "2. Tra cứu danh sách đơn hàng";
            // 
            // lblSearchOrder
            // 
            this.lblSearchOrder.AutoSize = true;
            this.lblSearchOrder.Location = new System.Drawing.Point(12, 28);
            this.lblSearchOrder.Name = "lblSearchOrder";
            this.lblSearchOrder.Size = new System.Drawing.Size(51, 13);
            this.lblSearchOrder.TabIndex = 0;
            this.lblSearchOrder.Text = "Từ khóa:";
            // 
            // txtSearchOrder
            // 
            this.txtSearchOrder.Location = new System.Drawing.Point(68, 25);
            this.txtSearchOrder.Name = "txtSearchOrder";
            this.txtSearchOrder.Size = new System.Drawing.Size(166, 20);
            this.txtSearchOrder.TabIndex = 1;
            // 
            // lblFilterStatus
            // 
            this.lblFilterStatus.AutoSize = true;
            this.lblFilterStatus.Location = new System.Drawing.Point(242, 28);
            this.lblFilterStatus.Name = "lblFilterStatus";
            this.lblFilterStatus.Size = new System.Drawing.Size(61, 13);
            this.lblFilterStatus.TabIndex = 2;
            this.lblFilterStatus.Text = "Trạng thái:";
            // 
            // cbxFilterStatus
            // 
            this.cbxFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxFilterStatus.FormattingEnabled = true;
            this.cbxFilterStatus.Location = new System.Drawing.Point(306, 24);
            this.cbxFilterStatus.Name = "cbxFilterStatus";
            this.cbxFilterStatus.Size = new System.Drawing.Size(96, 21);
            this.cbxFilterStatus.TabIndex = 3;
            // 
            // btnSearchOrder
            // 
            this.btnSearchOrder.Location = new System.Drawing.Point(412, 22);
            this.btnSearchOrder.Name = "btnSearchOrder";
            this.btnSearchOrder.Size = new System.Drawing.Size(80, 25);
            this.btnSearchOrder.TabIndex = 4;
            this.btnSearchOrder.Text = "Tìm kiếm";
            this.btnSearchOrder.UseVisualStyleBackColor = true;
            this.btnSearchOrder.Click += new System.EventHandler(this.btnSearchOrder_Click);
            // 
            // btnRefreshOrder
            // 
            this.btnRefreshOrder.Location = new System.Drawing.Point(498, 22);
            this.btnRefreshOrder.Name = "btnRefreshOrder";
            this.btnRefreshOrder.Size = new System.Drawing.Size(76, 25);
            this.btnRefreshOrder.TabIndex = 5;
            this.btnRefreshOrder.Text = "Tải lại";
            this.btnRefreshOrder.UseVisualStyleBackColor = true;
            this.btnRefreshOrder.Click += new System.EventHandler(this.btnRefreshOrder_Click);
            // 
            // lsvOrders
            // 
            this.lsvOrders.FullRowSelect = true;
            this.lsvOrders.GridLines = true;
            this.lsvOrders.HideSelection = false;
            this.lsvOrders.Location = new System.Drawing.Point(14, 56);
            this.lsvOrders.MultiSelect = false;
            this.lsvOrders.Name = "lsvOrders";
            this.lsvOrders.Size = new System.Drawing.Size(560, 220);
            this.lsvOrders.TabIndex = 6;
            this.lsvOrders.UseCompatibleStateImageBehavior = false;
            this.lsvOrders.View = System.Windows.Forms.View.Details;
            this.lsvOrders.SelectedIndexChanged += new System.EventHandler(this.lsvOrders_SelectedIndexChanged);
            // 
            // lblOrderDetails
            // 
            this.lblOrderDetails.AutoSize = true;
            this.lblOrderDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderDetails.Location = new System.Drawing.Point(14, 286);
            this.lblOrderDetails.Name = "lblOrderDetails";
            this.lblOrderDetails.Size = new System.Drawing.Size(166, 13);
            this.lblOrderDetails.TabIndex = 7;
            this.lblOrderDetails.Text = "Chi tiết đơn hàng đang chọn:";
            // 
            // lsvOrderDetails
            // 
            this.lsvOrderDetails.FullRowSelect = true;
            this.lsvOrderDetails.GridLines = true;
            this.lsvOrderDetails.HideSelection = false;
            this.lsvOrderDetails.Location = new System.Drawing.Point(14, 306);
            this.lsvOrderDetails.MultiSelect = false;
            this.lsvOrderDetails.Name = "lsvOrderDetails";
            this.lsvOrderDetails.Size = new System.Drawing.Size(560, 146);
            this.lsvOrderDetails.TabIndex = 8;
            this.lsvOrderDetails.UseCompatibleStateImageBehavior = false;
            this.lsvOrderDetails.View = System.Windows.Forms.View.Details;
            // 
            // btnOpenPayment
            // 
            this.btnOpenPayment.Location = new System.Drawing.Point(14, 464);
            this.btnOpenPayment.Name = "btnOpenPayment";
            this.btnOpenPayment.Size = new System.Drawing.Size(180, 34);
            this.btnOpenPayment.TabIndex = 9;
            this.btnOpenPayment.Text = "Mở thanh toán cho đơn này";
            this.btnOpenPayment.UseVisualStyleBackColor = true;
            this.btnOpenPayment.Click += new System.EventHandler(this.btnOpenPayment_Click);
            // 
            // btnCancelOrder
            // 
            this.btnCancelOrder.Location = new System.Drawing.Point(206, 464);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(180, 34);
            this.btnCancelOrder.TabIndex = 10;
            this.btnCancelOrder.Text = "Hủy đơn & Hoàn trả vé";
            this.btnCancelOrder.UseVisualStyleBackColor = true;
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1048, 566);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 28);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblTotalOrders});
            this.statusStrip1.Location = new System.Drawing.Point(0, 603);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1160, 22);
            this.statusStrip1.TabIndex = 4;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblTotalOrders
            // 
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(115, 17);
            this.lblTotalOrders.Text = "Tổng số đơn hàng: 0";
            // 
            // FrmOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1160, 625);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grpOrderList);
            this.Controls.Add(this.grpCreateOrder);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đặt vé & Quản lý đơn hàng";
            this.Load += new System.EventHandler(this.FrmOrder_Load);
            this.grpCreateOrder.ResumeLayout(false);
            this.grpCreateOrder.PerformLayout();
            this.grpOrderList.ResumeLayout(false);
            this.grpOrderList.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpCreateOrder;
        private System.Windows.Forms.Label lblEvent;
        private System.Windows.Forms.ComboBox cbxEvent;
        private System.Windows.Forms.Label lblTicketType;
        private System.Windows.Forms.ComboBox cbxTicketType;
        private System.Windows.Forms.Label lblPriceInfo;
        private System.Windows.Forms.Label lblRemainingInfo;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.ListView lsvCart;
        private System.Windows.Forms.Button btnRemoveFromCart;
        private System.Windows.Forms.Button btnClearCart;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cbxCustomer;
        private System.Windows.Forms.Button btnManageCustomer;
        private System.Windows.Forms.Label lblCartTotal;
        private System.Windows.Forms.Button btnCreateOrder;
        private System.Windows.Forms.GroupBox grpOrderList;
        private System.Windows.Forms.Label lblSearchOrder;
        private System.Windows.Forms.TextBox txtSearchOrder;
        private System.Windows.Forms.Label lblFilterStatus;
        private System.Windows.Forms.ComboBox cbxFilterStatus;
        private System.Windows.Forms.Button btnSearchOrder;
        private System.Windows.Forms.Button btnRefreshOrder;
        private System.Windows.Forms.ListView lsvOrders;
        private System.Windows.Forms.Label lblOrderDetails;
        private System.Windows.Forms.ListView lsvOrderDetails;
        private System.Windows.Forms.Button btnOpenPayment;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblTotalOrders;
    }
}
