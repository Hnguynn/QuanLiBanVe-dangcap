using System;
using System.Collections.Generic;
using System.Data;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    /// <summary>
    /// Class thực hiện các truy vấn thống kê bằng SQL (SELECT, COUNT, SUM, GROUP BY).
    /// Lưu ý nghiệp vụ quan trọng:
    /// - Doanh thu chỉ tính các giao dịch thanh toán thành công (PaymentStatus = 'Success').
    /// - Giao dịch hoàn tiền (PaymentStatus = 'Refunded') được thống kê riêng, KHÔNG cộng vào doanh thu.
    /// </summary>
    public class StatisticsService
    {
        public int GetTotalEvents()
        {
            string sql = "SELECT COUNT(*) FROM dbo.Events";
            return Convert.ToInt32(DatabaseConnection.ExecuteScalar(sql));
        }

        /// <summary>
        /// Tổng số vé đã bán (chỉ tính các đơn hàng đã Confirmed).
        /// </summary>
        public int GetTotalTicketsSold()
        {
            string sql = @"SELECT ISNULL(SUM(od.Quantity), 0)
                           FROM dbo.OrderDetails od
                           INNER JOIN dbo.Orders o ON od.OrderID = o.OrderID
                           WHERE o.OrderStatus = N'Confirmed'";
            return Convert.ToInt32(DatabaseConnection.ExecuteScalar(sql));
        }

        public int GetTotalTicketsRemaining()
        {
            string sql = "SELECT ISNULL(SUM(RemainingQuantity), 0) FROM dbo.TicketTypes";
            return Convert.ToInt32(DatabaseConnection.ExecuteScalar(sql));
        }

        public int GetTotalOrders()
        {
            string sql = "SELECT COUNT(*) FROM dbo.Orders";
            return Convert.ToInt32(DatabaseConnection.ExecuteScalar(sql));
        }

        /// <summary>
        /// Tổng doanh thu từ các giao dịch thanh toán thành công (PaymentStatus = 'Success').
        /// </summary>
        public decimal GetTotalSuccessfulRevenue()
        {
            string sql = @"SELECT ISNULL(SUM(Amount), 0)
                           FROM dbo.Payments
                           WHERE PaymentStatus = N'Success'";
            return Convert.ToDecimal(DatabaseConnection.ExecuteScalar(sql));
        }

        /// <summary>
        /// Tổng số tiền đã hoàn trả cho khách (PaymentStatus = 'Refunded').
        /// </summary>
        public decimal GetTotalRefundedAmount()
        {
            string sql = @"SELECT ISNULL(SUM(Amount), 0)
                           FROM dbo.Payments
                           WHERE PaymentStatus = N'Refunded'";
            return Convert.ToDecimal(DatabaseConnection.ExecuteScalar(sql));
        }

        /// <summary>
        /// Thống kê số vé đã bán, số vé còn lại và doanh thu theo từng sự kiện.
        /// Dùng EXISTS kiểm tra Payment 'Success' để tránh nhân bản dòng nếu 1 đơn có nhiều bản ghi Payment.
        /// </summary>
        public List<EventRevenueReport> GetRevenueByEvent()
        {
            List<EventRevenueReport> list = new List<EventRevenueReport>();
            string sql = @"
                SELECT
                    e.EventID,
                    e.EventName,
                    e.StartDate,
                    e.Status,
                    ISNULL(sold.TicketsSold, 0) AS TicketsSold,
                    ISNULL(rem.TicketsRemaining, 0) AS TicketsRemaining,
                    ISNULL(sold.Revenue, 0) AS Revenue
                FROM dbo.Events e
                LEFT JOIN
                (
                    SELECT EventID, SUM(RemainingQuantity) AS TicketsRemaining
                    FROM dbo.TicketTypes
                    GROUP BY EventID
                ) rem ON e.EventID = rem.EventID
                LEFT JOIN
                (
                    SELECT
                        tt.EventID,
                        SUM(od.Quantity) AS TicketsSold,
                        SUM(od.SubTotal) AS Revenue
                    FROM dbo.OrderDetails od
                    INNER JOIN dbo.TicketTypes tt ON od.TicketTypeID = tt.TicketTypeID
                    INNER JOIN dbo.Orders o ON od.OrderID = o.OrderID
                    WHERE o.OrderStatus = N'Confirmed'
                      AND EXISTS (
                          SELECT 1
                          FROM dbo.Payments p
                          WHERE p.OrderID = o.OrderID AND p.PaymentStatus = N'Success'
                      )
                    GROUP BY tt.EventID
                ) sold ON e.EventID = sold.EventID
                ORDER BY Revenue DESC, e.EventID ASC";

            DataTable table = DatabaseConnection.ExecuteQuery(sql);
            foreach (DataRow row in table.Rows)
            {
                EventRevenueReport item = new EventRevenueReport();
                item.EventID = Convert.ToInt32(row["EventID"]);
                item.EventName = row["EventName"].ToString();
                item.StartDate = Convert.ToDateTime(row["StartDate"]);
                item.Status = row["Status"].ToString();
                item.TicketsSold = Convert.ToInt32(row["TicketsSold"]);
                item.TicketsRemaining = Convert.ToInt32(row["TicketsRemaining"]);
                item.Revenue = Convert.ToDecimal(row["Revenue"]);
                list.Add(item);
            }
            return list;
        }
    }
}
