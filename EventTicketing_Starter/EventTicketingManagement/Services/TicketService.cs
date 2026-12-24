using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    /// <summary>
    /// Class xu ly cac nghiep vu lien quan den Loai ve (TicketTypes).
    /// </summary>
    public class TicketService
    {
        private TicketType MapRowToTicket(DataRow row)
        {
            TicketType t = new TicketType();
            t.TicketTypeID = Convert.ToInt32(row["TicketTypeID"]);
            t.EventID = Convert.ToInt32(row["EventID"]);
            t.TicketName = row["TicketName"].ToString();
            t.UnitPrice = Convert.ToDecimal(row["UnitPrice"]);
            t.TotalQuantity = Convert.ToInt32(row["TotalQuantity"]);
            t.RemainingQuantity = Convert.ToInt32(row["RemainingQuantity"]);
            t.EventName = row["EventName"].ToString();
            t.EventStatus = row["EventStatus"].ToString();
            return t;
        }

        /// <summary>
        /// Lay toan bo danh sach loai ve kem ten su kien.
        /// </summary>
        public List<TicketType> GetAll()
        {
            List<TicketType> list = new List<TicketType>();
            string sql = @"SELECT tt.TicketTypeID, tt.EventID, tt.TicketName, tt.UnitPrice,
                                  tt.TotalQuantity, tt.RemainingQuantity,
                                  e.EventName, e.Status AS EventStatus
                           FROM dbo.TicketTypes tt
                           INNER JOIN dbo.Events e ON tt.EventID = e.EventID
                           ORDER BY e.EventID ASC, tt.UnitPrice DESC";

            DataTable table = DatabaseConnection.ExecuteQuery(sql);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToTicket(row));
            }
            return list;
        }

        /// <summary>
        /// Lay danh sach loai ve thuoc ve mot su kien cu the.
        /// </summary>
        public List<TicketType> GetByEventId(int eventId)
        {
            List<TicketType> list = new List<TicketType>();
            string sql = @"SELECT tt.TicketTypeID, tt.EventID, tt.TicketName, tt.UnitPrice,
                                  tt.TotalQuantity, tt.RemainingQuantity,
                                  e.EventName, e.Status AS EventStatus
                           FROM dbo.TicketTypes tt
                           INNER JOIN dbo.Events e ON tt.EventID = e.EventID
                           WHERE tt.EventID = @EventID
                           ORDER BY tt.UnitPrice DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@EventID", eventId)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToTicket(row));
            }
            return list;
        }

        /// <summary>
        /// Lay thong tin mot loai ve theo ID.
        /// </summary>
        public TicketType GetById(int ticketTypeId)
        {
            string sql = @"SELECT tt.TicketTypeID, tt.EventID, tt.TicketName, tt.UnitPrice,
                                  tt.TotalQuantity, tt.RemainingQuantity,
                                  e.EventName, e.Status AS EventStatus
                           FROM dbo.TicketTypes tt
                           INNER JOIN dbo.Events e ON tt.EventID = e.EventID
                           WHERE tt.TicketTypeID = @TicketTypeID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TicketTypeID", ticketTypeId)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            if (table.Rows.Count == 0)
            {
                return null;
            }
            return MapRowToTicket(table.Rows[0]);
        }

        /// <summary>
        /// Tim kiem loai ve theo tu khoa va su kien (eventId = 0 nghia la tat ca su kien).
        /// </summary>
        public List<TicketType> Search(string keyword, int eventId)
        {
            List<TicketType> list = new List<TicketType>();
            string kw = keyword == null ? "" : keyword.Trim();

            string sql = @"SELECT tt.TicketTypeID, tt.EventID, tt.TicketName, tt.UnitPrice,
                                  tt.TotalQuantity, tt.RemainingQuantity,
                                  e.EventName, e.Status AS EventStatus
                           FROM dbo.TicketTypes tt
                           INNER JOIN dbo.Events e ON tt.EventID = e.EventID
                           WHERE (@EventID = 0 OR tt.EventID = @EventID)
                             AND (@Keyword = N'' OR tt.TicketName LIKE @LikeKeyword OR e.EventName LIKE @LikeKeyword)
                           ORDER BY e.EventID ASC, tt.UnitPrice DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@EventID", eventId),
                new SqlParameter("@Keyword", kw),
                new SqlParameter("@LikeKeyword", "%" + kw + "%")
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToTicket(row));
            }
            return list;
        }

        /// <summary>
        /// Them loai ve moi. Khi moi them, RemainingQuantity luon bang TotalQuantity.
        /// </summary>
        public bool Insert(TicketType ticket, out string errorMessage)
        {
            errorMessage = "";
            if (ticket == null || ticket.EventID <= 0)
            {
                errorMessage = "Vui lòng chọn sự kiện cho loại vé.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(ticket.TicketName))
            {
                errorMessage = "Tên loại vé không được để trống.";
                return false;
            }
            if (ticket.UnitPrice <= 0)
            {
                errorMessage = "Giá vé phải lớn hơn 0.";
                return false;
            }
            if (ticket.TotalQuantity <= 0)
            {
                errorMessage = "Tổng số lượng vé phải là số nguyên dương.";
                return false;
            }

            string sql = @"INSERT INTO dbo.TicketTypes (EventID, TicketName, UnitPrice, TotalQuantity, RemainingQuantity)
                           VALUES (@EventID, @TicketName, @UnitPrice, @TotalQuantity, @RemainingQuantity)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@EventID", ticket.EventID),
                new SqlParameter("@TicketName", ticket.TicketName.Trim()),
                new SqlParameter("@UnitPrice", ticket.UnitPrice),
                new SqlParameter("@TotalQuantity", ticket.TotalQuantity),
                new SqlParameter("@RemainingQuantity", ticket.TotalQuantity)
            };

            DatabaseConnection.ExecuteNonQuery(sql, parameters);
            return true;
        }

        /// <summary>
        /// Cap nhat thong tin loai ve.
        /// Quy tac: Khong duoc giam tong so ve xuong thap hon so ve da ban/dang giu.
        /// </summary>
        public bool Update(TicketType ticket, out string errorMessage)
        {
            errorMessage = "";
            if (ticket == null || ticket.TicketTypeID <= 0)
            {
                errorMessage = "Vui lòng chọn loại vé cần sửa.";
                return false;
            }
            if (ticket.EventID <= 0)
            {
                errorMessage = "Vui lòng chọn sự kiện hợp lệ.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(ticket.TicketName))
            {
                errorMessage = "Tên loại vé không được để trống.";
                return false;
            }
            if (ticket.UnitPrice <= 0)
            {
                errorMessage = "Giá vé phải lớn hơn 0.";
                return false;
            }
            if (ticket.TotalQuantity <= 0)
            {
                errorMessage = "Tổng số lượng vé phải là số nguyên dương.";
                return false;
            }

            // Doc lai so luong hien tai tu Database de tinh chinh xac so ve da ban/dang giu
            TicketType current = GetById(ticket.TicketTypeID);
            if (current == null)
            {
                errorMessage = "Không tìm thấy loại vé trong cơ sở dữ liệu.";
                return false;
            }

            int soldOrReserved = current.TotalQuantity - current.RemainingQuantity;
            if (ticket.TotalQuantity < soldOrReserved)
            {
                errorMessage = "Không thể giảm tổng số vé xuống " + ticket.TotalQuantity
                    + " vì đã có " + soldOrReserved + " vé được bán hoặc đang giữ chỗ.";
                return false;
            }

            int newRemaining = ticket.TotalQuantity - soldOrReserved;

            string sql = @"UPDATE dbo.TicketTypes
                           SET EventID = @EventID,
                               TicketName = @TicketName,
                               UnitPrice = @UnitPrice,
                               TotalQuantity = @TotalQuantity,
                               RemainingQuantity = @RemainingQuantity
                           WHERE TicketTypeID = @TicketTypeID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@EventID", ticket.EventID),
                new SqlParameter("@TicketName", ticket.TicketName.Trim()),
                new SqlParameter("@UnitPrice", ticket.UnitPrice),
                new SqlParameter("@TotalQuantity", ticket.TotalQuantity),
                new SqlParameter("@RemainingQuantity", newRemaining),
                new SqlParameter("@TicketTypeID", ticket.TicketTypeID)
            };

            DatabaseConnection.ExecuteNonQuery(sql, parameters);
            return true;
        }
    }
}
