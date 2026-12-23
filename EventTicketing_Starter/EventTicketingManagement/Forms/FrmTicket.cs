using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form quản lý loại vé theo sự kiện.
    /// Sinh viên tự hoàn thiện code theo Chương 6.5 của tài liệu hướng dẫn thực hành.
    /// </summary>
    public partial class FrmTicket : Form
    {
        // TODO: Khai báo currentUser, eventService, ticketService và selectedTicketTypeId.

        public FrmTicket()
        {
            InitializeComponent();
        }

        public FrmTicket(User user) : this()
        {
            // TODO: Lưu currentUser = user; khi thành viên phụ trách hoàn thiện FrmTicket.
        }

        private void FrmTicket_Load(object sender, EventArgs e)
        {
            // TODO 1: Tạo các cột cho lsvTicket.
            // TODO 2: Nạp danh sách sự kiện vào cbxEvent và cbxFilterEvent.
            // TODO 3: Gọi LoadTickets() và ApplyPermissions() (Staff chỉ xem & tra cứu).
        }

        private void lsvTicket_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Lấy object TicketType từ dòng đang chọn và hiển thị lên các ô nhập + chọn đúng sự kiện trong cbxEvent.
        }

        private void txtUnitPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            // TODO: Chỉ cho phép nhập chữ số, phím điều khiển và tối đa 1 dấu chấm '.'.
        }

        private void txtTotalQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            // TODO: Chỉ cho phép nhập chữ số và phím điều khiển (Backspace...).
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // TODO 1: Lấy Event đang chọn từ cbxEvent.
            // TODO 2: Kiểm tra giá vé (decimal.TryParse > 0) và tổng số lượng (int.TryParse > 0).
            // TODO 3: Tạo đối tượng TicketType và gọi ticketService.Insert(t, out err).
            // TODO 4: Tải lại LoadTickets() và xóa trắng ô nhập.
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra selectedTicketTypeId > 0, giá vé > 0, tổng SL > 0.
            // TODO 2: Tạo đối tượng TicketType và gọi ticketService.Update(t, out err).
            // TODO 3: Tải lại danh sách và hiện thông báo.
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // TODO: Xóa trắng các ô nhập và đặt selectedTicketTypeId = 0.
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // TODO: Lấy EventID từ cbxFilterEvent và gọi ticketService.Search(txtSearch.Text, filterEventId).
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Xóa bộ lọc và gọi LoadTickets().
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Gọi this.Close();
        }
    }
}
