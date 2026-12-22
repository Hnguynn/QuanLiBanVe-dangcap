using System;

namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lớp đại diện cho một Giao dịch thanh toán của đơn hàng.
    /// Ánh xạ với bảng dbo.Payments trong SQL Server.
    /// </summary>
    public class Payment
    {
        public int PaymentID { get; set; }
        public int OrderID { get; set; }
        public string PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string TransactionID { get; set; }
        public string PaymentStatus { get; set; }
        public string Note { get; set; }

        // Thuộc tính phụ dùng khi JOIN bảng Orders
        public string OrderCode { get; set; }

        public Payment()
        {
            PaymentMethod = "API";
            PaymentDate = DateTime.Now;
            TransactionID = "";
            PaymentStatus = "Pending";
            Note = "";
            OrderCode = "";
        }
    }
}
