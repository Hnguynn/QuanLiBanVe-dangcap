using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    /// <summary>
    /// Class xử lý các nghiệp vụ liên quan đến tài khoản người dùng (Users).
    /// </summary>
    public class UserService
    {
        // Hàm phụ để chuyển 1 dòng DataRow thành đối tượng User
        private User MapRowToUser(DataRow row)
        {
            User u = new User();
            u.UserID = Convert.ToInt32(row["UserID"]);
            u.Username = row["Username"].ToString();
            u.Password = row["Password"].ToString();
            u.FullName = row["FullName"].ToString();
            u.Role = row["Role"].ToString();
            u.IsActive = Convert.ToBoolean(row["IsActive"]);
            u.CreatedDate = Convert.ToDateTime(row["CreatedDate"]);
            return u;
        }

        /// <summary>
        /// Kiểm tra đăng nhập. Trả về đối tượng User nếu đúng, trả về null nếu sai.
        /// </summary>
        public User Login(string username, string password, out string errorMessage)
        {
            errorMessage = "";
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return null;
            }

            string sql = @"SELECT UserID, Username, Password, FullName, Role, IsActive, CreatedDate
                           FROM dbo.Users
                           WHERE Username = @Username AND Password = @Password";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", username.Trim()),
                new SqlParameter("@Password", password)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            if (table.Rows.Count == 0)
            {
                errorMessage = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return null;
            }

            User user = MapRowToUser(table.Rows[0]);
            if (!user.IsActive)
            {
                errorMessage = "Tài khoản này đã bị khóa. Vui lòng liên hệ Admin.";
                return null;
            }

            return user;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách tài khoản.
        /// </summary>
        public List<User> GetAll()
        {
            List<User> list = new List<User>();
            string sql = @"SELECT UserID, Username, Password, FullName, Role, IsActive, CreatedDate
                           FROM dbo.Users
                           ORDER BY UserID ASC";

            DataTable table = DatabaseConnection.ExecuteQuery(sql);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToUser(row));
            }
            return list;
        }

        /// <summary>
        /// Lấy thông tin 1 tài khoản theo UserID.
        /// </summary>
        public User GetById(int userId)
        {
            string sql = @"SELECT UserID, Username, Password, FullName, Role, IsActive, CreatedDate
                           FROM dbo.Users
                           WHERE UserID = @UserID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@UserID", userId)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            if (table.Rows.Count == 0)
            {
                return null;
            }
            return MapRowToUser(table.Rows[0]);
        }

        /// <summary>
        /// Tìm kiếm tài khoản theo từ khóa (tên đăng nhập hoặc họ tên) và vai trò.
        /// </summary>
        public List<User> Search(string keyword, string roleFilter)
        {
            List<User> list = new List<User>();
            string kw = keyword == null ? "" : keyword.Trim();
            string role = roleFilter == null ? "" : roleFilter.Trim();

            string sql = @"SELECT UserID, Username, Password, FullName, Role, IsActive, CreatedDate
                           FROM dbo.Users
                           WHERE (@Keyword = N'' OR Username LIKE @LikeKeyword OR FullName LIKE @LikeKeyword)
                             AND (@Role = N'' OR @Role = N'All' OR Role = @Role)
                           ORDER BY UserID ASC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Keyword", kw),
                new SqlParameter("@LikeKeyword", "%" + kw + "%"),
                new SqlParameter("@Role", role)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToUser(row));
            }
            return list;
        }

        /// <summary>
        /// Kiểm tra tên đăng nhập đã tồn tại chưa.
        /// </summary>
        public bool IsUsernameExists(string username, int excludeUserId = 0)
        {
            string sql = @"SELECT COUNT(*) FROM dbo.Users
                           WHERE Username = @Username AND UserID <> @ExcludeID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", username.Trim()),
                new SqlParameter("@ExcludeID", excludeUserId)
            };

            int count = Convert.ToInt32(DatabaseConnection.ExecuteScalar(sql, parameters));
            return count > 0;
        }

        private int CountActiveAdmins()
        {
            string sql = @"SELECT COUNT(*) FROM dbo.Users WHERE Role = N'Admin' AND IsActive = 1";
            return Convert.ToInt32(DatabaseConnection.ExecuteScalar(sql));
        }

        /// <summary>
        /// Thêm tài khoản mới.
        /// </summary>
        public bool Insert(User user, out string errorMessage)
        {
            errorMessage = "";
            if (user == null)
            {
                errorMessage = "Dữ liệu tài khoản không hợp lệ.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(user.Username))
            {
                errorMessage = "Tên đăng nhập không được để trống.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 4)
            {
                errorMessage = "Mật khẩu phải có ít nhất 4 ký tự.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(user.FullName))
            {
                errorMessage = "Họ tên không được để trống.";
                return false;
            }
            if (user.Role != "Admin" && user.Role != "Staff")
            {
                errorMessage = "Quyền chỉ được phép là Admin hoặc Staff.";
                return false;
            }
            if (IsUsernameExists(user.Username))
            {
                errorMessage = "Tên đăng nhập đã tồn tại trong hệ thống.";
                return false;
            }

            string sql = @"INSERT INTO dbo.Users (Username, Password, FullName, Role, IsActive, CreatedDate)
                           VALUES (@Username, @Password, @FullName, @Role, @IsActive, GETDATE())";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", user.Username.Trim()),
                new SqlParameter("@Password", user.Password),
                new SqlParameter("@FullName", user.FullName.Trim()),
                new SqlParameter("@Role", user.Role),
                new SqlParameter("@IsActive", user.IsActive)
            };

            DatabaseConnection.ExecuteNonQuery(sql, parameters);
            return true;
        }

        /// <summary>
        /// Cập nhật thông tin tài khoản. Nếu mật khẩu để trống thì giữ nguyên mật khẩu cũ.
        /// </summary>
        public bool Update(User user, int currentUserId, out string errorMessage)
        {
            errorMessage = "";
            if (user == null || user.UserID <= 0)
            {
                errorMessage = "Vui lòng chọn tài khoản cần cập nhật.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(user.Username))
            {
                errorMessage = "Tên đăng nhập không được để trống.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(user.FullName))
            {
                errorMessage = "Họ tên không được để trống.";
                return false;
            }
            if (user.Role != "Admin" && user.Role != "Staff")
            {
                errorMessage = "Quyền chỉ được phép là Admin hoặc Staff.";
                return false;
            }
            if (IsUsernameExists(user.Username, user.UserID))
            {
                errorMessage = "Tên đăng nhập đã tồn tại ở tài khoản khác.";
                return false;
            }

            User oldUser = GetById(user.UserID);
            if (oldUser == null)
            {
                errorMessage = "Không tìm thấy tài khoản trong cơ sở dữ liệu.";
                return false;
            }

            // Không cho phép Admin tự khóa chính mình
            if (user.UserID == currentUserId && !user.IsActive)
            {
                errorMessage = "Bạn không thể tự khóa tài khoản đang đăng nhập.";
                return false;
            }

            // Không cho phép làm mất Admin hoạt động cuối cùng
            if (oldUser.IsAdmin() && oldUser.IsActive && (!user.IsActive || user.Role != "Admin"))
            {
                if (CountActiveAdmins() <= 1)
                {
                    errorMessage = "Hệ thống phải còn ít nhất 1 tài khoản Admin đang hoạt động.";
                    return false;
                }
            }

            // Nếu người dùng không nhập mật khẩu mới thì giữ mật khẩu cũ
            string passwordToSave = string.IsNullOrWhiteSpace(user.Password) ? oldUser.Password : user.Password;
            if (passwordToSave.Length < 4)
            {
                errorMessage = "Mật khẩu phải có ít nhất 4 ký tự.";
                return false;
            }

            string sql = @"UPDATE dbo.Users
                           SET Username = @Username,
                               Password = @Password,
                               FullName = @FullName,
                               Role = @Role,
                               IsActive = @IsActive
                           WHERE UserID = @UserID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", user.Username.Trim()),
                new SqlParameter("@Password", passwordToSave),
                new SqlParameter("@FullName", user.FullName.Trim()),
                new SqlParameter("@Role", user.Role),
                new SqlParameter("@IsActive", user.IsActive),
                new SqlParameter("@UserID", user.UserID)
            };

            DatabaseConnection.ExecuteNonQuery(sql, parameters);
            return true;
        }

        /// <summary>
        /// Khóa hoặc mở khóa tài khoản.
        /// </summary>
        public bool ToggleActive(int userId, int currentUserId, out string message)
        {
            message = "";
            User target = GetById(userId);
            if (target == null)
            {
                message = "Không tìm thấy tài khoản.";
                return false;
            }

            if (target.UserID == currentUserId && target.IsActive)
            {
                message = "Bạn không thể tự khóa tài khoản đang đăng nhập.";
                return false;
            }

            bool newStatus = !target.IsActive;
            if (target.IsAdmin() && target.IsActive && !newStatus && CountActiveAdmins() <= 1)
            {
                message = "Không thể khóa tài khoản Admin hoạt động cuối cùng.";
                return false;
            }

            string sql = "UPDATE dbo.Users SET IsActive = @IsActive WHERE UserID = @UserID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@IsActive", newStatus),
                new SqlParameter("@UserID", userId)
            };

            DatabaseConnection.ExecuteNonQuery(sql, parameters);
            message = newStatus ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.";
            return true;
        }
    }
}
