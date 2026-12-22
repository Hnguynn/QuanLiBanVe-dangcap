namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lớp đại diện cho từng dòng Chi tiết đơn hàng.
    /// Ánh xạ với bảng dbo.OrderDetails trong SQL Server.
    /// </summary>
    public class OrderDetail
    {
        public int OrderDetailID { get; set; }
        public int OrderID { get; set; }
        public int TicketTypeID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }

        // Thuộc tính phụ dùng để hiển thị trên ListView giỏ hàng và chi tiết đơn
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
