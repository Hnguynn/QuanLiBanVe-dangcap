using System;

namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lop dai dien cho mot Giao dich thanh toan cua don hang.
    /// Anh xa voi bang dbo.Payments trong SQL Server.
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

        // Thuoc tinh phu dung khi JOIN bang Orders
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
