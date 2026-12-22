using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    /// <summary>
    /// Service xử lý nghiệp vụ Đặt vé, Tạo đơn hàng (SQL Transaction) và Hủy đơn hoàn vé.
    /// </summary>
    public class OrderService
    {
        // TODO: Viết hàm phụ MapRowToOrder(DataRow row) và MapRowToOrderDetail(DataRow row).
        // TODO: Viết phương thức GenerateOrderCode(SqlConnection conn, SqlTransaction tran).
        // TODO: Viết phương thức GetAllOrders().
        // TODO: Viết phương thức SearchOrders(string keyword, string statusFilter).
        // TODO: Viết phương thức GetOrderById(int orderId).
        // TODO: Viết phương thức GetOrderByCode(string orderCode).
        // TODO: Viết phương thức GetOrderDetails(int orderId).
        // TODO: Viết phương thức CreateOrder(int customerId, int? createdByUserId, List<OrderDetail> cartItems, out Order createdOrder, out string errorMessage)
        //       Lưu ý: Bắt buộc dùng SqlTransaction, đọc giá thật và tồn kho thật từ Database,
        //       trừ RemainingQuantity, tạo Orders (Pending), OrderDetails và Payments (Pending).
        // TODO: Viết phương thức CancelOrder(int orderId, out string message)
        //       Lưu ý: Dùng SqlTransaction + UPDLOCK, đảm bảo không bao giờ hoàn vé 2 lần.
    }
}
