namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lớp dùng để hứng dữ liệu JSON trả về từ API kiểm tra thanh toán.
    /// Tên các thuộc tính viết theo chuẩn camelCase để JavaScriptSerializer tự động ánh xạ.
    /// Ví dụ JSON:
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
    /// Lớp kết quả trả về cho Form sau khi PaymentService kiểm tra API xong.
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
