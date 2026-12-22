using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    /// <summary>
    /// Class xử lý nghiệp vụ Đặt vé, Tạo đơn hàng (dùng SQL Transaction) và Hủy đơn (hoàn vé an toàn).
    /// </summary>
    public class OrderService
    {
        private Order MapRowToOrder(DataRow row)
        {
            Order o = new Order();
            o.OrderID = Convert.ToInt32(row["OrderID"]);
            o.OrderCode = row["OrderCode"].ToString();
            o.CustomerID = Convert.ToInt32(row["CustomerID"]);
            o.CreatedByUserID = row["CreatedByUserID"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["CreatedByUserID"]);
            o.CreatedDate = Convert.ToDateTime(row["CreatedDate"]);
            o.TotalAmount = Convert.ToDecimal(row["TotalAmount"]);
            o.OrderStatus = row["OrderStatus"].ToString();
            o.CustomerName = row["CustomerName"].ToString();
            o.CustomerPhone = row["CustomerPhone"].ToString();
            o.CreatedByName = row["CreatedByName"] == DBNull.Value ? "" : row["CreatedByName"].ToString();
            return o;
        }

        private OrderDetail MapRowToOrderDetail(DataRow row)
        {
            OrderDetail d = new OrderDetail();
            d.OrderDetailID = Convert.ToInt32(row["OrderDetailID"]);
            d.OrderID = Convert.ToInt32(row["OrderID"]);
            d.TicketTypeID = Convert.ToInt32(row["TicketTypeID"]);
            d.Quantity = Convert.ToInt32(row["Quantity"]);
            d.UnitPrice = Convert.ToDecimal(row["UnitPrice"]);
            d.SubTotal = Convert.ToDecimal(row["SubTotal"]);
            d.EventID = Convert.ToInt32(row["EventID"]);
            d.EventName = row["EventName"].ToString();
            d.TicketName = row["TicketName"].ToString();
            return d;
        }

        /// <summary>
        /// Sinh mã đơn hàng tự động tăng theo dạng ORD0001, ORD0002...
        /// </summary>
        private string GenerateOrderCode(SqlConnection conn, SqlTransaction tran)
        {
            string sql = "SELECT ISNULL(MAX(OrderID), 0) + 1 FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK)";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                int nextNumber = Convert.ToInt32(cmd.ExecuteScalar());
                return "ORD" + nextNumber.ToString("0000");
            }
        }

        /// <summary>
        /// Lấy tất cả đơn hàng kèm tên khách hàng và nhân viên tạo.
        /// </summary>
        public List<Order> GetAllOrders()
        {
            List<Order> list = new List<Order>();
            string sql = @"SELECT o.OrderID, o.OrderCode, o.CustomerID, o.CreatedByUserID,
                                  o.CreatedDate, o.TotalAmount, o.OrderStatus,
                                  c.FullName AS CustomerName, c.Phone AS CustomerPhone,
                                  u.FullName AS CreatedByName
                           FROM dbo.Orders o
                           INNER JOIN dbo.Customers c ON o.CustomerID = c.CustomerID
                           LEFT JOIN dbo.Users u ON o.CreatedByUserID = u.UserID
                           ORDER BY o.OrderID DESC";

            DataTable table = DatabaseConnection.ExecuteQuery(sql);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToOrder(row));
            }
            return list;
        }

        /// <summary>
        /// Tìm kiếm đơn hàng theo mã đơn, tên/SĐT khách hàng và trạng thái đơn.
        /// </summary>
        public List<Order> SearchOrders(string keyword, string statusFilter)
        {
            List<Order> list = new List<Order>();
            string kw = keyword == null ? "" : keyword.Trim();
            string st = statusFilter == null ? "" : statusFilter.Trim();

            string sql = @"SELECT o.OrderID, o.OrderCode, o.CustomerID, o.CreatedByUserID,
                                  o.CreatedDate, o.TotalAmount, o.OrderStatus,
                                  c.FullName AS CustomerName, c.Phone AS CustomerPhone,
                                  u.FullName AS CreatedByName
                           FROM dbo.Orders o
                           INNER JOIN dbo.Customers c ON o.CustomerID = c.CustomerID
                           LEFT JOIN dbo.Users u ON o.CreatedByUserID = u.UserID
                           WHERE (@Keyword = N'' OR o.OrderCode LIKE @LikeKeyword OR c.FullName LIKE @LikeKeyword OR c.Phone LIKE @LikeKeyword)
                             AND (@Status = N'' OR @Status = N'All' OR o.OrderStatus = @Status)
                           ORDER BY o.OrderID DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Keyword", kw),
                new SqlParameter("@LikeKeyword", "%" + kw + "%"),
                new SqlParameter("@Status", st)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToOrder(row));
            }
            return list;
        }

        /// <summary>
        /// Lấy thông tin một đơn hàng theo OrderID.
        /// </summary>
        public Order GetOrderById(int orderId)
        {
            string sql = @"SELECT o.OrderID, o.OrderCode, o.CustomerID, o.CreatedByUserID,
                                  o.CreatedDate, o.TotalAmount, o.OrderStatus,
                                  c.FullName AS CustomerName, c.Phone AS CustomerPhone,
                                  u.FullName AS CreatedByName
                           FROM dbo.Orders o
                           INNER JOIN dbo.Customers c ON o.CustomerID = c.CustomerID
                           LEFT JOIN dbo.Users u ON o.CreatedByUserID = u.UserID
                           WHERE o.OrderID = @OrderID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@OrderID", orderId)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            if (table.Rows.Count == 0)
            {
                return null;
            }
            return MapRowToOrder(table.Rows[0]);
        }

        /// <summary>
        /// Lấy thông tin một đơn hàng theo mã OrderCode (ví dụ: ORD0001).
        /// </summary>
        public Order GetOrderByCode(string orderCode)
        {
            string sql = @"SELECT o.OrderID, o.OrderCode, o.CustomerID, o.CreatedByUserID,
                                  o.CreatedDate, o.TotalAmount, o.OrderStatus,
                                  c.FullName AS CustomerName, c.Phone AS CustomerPhone,
                                  u.FullName AS CreatedByName
                           FROM dbo.Orders o
                           INNER JOIN dbo.Customers c ON o.CustomerID = c.CustomerID
                           LEFT JOIN dbo.Users u ON o.CreatedByUserID = u.UserID
                           WHERE o.OrderCode = @OrderCode";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@OrderCode", orderCode == null ? "" : orderCode.Trim())
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            if (table.Rows.Count == 0)
            {
                return null;
            }
            return MapRowToOrder(table.Rows[0]);
        }

        /// <summary>
        /// Lấy danh sách chi tiết vé của một đơn hàng.
        /// </summary>
        public List<OrderDetail> GetOrderDetails(int orderId)
        {
            List<OrderDetail> list = new List<OrderDetail>();
            string sql = @"SELECT od.OrderDetailID, od.OrderID, od.TicketTypeID,
                                  od.Quantity, od.UnitPrice, od.SubTotal,
                                  e.EventID, e.EventName, tt.TicketName
                           FROM dbo.OrderDetails od
                           INNER JOIN dbo.TicketTypes tt ON od.TicketTypeID = tt.TicketTypeID
                           INNER JOIN dbo.Events e ON tt.EventID = e.EventID
                           WHERE od.OrderID = @OrderID
                           ORDER BY od.OrderDetailID ASC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@OrderID", orderId)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToOrderDetail(row));
            }
            return list;
        }

        /// <summary>
        /// Tạo đơn hàng mới trong 1 SQL Transaction:
        /// 1. Đọc giá vé và tồn kho TRỰC TIẾP TỪ DATABASE (không tin giá gửi từ giao diện).
        /// 2. Kiểm tra sự kiện chưa bị hủy / chưa kết thúc và số vé còn đủ.
        /// 3. Trừ số vé còn lại (RemainingQuantity).
        /// 4. Tạo bản ghi Orders (trạng thái Pending).
        /// 5. Tạo các bản ghi OrderDetails.
        /// 6. Tạo bản ghi Payments ban đầu (trạng thái Pending).
        /// Nếu bất kỳ bước nào lỗi -> Rollback toàn bộ để dữ liệu không bị sai lệch.
        /// </summary>
        public bool CreateOrder(int customerId, int? createdByUserId, List<OrderDetail> cartItems, out Order createdOrder, out string errorMessage)
        {
            createdOrder = null;
            errorMessage = "";

            if (customerId <= 0)
            {
                errorMessage = "Vui lòng chọn khách hàng.";
                return false;
            }
            if (cartItems == null || cartItems.Count == 0)
            {
                errorMessage = "Giỏ vé đang trống. Vui lòng thêm ít nhất 1 loại vé.";
                return false;
            }

            // Gộp các dòng trùng cùng TicketTypeID để kiểm tra tồn kho chính xác
            List<OrderDetail> mergedItems = new List<OrderDetail>();
            foreach (OrderDetail item in cartItems)
            {
                if (item.Quantity <= 0)
                {
                    errorMessage = "Số lượng vé phải lớn hơn 0.";
                    return false;
                }

                OrderDetail existing = null;
                foreach (OrderDetail m in mergedItems)
                {
                    if (m.TicketTypeID == item.TicketTypeID)
                    {
                        existing = m;
                        break;
                    }
                }

                if (existing != null)
                {
                    existing.Quantity += item.Quantity;
                }
                else
                {
                    OrderDetail copy = new OrderDetail();
                    copy.TicketTypeID = item.TicketTypeID;
                    copy.Quantity = item.Quantity;
                    mergedItems.Add(copy);
                }
            }

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        decimal totalAmount = 0;

                        // Bước 1 & 2: Đọc lại thông tin giá vé, tồn kho và trạng thái sự kiện từ Database
                        foreach (OrderDetail item in mergedItems)
                        {
                            string sqlCheck = @"SELECT tt.TicketName, tt.UnitPrice, tt.RemainingQuantity,
                                                       e.EventName, e.Status AS EventStatus
                                                FROM dbo.TicketTypes tt WITH (UPDLOCK, ROWLOCK)
                                                INNER JOIN dbo.Events e ON tt.EventID = e.EventID
                                                WHERE tt.TicketTypeID = @TicketTypeID";

                            using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn, tran))
                            {
                                cmdCheck.Parameters.AddWithValue("@TicketTypeID", item.TicketTypeID);
                                using (SqlDataReader reader = cmdCheck.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        errorMessage = "Không tìm thấy loại vé (ID = " + item.TicketTypeID + ").";
                                        tran.Rollback();
                                        return false;
                                    }

                                    string ticketName = reader["TicketName"].ToString();
                                    string eventName = reader["EventName"].ToString();
                                    string eventStatus = reader["EventStatus"].ToString();
                                    decimal dbUnitPrice = Convert.ToDecimal(reader["UnitPrice"]);
                                    int remaining = Convert.ToInt32(reader["RemainingQuantity"]);

                                    if (eventStatus == "Completed" || eventStatus == "Cancelled")
                                    {
                                        errorMessage = "Sự kiện '" + eventName + "' đã " + eventStatus + ", không được phép bán vé.";
                                        reader.Close();
                                        tran.Rollback();
                                        return false;
                                    }

                                    if (item.Quantity > remaining)
                                    {
                                        errorMessage = "Loại vé '" + ticketName + "' của sự kiện '" + eventName
                                            + "' chỉ còn " + remaining + " vé, không đủ số lượng " + item.Quantity + ".";
                                        reader.Close();
                                        tran.Rollback();
                                        return false;
                                    }

                                    // Gán giá lấy từ DATABASE (không dùng giá do giao diện truyền lên)
                                    item.UnitPrice = dbUnitPrice;
                                    item.SubTotal = dbUnitPrice * item.Quantity;
                                    item.TicketName = ticketName;
                                    item.EventName = eventName;
                                    totalAmount += item.SubTotal;
                                }
                            }
                        }

                        // Kiểm tra khách hàng tồn tại
                        using (SqlCommand cmdCust = new SqlCommand("SELECT COUNT(*) FROM dbo.Customers WHERE CustomerID = @CustomerID", conn, tran))
                        {
                            cmdCust.Parameters.AddWithValue("@CustomerID", customerId);
                            int exists = Convert.ToInt32(cmdCust.ExecuteScalar());
                            if (exists == 0)
                            {
                                errorMessage = "Không tìm thấy khách hàng trong cơ sở dữ liệu.";
                                tran.Rollback();
                                return false;
                            }
                        }

                        // Bước 3: Tạo mã đơn và thêm bản ghi vào bảng Orders
                        string orderCode = GenerateOrderCode(conn, tran);
                        string sqlInsertOrder = @"INSERT INTO dbo.Orders (OrderCode, CustomerID, CreatedByUserID, CreatedDate, TotalAmount, OrderStatus)
                                                  VALUES (@OrderCode, @CustomerID, @CreatedByUserID, GETDATE(), @TotalAmount, N'Pending');
                                                  SELECT SCOPE_IDENTITY();";

                        int newOrderId;
                        using (SqlCommand cmdOrder = new SqlCommand(sqlInsertOrder, conn, tran))
                        {
                            cmdOrder.Parameters.AddWithValue("@OrderCode", orderCode);
                            cmdOrder.Parameters.AddWithValue("@CustomerID", customerId);
                            cmdOrder.Parameters.AddWithValue("@CreatedByUserID", createdByUserId.HasValue ? (object)createdByUserId.Value : DBNull.Value);
                            cmdOrder.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            newOrderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                        }

                        // Bước 4 & 5: Trừ số vé còn lại và thêm từng dòng OrderDetails
                        foreach (OrderDetail item in mergedItems)
                        {
                            string sqlDeduct = @"UPDATE dbo.TicketTypes
                                                 SET RemainingQuantity = RemainingQuantity - @Quantity
                                                 WHERE TicketTypeID = @TicketTypeID AND RemainingQuantity >= @Quantity";

                            using (SqlCommand cmdDeduct = new SqlCommand(sqlDeduct, conn, tran))
                            {
                                cmdDeduct.Parameters.AddWithValue("@Quantity", item.Quantity);
                                cmdDeduct.Parameters.AddWithValue("@TicketTypeID", item.TicketTypeID);
                                int affected = cmdDeduct.ExecuteNonQuery();
                                if (affected == 0)
                                {
                                    errorMessage = "Số lượng vé còn lại không đủ để trừ kho cho '" + item.TicketName + "'.";
                                    tran.Rollback();
                                    return false;
                                }
                            }

                            string sqlDetail = @"INSERT INTO dbo.OrderDetails (OrderID, TicketTypeID, Quantity, UnitPrice, SubTotal)
                                                 VALUES (@OrderID, @TicketTypeID, @Quantity, @UnitPrice, @SubTotal)";

                            using (SqlCommand cmdDetail = new SqlCommand(sqlDetail, conn, tran))
                            {
                                cmdDetail.Parameters.AddWithValue("@OrderID", newOrderId);
                                cmdDetail.Parameters.AddWithValue("@TicketTypeID", item.TicketTypeID);
                                cmdDetail.Parameters.AddWithValue("@Quantity", item.Quantity);
                                cmdDetail.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                                cmdDetail.Parameters.AddWithValue("@SubTotal", item.SubTotal);
                                cmdDetail.ExecuteNonQuery();
                            }
                        }

                        // Bước 6: Tạo bản ghi Payment ban đầu ở trạng thái Pending
                        string sqlPayment = @"INSERT INTO dbo.Payments (OrderID, PaymentMethod, Amount, PaymentDate, TransactionID, PaymentStatus, Note)
                                              VALUES (@OrderID, N'API', @Amount, GETDATE(), NULL, N'Pending', N'Đơn hàng mới tạo, đang chờ thanh toán')";

                        using (SqlCommand cmdPay = new SqlCommand(sqlPayment, conn, tran))
                        {
                            cmdPay.Parameters.AddWithValue("@OrderID", newOrderId);
                            cmdPay.Parameters.AddWithValue("@Amount", totalAmount);
                            cmdPay.ExecuteNonQuery();
                        }

                        // Mọi bước đều thành công -> xác nhận lưu Transaction
                        tran.Commit();

                        createdOrder = GetOrderById(newOrderId);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        errorMessage = "Lỗi khi tạo đơn hàng (đã hoàn tác toàn bộ): " + ex.Message;
                        return false;
                    }
                }
            }
        }

        /// <summary>
        /// Hủy đơn hàng và hoàn trả số vé về kho trong 1 SQL Transaction.
        /// Đảm bảo KHÔNG BAO GIỜ hoàn vé 2 lần nếu nhân viên bấm hủy nhiều lần:
        /// - Khóa dòng đơn hàng bằng UPDLOCK, ROWLOCK.
        /// - Kiểm tra trạng thái hiện tại != 'Cancelled'.
        /// - Chỉ hoàn vé khi câu lệnh UPDATE Orders trả về đúng 1 dòng bị thay đổi.
        /// - Nếu đơn đã thanh toán Success -> cập nhật Payments sang Refunded.
        /// - Nếu đơn đang Pending -> cập nhật Payments Pending sang Failed.
        /// </summary>
        public bool CancelOrder(int orderId, out string message)
        {
            message = "";
            if (orderId <= 0)
            {
                message = "Vui lòng chọn đơn hàng cần hủy.";
                return false;
            }

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Khóa dòng đơn hàng để tránh 2 thao tác hủy cùng lúc
                        string currentStatus = "";
                        string orderCode = "";
                        string sqlSelect = @"SELECT OrderCode, OrderStatus
                                             FROM dbo.Orders WITH (UPDLOCK, ROWLOCK)
                                             WHERE OrderID = @OrderID";

                        using (SqlCommand cmdSelect = new SqlCommand(sqlSelect, conn, tran))
                        {
                            cmdSelect.Parameters.AddWithValue("@OrderID", orderId);
                            using (SqlDataReader reader = cmdSelect.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    message = "Không tìm thấy đơn hàng.";
                                    reader.Close();
                                    tran.Rollback();
                                    return false;
                                }
                                orderCode = reader["OrderCode"].ToString();
                                currentStatus = reader["OrderStatus"].ToString();
                            }
                        }

                        if (currentStatus == "Cancelled")
                        {
                            message = "Đơn hàng " + orderCode + " đã được hủy trước đó. Hệ thống không hoàn vé lần 2.";
                            tran.Rollback();
                            return false;
                        }

                        // Chỉ cập nhật khi trạng thái khác Cancelled
                        string sqlCancel = @"UPDATE dbo.Orders
                                             SET OrderStatus = N'Cancelled'
                                             WHERE OrderID = @OrderID AND OrderStatus <> N'Cancelled'";

                        int updatedOrders;
                        using (SqlCommand cmdCancel = new SqlCommand(sqlCancel, conn, tran))
                        {
                            cmdCancel.Parameters.AddWithValue("@OrderID", orderId);
                            updatedOrders = cmdCancel.ExecuteNonQuery();
                        }

                        if (updatedOrders != 1)
                        {
                            message = "Không thể hủy đơn hàng " + orderCode + " (có thể đã được hủy trước đó).";
                            tran.Rollback();
                            return false;
                        }

                        // Lấy danh sách chi tiết vé để cộng hoàn trả lại kho
                        List<OrderDetail> details = new List<OrderDetail>();
                        string sqlGetDetails = @"SELECT TicketTypeID, Quantity
                                                 FROM dbo.OrderDetails
                                                 WHERE OrderID = @OrderID";

                        using (SqlCommand cmdDetails = new SqlCommand(sqlGetDetails, conn, tran))
                        {
                            cmdDetails.Parameters.AddWithValue("@OrderID", orderId);
                            using (SqlDataReader reader = cmdDetails.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    OrderDetail d = new OrderDetail();
                                    d.TicketTypeID = Convert.ToInt32(reader["TicketTypeID"]);
                                    d.Quantity = Convert.ToInt32(reader["Quantity"]);
                                    details.Add(d);
                                }
                            }
                        }

                        int totalReturnedTickets = 0;
                        foreach (OrderDetail d in details)
                        {
                            string sqlRestore = @"UPDATE dbo.TicketTypes
                                                  SET RemainingQuantity = RemainingQuantity + @Quantity
                                                  WHERE TicketTypeID = @TicketTypeID";

                            using (SqlCommand cmdRestore = new SqlCommand(sqlRestore, conn, tran))
                            {
                                cmdRestore.Parameters.AddWithValue("@Quantity", d.Quantity);
                                cmdRestore.Parameters.AddWithValue("@TicketTypeID", d.TicketTypeID);
                                cmdRestore.ExecuteNonQuery();
                                totalReturnedTickets += d.Quantity;
                            }
                        }

                        // Cập nhật trạng thái thanh toán tương ứng
                        // 1. Giao dịch Success -> chuyển sang Refunded (hoàn tiền)
                        string sqlRefund = @"UPDATE dbo.Payments
                                             SET PaymentStatus = N'Refunded',
                                                 PaymentDate = GETDATE(),
                                                 Note = N'Đơn hàng bị hủy, đã hoàn tiền cho khách'
                                             WHERE OrderID = @OrderID AND PaymentStatus = N'Success'";
                        int refundedCount;
                        using (SqlCommand cmdRefund = new SqlCommand(sqlRefund, conn, tran))
                        {
                            cmdRefund.Parameters.AddWithValue("@OrderID", orderId);
                            refundedCount = cmdRefund.ExecuteNonQuery();
                        }

                        // 2. Giao dịch đang Pending -> chuyển sang Failed
                        string sqlFailPending = @"UPDATE dbo.Payments
                                                  SET PaymentStatus = N'Failed',
                                                      PaymentDate = GETDATE(),
                                                      Note = N'Đơn hàng đã bị hủy trước khi thanh toán'
                                                  WHERE OrderID = @OrderID AND PaymentStatus = N'Pending'";
                        using (SqlCommand cmdFail = new SqlCommand(sqlFailPending, conn, tran))
                        {
                            cmdFail.Parameters.AddWithValue("@OrderID", orderId);
                            cmdFail.ExecuteNonQuery();
                        }

                        tran.Commit();

                        if (refundedCount > 0)
                        {
                            message = "Đã hủy đơn " + orderCode + ", hoàn lại " + totalReturnedTickets
                                + " vé về kho và chuyển giao dịch thanh toán sang 'Refunded'.";
                        }
                        else
                        {
                            message = "Đã hủy đơn " + orderCode + " và hoàn lại " + totalReturnedTickets + " vé về kho.";
                        }
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        message = "Lỗi khi hủy đơn hàng (đã hoàn tác): " + ex.Message;
                        return false;
                    }
                }
            }
        }
    }
}
