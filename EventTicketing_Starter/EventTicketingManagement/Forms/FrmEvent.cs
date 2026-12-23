using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form quan ly su kien.
    /// Admin: Them, sua, doi trang thai, xoa/huy su kien.
    /// Staff: Chi xem danh sach va tim kiem.
    /// </summary>
    public partial class FrmEvent : Form
    {
        private User currentUser;
        private EventService eventService = new EventService();
        private int selectedEventId = 0;

        public FrmEvent()
        {
            InitializeComponent();
        }

        public FrmEvent(User user) : this()
        {
            currentUser = user;
        }

        private void FrmEvent_Load(object sender, EventArgs e)
        {
            cbxEventStatus.Items.AddRange(new object[] { "Upcoming", "Ongoing", "Completed", "Cancelled" });
            cbxEventStatus.SelectedIndex = 0;

            cbxFilterStatus.Items.AddRange(new object[] { "All", "Upcoming", "Ongoing", "Completed", "Cancelled" });
            cbxFilterStatus.SelectedIndex = 0;

            dtpStartDate.Format = DateTimePickerFormat.Custom;
            dtpStartDate.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFilterDate.Format = DateTimePickerFormat.Custom;
            dtpFilterDate.CustomFormat = "dd/MM/yyyy";
            dtpFilterDate.Enabled = false;

            SetupListView();
            LoadEvents();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            bool isAdmin = currentUser != null && currentUser.IsAdmin();
            if (!isAdmin)
            {
                txtEventName.ReadOnly = true;
                txtLocation.ReadOnly = true;
                txtDescription.ReadOnly = true;
                dtpStartDate.Enabled = false;
                cbxEventStatus.Enabled = false;

                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                btnChangeStatus.Enabled = false;

                lblMode.Text = "Chế độ Staff: Chỉ xem và tra cứu sự kiện.";
            }
            else
            {
                lblMode.Text = "Chế độ Admin: Toàn quyền quản lý sự kiện.";
            }
        }

        private void SetupListView()
        {
            lsvEvent.Columns.Clear();
            lsvEvent.Columns.Add("ID", 45);
            lsvEvent.Columns.Add("Tên sự kiện", 210);
            lsvEvent.Columns.Add("Địa điểm", 130);
            lsvEvent.Columns.Add("Ngày tổ chức", 125);
            lsvEvent.Columns.Add("Trạng thái", 95);
            lsvEvent.Columns.Add("Mô tả", 200);
        }

        private void LoadEvents(List<Event> list = null)
        {
            try
            {
                if (list == null)
                {
                    list = eventService.GetAll();
                }

                lsvEvent.Items.Clear();
                foreach (Event ev in list)
                {
                    ListViewItem item = new ListViewItem(ev.EventID.ToString());
                    item.SubItems.Add(ev.EventName);
                    item.SubItems.Add(ev.Location);
                    item.SubItems.Add(ev.StartDate.ToString("dd/MM/yyyy HH:mm"));
                    item.SubItems.Add(ev.Status);
                    item.SubItems.Add(ev.Description);
                    item.Tag = ev;
                    lsvEvent.Items.Add(item);
                }

                lblTotalCount.Text = "Tổng số sự kiện: " + list.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sự kiện: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            selectedEventId = 0;
            txtEventID.Text = "";
            txtEventName.Text = "";
            txtLocation.Text = "";
            txtDescription.Text = "";
            dtpStartDate.Value = DateTime.Now.AddDays(7);
            cbxEventStatus.SelectedIndex = 0;
            txtEventName.Focus();
        }

        private void lsvEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvEvent.SelectedItems.Count == 0)
            {
                return;
            }

            Event ev = lsvEvent.SelectedItems[0].Tag as Event;
            if (ev == null)
            {
                return;
            }

            selectedEventId = ev.EventID;
            txtEventID.Text = ev.EventID.ToString();
            txtEventName.Text = ev.EventName;
            txtLocation.Text = ev.Location;
            dtpStartDate.Value = ev.StartDate;
            txtDescription.Text = ev.Description;
            cbxEventStatus.SelectedItem = ev.Status;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lay du lieu tu cac Control tren Form
                Event ev = new Event();
                ev.EventName = txtEventName.Text.Trim();
                ev.Location = txtLocation.Text.Trim();
                ev.StartDate = dtpStartDate.Value;
                ev.Description = txtDescription.Text.Trim();
                ev.Status = cbxEventStatus.Text;

                // 2. Goi EventService.Insert() de kiem tra va luu vao SQL Server
                string errorMessage;
                if (eventService.Insert(ev, out errorMessage))
                {
                    MessageBox.Show("Thêm sự kiện thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEvents();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(errorMessage, "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sự kiện: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedEventId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một sự kiện trong danh sách để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Event ev = new Event();
                ev.EventID = selectedEventId;
                ev.EventName = txtEventName.Text.Trim();
                ev.Location = txtLocation.Text.Trim();
                ev.StartDate = dtpStartDate.Value;
                ev.Description = txtDescription.Text.Trim();
                ev.Status = cbxEventStatus.Text;

                string errorMessage;
                if (eventService.Update(ev, out errorMessage))
                {
                    MessageBox.Show("Cập nhật sự kiện thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEvents();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(errorMessage, "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật sự kiện: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChangeStatus_Click(object sender, EventArgs e)
        {
            if (selectedEventId <= 0)
            {
                MessageBox.Show("Vui lòng chọn sự kiện cần đổi trạng thái.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string errorMessage;
                if (eventService.UpdateStatus(selectedEventId, cbxEventStatus.Text, out errorMessage))
                {
                    MessageBox.Show("Đã đổi trạng thái sự kiện sang '" + cbxEventStatus.Text + "'.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEvents();
                }
                else
                {
                    MessageBox.Show(errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi trạng thái: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedEventId <= 0)
            {
                MessageBox.Show("Vui lòng chọn sự kiện cần xóa / hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa sự kiện này?\n(Lưu ý: Nếu sự kiện đã có đơn hàng, hệ thống sẽ chuyển trạng thái sang 'Cancelled' thay vì xóa.)",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string message;
                if (eventService.DeleteOrCancel(selectedEventId, out message))
                {
                    MessageBox.Show(message, "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEvents();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(message, "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa/hủy sự kiện: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void chkFilterDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpFilterDate.Enabled = chkFilterDate.Checked;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                List<Event> list = eventService.Search(
                    txtSearch.Text,
                    cbxFilterStatus.Text,
                    chkFilterDate.Checked,
                    dtpFilterDate.Value);
                LoadEvents(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm sự kiện: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cbxFilterStatus.SelectedIndex = 0;
            chkFilterDate.Checked = false;
            LoadEvents();
            ClearInputs();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
