using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form Thong ke doanh thu va bao cao (chi danh cho Admin).
    /// Sinh vien tu hoan thien code theo Chuong 6.9 cua tai lieu huong dan thuc hanh.
    /// </summary>
    public partial class FrmStatistics : Form
    {
        // TODO: Khai bao currentUser va statisticsService.

        public FrmStatistics()
        {
            InitializeComponent();
        }

        public FrmStatistics(User user) : this()
        {
            // TODO: Luu currentUser = user; khi thanh vien phu trach hoan thien FrmStatistics.
        }

        private void FrmStatistics_Load(object sender, EventArgs e)
        {
            // TODO 1: Kiem tra quyen Admin (khong phai Admin thi canh bao va dong Form).
            // TODO 2: Tao cac cot cho lsvRevenueByEvent.
            // TODO 3: Goi LoadStatistics() de tinh toan va hien thi 6 chi so tong quan + bang doanh thu tung su kien.
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Goi LoadStatistics() de cap nhat so lieu moi nhat tu SQL Server.
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Goi this.Close();
        }
    }
}
