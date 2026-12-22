using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EventTicketingManagement.Data
{
    /// <summary>
    /// Class dùng chung để quản lý kết nối SQL Server bằng ADO.NET.
    /// Sinh viên tự hoàn thiện theo Chương 5 của tài liệu hướng dẫn thực hành.
    /// </summary>
    public static class DatabaseConnection
    {
        // TODO 1: Viết phương thức GetConnectionString() đọc chuỗi kết nối "EventTicketingDB" từ App.config.

        // TODO 2: Viết phương thức GetConnection() trả về đối tượng SqlConnection mới.

        // TODO 3: Viết phương thức TestConnection(out string errorMessage) kiểm tra kết nối SQL Server.

        // TODO 4: Viết phương thức ExecuteQuery(string sql, SqlParameter[] parameters = null) trả về DataTable.

        // TODO 5: Viết phương thức ExecuteNonQuery(string sql, SqlParameter[] parameters = null) trả về int (số dòng ảnh hưởng).

        // TODO 6: Viết phương thức ExecuteScalar(string sql, SqlParameter[] parameters = null) trả về object.
    }
}
