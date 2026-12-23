namespace EventTicketingManagement.Models
{
    /// <summary>
    /// Lop dai dien cho Khach hang mua ve.
    /// Anh xa voi bang dbo.Customers trong SQL Server.
    /// </summary>
    public class Customer
    {
        public int CustomerID { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public Customer()
        {
            FullName = "";
            Phone = "";
            Email = "";
            Address = "";
        }

        public override string ToString()
        {
            return FullName + " - " + Phone;
        }
    }
}
