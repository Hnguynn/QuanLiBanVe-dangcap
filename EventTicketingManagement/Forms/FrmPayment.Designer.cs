namespace EventTicketingManagement.Forms
{
    partial class FrmPayment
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
            this.grpOrders = new System.Windows.Forms.GroupBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cbxFilterStatus = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lsvOrders = new System.Windows.Forms.ListView();
            this.grpOrderInfo = new System.Windows.Forms.GroupBox();
            this.lblOrderCode = new System.Windows.Forms.Label();
            this.txtOrderCode = new System.Windows.Forms.TextBox();
            this.lblOrderStatus = new System.Windows.Forms.Label();
            this.txtOrderStatus = new System.Windows.Forms.TextBox();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.grpCash = new System.Windows.Forms.GroupBox();
            this.btnConfirmCash = new System.Windows.Forms.Button();
            this.lblCashNote = new System.Windows.Forms.Label();
            this.grpApi = new System.Windows.Forms.GroupBox();
            this.rdbDemoMode = new System.Windows.Forms.RadioButton();
            this.rdbRealMode = new System.Windows.Forms.RadioButton();
            this.lblDemoScenario = new System.Windows.Forms.Label();
            this.cbxDemoScenario = new System.Windows.Forms.ComboBox();
            this.lblRealApiConfig = new System.Windows.Forms.Label();
            this.btnCheckApi = new System.Windows.Forms.Button();
            this.lblRawJson = new System.Windows.Forms.Label();
            this.txtRawJson = new System.Windows.Forms.TextBox();
            this.grpPayments = new System.Windows.Forms.GroupBox();
            this.lsvPayments = new System.Windows.Forms.ListView();
            this.btnClose = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpOrders.SuspendLayout();
            this.grpOrderInfo.SuspendLayout();
            this.grpCash.SuspendLayout();
            this.grpApi.SuspendLayout();
            this.grpPayments.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(12, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1076, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "THANH TOÁN & KIỂM TRA GIAO DỊCH API";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpOrders
            // 
            this.grpOrders.Controls.Add(this.lblSearch);
            this.grpOrders.Controls.Add(this.txtSearch);
            this.grpOrders.Controls.Add(this.cbxFilterStatus);
            this.grpOrders.Controls.Add(this.btnSearch);
            this.grpOrders.Controls.Add(this.btnRefresh);
            this.grpOrders.Controls.Add(this.lsvOrders);
            this.grpOrders.Location = new System.Drawing.Point(16, 46);
            this.grpOrders.Name = "grpOrders";
            this.grpOrders.Size = new System.Drawing.Size(422, 344);
            this.grpOrders.TabIndex = 1;
            this.grpOrders.TabStop = false;
            this.grpOrders.Text = "1. Chọn đơn hàng cần thanh toán";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(12, 26);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(29, 13);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Tìm:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(44, 23);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(124, 20);
            this.txtSearch.TabIndex = 1;
            // 
            // cbxFilterStatus
            // 
            this.cbxFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxFilterStatus.FormattingEnabled = true;
            this.cbxFilterStatus.Location = new System.Drawing.Point(174, 22);
            this.cbxFilterStatus.Name = "cbxFilterStatus";
            this.cbxFilterStatus.Size = new System.Drawing.Size(88, 21);
            this.cbxFilterStatus.TabIndex = 2;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(268, 21);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(68, 24);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Tìm";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(342, 21);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(68, 24);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Tải lại";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lsvOrders
            // 
            this.lsvOrders.FullRowSelect = true;
            this.lsvOrders.GridLines = true;
            this.lsvOrders.HideSelection = false;
            this.lsvOrders.Location = new System.Drawing.Point(12, 54);
            this.lsvOrders.MultiSelect = false;
            this.lsvOrders.Name = "lsvOrders";
            this.lsvOrders.Size = new System.Drawing.Size(398, 276);
            this.lsvOrders.TabIndex = 5;
            this.lsvOrders.UseCompatibleStateImageBehavior = false;
            this.lsvOrders.View = System.Windows.Forms.View.Details;
            this.lsvOrders.SelectedIndexChanged += new System.EventHandler(this.lsvOrders_SelectedIndexChanged);
            // 
            // grpOrderInfo
            // 
            this.grpOrderInfo.Controls.Add(this.lblOrderCode);
            this.grpOrderInfo.Controls.Add(this.txtOrderCode);
            this.grpOrderInfo.Controls.Add(this.lblOrderStatus);
            this.grpOrderInfo.Controls.Add(this.txtOrderStatus);
            this.grpOrderInfo.Controls.Add(this.lblCustomerName);
            this.grpOrderInfo.Controls.Add(this.txtCustomerName);
            this.grpOrderInfo.Controls.Add(this.lblAmount);
            this.grpOrderInfo.Controls.Add(this.txtAmount);
            this.grpOrderInfo.Controls.Add(this.btnCancelOrder);
            this.grpOrderInfo.Location = new System.Drawing.Point(448, 46);
            this.grpOrderInfo.Name = "grpOrderInfo";
            this.grpOrderInfo.Size = new System.Drawing.Size(634, 96);
            this.grpOrderInfo.TabIndex = 2;
            this.grpOrderInfo.TabStop = false;
            this.grpOrderInfo.Text = "Thông tin đơn hàng đang chọn";
            // 
            // lblOrderCode
            // 
            this.lblOrderCode.AutoSize = true;
            this.lblOrderCode.Location = new System.Drawing.Point(16, 26);
            this.lblOrderCode.Name = "lblOrderCode";
            this.lblOrderCode.Size = new System.Drawing.Size(46, 13);
            this.lblOrderCode.TabIndex = 0;
            this.lblOrderCode.Text = "Mã đơn:";
            // 
            // txtOrderCode
            // 
            this.txtOrderCode.Location = new System.Drawing.Point(92, 23);
            this.txtOrderCode.Name = "txtOrderCode";
            this.txtOrderCode.ReadOnly = true;
            this.txtOrderCode.Size = new System.Drawing.Size(120, 20);
            this.txtOrderCode.TabIndex = 1;
            // 
            // lblOrderStatus
            // 
            this.lblOrderStatus.AutoSize = true;
            this.lblOrderStatus.Location = new System.Drawing.Point(228, 26);
            this.lblOrderStatus.Name = "lblOrderStatus";
            this.lblOrderStatus.Size = new System.Drawing.Size(61, 13);
            this.lblOrderStatus.TabIndex = 2;
            this.lblOrderStatus.Text = "Trạng thái:";
            // 
            // txtOrderStatus
            // 
            this.txtOrderStatus.Location = new System.Drawing.Point(296, 23);
            this.txtOrderStatus.Name = "txtOrderStatus";
            this.txtOrderStatus.ReadOnly = true;
            this.txtOrderStatus.Size = new System.Drawing.Size(120, 20);
            this.txtOrderStatus.TabIndex = 3;
            // 
            // btnCancelOrder
            // 
            this.btnCancelOrder.Location = new System.Drawing.Point(438, 20);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(176, 28);
            this.btnCancelOrder.TabIndex = 4;
            this.btnCancelOrder.Text = "Hủy đơn & Hoàn trả vé";
            this.btnCancelOrder.UseVisualStyleBackColor = true;
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Location = new System.Drawing.Point(16, 60);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(66, 13);
            this.lblCustomerName.TabIndex = 5;
            this.lblCustomerName.Text = "Khách hàng:";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Location = new System.Drawing.Point(92, 57);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.ReadOnly = true;
            this.txtCustomerName.Size = new System.Drawing.Size(260, 20);
            this.txtCustomerName.TabIndex = 6;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(368, 60);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(44, 13);
            this.lblAmount.TabIndex = 7;
            this.lblAmount.Text = "Số tiền:";
            // 
            // txtAmount
            // 
            this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.Location = new System.Drawing.Point(420, 56);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.ReadOnly = true;
            this.txtAmount.Size = new System.Drawing.Size(194, 21);
            this.txtAmount.TabIndex = 8;
            // 
            // grpCash
            // 
            this.grpCash.Controls.Add(this.btnConfirmCash);
            this.grpCash.Controls.Add(this.lblCashNote);
            this.grpCash.Location = new System.Drawing.Point(448, 150);
            this.grpCash.Name = "grpCash";
            this.grpCash.Size = new System.Drawing.Size(634, 66);
            this.grpCash.TabIndex = 3;
            this.grpCash.TabStop = false;
            this.grpCash.Text = "Phương thức 1: Thanh toán tiền mặt (Admin xác nhận)";
            // 
            // btnConfirmCash
            // 
            this.btnConfirmCash.Location = new System.Drawing.Point(16, 24);
            this.btnConfirmCash.Name = "btnConfirmCash";
            this.btnConfirmCash.Size = new System.Drawing.Size(218, 30);
            this.btnConfirmCash.TabIndex = 0;
            this.btnConfirmCash.Text = "Xác nhận đã thu tiền mặt";
            this.btnConfirmCash.UseVisualStyleBackColor = true;
            this.btnConfirmCash.Click += new System.EventHandler(this.btnConfirmCash_Click);
            // 
            // lblCashNote
            // 
            this.lblCashNote.AutoSize = true;
            this.lblCashNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCashNote.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblCashNote.Location = new System.Drawing.Point(246, 32);
            this.lblCashNote.Name = "lblCashNote";
            this.lblCashNote.Size = new System.Drawing.Size(240, 13);
            this.lblCashNote.TabIndex = 1;
            this.lblCashNote.Text = "(Chỉ Admin mới có quyền xác nhận tiền mặt.)";
            // 
            // grpApi
            // 
            this.grpApi.Controls.Add(this.rdbDemoMode);
            this.grpApi.Controls.Add(this.rdbRealMode);
            this.grpApi.Controls.Add(this.lblDemoScenario);
            this.grpApi.Controls.Add(this.cbxDemoScenario);
            this.grpApi.Controls.Add(this.lblRealApiConfig);
            this.grpApi.Controls.Add(this.btnCheckApi);
            this.grpApi.Controls.Add(this.lblRawJson);
            this.grpApi.Controls.Add(this.txtRawJson);
            this.grpApi.Location = new System.Drawing.Point(448, 224);
            this.grpApi.Name = "grpApi";
            this.grpApi.Size = new System.Drawing.Size(634, 166);
            this.grpApi.TabIndex = 4;
            this.grpApi.TabStop = false;
            this.grpApi.Text = "Phương thức 2: Kiểm tra thanh toán qua HTTP GET API";
            // 
            // rdbDemoMode
            // 
            this.rdbDemoMode.AutoSize = true;
            this.rdbDemoMode.Checked = true;
            this.rdbDemoMode.Location = new System.Drawing.Point(16, 24);
            this.rdbDemoMode.Name = "rdbDemoMode";
            this.rdbDemoMode.Size = new System.Drawing.Size(141, 17);
            this.rdbDemoMode.TabIndex = 0;
            this.rdbDemoMode.TabStop = true;
            this.rdbDemoMode.Text = "Demo Mode (API giả lập)";
            this.rdbDemoMode.UseVisualStyleBackColor = true;
            this.rdbDemoMode.CheckedChanged += new System.EventHandler(this.rdbDemoMode_CheckedChanged);
            // 
            // rdbRealMode
            // 
            this.rdbRealMode.AutoSize = true;
            this.rdbRealMode.Location = new System.Drawing.Point(180, 24);
            this.rdbRealMode.Name = "rdbRealMode";
            this.rdbRealMode.Size = new System.Drawing.Size(166, 17);
            this.rdbRealMode.TabIndex = 1;
            this.rdbRealMode.Text = "Real API Mode (từ App.config)";
            this.rdbRealMode.UseVisualStyleBackColor = true;
            this.rdbRealMode.CheckedChanged += new System.EventHandler(this.rdbRealMode_CheckedChanged);
            // 
            // lblDemoScenario
            // 
            this.lblDemoScenario.AutoSize = true;
            this.lblDemoScenario.Location = new System.Drawing.Point(362, 26);
            this.lblDemoScenario.Name = "lblDemoScenario";
            this.lblDemoScenario.Size = new System.Drawing.Size(80, 13);
            this.lblDemoScenario.TabIndex = 2;
            this.lblDemoScenario.Text = "Kịch bản Demo:";
            // 
            // cbxDemoScenario
            // 
            this.cbxDemoScenario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxDemoScenario.FormattingEnabled = true;
            this.cbxDemoScenario.Location = new System.Drawing.Point(448, 22);
            this.cbxDemoScenario.Name = "cbxDemoScenario";
            this.cbxDemoScenario.Size = new System.Drawing.Size(166, 21);
            this.cbxDemoScenario.TabIndex = 3;
            // 
            // lblRealApiConfig
            // 
            this.lblRealApiConfig.AutoSize = false;
            this.lblRealApiConfig.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRealApiConfig.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblRealApiConfig.Location = new System.Drawing.Point(16, 48);
            this.lblRealApiConfig.Name = "lblRealApiConfig";
            this.lblRealApiConfig.Size = new System.Drawing.Size(598, 16);
            this.lblRealApiConfig.TabIndex = 4;
            this.lblRealApiConfig.Text = "URL cấu hình (App.config): ...";
            // 
            // btnCheckApi
            // 
            this.btnCheckApi.Location = new System.Drawing.Point(16, 68);
            this.btnCheckApi.Name = "btnCheckApi";
            this.btnCheckApi.Size = new System.Drawing.Size(218, 30);
            this.btnCheckApi.TabIndex = 5;
            this.btnCheckApi.Text = "Kiểm tra thanh toán API";
            this.btnCheckApi.UseVisualStyleBackColor = true;
            this.btnCheckApi.Click += new System.EventHandler(this.btnCheckApi_Click);
            // 
            // lblRawJson
            // 
            this.lblRawJson.AutoSize = true;
            this.lblRawJson.Location = new System.Drawing.Point(246, 76);
            this.lblRawJson.Name = "lblRawJson";
            this.lblRawJson.Size = new System.Drawing.Size(141, 13);
            this.lblRawJson.TabIndex = 6;
            this.lblRawJson.Text = "JSON Response trả về từ API:";
            // 
            // txtRawJson
            // 
            this.txtRawJson.Font = new System.Drawing.Font("Consolas", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRawJson.Location = new System.Drawing.Point(16, 104);
            this.txtRawJson.Multiline = true;
            this.txtRawJson.Name = "txtRawJson";
            this.txtRawJson.ReadOnly = true;
            this.txtRawJson.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRawJson.Size = new System.Drawing.Size(598, 50);
            this.txtRawJson.TabIndex = 7;
            // 
            // grpPayments
            // 
            this.grpPayments.Controls.Add(this.lsvPayments);
            this.grpPayments.Location = new System.Drawing.Point(16, 398);
            this.grpPayments.Name = "grpPayments";
            this.grpPayments.Size = new System.Drawing.Size(1066, 152);
            this.grpPayments.TabIndex = 5;
            this.grpPayments.TabStop = false;
            this.grpPayments.Text = "Lịch sử giao dịch thanh toán của đơn hàng đang chọn";
            // 
            // lsvPayments
            // 
            this.lsvPayments.FullRowSelect = true;
            this.lsvPayments.GridLines = true;
            this.lsvPayments.HideSelection = false;
            this.lsvPayments.Location = new System.Drawing.Point(12, 22);
            this.lsvPayments.MultiSelect = false;
            this.lsvPayments.Name = "lsvPayments";
            this.lsvPayments.Size = new System.Drawing.Size(1042, 118);
            this.lsvPayments.TabIndex = 0;
            this.lsvPayments.UseCompatibleStateImageBehavior = false;
            this.lsvPayments.View = System.Windows.Forms.View.Details;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(986, 558);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 28);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 595);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1100, 22);
            this.statusStrip1.TabIndex = 7;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(55, 17);
            this.lblStatus.Text = "Sẵn sàng.";
            // 
            // FrmPayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 617);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grpPayments);
            this.Controls.Add(this.grpApi);
            this.Controls.Add(this.grpCash);
            this.Controls.Add(this.grpOrderInfo);
            this.Controls.Add(this.grpOrders);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmPayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thanh toán & API";
            this.Load += new System.EventHandler(this.FrmPayment_Load);
            this.grpOrders.ResumeLayout(false);
            this.grpOrders.PerformLayout();
            this.grpOrderInfo.ResumeLayout(false);
            this.grpOrderInfo.PerformLayout();
            this.grpCash.ResumeLayout(false);
            this.grpCash.PerformLayout();
            this.grpApi.ResumeLayout(false);
            this.grpApi.PerformLayout();
            this.grpPayments.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpOrders;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cbxFilterStatus;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ListView lsvOrders;
        private System.Windows.Forms.GroupBox grpOrderInfo;
        private System.Windows.Forms.Label lblOrderCode;
        private System.Windows.Forms.TextBox txtOrderCode;
        private System.Windows.Forms.Label lblOrderStatus;
        private System.Windows.Forms.TextBox txtOrderStatus;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.GroupBox grpCash;
        private System.Windows.Forms.Button btnConfirmCash;
        private System.Windows.Forms.Label lblCashNote;
        private System.Windows.Forms.GroupBox grpApi;
        private System.Windows.Forms.RadioButton rdbDemoMode;
        private System.Windows.Forms.RadioButton rdbRealMode;
        private System.Windows.Forms.Label lblDemoScenario;
        private System.Windows.Forms.ComboBox cbxDemoScenario;
        private System.Windows.Forms.Label lblRealApiConfig;
        private System.Windows.Forms.Button btnCheckApi;
        private System.Windows.Forms.Label lblRawJson;
        private System.Windows.Forms.TextBox txtRawJson;
        private System.Windows.Forms.GroupBox grpPayments;
        private System.Windows.Forms.ListView lsvPayments;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
    }
}
