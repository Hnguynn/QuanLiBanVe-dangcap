namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lop dai dien cho mot Loai ve thuoc ve mot su kien.
    /// Anh xa voi bang dbo.TicketTypes trong SQL Server.
    /// </summary>
    public class TicketType
    {
        public int TicketTypeID { get; set; }
        public int EventID { get; set; }
        public string TicketName { get; set; }
        public decimal UnitPrice { get; set; }
        public int TotalQuantity { get; set; }
        public int RemainingQuantity { get; set; }

        // Thuoc tinh phu de hien thi ten su kien khi JOIN bang Events
        public string EventName { get; set; }
        public string EventStatus { get; set; }

        public TicketType()
        {
            TicketName = "";
            EventName = "";
            EventStatus = "";
        }

        public int SoldQuantity
        {
            get { return TotalQuantity - RemainingQuantity; }
        }

        public override string ToString()
        {
            return TicketName + " - " + UnitPrice.ToString("N0") + " đ (Còn: " + RemainingQuantity + ")";
        }
    }
}
