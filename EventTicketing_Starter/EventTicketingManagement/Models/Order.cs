using System;

namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lop dai dien cho Don dat ve (phan thong tin chung).
    /// Anh xa voi bang dbo.Orders trong SQL Server (da ho tro DiscountAmount cho luong VNPay giam 5%).
    /// </summary>
    public class Order
    {
        public int OrderID { get; set; }
        public string OrderCode { get; set; }
        public int CustomerID { get; set; }
        public int? CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public string OrderStatus { get; set; }

        // Thuoc tinh phu de hien thi khi JOIN bang Customers va Users
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CreatedByName { get; set; }

        public Order()
        {
            OrderCode = "";
            CreatedDate = DateTime.Now;
            DiscountAmount = 0;
            OrderStatus = "Pending";
            CustomerName = "";
            CustomerPhone = "";
            CreatedByName = "";
        }

        public override string ToString()
        {
            return OrderCode + " - " + CustomerName + " (" + TotalAmount.ToString("N0") + " đ)";
        }
    }
}
