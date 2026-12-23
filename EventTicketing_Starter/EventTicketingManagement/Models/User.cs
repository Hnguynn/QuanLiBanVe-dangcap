using System;

namespace EventTicketingManagement.Models
{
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
            return Role == "Admin";
        }

        public override string ToString()
        {
            return Username + " (" + Role + ")";
        }
    }
}
