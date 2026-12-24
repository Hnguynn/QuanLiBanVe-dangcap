using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;

namespace EventTicketingManagement.Forms
{
    /// <summary>
    /// Form quan ly loai ve theo su kien.
    /// Admin: Them, sua loai ve.
    /// Staff: Chi xem va tra cuu loai ve.
    /// </summary>
    public partial class FrmTicket : Form
    {
        private User currentUser;
        private EventService eventService = new EventService();
        private TicketService ticketService = new TicketService();
        private int selectedTicketTypeId = 0;

        public FrmTicket()
        {
            InitializeComponent();
        }

        public FrmTicket(User user) : this()
        {
            currentUser = user;
        }

        private void FrmTicket_Load(object sender, EventArgs e)
        {
            SetupListView();
            LoadEventComboBoxes();
            LoadTickets();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            bool isAdmin = currentUser != null && currentUser.IsAdmin();
            if (!isAdmin)
            {
                cbxEvent.Enabled = false;
                txtTicketName.ReadOnly = true;
                txtUnitPrice.ReadOnly = true;
                txtTotalQuantity.ReadOnly = true;
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                lblMode.Text = "Chế độ Staff: Chỉ xem và tra cứu loại vé.";
            }
            else
            {
                lblMode.Text = "Chế độ Admin: Thêm và cập nhật thông tin loại vé.";
            }
        }

        private void SetupListView()
        {
            lsvTicket.Columns.Clear();
            lsvTicket.Columns.Add("ID", 45);
            lsvTicket.Columns.Add("Sự kiện", 215);
            lsvTicket.Columns.Add("Trạng thái SK", 95);
            lsvTicket.Columns.Add("Loại vé", 110);
            lsvTicket.Columns.Add("Giá vé (VNĐ)", 115);
            lsvTicket.Columns.Add("Tổng SL", 75);
            lsvTicket.Columns.Add("Đã bán/giữ", 80);
            lsvTicket.Columns.Add("Còn lại", 75);
        }

        private void LoadEventComboBoxes()
        {
            try
            {
                List<Event> events = eventService.GetAll();

                cbxEvent.Items.Clear();
                foreach (Event ev in events)
                {
                    cbxEvent.Items.Add(ev);
                }
                if (cbxEvent.Items.Count > 0)
                {
                    cbxEvent.SelectedIndex = 0;
                }

                // ComboBox loc co them muc Tat ca su kien (EventID = 0)
                cbxFilterEvent.Items.Clear();
                Event allItem = new Event();
                allItem.EventID = 0;
                allItem.EventName = "-- Tất cả sự kiện --";
                cbxFilterEvent.Items.Add(allItem);

                foreach (Event ev in events)
                {
                    cbxFilterEvent.Items.Add(ev);
                }
                cbxFilterEvent.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sự kiện: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTickets(List<TicketType> list = null)
        {
            try
            {
                if (list == null)
                {
                    list = ticketService.GetAll();
                }

                lsvTicket.Items.Clear();
                foreach (TicketType t in list)
                {
                    ListViewItem item = new ListViewItem(t.TicketTypeID.ToString());
                    item.SubItems.Add(t.EventName);
                    item.SubItems.Add(t.EventStatus);
                    item.SubItems.Add(t.TicketName);
                    item.SubItems.Add(t.UnitPrice.ToString("N0"));
                    item.SubItems.Add(t.TotalQuantity.ToString());
                    item.SubItems.Add(t.SoldQuantity.ToString());
                    item.SubItems.Add(t.RemainingQuantity.ToString());
                    item.Tag = t;
                    lsvTicket.Items.Add(item);
                }

                lblTotalCount.Text = "Tổng số loại vé: " + list.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách loại vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            selectedTicketTypeId = 0;
            txtTicketTypeID.Text = "";
            txtTicketName.Text = "";
            txtUnitPrice.Text = "";
            txtTotalQuantity.Text = "";
            txtRemainingQuantity.Text = "";
            if (cbxEvent.Items.Count > 0)
            {
                cbxEvent.SelectedIndex = 0;
            }
            txtTicketName.Focus();
        }

        private void lsvTicket_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvTicket.SelectedItems.Count == 0)
            {
                return;
            }

            TicketType t = lsvTicket.SelectedItems[0].Tag as TicketType;
            if (t == null)
            {
                return;
            }

            selectedTicketTypeId = t.TicketTypeID;
            txtTicketTypeID.Text = t.TicketTypeID.ToString();
            txtTicketName.Text = t.TicketName;
            txtUnitPrice.Text = t.UnitPrice.ToString("0.##");
            txtTotalQuantity.Text = t.TotalQuantity.ToString();
            txtRemainingQuantity.Text = t.RemainingQuantity.ToString();

            for (int i = 0; i < cbxEvent.Items.Count; i++)
            {
                Event ev = cbxEvent.Items[i] as Event;
                if (ev != null && ev.EventID == t.EventID)
                {
                    cbxEvent.SelectedIndex = i;
                    break;
                }
            }
        }

        // Chi cho phep nhap so nguyen vao o tong so luong
        private void txtTotalQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Chi cho phep nhap so va toi da 1 dau cham thap phan vao o gia ve
        private void txtUnitPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                if (e.KeyChar != '.' || txtUnitPrice.Text.Contains("."))
                {
                    e.Handled = true;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Event selectedEvent = cbxEvent.SelectedItem as Event;
            if (selectedEvent == null)
            {
                MessageBox.Show("Vui lòng chọn sự kiện.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal unitPrice;
            if (!decimal.TryParse(txtUnitPrice.Text.Trim(), out unitPrice) || unitPrice <= 0)
            {
                MessageBox.Show("Giá vé phải là số lớn hơn 0.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnitPrice.Focus();
                return;
            }

            int totalQuantity;
            if (!int.TryParse(txtTotalQuantity.Text.Trim(), out totalQuantity) || totalQuantity <= 0)
            {
                MessageBox.Show("Tổng số lượng vé phải là số nguyên dương.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTotalQuantity.Focus();
                return;
            }

            try
            {
                TicketType t = new TicketType();
                t.EventID = selectedEvent.EventID;
                t.TicketName = txtTicketName.Text.Trim();
                t.UnitPrice = unitPrice;
                t.TotalQuantity = totalQuantity;

                string err;
                if (ticketService.Insert(t, out err))
                {
                    MessageBox.Show("Thêm loại vé thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTickets();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(err, "Không thể thêm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm loại vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedTicketTypeId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một loại vé trong danh sách để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Event selectedEvent = cbxEvent.SelectedItem as Event;
            if (selectedEvent == null)
            {
                MessageBox.Show("Vui lòng chọn sự kiện.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal unitPrice;
            if (!decimal.TryParse(txtUnitPrice.Text.Trim(), out unitPrice) || unitPrice <= 0)
            {
                MessageBox.Show("Giá vé phải là số lớn hơn 0.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnitPrice.Focus();
                return;
            }

            int totalQuantity;
            if (!int.TryParse(txtTotalQuantity.Text.Trim(), out totalQuantity) || totalQuantity <= 0)
            {
                MessageBox.Show("Tổng số lượng vé phải là số nguyên dương.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTotalQuantity.Focus();
                return;
            }

            try
            {
                TicketType t = new TicketType();
                t.TicketTypeID = selectedTicketTypeId;
                t.EventID = selectedEvent.EventID;
                t.TicketName = txtTicketName.Text.Trim();
                t.UnitPrice = unitPrice;
                t.TotalQuantity = totalQuantity;

                string err;
                if (ticketService.Update(t, out err))
                {
                    MessageBox.Show("Cập nhật loại vé thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTickets();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(err, "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật loại vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                int filterEventId = 0;
                Event selectedFilter = cbxFilterEvent.SelectedItem as Event;
                if (selectedFilter != null)
                {
                    filterEventId = selectedFilter.EventID;
                }

                List<TicketType> list = ticketService.Search(txtSearch.Text, filterEventId);
                LoadTickets(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm loại vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            if (cbxFilterEvent.Items.Count > 0)
            {
                cbxFilterEvent.SelectedIndex = 0;
            }
            LoadTickets();
            ClearInputs();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
