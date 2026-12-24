using System;
using System.Collections.Generic;
using System.Data;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    /// <summary>
    /// Class thuc hien cac truy van thong ke bang SQL (SELECT, COUNT, SUM, GROUP BY).
    /// Luu y nghiep vu:
    /// - Doanh thu chi tinh cac giao dich thanh toan thanh cong (PaymentStatus = 'Success').
    /// - Giao dich hoan tien (PaymentStatus = 'Refunded') duoc thong ke rieng.
    /// - Tinh dung doanh thu sau giam gia VNPay (DiscountAmount) de khop voi Payments.Amount.
    /// </summary>
    public class StatisticsService
    {
        public int GetTotalEvents()
        {
            string sql = "SELECT COUNT(*) FROM dbo.Events";
            return Convert.ToInt32(DatabaseConnection.ExecuteScalar(sql));
        }

        // Tong so ve da ban (chi tinh cac don hang da Confirmed)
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

        // Tong doanh thu tu cac giao dich thanh toan thanh cong (PaymentStatus = 'Success')
        public decimal GetTotalSuccessfulRevenue()
        {
            string sql = @"SELECT ISNULL(SUM(Amount), 0)
                           FROM dbo.Payments
                           WHERE PaymentStatus = N'Success'";
            return Convert.ToDecimal(DatabaseConnection.ExecuteScalar(sql));
        }

        // Tong so tien da hoan tra cho khach (PaymentStatus = 'Refunded')
        public decimal GetTotalRefundedAmount()
        {
            string sql = @"SELECT ISNULL(SUM(Amount), 0)
                           FROM dbo.Payments
                           WHERE PaymentStatus = N'Refunded'";
            return Convert.ToDecimal(DatabaseConnection.ExecuteScalar(sql));
        }

        // Thong ke ve da ban, ve con lai va doanh thu theo tung su kien.
        // Dung EXISTS de tranh nhan ban dong khi 1 don co nhieu ban ghi Payment.
        // Phan bo DiscountAmount theo ty le SubTotal de doanh thu khop voi Payments.Amount (VNPay giam 5%).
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
                        ROUND(SUM(
                            CASE
                                WHEN (o.TotalAmount + o.DiscountAmount) > 0
                                    THEN od.SubTotal * o.TotalAmount / (o.TotalAmount + o.DiscountAmount)
                                ELSE 0
                            END
                        ), 0) AS Revenue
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
