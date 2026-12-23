using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form quan ly loai ve theo su kien.
    /// Sinh vien tu hoan thien code theo Chuong 6.5 cua tai lieu huong dan thuc hanh.
    /// </summary>
    public partial class FrmTicket : Form
    {
        // TODO: Khai bao currentUser, eventService, ticketService va selectedTicketTypeId.

        public FrmTicket()
        {
            InitializeComponent();
        }

        public FrmTicket(User user) : this()
        {
            // TODO: Luu currentUser = user; khi thanh vien phu trach hoan thien FrmTicket.
        }

        private void FrmTicket_Load(object sender, EventArgs e)
        {
            // TODO 1: Tao cac cot cho lsvTicket.
            // TODO 2: Nap danh sach su kien vao cbxEvent va cbxFilterEvent.
            // TODO 3: Goi LoadTickets() va ApplyPermissions() (Staff chi xem & tra cuu).
        }

        private void lsvTicket_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Lay object TicketType tu dong dang chon va hien thi len cac o nhap + chon dung su kien trong cbxEvent.
        }

        private void txtUnitPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            // TODO: Chi cho phep nhap chu so, phim dieu khien va toi da 1 dau cham '.'.
        }

        private void txtTotalQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            // TODO: Chi cho phep nhap chu so va phim dieu khien (Backspace...).
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // TODO 1: Lay Event dang chon tu cbxEvent.
            // TODO 2: Kiem tra gia ve (decimal.TryParse > 0) va tong so luong (int.TryParse > 0).
            // TODO 3: Tao doi tuong TicketType va goi ticketService.Insert(t, out err).
            // TODO 4: Tai lai LoadTickets() va xoa trang o nhap.
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiem tra selectedTicketTypeId > 0, gia ve > 0, tong SL > 0.
            // TODO 2: Tao doi tuong TicketType va goi ticketService.Update(t, out err).
            // TODO 3: Tai lai danh sach va hien thong bao.
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // TODO: Xoa trang cac o nhap va dat selectedTicketTypeId = 0.
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // TODO: Lay EventID tu cbxFilterEvent va goi ticketService.Search(txtSearch.Text, filterEventId).
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Xoa bo loc va goi LoadTickets().
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Goi this.Close();
        }
    }
}
