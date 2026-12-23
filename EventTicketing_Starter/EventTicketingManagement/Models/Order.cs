using System;

namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lớp đại diện cho Đơn đặt vé (phần thông tin chung).
    /// Ánh xạ với bảng dbo.Orders trong SQL Server (đã hỗ trợ DiscountAmount cho luồng VNPay giảm 5%).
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

        // Thuộc tính phụ để hiển thị khi JOIN bảng Customers và Users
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
