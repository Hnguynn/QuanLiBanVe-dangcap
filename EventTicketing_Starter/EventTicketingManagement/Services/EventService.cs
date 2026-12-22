using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    /// <summary>
    /// Service xử lý nghiệp vụ Sự kiện (bảng dbo.Events).
    /// </summary>
    public class EventService
    {
        // TODO: Viết hàm phụ MapRowToEvent(DataRow row) và IsValidStatus(string status).
        // TODO: Viết phương thức GetAll().
        // TODO: Viết phương thức GetAvailableForSale() (chỉ lấy Upcoming / Ongoing).
        // TODO: Viết phương thức GetById(int eventId).
        // TODO: Viết phương thức Search(string keyword, string statusFilter, bool filterByDate, DateTime startDate).
        // TODO: Viết phương thức Insert(Event ev, out string errorMessage).
        // TODO: Viết phương thức Update(Event ev, out string errorMessage).
        // TODO: Viết phương thức UpdateStatus(int eventId, string status, out string errorMessage).
        // TODO: Viết phương thức HasOrders(int eventId).
        // TODO: Viết phương thức DeleteOrCancel(int eventId, out string message)
        //       (nếu đã có đơn hàng thì chuyển Cancelled, không được xóa).
    }
}
