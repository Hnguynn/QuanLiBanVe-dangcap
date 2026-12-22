using System;

namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lớp chứa dữ liệu thống kê doanh thu theo từng sự kiện.
    /// Dùng cho Form FrmStatistics.
    /// </summary>
    public class EventRevenueReport
    {
        public int EventID { get; set; }
        public string EventName { get; set; }
        public DateTime StartDate { get; set; }
        public string Status { get; set; }
        public int TicketsSold { get; set; }
        public int TicketsRemaining { get; set; }
        public decimal Revenue { get; set; }

        public EventRevenueReport()
        {
            EventName = "";
            Status = "";
        }
    }
}
