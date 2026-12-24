namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lop dung de hung du lieu JSON tra ve tu API kiem tra thanh toan.
    /// Ten cac thuoc tinh viet theo chuan camelCase de JavaScriptSerializer tu dong anh xa.
    /// Vi du JSON:
    /// {
    ///   "orderCode": "ORD0001",
    ///   "status": "SUCCESS",
    ///   "amount": 14500000,
    ///   "transactionId": "TXN001",
    ///   "message": "Payment successful"
    /// }
    /// </summary>
    public class PaymentApiResponse
    {
        public string orderCode { get; set; }
        public string status { get; set; }
        public decimal? amount { get; set; }
        public string transactionId { get; set; }
        public string message { get; set; }

        public PaymentApiResponse()
        {
            orderCode = "";
            status = "";
            transactionId = "";
            message = "";
        }
    }

    /// <summary>
    /// Lop ket qua tra ve cho Form sau khi PaymentService kiem tra API xong.
    /// </summary>
    public class PaymentCheckResult
    {
        public bool IsSuccess { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public string RawJson { get; set; }

        public PaymentCheckResult()
        {
            Status = "";
            Message = "";
            RawJson = "";
        }
    }
}
