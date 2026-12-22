namespace EventTicketingManagement.Forms
{
    partial class FrmTicket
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
            this.lblMode = new System.Windows.Forms.Label();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.lblTicketTypeID = new System.Windows.Forms.Label();
            this.txtTicketTypeID = new System.Windows.Forms.TextBox();
            this.lblEvent = new System.Windows.Forms.Label();
            this.cbxEvent = new System.Windows.Forms.ComboBox();
            this.lblTicketName = new System.Windows.Forms.Label();
            this.txtTicketName = new System.Windows.Forms.TextBox();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.txtUnitPrice = new System.Windows.Forms.TextBox();
            this.lblTotalQuantity = new System.Windows.Forms.Label();
            this.txtTotalQuantity = new System.Windows.Forms.TextBox();
            this.lblRemainingQuantity = new System.Windows.Forms.Label();
            this.txtRemainingQuantity = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblFilterEvent = new System.Windows.Forms.Label();
            this.cbxFilterEvent = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lsvTicket = new System.Windows.Forms.ListView();
            this.btnClose = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblTotalCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpInfo.SuspendLayout();
            this.grpSearch.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(12, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(836, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ LOẠI VÉ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = false;
            this.lblMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMode.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblMode.Location = new System.Drawing.Point(18, 38);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(824, 16);
            this.lblMode.TabIndex = 1;
            this.lblMode.Text = "...";
            this.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpInfo
            // 
            this.grpInfo.Controls.Add(this.lblTicketTypeID);
            this.grpInfo.Controls.Add(this.txtTicketTypeID);
            this.grpInfo.Controls.Add(this.lblEvent);
            this.grpInfo.Controls.Add(this.cbxEvent);
            this.grpInfo.Controls.Add(this.lblTicketName);
            this.grpInfo.Controls.Add(this.txtTicketName);
            this.grpInfo.Controls.Add(this.lblUnitPrice);
            this.grpInfo.Controls.Add(this.txtUnitPrice);
            this.grpInfo.Controls.Add(this.lblTotalQuantity);
            this.grpInfo.Controls.Add(this.txtTotalQuantity);
            this.grpInfo.Controls.Add(this.lblRemainingQuantity);
            this.grpInfo.Controls.Add(this.txtRemainingQuantity);
            this.grpInfo.Controls.Add(this.btnAdd);
            this.grpInfo.Controls.Add(this.btnUpdate);
            this.grpInfo.Controls.Add(this.btnClear);
            this.grpInfo.Location = new System.Drawing.Point(18, 58);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(824, 140);
            this.grpInfo.TabIndex = 2;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Thông tin loại vé";
            // 
            // lblTicketTypeID
            // 
            this.lblTicketTypeID.AutoSize = true;
            this.lblTicketTypeID.Location = new System.Drawing.Point(18, 28);
            this.lblTicketTypeID.Name = "lblTicketTypeID";
            this.lblTicketTypeID.Size = new System.Drawing.Size(55, 13);
            this.lblTicketTypeID.TabIndex = 0;
            this.lblTicketTypeID.Text = "Mã vé:";
            // 
            // txtTicketTypeID
            // 
            this.txtTicketTypeID.Location = new System.Drawing.Point(110, 25);
            this.txtTicketTypeID.Name = "txtTicketTypeID";
            this.txtTicketTypeID.ReadOnly = true;
            this.txtTicketTypeID.Size = new System.Drawing.Size(80, 20);
            this.txtTicketTypeID.TabIndex = 1;
            // 
            // lblEvent
            // 
            this.lblEvent.AutoSize = true;
            this.lblEvent.Location = new System.Drawing.Point(210, 28);
            this.lblEvent.Name = "lblEvent";
            this.lblEvent.Size = new System.Drawing.Size(47, 13);
            this.lblEvent.TabIndex = 2;
            this.lblEvent.Text = "Sự kiện:";
            // 
            // cbxEvent
            // 
            this.cbxEvent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxEvent.FormattingEnabled = true;
            this.cbxEvent.Location = new System.Drawing.Point(268, 24);
            this.cbxEvent.Name = "cbxEvent";
            this.cbxEvent.Size = new System.Drawing.Size(534, 21);
            this.cbxEvent.TabIndex = 3;
            // 
            // lblTicketName
            // 
            this.lblTicketName.AutoSize = true;
            this.lblTicketName.Location = new System.Drawing.Point(18, 60);
            this.lblTicketName.Name = "lblTicketName";
            this.lblTicketName.Size = new System.Drawing.Size(64, 13);
            this.lblTicketName.TabIndex = 4;
            this.lblTicketName.Text = "Tên loại vé:";
            // 
            // txtTicketName
            // 
            this.txtTicketName.Location = new System.Drawing.Point(110, 57);
            this.txtTicketName.Name = "txtTicketName";
            this.txtTicketName.Size = new System.Drawing.Size(180, 20);
            this.txtTicketName.TabIndex = 5;
            // 
            // lblUnitPrice
            // 
            this.lblUnitPrice.AutoSize = true;
            this.lblUnitPrice.Location = new System.Drawing.Point(306, 60);
            this.lblUnitPrice.Name = "lblUnitPrice";
            this.lblUnitPrice.Size = new System.Drawing.Size(44, 13);
            this.lblUnitPrice.TabIndex = 6;
            this.lblUnitPrice.Text = "Giá vé:";
            // 
            // txtUnitPrice
            // 
            this.txtUnitPrice.Location = new System.Drawing.Point(358, 57);
            this.txtUnitPrice.Name = "txtUnitPrice";
            this.txtUnitPrice.Size = new System.Drawing.Size(130, 20);
            this.txtUnitPrice.TabIndex = 7;
            this.txtUnitPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUnitPrice_KeyPress);
            // 
            // lblTotalQuantity
            // 
            this.lblTotalQuantity.AutoSize = true;
            this.lblTotalQuantity.Location = new System.Drawing.Point(504, 60);
            this.lblTotalQuantity.Name = "lblTotalQuantity";
            this.lblTotalQuantity.Size = new System.Drawing.Size(50, 13);
            this.lblTotalQuantity.TabIndex = 8;
            this.lblTotalQuantity.Text = "Tổng SL:";
            // 
            // txtTotalQuantity
            // 
            this.txtTotalQuantity.Location = new System.Drawing.Point(562, 57);
            this.txtTotalQuantity.Name = "txtTotalQuantity";
            this.txtTotalQuantity.Size = new System.Drawing.Size(80, 20);
            this.txtTotalQuantity.TabIndex = 9;
            this.txtTotalQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTotalQuantity_KeyPress);
            // 
            // lblRemainingQuantity
            // 
            this.lblRemainingQuantity.AutoSize = true;
            this.lblRemainingQuantity.Location = new System.Drawing.Point(658, 60);
            this.lblRemainingQuantity.Name = "lblRemainingQuantity";
            this.lblRemainingQuantity.Size = new System.Drawing.Size(44, 13);
            this.lblRemainingQuantity.TabIndex = 10;
            this.lblRemainingQuantity.Text = "Còn lại:";
            // 
            // txtRemainingQuantity
            // 
            this.txtRemainingQuantity.Location = new System.Drawing.Point(710, 57);
            this.txtRemainingQuantity.Name = "txtRemainingQuantity";
            this.txtRemainingQuantity.ReadOnly = true;
            this.txtRemainingQuantity.Size = new System.Drawing.Size(92, 20);
            this.txtRemainingQuantity.TabIndex = 11;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(110, 96);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(112, 28);
            this.btnAdd.TabIndex = 12;
            this.btnAdd.Text = "Thêm loại vé";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(234, 96);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(112, 28);
            this.btnUpdate.TabIndex = 13;
            this.btnUpdate.Text = "Cập nhật";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(358, 96);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(112, 28);
            this.btnClear.TabIndex = 14;
            this.btnClear.Text = "Làm mới";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // grpSearch
            // 
            this.grpSearch.Controls.Add(this.lblFilterEvent);
            this.grpSearch.Controls.Add(this.cbxFilterEvent);
            this.grpSearch.Controls.Add(this.lblSearch);
            this.grpSearch.Controls.Add(this.txtSearch);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnRefresh);
            this.grpSearch.Location = new System.Drawing.Point(18, 206);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(824, 56);
            this.grpSearch.TabIndex = 3;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Lọc và tìm kiếm loại vé";
            // 
            // lblFilterEvent
            // 
            this.lblFilterEvent.AutoSize = true;
            this.lblFilterEvent.Location = new System.Drawing.Point(14, 25);
            this.lblFilterEvent.Name = "lblFilterEvent";
            this.lblFilterEvent.Size = new System.Drawing.Size(47, 13);
            this.lblFilterEvent.TabIndex = 0;
            this.lblFilterEvent.Text = "Sự kiện:";
            // 
            // cbxFilterEvent
            // 
            this.cbxFilterEvent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxFilterEvent.FormattingEnabled = true;
            this.cbxFilterEvent.Location = new System.Drawing.Point(68, 21);
            this.cbxFilterEvent.Name = "cbxFilterEvent";
            this.cbxFilterEvent.Size = new System.Drawing.Size(270, 21);
            this.cbxFilterEvent.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(354, 25);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(51, 13);
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "Từ khóa:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(412, 22);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 20);
            this.txtSearch.TabIndex = 3;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(626, 20);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(88, 25);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(722, 20);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(82, 25);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Tải lại";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lsvTicket
            // 
            this.lsvTicket.FullRowSelect = true;
            this.lsvTicket.GridLines = true;
            this.lsvTicket.HideSelection = false;
            this.lsvTicket.Location = new System.Drawing.Point(18, 270);
            this.lsvTicket.MultiSelect = false;
            this.lsvTicket.Name = "lsvTicket";
            this.lsvTicket.Size = new System.Drawing.Size(824, 218);
            this.lsvTicket.TabIndex = 4;
            this.lsvTicket.UseCompatibleStateImageBehavior = false;
            this.lsvTicket.View = System.Windows.Forms.View.Details;
            this.lsvTicket.SelectedIndexChanged += new System.EventHandler(this.lsvTicket_SelectedIndexChanged);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(746, 496);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 28);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblTotalCount});
            this.statusStrip1.Location = new System.Drawing.Point(0, 533);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(860, 22);
            this.statusStrip1.TabIndex = 6;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(98, 17);
            this.lblTotalCount.Text = "Tổng số loại vé: 0";
            // 
            // FrmTicket
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 555);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lsvTicket);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.lblMode);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmTicket";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý loại vé";
            this.Load += new System.EventHandler(this.FrmTicket_Load);
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label lblTicketTypeID;
        private System.Windows.Forms.TextBox txtTicketTypeID;
        private System.Windows.Forms.Label lblEvent;
        private System.Windows.Forms.ComboBox cbxEvent;
        private System.Windows.Forms.Label lblTicketName;
        private System.Windows.Forms.TextBox txtTicketName;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.TextBox txtUnitPrice;
        private System.Windows.Forms.Label lblTotalQuantity;
        private System.Windows.Forms.TextBox txtTotalQuantity;
        private System.Windows.Forms.Label lblRemainingQuantity;
        private System.Windows.Forms.TextBox txtRemainingQuantity;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblFilterEvent;
        private System.Windows.Forms.ComboBox cbxFilterEvent;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ListView lsvTicket;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblTotalCount;
    }
}
