namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lớp đại diện cho một Loại vé thuộc về một sự kiện.
    /// Ánh xạ với bảng dbo.TicketTypes trong SQL Server.
    /// </summary>
    public class TicketType
    {
        public int TicketTypeID { get; set; }
        public int EventID { get; set; }
        public string TicketName { get; set; }
        public decimal UnitPrice { get; set; }
        public int TotalQuantity { get; set; }
        public int RemainingQuantity { get; set; }

        // Thuộc tính phụ để hiển thị tên sự kiện khi JOIN bảng Events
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
