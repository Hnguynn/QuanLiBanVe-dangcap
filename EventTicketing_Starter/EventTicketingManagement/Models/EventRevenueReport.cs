using System;

namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lop chua du lieu thong ke doanh thu theo tung su kien.
    /// Dung cho Form FrmStatistics.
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
