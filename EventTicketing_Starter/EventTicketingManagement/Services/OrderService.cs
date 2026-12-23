using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    /// <summary>
    /// Class xu ly nghiep vu Dat ve, Tao don hang (dung SQL Transaction) va Huy don (hoan ve an toan).
    /// Da tich hop cot DiscountAmount de tuong thich hoan toan voi module QR Banking / VNPay (feature/qrbanking).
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
            o.DiscountAmount = row.Table.Columns.Contains("DiscountAmount") && row["DiscountAmount"] != DBNull.Value
                ? Convert.ToDecimal(row["DiscountAmount"])
                : 0;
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
        /// Sinh ma don hang tu dong tang theo dang ORD0001, ORD0002...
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
        /// Lay tat ca don hang kem ten khach hang va nhan vien tao.
        /// </summary>
        public List<Order> GetAllOrders()
        {
            List<Order> list = new List<Order>();
            string sql = @"SELECT o.OrderID, o.OrderCode, o.CustomerID, o.CreatedByUserID,
                                  o.CreatedDate, o.TotalAmount, o.DiscountAmount, o.OrderStatus,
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
        /// Tim kiem don hang theo ma don, ten/SDT khach hang va trang thai don.
        /// </summary>
        public List<Order> SearchOrders(string keyword, string statusFilter)
        {
            List<Order> list = new List<Order>();
            string kw = keyword == null ? "" : keyword.Trim();
            string st = statusFilter == null ? "" : statusFilter.Trim();

            string sql = @"SELECT o.OrderID, o.OrderCode, o.CustomerID, o.CreatedByUserID,
                                  o.CreatedDate, o.TotalAmount, o.DiscountAmount, o.OrderStatus,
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
        /// Lay thong tin mot don hang theo OrderID.
        /// </summary>
        public Order GetOrderById(int orderId)
        {
            string sql = @"SELECT o.OrderID, o.OrderCode, o.CustomerID, o.CreatedByUserID,
                                  o.CreatedDate, o.TotalAmount, o.DiscountAmount, o.OrderStatus,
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
        /// Lay thong tin mot don hang theo ma OrderCode (vi du: ORD0001).
        /// </summary>
        public Order GetOrderByCode(string orderCode)
        {
            string sql = @"SELECT o.OrderID, o.OrderCode, o.CustomerID, o.CreatedByUserID,
                                  o.CreatedDate, o.TotalAmount, o.DiscountAmount, o.OrderStatus,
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
        /// Lay danh sach chi tiet ve cua mot don hang.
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
        /// Tao don hang moi trong 1 SQL Transaction:
        /// 1. Doc gia ve va ton kho TRUC TIEP TU DATABASE (khong tin gia gui tu giao dien).
        /// 2. Kiem tra su kien chua bi huy / chua ket thuc va so ve con du.
        /// 3. Tru so ve con lai (RemainingQuantity).
        /// 4. Tao ban ghi Orders (trang thai Pending, DiscountAmount = 0).
        /// 5. Tao cac ban ghi OrderDetails.
        /// 6. Tao ban ghi Payments ban dau (trang thai Pending).
        /// Neu bat ky buoc nao loi -> Rollback toan bo de du lieu khong bi sai lech.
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

            // Gop cac dong trung cung TicketTypeID de kiem tra ton kho chinh xac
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

                        // Buoc 1 & 2: Doc lai thong tin gia ve, ton kho va trang thai su kien tu Database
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
                                        reader.Close();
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

                                    // Gan gia lay tu DATABASE (khong dung gia do giao dien truyen len)
                                    item.UnitPrice = dbUnitPrice;
                                    item.SubTotal = dbUnitPrice * item.Quantity;
                                    item.TicketName = ticketName;
                                    item.EventName = eventName;
                                    totalAmount += item.SubTotal;
                                }
                            }
                        }

                        // Kiem tra khach hang ton tai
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

                        // Buoc 3: Tao ma don va them ban ghi vao bang Orders
                        string orderCode = GenerateOrderCode(conn, tran);
                        string sqlInsertOrder = @"INSERT INTO dbo.Orders (OrderCode, CustomerID, CreatedByUserID, CreatedDate, TotalAmount, DiscountAmount, OrderStatus)
                                                  VALUES (@OrderCode, @CustomerID, @CreatedByUserID, GETDATE(), @TotalAmount, 0, N'Pending');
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

                        // Buoc 4 & 5: Tru so ve con lai va them tung dong OrderDetails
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

                        // Buoc 6: Tao ban ghi Payment ban dau o trang thai Pending
                        string sqlPayment = @"INSERT INTO dbo.Payments (OrderID, PaymentMethod, Amount, PaymentDate, TransactionID, PaymentStatus, Note)
                                              VALUES (@OrderID, N'API', @Amount, GETDATE(), NULL, N'Pending', N'Đơn hàng mới tạo, đang chờ thanh toán')";

                        using (SqlCommand cmdPay = new SqlCommand(sqlPayment, conn, tran))
                        {
                            cmdPay.Parameters.AddWithValue("@OrderID", newOrderId);
                            cmdPay.Parameters.AddWithValue("@Amount", totalAmount);
                            cmdPay.ExecuteNonQuery();
                        }

                        // Moi buoc deu thanh cong -> xac nhan luu Transaction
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
        /// Huy don hang va hoan tra so ve ve kho trong 1 SQL Transaction.
        /// Dam bao KHONG BAO GIO hoan ve 2 lan neu nhan vien bam huy nhieu lan.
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
