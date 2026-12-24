using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form Thong ke doanh thu va bao cao (chi danh cho Admin).
    /// Su dung StatisticsService voi cac cau lenh SQL COUNT, SUM, GROUP BY.
    /// </summary>
    public partial class FrmStatistics : Form
    {
        private User currentUser;
        private StatisticsService statisticsService = new StatisticsService();

        public FrmStatistics()
        {
            InitializeComponent();
        }

        public FrmStatistics(User user) : this()
        {
            currentUser = user;
        }

        private void FrmStatistics_Load(object sender, EventArgs e)
        {
            if (currentUser == null || !currentUser.IsAdmin())
            {
                MessageBox.Show("Chỉ Admin mới được phép xem thống kê doanh thu.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            SetupListView();
            LoadStatistics();
        }

        private void SetupListView()
        {
            lsvRevenueByEvent.Columns.Clear();
            lsvRevenueByEvent.Columns.Add("ID", 45);
            lsvRevenueByEvent.Columns.Add("Tên sự kiện", 230);
            lsvRevenueByEvent.Columns.Add("Ngày tổ chức", 115);
            lsvRevenueByEvent.Columns.Add("Trạng thái", 95);
            lsvRevenueByEvent.Columns.Add("Vé đã bán", 85);
            lsvRevenueByEvent.Columns.Add("Vé còn lại", 85);
            lsvRevenueByEvent.Columns.Add("Doanh thu (VNĐ)", 130);
        }

        private void LoadStatistics()
        {
            try
            {
                int totalEvents = statisticsService.GetTotalEvents();
                int totalTicketsSold = statisticsService.GetTotalTicketsSold();
                int totalTicketsRemaining = statisticsService.GetTotalTicketsRemaining();
                int totalOrders = statisticsService.GetTotalOrders();
                decimal totalRevenue = statisticsService.GetTotalSuccessfulRevenue();
                decimal totalRefunded = statisticsService.GetTotalRefundedAmount();

                lblTotalEventsVal.Text = totalEvents.ToString("N0");
                lblTotalSoldVal.Text = totalTicketsSold.ToString("N0");
                lblTotalRemainingVal.Text = totalTicketsRemaining.ToString("N0");
                lblTotalOrdersVal.Text = totalOrders.ToString("N0");
                lblTotalRevenueVal.Text = totalRevenue.ToString("N0") + " đ";
                lblTotalRefundedVal.Text = totalRefunded.ToString("N0") + " đ";

                List<EventRevenueReport> list = statisticsService.GetRevenueByEvent();
                lsvRevenueByEvent.Items.Clear();

                foreach (EventRevenueReport r in list)
                {
                    ListViewItem item = new ListViewItem(r.EventID.ToString());
                    item.SubItems.Add(r.EventName);
                    item.SubItems.Add(r.StartDate.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(r.Status);
                    item.SubItems.Add(r.TicketsSold.ToString("N0"));
                    item.SubItems.Add(r.TicketsRemaining.ToString("N0"));
                    item.SubItems.Add(r.Revenue.ToString("N0"));
                    lsvRevenueByEvent.Items.Add(item);
                }

                lblUpdatedTime.Text = "Cập nhật lần cuối: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
