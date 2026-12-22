namespace EventTicketingManagement.Forms
{
    partial class FrmStatistics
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
            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.lblTotalEvents = new System.Windows.Forms.Label();
            this.lblTotalEventsVal = new System.Windows.Forms.Label();
            this.lblTotalSold = new System.Windows.Forms.Label();
            this.lblTotalSoldVal = new System.Windows.Forms.Label();
            this.lblTotalRemaining = new System.Windows.Forms.Label();
            this.lblTotalRemainingVal = new System.Windows.Forms.Label();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.lblTotalOrdersVal = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblTotalRevenueVal = new System.Windows.Forms.Label();
            this.lblTotalRefunded = new System.Windows.Forms.Label();
            this.lblTotalRefundedVal = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.grpByEvent = new System.Windows.Forms.GroupBox();
            this.lsvRevenueByEvent = new System.Windows.Forms.ListView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblUpdatedTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpSummary.SuspendLayout();
            this.grpByEvent.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(836, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "THỐNG KÊ DOANH THU VÀ BÁN VÉ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpSummary
            // 
            this.grpSummary.Controls.Add(this.lblTotalEvents);
            this.grpSummary.Controls.Add(this.lblTotalEventsVal);
            this.grpSummary.Controls.Add(this.lblTotalSold);
            this.grpSummary.Controls.Add(this.lblTotalSoldVal);
            this.grpSummary.Controls.Add(this.lblTotalRemaining);
            this.grpSummary.Controls.Add(this.lblTotalRemainingVal);
            this.grpSummary.Controls.Add(this.lblTotalOrders);
            this.grpSummary.Controls.Add(this.lblTotalOrdersVal);
            this.grpSummary.Controls.Add(this.lblTotalRevenue);
            this.grpSummary.Controls.Add(this.lblTotalRevenueVal);
            this.grpSummary.Controls.Add(this.lblTotalRefunded);
            this.grpSummary.Controls.Add(this.lblTotalRefundedVal);
            this.grpSummary.Controls.Add(this.lblNote);
            this.grpSummary.Location = new System.Drawing.Point(18, 48);
            this.grpSummary.Name = "grpSummary";
            this.grpSummary.Size = new System.Drawing.Size(824, 134);
            this.grpSummary.TabIndex = 1;
            this.grpSummary.TabStop = false;
            this.grpSummary.Text = "Tổng quan hệ thống";
            // 
            // lblTotalEvents
            // 
            this.lblTotalEvents.AutoSize = true;
            this.lblTotalEvents.Location = new System.Drawing.Point(22, 28);
            this.lblTotalEvents.Name = "lblTotalEvents";
            this.lblTotalEvents.Size = new System.Drawing.Size(87, 13);
            this.lblTotalEvents.TabIndex = 0;
            this.lblTotalEvents.Text = "Tổng số sự kiện:";
            // 
            // lblTotalEventsVal
            // 
            this.lblTotalEventsVal.AutoSize = true;
            this.lblTotalEventsVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalEventsVal.Location = new System.Drawing.Point(150, 26);
            this.lblTotalEventsVal.Name = "lblTotalEventsVal";
            this.lblTotalEventsVal.Size = new System.Drawing.Size(17, 17);
            this.lblTotalEventsVal.TabIndex = 1;
            this.lblTotalEventsVal.Text = "0";
            // 
            // lblTotalSold
            // 
            this.lblTotalSold.AutoSize = true;
            this.lblTotalSold.Location = new System.Drawing.Point(290, 28);
            this.lblTotalSold.Name = "lblTotalSold";
            this.lblTotalSold.Size = new System.Drawing.Size(97, 13);
            this.lblTotalSold.TabIndex = 2;
            this.lblTotalSold.Text = "Tổng vé đã bán:";
            // 
            // lblTotalSoldVal
            // 
            this.lblTotalSoldVal.AutoSize = true;
            this.lblTotalSoldVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSoldVal.Location = new System.Drawing.Point(416, 26);
            this.lblTotalSoldVal.Name = "lblTotalSoldVal";
            this.lblTotalSoldVal.Size = new System.Drawing.Size(17, 17);
            this.lblTotalSoldVal.TabIndex = 3;
            this.lblTotalSoldVal.Text = "0";
            // 
            // lblTotalRemaining
            // 
            this.lblTotalRemaining.AutoSize = true;
            this.lblTotalRemaining.Location = new System.Drawing.Point(560, 28);
            this.lblTotalRemaining.Name = "lblTotalRemaining";
            this.lblTotalRemaining.Size = new System.Drawing.Size(95, 13);
            this.lblTotalRemaining.TabIndex = 4;
            this.lblTotalRemaining.Text = "Tổng vé còn lại:";
            // 
            // lblTotalRemainingVal
            // 
            this.lblTotalRemainingVal.AutoSize = true;
            this.lblTotalRemainingVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRemainingVal.Location = new System.Drawing.Point(680, 26);
            this.lblTotalRemainingVal.Name = "lblTotalRemainingVal";
            this.lblTotalRemainingVal.Size = new System.Drawing.Size(17, 17);
            this.lblTotalRemainingVal.TabIndex = 5;
            this.lblTotalRemainingVal.Text = "0";
            // 
            // lblTotalOrders
            // 
            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Location = new System.Drawing.Point(22, 66);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(96, 13);
            this.lblTotalOrders.TabIndex = 6;
            this.lblTotalOrders.Text = "Tổng số đơn hàng:";
            // 
            // lblTotalOrdersVal
            // 
            this.lblTotalOrdersVal.AutoSize = true;
            this.lblTotalOrdersVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalOrdersVal.Location = new System.Drawing.Point(150, 64);
            this.lblTotalOrdersVal.Name = "lblTotalOrdersVal";
            this.lblTotalOrdersVal.Size = new System.Drawing.Size(17, 17);
            this.lblTotalOrdersVal.TabIndex = 7;
            this.lblTotalOrdersVal.Text = "0";
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Location = new System.Drawing.Point(290, 66);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(107, 13);
            this.lblTotalRevenue.TabIndex = 8;
            this.lblTotalRevenue.Text = "Doanh thu (Success):";
            // 
            // lblTotalRevenueVal
            // 
            this.lblTotalRevenueVal.AutoSize = true;
            this.lblTotalRevenueVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRevenueVal.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalRevenueVal.Location = new System.Drawing.Point(416, 64);
            this.lblTotalRevenueVal.Name = "lblTotalRevenueVal";
            this.lblTotalRevenueVal.Size = new System.Drawing.Size(34, 17);
            this.lblTotalRevenueVal.TabIndex = 9;
            this.lblTotalRevenueVal.Text = "0 đ";
            // 
            // lblTotalRefunded
            // 
            this.lblTotalRefunded.AutoSize = true;
            this.lblTotalRefunded.Location = new System.Drawing.Point(560, 66);
            this.lblTotalRefunded.Name = "lblTotalRefunded";
            this.lblTotalRefunded.Size = new System.Drawing.Size(113, 13);
            this.lblTotalRefunded.TabIndex = 10;
            this.lblTotalRefunded.Text = "Hoàn tiền (Refunded):";
            // 
            // lblTotalRefundedVal
            // 
            this.lblTotalRefundedVal.AutoSize = true;
            this.lblTotalRefundedVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRefundedVal.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTotalRefundedVal.Location = new System.Drawing.Point(680, 64);
            this.lblTotalRefundedVal.Name = "lblTotalRefundedVal";
            this.lblTotalRefundedVal.Size = new System.Drawing.Size(34, 17);
            this.lblTotalRefundedVal.TabIndex = 11;
            this.lblTotalRefundedVal.Text = "0 đ";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = false;
            this.lblNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNote.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblNote.Location = new System.Drawing.Point(22, 102);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(780, 20);
            this.lblNote.TabIndex = 12;
            this.lblNote.Text = "Lưu ý: Doanh thu chỉ tính các giao dịch thanh toán thành công (PaymentStatus = Success). Tiền hoàn (Refunded) được tách riêng.";
            // 
            // grpByEvent
            // 
            this.grpByEvent.Controls.Add(this.lsvRevenueByEvent);
            this.grpByEvent.Location = new System.Drawing.Point(18, 190);
            this.grpByEvent.Name = "grpByEvent";
            this.grpByEvent.Size = new System.Drawing.Size(824, 286);
            this.grpByEvent.TabIndex = 2;
            this.grpByEvent.TabStop = false;
            this.grpByEvent.Text = "Doanh thu theo từng sự kiện";
            // 
            // lsvRevenueByEvent
            // 
            this.lsvRevenueByEvent.FullRowSelect = true;
            this.lsvRevenueByEvent.GridLines = true;
            this.lsvRevenueByEvent.HideSelection = false;
            this.lsvRevenueByEvent.Location = new System.Drawing.Point(14, 22);
            this.lsvRevenueByEvent.MultiSelect = false;
            this.lsvRevenueByEvent.Name = "lsvRevenueByEvent";
            this.lsvRevenueByEvent.Size = new System.Drawing.Size(796, 250);
            this.lsvRevenueByEvent.TabIndex = 0;
            this.lsvRevenueByEvent.UseCompatibleStateImageBehavior = false;
            this.lsvRevenueByEvent.View = System.Windows.Forms.View.Details;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(626, 484);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 28);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Làm mới số liệu";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(746, 484);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 28);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblUpdatedTime});
            this.statusStrip1.Location = new System.Drawing.Point(0, 521);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(860, 22);
            this.statusStrip1.TabIndex = 5;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblUpdatedTime
            // 
            this.lblUpdatedTime.Name = "lblUpdatedTime";
            this.lblUpdatedTime.Size = new System.Drawing.Size(120, 17);
            this.lblUpdatedTime.Text = "Cập nhật lần cuối: ...";
            // 
            // FrmStatistics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 543);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.grpByEvent);
            this.Controls.Add(this.grpSummary);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmStatistics";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thống kê doanh thu";
            this.Load += new System.EventHandler(this.FrmStatistics_Load);
            this.grpSummary.ResumeLayout(false);
            this.grpSummary.PerformLayout();
            this.grpByEvent.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpSummary;
        private System.Windows.Forms.Label lblTotalEvents;
        private System.Windows.Forms.Label lblTotalEventsVal;
        private System.Windows.Forms.Label lblTotalSold;
        private System.Windows.Forms.Label lblTotalSoldVal;
        private System.Windows.Forms.Label lblTotalRemaining;
        private System.Windows.Forms.Label lblTotalRemainingVal;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Label lblTotalOrdersVal;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblTotalRevenueVal;
        private System.Windows.Forms.Label lblTotalRefunded;
        private System.Windows.Forms.Label lblTotalRefundedVal;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.GroupBox grpByEvent;
        private System.Windows.Forms.ListView lsvRevenueByEvent;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblUpdatedTime;
    }
}
