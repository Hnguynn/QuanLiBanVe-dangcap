using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form quan ly thong tin khach hang (ca Admin va Staff deu duoc su dung).
    /// </summary>
    public partial class FrmCustomer : Form
    {
        private User currentUser;
        private CustomerService customerService = new CustomerService();
        private int selectedCustomerId = 0;

        public FrmCustomer()
        {
            InitializeComponent();
        }

        public FrmCustomer(User user) : this()
        {
            currentUser = user;
        }

        private void FrmCustomer_Load(object sender, EventArgs e)
        {
            SetupListView();
            LoadCustomers();
            ClearInputs();
        }

        private void SetupListView()
        {
            lsvCustomer.Columns.Clear();
            lsvCustomer.Columns.Add("ID", 50);
            lsvCustomer.Columns.Add("Họ tên", 190);
            lsvCustomer.Columns.Add("Số điện thoại", 115);
            lsvCustomer.Columns.Add("Email", 175);
            lsvCustomer.Columns.Add("Địa chỉ", 220);
        }

        private void LoadCustomers(List<Customer> list = null)
        {
            try
            {
                if (list == null)
                {
                    list = customerService.GetAll();
                }

                lsvCustomer.Items.Clear();
                foreach (Customer c in list)
                {
                    ListViewItem item = new ListViewItem(c.CustomerID.ToString());
                    item.SubItems.Add(c.FullName);
                    item.SubItems.Add(c.Phone);
                    item.SubItems.Add(c.Email);
                    item.SubItems.Add(c.Address);
                    item.Tag = c;
                    lsvCustomer.Items.Add(item);
                }

                lblTotalCount.Text = "Tổng số khách hàng: " + list.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            selectedCustomerId = 0;
            txtCustomerID.Text = "";
            txtFullName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtFullName.Focus();
        }

        private void lsvCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvCustomer.SelectedItems.Count == 0)
            {
                return;
            }

            Customer c = lsvCustomer.SelectedItems[0].Tag as Customer;
            if (c == null)
            {
                return;
            }

            selectedCustomerId = c.CustomerID;
            txtCustomerID.Text = c.CustomerID.ToString();
            txtFullName.Text = c.FullName;
            txtPhone.Text = c.Phone;
            txtEmail.Text = c.Email;
            txtAddress.Text = c.Address;
        }

        // Chi cho phep nhap chu so vao o so dien thoai
        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Customer c = new Customer();
                c.FullName = txtFullName.Text.Trim();
                c.Phone = txtPhone.Text.Trim();
                c.Email = txtEmail.Text.Trim();
                c.Address = txtAddress.Text.Trim();

                string err;
                if (customerService.Insert(c, out err))
                {
                    MessageBox.Show("Thêm khách hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCustomers();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(err, "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng trong danh sách để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Customer c = new Customer();
                c.CustomerID = selectedCustomerId;
                c.FullName = txtFullName.Text.Trim();
                c.Phone = txtPhone.Text.Trim();
                c.Email = txtEmail.Text.Trim();
                c.Address = txtAddress.Text.Trim();

                string err;
                if (customerService.Update(c, out err))
                {
                    MessageBox.Show("Cập nhật thông tin khách hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCustomers();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(err, "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                List<Customer> list = customerService.Search(txtSearch.Text);
                LoadCustomers(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCustomers();
            ClearInputs();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
