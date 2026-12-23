using System;

namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lop dai dien cho mot Su kien (concert, hoi thao, le hoi...).
    /// Anh xa voi bang dbo.Events trong SQL Server.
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
        /// Ghi de ToString() de hien thi de doc khi dua object Event vao ComboBox.
        /// </summary>
        public override string ToString()
        {
            return EventName + " (" + StartDate.ToString("dd/MM/yyyy") + " - " + Status + ")";
        }
    }
}
