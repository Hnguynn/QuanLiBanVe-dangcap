using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form quan ly thong tin khach hang.
    /// Sinh vien tu hoan thien code theo Chuong 6.6 cua tai lieu huong dan thuc hanh.
    /// </summary>
    public partial class FrmCustomer : Form
    {
        // TODO: Khai bao currentUser, customerService va selectedCustomerId.

        public FrmCustomer()
        {
            InitializeComponent();
        }

        public FrmCustomer(User user) : this()
        {
            // TODO: Luu currentUser = user; khi thanh vien phu trach hoan thien FrmCustomer.
        }

        private void FrmCustomer_Load(object sender, EventArgs e)
        {
            // TODO 1: Tao cac cot cho lsvCustomer.
            // TODO 2: Goi LoadCustomers() va ClearInputs().
        }

        private void lsvCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Lay object Customer tu dong dang chon va hien thi len cac TextBox.
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // TODO: Chi cho phep nhap chu so va phim dieu khien.
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // TODO 1: Lay du lieu tu txtFullName, txtPhone, txtEmail, txtAddress.
            // TODO 2: Tao doi tuong Customer.
            // TODO 3: Goi customerService.Insert(c, out err) (kiem tra trong, SDT trung, Email hop le).
            // TODO 4: Cap nhat lsvCustomer va xoa trang o nhap.
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiem tra selectedCustomerId > 0.
            // TODO 2: Tao doi tuong Customer voi CustomerID = selectedCustomerId.
            // TODO 3: Goi customerService.Update(c, out err).
            // TODO 4: Cap nhat danh sach va hien thong bao.
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // TODO: Lam moi cac o nhap va dat selectedCustomerId = 0.
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // TODO: Goi customerService.Search(txtSearch.Text) va hien thi len lsvCustomer.
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Xoa tu khoa tim kiem va tai lai toan bo khach hang.
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Goi this.Close();
        }
    }
}
