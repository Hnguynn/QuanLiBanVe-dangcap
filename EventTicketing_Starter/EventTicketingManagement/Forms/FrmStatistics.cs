using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form Thống kê doanh thu và báo cáo (chỉ dành cho Admin).
    /// Sinh viên tự hoàn thiện code theo Chương 6.9 của tài liệu hướng dẫn thực hành.
    /// </summary>
    public partial class FrmStatistics : Form
    {
        // TODO: Khai báo currentUser và statisticsService.

        public FrmStatistics()
        {
            InitializeComponent();
        }

        public FrmStatistics(User user) : this()
        {
            // TODO: Lưu currentUser = user; khi thành viên phụ trách hoàn thiện FrmStatistics.
        }

        private void FrmStatistics_Load(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra quyền Admin (không phải Admin thì cảnh báo và đóng Form).
            // TODO 2: Tạo các cột cho lsvRevenueByEvent.
            // TODO 3: Gọi LoadStatistics() để tính toán và hiển thị 6 chỉ số tổng quan + bảng doanh thu từng sự kiện.
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Gọi LoadStatistics() để cập nhật số liệu mới nhất từ SQL Server.
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Gọi this.Close();
        }
    }
}
