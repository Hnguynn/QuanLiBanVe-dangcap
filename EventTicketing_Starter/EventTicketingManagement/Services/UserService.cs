using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    public class UserService
    {
        private User MapRowToUser(DataRow row)
        {
            // chuyen mot dong du lieu thanh user
            User user = new User();
            user.UserID = Convert.ToInt32(row["UserID"]);
            user.Username = row["Username"].ToString();
            user.Password = row["Password"].ToString();
            user.FullName = row["FullName"].ToString();
            user.Role = row["Role"].ToString();
            user.IsActive = Convert.ToBoolean(row["IsActive"]);
            user.CreatedDate = Convert.ToDateTime(row["CreatedDate"]);
            return user;
        }

        public User Login(string username, string password, out string errorMessage)
        {
            // kiem tra dang nhap
            errorMessage = "";
            if (username == null || username.Trim() == "" || password == null || password.Trim() == "")
            {
                errorMessage = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                return null;
            }

            string sql = "SELECT UserID, Username, Password, FullName, Role, IsActive, CreatedDate FROM dbo.Users WHERE Username = @username AND Password = @password";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@username", username.Trim()),
                new SqlParameter("@password", password)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            if (table.Rows.Count == 0)
            {
                errorMessage = "Sai tên đăng nhập hoặc mật khẩu.";
                return null;
            }

            User foundUser = MapRowToUser(table.Rows[0]);
            if (!foundUser.IsActive)
            {
                errorMessage = "Tài khoản đang bị khóa.";
                return null;
            }

            return foundUser;
        }

        public List<User> GetAll()
        {
            // lay tat ca tai khoan
            List<User> users = new List<User>();
            string sql = "SELECT UserID, Username, Password, FullName, Role, IsActive, CreatedDate FROM dbo.Users ORDER BY UserID";
            DataTable table = DatabaseConnection.ExecuteQuery(sql);

            foreach (DataRow row in table.Rows)
            {
                users.Add(MapRowToUser(row));
            }
            return users;
        }

        public User GetById(int userId)
        {
            // lay tai khoan theo id
            string sql = "SELECT UserID, Username, Password, FullName, Role, IsActive, CreatedDate FROM dbo.Users WHERE UserID = @userId";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@userId", userId)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            if (table.Rows.Count == 0)
            {
                return null;
            }
            return MapRowToUser(table.Rows[0]);
        }

        public List<User> Search(string keyword, string roleFilter)
        {
            // tim kiem tai khoan
            List<User> users = new List<User>();
            string searchText = keyword == null ? "" : keyword.Trim();
            string role = roleFilter == null ? "" : roleFilter.Trim();

            string sql = @"SELECT UserID, Username, Password, FullName, Role, IsActive, CreatedDate
                           FROM dbo.Users
                           WHERE (@keyword = '' OR Username LIKE @likeKeyword OR FullName LIKE @likeKeyword)
                             AND (@role = '' OR @role = 'All' OR Role = @role)
                           ORDER BY UserID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@keyword", searchText),
                new SqlParameter("@likeKeyword", "%" + searchText + "%"),
                new SqlParameter("@role", role)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            foreach (DataRow row in table.Rows)
            {
                users.Add(MapRowToUser(row));
            }
            return users;
        }

        public bool IsUsernameExists(string username, int excludeUserId = 0)
        {
            // kiem tra ten dang nhap da ton tai
            string sql = "SELECT COUNT(*) FROM dbo.Users WHERE Username = @username AND UserID <> @excludeUserId";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@username", username.Trim()),
                new SqlParameter("@excludeUserId", excludeUserId)
            };

            int count = Convert.ToInt32(DatabaseConnection.ExecuteScalar(sql, parameters));
            return count > 0;
        }

        private int CountActiveAdmins()
        {
            // dem admin dang hoat dong
            string sql = "SELECT COUNT(*) FROM dbo.Users WHERE Role = 'Admin' AND IsActive = 1";
            return Convert.ToInt32(DatabaseConnection.ExecuteScalar(sql));
        }

        public bool Insert(User user, out string errorMessage)
        {
            // them tai khoan moi
            errorMessage = "";
            if (user == null || user.Username == null || user.Username.Trim() == "")
            {
                errorMessage = "Tên đăng nhập không được để trống.";
                return false;
            }
            if (user.Password == null || user.Password.Length < 4)
            {
                errorMessage = "Mật khẩu phải có ít nhất 4 ký tự.";
                return false;
            }
            if (user.FullName == null || user.FullName.Trim() == "")
            {
                errorMessage = "Họ tên không được để trống.";
                return false;
            }
            if (user.Role != "Admin" && user.Role != "Staff")
            {
                errorMessage = "Quyền chỉ được là Admin hoặc Staff.";
                return false;
            }
            if (IsUsernameExists(user.Username))
            {
                errorMessage = "Tên đăng nhập đã tồn tại.";
                return false;
            }

            string sql = @"INSERT INTO dbo.Users (Username, Password, FullName, Role, IsActive, CreatedDate)
                           VALUES (@username, @password, @fullName, @role, @isActive, GETDATE())";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@username", user.Username.Trim()),
                new SqlParameter("@password", user.Password),
                new SqlParameter("@fullName", user.FullName.Trim()),
                new SqlParameter("@role", user.Role),
                new SqlParameter("@isActive", user.IsActive)
            };

            DatabaseConnection.ExecuteNonQuery(sql, parameters);
            return true;
        }

        public bool Update(User user, int currentUserId, out string errorMessage)
        {
            // cap nhat tai khoan
            errorMessage = "";
            if (user == null || user.UserID <= 0)
            {
                errorMessage = "Vui lòng chọn tài khoản cần cập nhật.";
                return false;
            }
            if (user.Username == null || user.Username.Trim() == "")
            {
                errorMessage = "Tên đăng nhập không được để trống.";
                return false;
            }
            if (user.FullName == null || user.FullName.Trim() == "")
            {
                errorMessage = "Họ tên không được để trống.";
                return false;
            }
            if (user.Role != "Admin" && user.Role != "Staff")
            {
                errorMessage = "Quyền chỉ được là Admin hoặc Staff.";
                return false;
            }
            if (IsUsernameExists(user.Username, user.UserID))
            {
                errorMessage = "Tên đăng nhập đã tồn tại.";
                return false;
            }

            User oldUser = GetById(user.UserID);
            if (oldUser == null)
            {
                errorMessage = "Không tìm thấy tài khoản.";
                return false;
            }
            if (user.UserID == currentUserId && !user.IsActive)
            {
                errorMessage = "Không thể tự khóa tài khoản đang đăng nhập.";
                return false;
            }
            if (oldUser.IsAdmin() && oldUser.IsActive && (!user.IsActive || user.Role != "Admin"))
            {
                if (CountActiveAdmins() <= 1)
                {
                    errorMessage = "Phải còn ít nhất một Admin đang hoạt động.";
                    return false;
                }
            }

            string newPassword = user.Password == null || user.Password.Trim() == "" ? oldUser.Password : user.Password;
            if (newPassword.Length < 4)
            {
                errorMessage = "Mật khẩu phải có ít nhất 4 ký tự.";
                return false;
            }

            string sql = @"UPDATE dbo.Users
                           SET Username = @username,
                               Password = @password,
                               FullName = @fullName,
                               Role = @role,
                               IsActive = @isActive
                           WHERE UserID = @userId";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@username", user.Username.Trim()),
                new SqlParameter("@password", newPassword),
                new SqlParameter("@fullName", user.FullName.Trim()),
                new SqlParameter("@role", user.Role),
                new SqlParameter("@isActive", user.IsActive),
                new SqlParameter("@userId", user.UserID)
            };

            DatabaseConnection.ExecuteNonQuery(sql, parameters);
            return true;
        }

        public bool ToggleActive(int userId, int currentUserId, out string message)
        {
            // khoa hoac mo khoa tai khoan
            message = "";
            User user = GetById(userId);
            if (user == null)
            {
                message = "Không tìm thấy tài khoản.";
                return false;
            }
            if (user.UserID == currentUserId && user.IsActive)
            {
                message = "Không thể tự khóa tài khoản đang đăng nhập.";
                return false;
            }

            bool newStatus = !user.IsActive;
            if (user.IsAdmin() && user.IsActive && CountActiveAdmins() <= 1)
            {
                message = "Không thể khóa Admin hoạt động cuối cùng.";
                return false;
            }

            string sql = "UPDATE dbo.Users SET IsActive = @isActive WHERE UserID = @userId";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@isActive", newStatus),
                new SqlParameter("@userId", userId)
            };

            DatabaseConnection.ExecuteNonQuery(sql, parameters);
            message = newStatus ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.";
            return true;
        }
    }
}
