using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    /// <summary>
    /// Service xử lý thanh toán tiền mặt và kiểm tra thanh toán qua HTTP GET API.
    /// Sinh viên tự hoàn thiện theo Chương 8 của tài liệu hướng dẫn thực hành.
    /// </summary>
    public class PaymentService
    {
        // TODO 1: Khai báo static readonly HttpClient httpClient và static constructor bật TLS 1.2.

        // TODO 2: Viết các hàm đọc cấu hình từ App.config:
        //         GetApiMode(), GetApiBaseUrl(), GetApiCheckEndpoint(), GetApiKey(), GetApiTimeoutSeconds().

        // TODO 3: Viết hàm phụ MapRowToPayment(DataRow row).
        // TODO 4: Viết GetPaymentsByOrderId(int orderId) và GetAllPayments().

        // TODO 5: Viết ConfirmCashPayment(int orderId, User currentUser, out string message)
        //         (chỉ Admin mới được xác nhận; dùng SqlTransaction cập nhật Payment Success & Order Confirmed).

        // TODO 6: Viết async Task<PaymentCheckResult> CheckAndProcessApiPaymentAsync(int orderId, bool useDemoMode, string demoScenario)
        //         - Demo Mode: sinh JSON giả lập (SUCCESS, PENDING, FAILED, AMOUNT_MISMATCH, ORDER_MISMATCH, INVALID_JSON).
        //         - Real API Mode: gửi HTTP GET tới BaseUrl + Endpoint + ?orderCode=...
        //         - Deserialize JSON bằng JavaScriptSerializer thành PaymentApiResponse.
        //         - Kiểm tra chặt orderCode, amount, status. Không bao giờ coi lỗi API là thành công.

        // TODO 7: Viết các hàm phụ BuildDemoJsonResponse(), CallRealApiGetAsync(),
        //         DeserializePaymentJson(), UpdateOrderPaymentFromApi(), SavePaymentResultInTransaction().
    }
}
