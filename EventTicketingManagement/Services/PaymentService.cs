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
    /// Class xử lý thanh toán tiền mặt và kiểm tra thanh toán qua HTTP API (HttpClient + JSON).
    /// Hỗ trợ 2 chế độ:
    /// 1. Demo Mode: giả lập chuỗi JSON đúng định dạng để sinh viên kiểm thử.
    /// 2. Real API Mode: gửi HTTP GET tới địa chỉ API cấu hình trong App.config.
    /// </summary>
    public class PaymentService
    {
        // Dùng chung 1 HttpClient cho toàn chương trình (tránh tạo/hủy liên tục gây tốn cổng mạng)
        private static readonly HttpClient httpClient;

        static PaymentService()
        {
            // Bật hỗ trợ TLS 1.2 khi gọi HTTPS API trên .NET Framework 4.7.2
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            httpClient = new HttpClient();
        }

        // Các hàm đọc cấu hình từ App.config
        public string GetApiMode()
        {
            string mode = ConfigurationManager.AppSettings["PaymentApiMode"];
            return string.IsNullOrWhiteSpace(mode) ? "Demo" : mode.Trim();
        }

        public string GetApiBaseUrl()
        {
            string url = ConfigurationManager.AppSettings["PaymentApiBaseUrl"];
            return url == null ? "" : url.Trim().TrimEnd('/');
        }

        public string GetApiCheckEndpoint()
        {
            string endpoint = ConfigurationManager.AppSettings["PaymentApiCheckEndpoint"];
            if (string.IsNullOrWhiteSpace(endpoint))
            {
                return "/api/payments/check";
            }
            endpoint = endpoint.Trim();
            if (!endpoint.StartsWith("/"))
            {
                endpoint = "/" + endpoint;
            }
            return endpoint;
        }

        public string GetApiKey()
        {
            string key = ConfigurationManager.AppSettings["PaymentApiKey"];
            return key == null ? "" : key.Trim();
        }

        public int GetApiTimeoutSeconds()
        {
            string raw = ConfigurationManager.AppSettings["PaymentApiTimeoutSeconds"];
            int seconds;
            if (int.TryParse(raw, out seconds) && seconds > 0)
            {
                return seconds;
            }
            return 10;
        }

        private Payment MapRowToPayment(DataRow row)
        {
            Payment p = new Payment();
            p.PaymentID = Convert.ToInt32(row["PaymentID"]);
            p.OrderID = Convert.ToInt32(row["OrderID"]);
            p.PaymentMethod = row["PaymentMethod"].ToString();
            p.Amount = Convert.ToDecimal(row["Amount"]);
            p.PaymentDate = Convert.ToDateTime(row["PaymentDate"]);
            p.TransactionID = row["TransactionID"] == DBNull.Value ? "" : row["TransactionID"].ToString();
            p.PaymentStatus = row["PaymentStatus"].ToString();
            p.Note = row["Note"] == DBNull.Value ? "" : row["Note"].ToString();
            p.OrderCode = row["OrderCode"].ToString();
            return p;
        }

        /// <summary>
        /// Lấy lịch sử giao dịch thanh toán của 1 đơn hàng.
        /// </summary>
        public List<Payment> GetPaymentsByOrderId(int orderId)
        {
            List<Payment> list = new List<Payment>();
            string sql = @"SELECT p.PaymentID, p.OrderID, p.PaymentMethod, p.Amount,
                                  p.PaymentDate, p.TransactionID, p.PaymentStatus, p.Note,
                                  o.OrderCode
                           FROM dbo.Payments p
                           INNER JOIN dbo.Orders o ON p.OrderID = o.OrderID
                           WHERE p.OrderID = @OrderID
                           ORDER BY p.PaymentID DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@OrderID", orderId)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToPayment(row));
            }
            return list;
        }

        /// <summary>
        /// Lấy tất cả giao dịch thanh toán trong hệ thống.
        /// </summary>
        public List<Payment> GetAllPayments()
        {
            List<Payment> list = new List<Payment>();
            string sql = @"SELECT p.PaymentID, p.OrderID, p.PaymentMethod, p.Amount,
                                  p.PaymentDate, p.TransactionID, p.PaymentStatus, p.Note,
                                  o.OrderCode
                           FROM dbo.Payments p
                           INNER JOIN dbo.Orders o ON p.OrderID = o.OrderID
                           ORDER BY p.PaymentID DESC";

            DataTable table = DatabaseConnection.ExecuteQuery(sql);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToPayment(row));
            }
            return list;
        }

        /// <summary>
        /// PHƯƠNG THỨC 1: Admin xác nhận thanh toán tiền mặt.
        /// Thực hiện trong SQL Transaction:
        /// - Chỉ Admin mới được phép thực hiện.
        /// - Đơn hàng phải ở trạng thái Pending.
        /// - Tạo/cập nhật bản ghi Payments (Cash / Success) và chuyển Orders sang Confirmed.
        /// </summary>
        public bool ConfirmCashPayment(int orderId, User currentUser, out string message)
        {
            message = "";
            if (currentUser == null || !currentUser.IsAdmin())
            {
                message = "Chỉ tài khoản Admin mới có quyền xác nhận thanh toán tiền mặt.";
                return false;
            }
            if (orderId <= 0)
            {
                message = "Vui lòng chọn đơn hàng cần xác nhận thanh toán.";
                return false;
            }

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string orderCode = "";
                        string orderStatus = "";
                        decimal totalAmount = 0;

                        string sqlOrder = @"SELECT OrderCode, OrderStatus, TotalAmount
                                            FROM dbo.Orders WITH (UPDLOCK, ROWLOCK)
                                            WHERE OrderID = @OrderID";

                        using (SqlCommand cmdOrder = new SqlCommand(sqlOrder, conn, tran))
                        {
                            cmdOrder.Parameters.AddWithValue("@OrderID", orderId);
                            using (SqlDataReader reader = cmdOrder.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    message = "Không tìm thấy đơn hàng.";
                                    reader.Close();
                                    tran.Rollback();
                                    return false;
                                }
                                orderCode = reader["OrderCode"].ToString();
                                orderStatus = reader["OrderStatus"].ToString();
                                totalAmount = Convert.ToDecimal(reader["TotalAmount"]);
                            }
                        }

                        if (orderStatus == "Confirmed")
                        {
                            message = "Đơn hàng " + orderCode + " đã được xác nhận thanh toán trước đó.";
                            tran.Rollback();
                            return false;
                        }
                        if (orderStatus == "Cancelled")
                        {
                            message = "Đơn hàng " + orderCode + " đã bị hủy, không thể xác nhận thanh toán.";
                            tran.Rollback();
                            return false;
                        }

                        string txId = "CASH-" + orderCode;
                        string note = "Admin " + currentUser.Username + " đã xác nhận thu tiền mặt";

                        SavePaymentResultInTransaction(conn, tran, orderId, "Cash", totalAmount, txId, "Success", note);

                        string sqlConfirm = "UPDATE dbo.Orders SET OrderStatus = N'Confirmed' WHERE OrderID = @OrderID";
                        using (SqlCommand cmdConfirm = new SqlCommand(sqlConfirm, conn, tran))
                        {
                            cmdConfirm.Parameters.AddWithValue("@OrderID", orderId);
                            cmdConfirm.ExecuteNonQuery();
                        }

                        tran.Commit();
                        message = "Đã xác nhận thanh toán tiền mặt thành công cho đơn " + orderCode + ".";
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        message = "Lỗi khi xác nhận thanh toán tiền mặt: " + ex.Message;
                        return false;
                    }
                }
            }
        }

        /// <summary>
        /// PHƯƠNG THỨC 2: Kiểm tra thanh toán thông qua HTTP API (async/await để không làm treo giao diện WinForms).
        /// Tham số demoScenario (chỉ dùng khi useDemoMode = true):
        /// "SUCCESS", "FAILED", "PENDING", "AMOUNT_MISMATCH", "INVALID_JSON"
        /// </summary>
        public async Task<PaymentCheckResult> CheckAndProcessApiPaymentAsync(int orderId, bool useDemoMode, string demoScenario)
        {
            PaymentCheckResult result = new PaymentCheckResult();

            OrderService orderService = new OrderService();
            Order order = orderService.GetOrderById(orderId);
            if (order == null)
            {
                result.IsSuccess = false;
                result.Status = "ERROR";
                result.Message = "Không tìm thấy đơn hàng trong cơ sở dữ liệu.";
                return result;
            }

            if (order.OrderStatus == "Cancelled")
            {
                result.IsSuccess = false;
                result.Status = "CANCELLED";
                result.Message = "Đơn hàng " + order.OrderCode + " đã bị hủy, không thể kiểm tra thanh toán.";
                return result;
            }
            if (order.OrderStatus == "Confirmed")
            {
                result.IsSuccess = false;
                result.Status = "ALREADY_CONFIRMED";
                result.Message = "Đơn hàng " + order.OrderCode + " đã được thanh toán và xác nhận trước đó.";
                return result;
            }

            // Bước 1: Lấy chuỗi JSON từ Demo Mode hoặc Real API Mode
            string rawJson = "";
            if (useDemoMode)
            {
                rawJson = BuildDemoJsonResponse(order, demoScenario);
            }
            else
            {
                string fetchError;
                rawJson = await CallRealApiGetAsync(order.OrderCode);
                if (rawJson != null && rawJson.StartsWith("__ERROR__:"))
                {
                    fetchError = rawJson.Substring("__ERROR__:".Length);
                    result.IsSuccess = false;
                    result.Status = "CONNECTION_ERROR";
                    result.Message = fetchError;
                    result.RawJson = "";
                    return result;
                }
            }

            result.RawJson = rawJson;

            // Bước 2: Chuyển đổi (Deserialize) chuỗi JSON thành đối tượng PaymentApiResponse
            PaymentApiResponse apiData = DeserializePaymentJson(rawJson);
            if (apiData == null || string.IsNullOrWhiteSpace(apiData.status))
            {
                result.IsSuccess = false;
                result.Status = "INVALID_JSON";
                result.Message = "Dữ liệu JSON từ API không hợp lệ hoặc thiếu trường bắt buộc. Không cập nhật trạng thái đơn hàng.";
                return result;
            }

            // Bước 3: Kiểm tra mã đơn hàng phải khớp tuyệt đối
            if (string.IsNullOrWhiteSpace(apiData.orderCode) ||
                !string.Equals(apiData.orderCode.Trim(), order.OrderCode, StringComparison.OrdinalIgnoreCase))
            {
                result.IsSuccess = false;
                result.Status = "ORDER_MISMATCH";
                result.Message = "Mã đơn hàng từ API (" + apiData.orderCode + ") không khớp với đơn hàng hiện tại ("
                    + order.OrderCode + "). Không xác nhận thanh toán.";
                return result;
            }

            string normalizedStatus = apiData.status.Trim().ToUpperInvariant();

            // Bước 4: Xử lý theo từng trạng thái API trả về
            if (normalizedStatus == "SUCCESS")
            {
                // Kiểm tra số tiền phải khớp với TotalAmount trong Database
                if (!apiData.amount.HasValue || apiData.amount.Value != order.TotalAmount)
                {
                    string receivedAmount = apiData.amount.HasValue ? apiData.amount.Value.ToString("N0") : "null";
                    result.IsSuccess = false;
                    result.Status = "AMOUNT_MISMATCH";
                    result.Message = "Số tiền từ API (" + receivedAmount + " đ) không khớp với tổng tiền đơn hàng ("
                        + order.TotalAmount.ToString("N0") + " đ). Không xác nhận thanh toán.";
                    return result;
                }

                string txId = string.IsNullOrWhiteSpace(apiData.transactionId)
                    ? "API-" + order.OrderCode
                    : apiData.transactionId.Trim();
                string note = useDemoMode
                    ? "Thanh toán API (Demo Mode) thành công: " + apiData.message
                    : "Thanh toán API (Real Mode) thành công: " + apiData.message;

                string dbError;
                bool updated = UpdateOrderPaymentFromApi(order.OrderID, "Success", order.TotalAmount, txId, note, true, out dbError);
                if (!updated)
                {
                    result.IsSuccess = false;
                    result.Status = "DB_ERROR";
                    result.Message = dbError;
                    return result;
                }

                result.IsSuccess = true;
                result.Status = "SUCCESS";
                result.Message = "Thanh toán API hợp lệ! Đơn hàng " + order.OrderCode + " đã chuyển sang 'Confirmed'.";
                return result;
            }
            else if (normalizedStatus == "FAILED")
            {
                string note = useDemoMode
                    ? "Thanh toán API (Demo Mode) thất bại: " + apiData.message
                    : "Thanh toán API (Real Mode) thất bại: " + apiData.message;
                string dbError;
                UpdateOrderPaymentFromApi(order.OrderID, "Failed", order.TotalAmount, apiData.transactionId, note, false, out dbError);

                result.IsSuccess = false;
                result.Status = "FAILED";
                result.Message = "API báo thanh toán thất bại (" + apiData.message + "). Trạng thái thanh toán đã cập nhật 'Failed', đơn hàng vẫn giữ 'Pending'.";
                return result;
            }
            else if (normalizedStatus == "PENDING")
            {
                string note = useDemoMode
                    ? "API (Demo Mode): đang chờ thanh toán"
                    : "API (Real Mode): đang chờ thanh toán";
                string dbError;
                UpdateOrderPaymentFromApi(order.OrderID, "Pending", order.TotalAmount, apiData.transactionId, note, false, out dbError);

                result.IsSuccess = false;
                result.Status = "PENDING";
                result.Message = "API báo đơn hàng vẫn đang chờ thanh toán (PENDING). Vui lòng thử kiểm tra lại sau.";
                return result;
            }
            else
            {
                result.IsSuccess = false;
                result.Status = "UNKNOWN_STATUS";
                result.Message = "API trả về trạng thái không xác định: '" + apiData.status + "'. Không cập nhật đơn hàng.";
                return result;
            }
        }

        // Sinh chuỗi JSON giả lập đúng định dạng tài liệu để kiểm thử Demo Mode
        private string BuildDemoJsonResponse(Order order, string scenario)
        {
            string mode = string.IsNullOrWhiteSpace(scenario) ? "PENDING" : scenario.Trim().ToUpperInvariant();
            if (mode == "INVALID_JSON")
            {
                return "{ du_lieu_json_bi_loi !!! ";
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            PaymentApiResponse fake = new PaymentApiResponse();
            fake.orderCode = order.OrderCode;

            if (mode == "SUCCESS")
            {
                fake.status = "SUCCESS";
                fake.amount = order.TotalAmount;
                fake.transactionId = "TXN-DEMO-" + order.OrderCode;
                fake.message = "Payment successful (Demo Mode)";
            }
            else if (mode == "FAILED")
            {
                fake.status = "FAILED";
                fake.amount = order.TotalAmount;
                fake.transactionId = "TXN-FAIL-" + order.OrderCode;
                fake.message = "Payment failed (Demo Mode)";
            }
            else if (mode == "AMOUNT_MISMATCH")
            {
                fake.status = "SUCCESS";
                fake.amount = Math.Max(0, order.TotalAmount - 100000);
                fake.transactionId = "TXN-BAD-" + order.OrderCode;
                fake.message = "Amount mismatch test (Demo Mode)";
            }
            else if (mode == "ORDER_MISMATCH")
            {
                fake.orderCode = "ORD9999";
                fake.status = "SUCCESS";
                fake.amount = order.TotalAmount;
                fake.transactionId = "TXN-WRONG-" + order.OrderCode;
                fake.message = "Order code mismatch test (Demo Mode)";
            }
            else
            {
                fake.status = "PENDING";
                fake.amount = order.TotalAmount;
                fake.transactionId = "";
                fake.message = "Waiting for customer payment (Demo Mode)";
            }

            return serializer.Serialize(fake);
        }

        // Gửi HTTP GET Request thực tế đến địa chỉ API cấu hình trong App.config
        private async Task<string> CallRealApiGetAsync(string orderCode)
        {
            string baseUrl = GetApiBaseUrl();
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                return "__ERROR__:Chưa cấu hình PaymentApiBaseUrl trong file App.config.";
            }

            string endpoint = GetApiCheckEndpoint();
            string fullUrl = baseUrl + endpoint + "?orderCode=" + Uri.EscapeDataString(orderCode);
            string apiKey = GetApiKey();
            int timeoutSeconds = GetApiTimeoutSeconds();

            try
            {
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, fullUrl))
                {
                    if (!string.IsNullOrWhiteSpace(apiKey) && apiKey != "YOUR_API_KEY_HERE")
                    {
                        request.Headers.Add("X-API-Key", apiKey);
                    }

                    using (System.Threading.CancellationTokenSource cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds)))
                    {
                        using (HttpResponseMessage response = await httpClient.SendAsync(request, cts.Token))
                        {
                            if (!response.IsSuccessStatusCode)
                            {
                                return "__ERROR__:API trả về mã lỗi HTTP " + (int)response.StatusCode + " (" + response.ReasonPhrase + ").";
                            }

                            string body = await response.Content.ReadAsStringAsync();
                            return body;
                        }
                    }
                }
            }
            catch (TaskCanceledException)
            {
                return "__ERROR__:API không phản hồi (hết thời gian chờ " + timeoutSeconds + " giây - Timeout).";
            }
            catch (HttpRequestException ex)
            {
                return "__ERROR__:Không thể kết nối tới máy chủ API (" + fullUrl + "). Chi tiết: " + ex.Message;
            }
            catch (Exception ex)
            {
                return "__ERROR__:Lỗi không xác định khi gọi API: " + ex.Message;
            }
        }

        // Chuyển chuỗi JSON thành đối tượng C# bằng JavaScriptSerializer (có sẵn trong System.Web.Extensions)
        public PaymentApiResponse DeserializePaymentJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                return serializer.Deserialize<PaymentApiResponse>(json);
            }
            catch
            {
                return null;
            }
        }

        // Cập nhật kết quả thanh toán API và trạng thái đơn hàng trong 1 SQL Transaction
        private bool UpdateOrderPaymentFromApi(int orderId, string paymentStatus, decimal amount, string transactionId, string note, bool confirmOrder, out string errorMessage)
        {
            errorMessage = "";
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        SavePaymentResultInTransaction(conn, tran, orderId, "API", amount, transactionId, paymentStatus, note);

                        if (confirmOrder)
                        {
                            string sqlConfirm = @"UPDATE dbo.Orders
                                                  SET OrderStatus = N'Confirmed'
                                                  WHERE OrderID = @OrderID AND OrderStatus = N'Pending'";
                            using (SqlCommand cmdConfirm = new SqlCommand(sqlConfirm, conn, tran))
                            {
                                cmdConfirm.Parameters.AddWithValue("@OrderID", orderId);
                                int affected = cmdConfirm.ExecuteNonQuery();
                                if (affected != 1)
                                {
                                    errorMessage = "Không thể xác nhận đơn hàng (có thể trạng thái đơn đã thay đổi).";
                                    tran.Rollback();
                                    return false;
                                }
                            }
                        }

                        tran.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        errorMessage = "Lỗi khi cập nhật kết quả thanh toán vào SQL Server: " + ex.Message;
                        return false;
                    }
                }
            }
        }

        // Nếu đơn hàng đang có sẵn 1 bản ghi Payment ở trạng thái Pending thì cập nhật bản ghi đó; nếu không thì thêm mới
        private void SavePaymentResultInTransaction(SqlConnection conn, SqlTransaction tran, int orderId, string method, decimal amount, string transactionId, string status, string note)
        {
            int existingPendingPaymentId = 0;
            string sqlFind = @"SELECT TOP 1 PaymentID
                               FROM dbo.Payments
                               WHERE OrderID = @OrderID AND PaymentStatus = N'Pending'
                               ORDER BY PaymentID DESC";

            using (SqlCommand cmdFind = new SqlCommand(sqlFind, conn, tran))
            {
                cmdFind.Parameters.AddWithValue("@OrderID", orderId);
                object val = cmdFind.ExecuteScalar();
                if (val != null && val != DBNull.Value)
                {
                    existingPendingPaymentId = Convert.ToInt32(val);
                }
            }

            if (existingPendingPaymentId > 0)
            {
                string sqlUpdate = @"UPDATE dbo.Payments
                                     SET PaymentMethod = @PaymentMethod,
                                         Amount = @Amount,
                                         PaymentDate = GETDATE(),
                                         TransactionID = @TransactionID,
                                         PaymentStatus = @PaymentStatus,
                                         Note = @Note
                                     WHERE PaymentID = @PaymentID";

                using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn, tran))
                {
                    cmdUpdate.Parameters.AddWithValue("@PaymentMethod", method);
                    cmdUpdate.Parameters.AddWithValue("@Amount", amount);
                    cmdUpdate.Parameters.AddWithValue("@TransactionID", string.IsNullOrWhiteSpace(transactionId) ? (object)DBNull.Value : transactionId);
                    cmdUpdate.Parameters.AddWithValue("@PaymentStatus", status);
                    cmdUpdate.Parameters.AddWithValue("@Note", note == null ? "" : note);
                    cmdUpdate.Parameters.AddWithValue("@PaymentID", existingPendingPaymentId);
                    cmdUpdate.ExecuteNonQuery();
                }
            }
            else
            {
                string sqlInsert = @"INSERT INTO dbo.Payments (OrderID, PaymentMethod, Amount, PaymentDate, TransactionID, PaymentStatus, Note)
                                     VALUES (@OrderID, @PaymentMethod, @Amount, GETDATE(), @TransactionID, @PaymentStatus, @Note)";

                using (SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn, tran))
                {
                    cmdInsert.Parameters.AddWithValue("@OrderID", orderId);
                    cmdInsert.Parameters.AddWithValue("@PaymentMethod", method);
                    cmdInsert.Parameters.AddWithValue("@Amount", amount);
                    cmdInsert.Parameters.AddWithValue("@TransactionID", string.IsNullOrWhiteSpace(transactionId) ? (object)DBNull.Value : transactionId);
                    cmdInsert.Parameters.AddWithValue("@PaymentStatus", status);
                    cmdInsert.Parameters.AddWithValue("@Note", note == null ? "" : note);
                    cmdInsert.ExecuteNonQuery();
                }
            }
        }
    }
}
