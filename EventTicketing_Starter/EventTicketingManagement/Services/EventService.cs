using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    /// <summary>
    /// Class xu ly cac nghiep vu lien quan den Su kien (Events).
    /// </summary>
    public class EventService
    {
        private Event MapRowToEvent(DataRow row)
        {
            Event ev = new Event();
            ev.EventID = Convert.ToInt32(row["EventID"]);
            ev.EventName = row["EventName"].ToString();
            ev.Location = row["Location"].ToString();
            ev.StartDate = Convert.ToDateTime(row["StartDate"]);
            ev.Description = row["Description"] == DBNull.Value ? "" : row["Description"].ToString();
            ev.Status = row["Status"].ToString();
            return ev;
        }

        private bool IsValidStatus(string status)
        {
            return status == "Upcoming" || status == "Ongoing" || status == "Completed" || status == "Cancelled";
        }

        /// <summary>
        /// Lay tat ca su kien trong database.
        /// </summary>
        public List<Event> GetAll()
        {
            List<Event> list = new List<Event>();
            string sql = @"SELECT EventID, EventName, Location, StartDate, Description, Status
                           FROM dbo.Events
                           ORDER BY StartDate DESC, EventID DESC";

            DataTable table = DatabaseConnection.ExecuteQuery(sql);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToEvent(row));
            }
            return list;
        }

        /// <summary>
        /// Lay danh sach su kien dang duoc phep ban ve (Upcoming hoac Ongoing).
        /// Khong lay su kien da ket thuc (Completed) hoac da huy (Cancelled).
        /// </summary>
        public List<Event> GetAvailableForSale()
        {
            List<Event> list = new List<Event>();
            string sql = @"SELECT EventID, EventName, Location, StartDate, Description, Status
                           FROM dbo.Events
                           WHERE Status IN (N'Upcoming', N'Ongoing')
                           ORDER BY StartDate ASC";

            DataTable table = DatabaseConnection.ExecuteQuery(sql);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToEvent(row));
            }
            return list;
        }

        /// <summary>
        /// Lay thong tin mot su kien theo EventID.
        /// </summary>
        public Event GetById(int eventId)
        {
            string sql = @"SELECT EventID, EventName, Location, StartDate, Description, Status
                           FROM dbo.Events
                           WHERE EventID = @EventID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@EventID", eventId)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            if (table.Rows.Count == 0)
            {
                return null;
            }
            return MapRowToEvent(table.Rows[0]);
        }

        /// <summary>
        /// Tim kiem su kien theo ten/dia diem, trang thai va tuy chon loc theo ngay to chuc.
        /// </summary>
        public List<Event> Search(string keyword, string statusFilter, bool filterByDate, DateTime startDate)
        {
            List<Event> list = new List<Event>();
            string kw = keyword == null ? "" : keyword.Trim();
            string st = statusFilter == null ? "" : statusFilter.Trim();

            string sql = @"SELECT EventID, EventName, Location, StartDate, Description, Status
                           FROM dbo.Events
                           WHERE (@Keyword = N'' OR EventName LIKE @LikeKeyword OR Location LIKE @LikeKeyword)
                             AND (@Status = N'' OR @Status = N'All' OR Status = @Status)
                             AND (@FilterDate = 0 OR CAST(StartDate AS DATE) = CAST(@StartDate AS DATE))
                           ORDER BY StartDate DESC, EventID DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Keyword", kw),
                new SqlParameter("@LikeKeyword", "%" + kw + "%"),
                new SqlParameter("@Status", st),
                new SqlParameter("@FilterDate", filterByDate ? 1 : 0),
                new SqlParameter("@StartDate", startDate.Date)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToEvent(row));
            }
            return list;
        }

        /// <summary>
        /// Them su kien moi.
        /// </summary>
        public bool Insert(Event ev, out string errorMessage)
        {
            errorMessage = "";
            if (ev == null)
            {
                errorMessage = "Dữ liệu sự kiện không hợp lệ.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(ev.EventName))
            {
                errorMessage = "Tên sự kiện không được để trống.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(ev.Location))
            {
                errorMessage = "Địa điểm tổ chức không được để trống.";
                return false;
            }
            if (ev.StartDate == DateTime.MinValue)
            {
                errorMessage = "Ngày tổ chức không hợp lệ.";
                return false;
            }
            if (!IsValidStatus(ev.Status))
            {
                errorMessage = "Trạng thái sự kiện không hợp lệ.";
                return false;
            }

            string sql = @"INSERT INTO dbo.Events (EventName, Location, StartDate, Description, Status)
                           VALUES (@EventName, @Location, @StartDate, @Description, @Status)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@EventName", ev.EventName.Trim()),
                new SqlParameter("@Location", ev.Location.Trim()),
                new SqlParameter("@StartDate", ev.StartDate),
                new SqlParameter("@Description", ev.Description == null ? "" : ev.Description.Trim()),
                new SqlParameter("@Status", ev.Status)
            };

            DatabaseConnection.ExecuteNonQuery(sql, parameters);
            return true;
        }

        /// <summary>
        /// Cap nhat thong tin su kien.
        /// </summary>
        public bool Update(Event ev, out string errorMessage)
        {
            errorMessage = "";
            if (ev == null || ev.EventID <= 0)
            {
                errorMessage = "Vui lòng chọn sự kiện cần sửa.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(ev.EventName))
            {
                errorMessage = "Tên sự kiện không được để trống.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(ev.Location))
            {
                errorMessage = "Địa điểm tổ chức không được để trống.";
                return false;
            }
            if (ev.StartDate == DateTime.MinValue)
            {
                errorMessage = "Ngày tổ chức không hợp lệ.";
                return false;
            }
            if (!IsValidStatus(ev.Status))
            {
                errorMessage = "Trạng thái sự kiện không hợp lệ.";
                return false;
            }

            string sql = @"UPDATE dbo.Events
                           SET EventName = @EventName,
                               Location = @Location,
                               StartDate = @StartDate,
                               Description = @Description,
                               Status = @Status
                           WHERE EventID = @EventID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@EventName", ev.EventName.Trim()),
                new SqlParameter("@Location", ev.Location.Trim()),
                new SqlParameter("@StartDate", ev.StartDate),
                new SqlParameter("@Description", ev.Description == null ? "" : ev.Description.Trim()),
                new SqlParameter("@Status", ev.Status),
                new SqlParameter("@EventID", ev.EventID)
            };

            int rows = DatabaseConnection.ExecuteNonQuery(sql, parameters);
            if (rows == 0)
            {
                errorMessage = "Không tìm thấy sự kiện để cập nhật.";
                return false;
            }
            return true;
        }

        /// <summary>
        /// Cap nhat nhanh trang thai cua su kien.
        /// </summary>
        public bool UpdateStatus(int eventId, string status, out string errorMessage)
        {
            errorMessage = "";
            if (!IsValidStatus(status))
            {
                errorMessage = "Trạng thái sự kiện không hợp lệ.";
                return false;
            }

            string sql = "UPDATE dbo.Events SET Status = @Status WHERE EventID = @EventID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Status", status),
                new SqlParameter("@EventID", eventId)
            };

            int rows = DatabaseConnection.ExecuteNonQuery(sql, parameters);
            if (rows == 0)
            {
                errorMessage = "Không tìm thấy sự kiện.";
                return false;
            }
            return true;
        }

        /// <summary>
        /// Kiem tra su kien da phat sinh don hang nao hay chua.
        /// </summary>
        public bool HasOrders(int eventId)
        {
            string sql = @"SELECT COUNT(*)
                           FROM dbo.OrderDetails od
                           INNER JOIN dbo.TicketTypes tt ON od.TicketTypeID = tt.TicketTypeID
                           WHERE tt.EventID = @EventID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@EventID", eventId)
            };

            int count = Convert.ToInt32(DatabaseConnection.ExecuteScalar(sql, parameters));
            return count > 0;
        }

        /// <summary>
        /// Xoa su kien theo dung quy tac nghiep vu:
        /// - Neu su kien da co don hang: KHONG xoa, chi chuyen trang thai sang Cancelled.
        /// - Neu chua co don hang: xoa cac loai ve (neu co) va xoa su kien trong 1 Transaction.
        /// </summary>
        public bool DeleteOrCancel(int eventId, out string message)
        {
            message = "";
            Event ev = GetById(eventId);
            if (ev == null)
            {
                message = "Không tìm thấy sự kiện.";
                return false;
            }

            if (HasOrders(eventId))
            {
                string err;
                bool ok = UpdateStatus(eventId, "Cancelled", out err);
                if (ok)
                {
                    message = "Sự kiện đã có đơn hàng nên không được xóa. Hệ thống đã chuyển trạng thái sang 'Cancelled'.";
                }
                else
                {
                    message = err;
                }
                return ok;
            }

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdTickets = new SqlCommand("DELETE FROM dbo.TicketTypes WHERE EventID = @EventID", conn, tran))
                        {
                            cmdTickets.Parameters.AddWithValue("@EventID", eventId);
                            cmdTickets.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdEvent = new SqlCommand("DELETE FROM dbo.Events WHERE EventID = @EventID", conn, tran))
                        {
                            cmdEvent.Parameters.AddWithValue("@EventID", eventId);
                            cmdEvent.ExecuteNonQuery();
                        }

                        tran.Commit();
                        message = "Đã xóa sự kiện thành công (do sự kiện chưa phát sinh đơn hàng).";
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        message = "Lỗi khi xóa sự kiện: " + ex.Message;
                        return false;
                    }
                }
            }
        }
    }
}
