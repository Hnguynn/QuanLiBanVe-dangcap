using System;

namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lớp đại diện cho một Sự kiện (concert, hội thảo, lễ hội...).
    /// Ánh xạ với bảng dbo.Events trong SQL Server.
    /// </summary>
    public class Event
    {
        public int EventID { get; set; }
        public string EventName { get; set; }
        public string Location { get; set; }
        public DateTime StartDate { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public Event()
        {
            EventName = "";
            Location = "";
            StartDate = DateTime.Now;
            Description = "";
            Status = "Upcoming";
        }

        /// <summary>
        /// Ghi đè ToString() để hiển thị dễ đọc khi đưa object Event vào ComboBox.
        /// </summary>
        public override string ToString()
        {
            return EventName + " (" + StartDate.ToString("dd/MM/yyyy") + " - " + Status + ")";
        }
    }
}
