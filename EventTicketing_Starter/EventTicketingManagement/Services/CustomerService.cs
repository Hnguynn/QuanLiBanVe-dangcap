using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EventTicketingManagement.Data;
using EventTicketingManagement.Models;

namespace EventTicketingManagement.Services
{
    /// <summary>
    /// Class xu ly cac nghiep vu lien quan den Khach hang (Customers).
    /// </summary>
    public class CustomerService
    {
        private Customer MapRowToCustomer(DataRow row)
        {
            Customer c = new Customer();
            c.CustomerID = Convert.ToInt32(row["CustomerID"]);
            c.FullName = row["FullName"].ToString();
            c.Phone = row["Phone"].ToString();
            c.Email = row["Email"] == DBNull.Value ? "" : row["Email"].ToString();
            c.Address = row["Address"] == DBNull.Value ? "" : row["Address"].ToString();
            return c;
        }

        /// <summary>
        /// Kiem tra dinh dang email o muc co ban (cho phep de trong email).
        /// </summary>
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return true;
            }

            string trimmed = email.Trim();
            int atIndex = trimmed.IndexOf('@');
            int dotIndex = trimmed.LastIndexOf('.');

            if (trimmed.Contains(" "))
            {
                return false;
            }
            if (atIndex <= 0)
            {
                return false;
            }
            if (dotIndex <= atIndex + 1)
            {
                return false;
            }
            if (dotIndex >= trimmed.Length - 1)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Lay toan bo danh sach khach hang.
        /// </summary>
        public List<Customer> GetAll()
        {
            List<Customer> list = new List<Customer>();
            string sql = @"SELECT CustomerID, FullName, Phone, Email, Address
                           FROM dbo.Customers
                           ORDER BY CustomerID DESC";

            DataTable table = DatabaseConnection.ExecuteQuery(sql);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToCustomer(row));
            }
            return list;
        }

        /// <summary>
        /// Lay thong tin mot khach hang theo CustomerID.
        /// </summary>
        public Customer GetById(int customerId)
        {
            string sql = @"SELECT CustomerID, FullName, Phone, Email, Address
                           FROM dbo.Customers
                           WHERE CustomerID = @CustomerID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@CustomerID", customerId)
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            if (table.Rows.Count == 0)
            {
                return null;
            }
            return MapRowToCustomer(table.Rows[0]);
        }

        /// <summary>
        /// Tim kiem khach hang theo ho ten, so dien thoai hoac email.
        /// </summary>
        public List<Customer> Search(string keyword)
        {
            List<Customer> list = new List<Customer>();
            string kw = keyword == null ? "" : keyword.Trim();

            string sql = @"SELECT CustomerID, FullName, Phone, Email, Address
                           FROM dbo.Customers
                           WHERE @Keyword = N''
                              OR FullName LIKE @LikeKeyword
                              OR Phone LIKE @LikeKeyword
                              OR Email LIKE @LikeKeyword
                           ORDER BY CustomerID DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Keyword", kw),
                new SqlParameter("@LikeKeyword", "%" + kw + "%")
            };

            DataTable table = DatabaseConnection.ExecuteQuery(sql, parameters);
            foreach (DataRow row in table.Rows)
            {
                list.Add(MapRowToCustomer(row));
            }
            return list;
        }

        /// <summary>
        /// Kiem tra so dien thoai da ton tai trong he thong chua.
        /// </summary>
        public bool IsPhoneExists(string phone, int excludeCustomerId = 0)
        {
            string sql = @"SELECT COUNT(*) FROM dbo.Customers
                           WHERE Phone = @Phone AND CustomerID <> @ExcludeID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Phone", phone.Trim()),
                new SqlParameter("@ExcludeID", excludeCustomerId)
            };

            int count = Convert.ToInt32(DatabaseConnection.ExecuteScalar(sql, parameters));
            return count > 0;
        }

        /// <summary>
        /// Them khach hang moi.
        /// </summary>
        public bool Insert(Customer customer, out string errorMessage)
        {
            errorMessage = "";
            if (customer == null)
            {
                errorMessage = "Dữ liệu khách hàng không hợp lệ.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(customer.FullName))
            {
                errorMessage = "Họ tên khách hàng không được để trống.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(customer.Phone))
            {
                errorMessage = "Số điện thoại không được để trống.";
                return false;
            }
            if (!IsValidEmail(customer.Email))
            {
                errorMessage = "Định dạng Email không hợp lệ (ví dụ: ten@gmail.com).";
                return false;
            }
            if (IsPhoneExists(customer.Phone))
            {
                errorMessage = "Số điện thoại này đã tồn tại trong hệ thống.";
                return false;
            }

            string sql = @"INSERT INTO dbo.Customers (FullName, Phone, Email, Address)
                           VALUES (@FullName, @Phone, @Email, @Address)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@FullName", customer.FullName.Trim()),
                new SqlParameter("@Phone", customer.Phone.Trim()),
                new SqlParameter("@Email", customer.Email == null ? "" : customer.Email.Trim()),
                new SqlParameter("@Address", customer.Address == null ? "" : customer.Address.Trim())
            };

            DatabaseConnection.ExecuteNonQuery(sql, parameters);
            return true;
        }

        /// <summary>
        /// Cap nhat thong tin khach hang.
        /// </summary>
        public bool Update(Customer customer, out string errorMessage)
        {
            errorMessage = "";
            if (customer == null || customer.CustomerID <= 0)
            {
                errorMessage = "Vui lòng chọn khách hàng cần sửa.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(customer.FullName))
            {
                errorMessage = "Họ tên khách hàng không được để trống.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(customer.Phone))
            {
                errorMessage = "Số điện thoại không được để trống.";
                return false;
            }
            if (!IsValidEmail(customer.Email))
            {
                errorMessage = "Định dạng Email không hợp lệ (ví dụ: ten@gmail.com).";
                return false;
            }
            if (IsPhoneExists(customer.Phone, customer.CustomerID))
            {
                errorMessage = "Số điện thoại này đã thuộc về khách hàng khác.";
                return false;
            }

            string sql = @"UPDATE dbo.Customers
                           SET FullName = @FullName,
                               Phone = @Phone,
                               Email = @Email,
                               Address = @Address
                           WHERE CustomerID = @CustomerID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@FullName", customer.FullName.Trim()),
                new SqlParameter("@Phone", customer.Phone.Trim()),
                new SqlParameter("@Email", customer.Email == null ? "" : customer.Email.Trim()),
                new SqlParameter("@Address", customer.Address == null ? "" : customer.Address.Trim()),
                new SqlParameter("@CustomerID", customer.CustomerID)
            };

            int rows = DatabaseConnection.ExecuteNonQuery(sql, parameters);
            if (rows == 0)
            {
                errorMessage = "Không tìm thấy khách hàng để cập nhật.";
                return false;
            }
            return true;
        }
    }
}
