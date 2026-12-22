using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form quản lý sự kiện (Admin: CRUD; Staff: chỉ xem & tìm kiếm).
    /// Sinh viên tự hoàn thiện code theo Chương 6.4 của tài liệu hướng dẫn thực hành.
    /// </summary>
    public partial class FrmEvent : Form
    {
        // TODO: Khai báo currentUser, eventService và selectedEventId.

        public FrmEvent()
        {
            InitializeComponent();
        }

        // TODO: Viết thêm Constructor public FrmEvent(User user) : this().

        private void FrmEvent_Load(object sender, EventArgs e)
        {
            // TODO 1: Nạp dữ liệu cho cbxEventStatus và cbxFilterStatus (Upcoming, Ongoing, Completed, Cancelled).
            // TODO 2: Định dạng CustomFormat cho dtpStartDate ("dd/MM/yyyy HH:mm") và dtpFilterDate ("dd/MM/yyyy").
            // TODO 3: Tạo các cột cho lsvEvent.
            // TODO 4: Gọi LoadEvents() và ApplyPermissions() (khóa nút thêm/sửa/xóa nếu là Staff).
        }

        private void lsvEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Lấy object Event từ dòng đang chọn (Tag) và hiển thị lên các ô nhập.
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // TODO 1: Lấy dữ liệu từ txtEventName, txtLocation, dtpStartDate, txtDescription, cbxEventStatus.
            // TODO 2: Kiểm tra dữ liệu hợp lệ.
            // TODO 3: Tạo đối tượng Event.
            // TODO 4: Gọi eventService.Insert(ev, out errorMessage).
            // TODO 5: Cập nhật danh sách lsvEvent và hiện MessageBox.
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra selectedEventId > 0.
            // TODO 2: Tạo đối tượng Event với EventID = selectedEventId.
            // TODO 3: Gọi eventService.Update(ev, out errorMessage).
            // TODO 4: Cập nhật danh sách lsvEvent và hiện thông báo.
        }

        private void btnChangeStatus_Click(object sender, EventArgs e)
        {
            // TODO: Gọi eventService.UpdateStatus(selectedEventId, cbxEventStatus.Text, out errorMessage).
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // TODO 1: Kiểm tra selectedEventId > 0 và hỏi xác nhận Yes/No.
            // TODO 2: Gọi eventService.DeleteOrCancel(selectedEventId, out message)
            //         (sự kiện đã có đơn hàng phải chuyển sang Cancelled, không được xóa).
            // TODO 3: Hiện kết quả và tải lại danh sách.
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // TODO: Xóa trắng các ô nhập và đặt selectedEventId = 0.
        }

        private void chkFilterDate_CheckedChanged(object sender, EventArgs e)
        {
            // TODO: Bật/tắt dtpFilterDate.Enabled = chkFilterDate.Checked;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // TODO: Gọi eventService.Search(txtSearch.Text, cbxFilterStatus.Text, chkFilterDate.Checked, dtpFilterDate.Value).
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Xóa bộ lọc tìm kiếm và tải lại toàn bộ sự kiện.
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Gọi this.Close();
        }
    }
}
