using System;
using System.Collections.Generic;
using System.Data;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    /// <summary>
    /// Service thống kê doanh thu và báo cáo bằng SQL (SELECT, COUNT, SUM, GROUP BY).
    /// Lưu ý: Doanh thu chỉ tính giao dịch Success; hoàn tiền (Refunded) tách riêng.
    /// </summary>
    public class StatisticsService
    {
        // TODO: Viết phương thức GetTotalEvents() trả về int.
        // TODO: Viết phương thức GetTotalTicketsSold() trả về int (chỉ tính đơn Confirmed).
        // TODO: Viết phương thức GetTotalTicketsRemaining() trả về int.
        // TODO: Viết phương thức GetTotalOrders() trả về int.
        // TODO: Viết phương thức GetTotalSuccessfulRevenue() trả về decimal (PaymentStatus = 'Success').
        // TODO: Viết phương thức GetTotalRefundedAmount() trả về decimal (PaymentStatus = 'Refunded').
        // TODO: Viết phương thức GetRevenueByEvent() trả về List<EventRevenueReport> (dùng GROUP BY và EXISTS).
    }
}
