using System;

namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lớp đại diện cho tài khoản người dùng (Admin hoặc Staff).
    /// Ánh xạ với bảng dbo.Users trong SQL Server.
    /// </summary>
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        public User()
        {
            Username = "";
            Password = "";
            FullName = "";
            Role = "Staff";
            IsActive = true;
            CreatedDate = DateTime.Now;
        }

        public bool IsAdmin()
        {
            return string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return Username + " - " + FullName + " (" + Role + ")";
        }
    }
}
