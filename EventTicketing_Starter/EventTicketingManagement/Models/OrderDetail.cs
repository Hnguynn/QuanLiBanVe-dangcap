namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lop dai dien cho tung dong Chi tiet don hang.
    /// Anh xa voi bang dbo.OrderDetails trong SQL Server.
    /// </summary>
    public class OrderDetail
    {
        public int OrderDetailID { get; set; }
        public int OrderID { get; set; }
        public int TicketTypeID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }

        // Thuoc tinh phu dung de hien thi tren ListView gio hang va chi tiet don
        public int EventID { get; set; }
        public string EventName { get; set; }
        public string TicketName { get; set; }

        public OrderDetail()
        {
            EventName = "";
            TicketName = "";
        }
    }
}
