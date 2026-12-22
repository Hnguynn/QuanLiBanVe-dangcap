using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EventTicketingManagement.Data
{
    /// <summary>
    /// Class dùng chung để quản lý kết nối và thực thi câu lệnh SQL bằng ADO.NET.
    /// Đọc chuỗi kết nối từ file App.config để dễ thay đổi khi đổi máy.
    /// </summary>
    public static class DatabaseConnection
    {
        // Đọc chuỗi kết nối có tên "EventTicketingDB" trong mục <connectionStrings> của App.config
        private static string GetConnectionString()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["EventTicketingDB"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException("Không tìm thấy chuỗi kết nối 'EventTicketingDB' trong App.config.");
            }
            return settings.ConnectionString;
        }

        /// <summary>
        /// Tạo mới một đối tượng SqlConnection (chưa mở).
        /// Luôn dùng kèm câu lệnh using(...) { } để tự động đóng kết nối khi xong.
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        /// <summary>
        /// Kiểm tra xem chương trình có kết nối được tới SQL Server hay không.
        /// </summary>
        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = "";
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Thực thi câu lệnh SELECT và trả về kết quả dưới dạng DataTable (dùng SqlDataAdapter).
        /// Luôn truyền tham số qua SqlParameter[] để tránh lỗi SQL Injection.
        /// </summary>
        public static DataTable ExecuteQuery(string sql, SqlParameter[] parameters = null)
        {
            DataTable table = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(table);
                    }
                }
            }
            return table;
        }

        /// <summary>
        /// Thực thi câu lệnh INSERT / UPDATE / DELETE và trả về số dòng bị tác động.
        /// </summary>
        public static int ExecuteNonQuery(string sql, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Thực thi câu lệnh trả về đúng 1 giá trị duy nhất (ví dụ COUNT(*), SUM(...), SCOPE_IDENTITY()).
        /// </summary>
        public static object ExecuteScalar(string sql, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}
