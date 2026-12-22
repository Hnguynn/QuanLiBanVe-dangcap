# TÀI LIỆU HƯỚNG DẪN LẬP TRÌNH CHI TIẾT (DÀNH CHO SINH VIÊN)

Tài liệu này giúp bạn hiểu toàn bộ cách chương trình hoạt động, có thể tự mở từng file code, đọc hiểu và tự tin bảo vệ đồ án trước giảng viên.

---

## PHẦN A. GIẢI THÍCH CÁC KIẾN THỨC MỚI BỔ SUNG

### 1. Kiến trúc 3 phần đơn giản (Form → Service → DatabaseConnection)

Thay vì viết toàn bộ câu lệnh SQL ngay trong sự kiện `btnAdd_Click`, chương trình tách thành 3 phần rất dễ hiểu:

1. **Form (`Forms/`)**: Chỉ lo giao diện — nhận dữ liệu từ `TextBox`/`ComboBox`, gọi phương thức của `Service`, nhận kết quả và hiển thị lên `ListView` hoặc `MessageBox`.
2. **Service (`Services/`)**: Chứa quy tắc nghiệp vụ và câu lệnh SQL (ví dụ `EventService.Insert(ev, out errorMessage)`).
3. **DatabaseConnection (`Data/DatabaseConnection.cs`)**: Class dùng chung để mở kết nối `SqlConnection` và chạy SQL bằng ADO.NET.

**Ví dụ luồng nhấn nút Thêm sự kiện (`btnAdd_Click`):**
```text
Người dùng nhập thông tin → Nhấn btnAdd
→ Chạy hàm btnAdd_Click() trong FrmEvent.cs
→ Tạo đối tượng Event ev = new Event()
→ Gán thuộc tính ev.EventName = txtEventName.Text.Trim()...
→ Gọi eventService.Insert(ev, out errorMessage)
→ EventService kiểm tra dữ liệu hợp lệ (tên rỗng, địa điểm rỗng...)
→ EventService tạo mảng SqlParameter[] và gọi DatabaseConnection.ExecuteNonQuery()
→ SQL Server lưu dòng dữ liệu mới vào bảng dbo.Events
→ Quay lại FrmEvent: hiện MessageBox và gọi LoadEvents() để tải lại ListView
```

### 2. ADO.NET, SqlParameter và `using`

- **`SqlConnection`**: Mở/đóng đường truyền tới SQL Server (đọc chuỗi kết nối từ `App.config`).
- **`SqlCommand`**: Chứa câu lệnh SQL cần chạy.
- **`SqlDataAdapter` + `DataTable`**: Dùng cho `SELECT` để đổ nhiều dòng dữ liệu vào bảng `DataTable` trong RAM.
- **`ExecuteNonQuery()`**: Dùng cho `INSERT`, `UPDATE`, `DELETE`, trả về số dòng bị ảnh hưởng.
- **`ExecuteScalar()`**: Dùng khi SQL chỉ trả về **1 giá trị duy nhất** (ví dụ `COUNT(*)`, `SUM(...)`, `SCOPE_IDENTITY()`).
- **`ExecuteReader()`**: Đọc từng dòng dữ liệu khi đang ở trong giao dịch `SqlTransaction`.
- **`SqlParameter`**: Truyền dữ liệu vào câu SQL qua `@EventName`, `@UnitPrice` thay vì nối chuỗi `+`, giúp **tránh lỗi SQL Injection** và tránh lỗi dấu nháy đơn `'`.
- **`using (...) { }`**: Đảm bảo dù code chạy xong hay bị lỗi thì `SqlConnection`/`SqlCommand` vẫn tự động đóng lại, không gây treo kết nối.

### 3. SQL Transaction (`SqlTransaction`) trong tạo đơn & hủy đơn

Khi tạo đơn hàng phải làm nhiều bước liên tiếp:
1. Kiểm tra tồn kho và đọc **giá thật từ Database**.
2. Tạo dòng mới trong `Orders`.
3. Trừ `RemainingQuantity` trong `TicketTypes`.
4. Tạo các dòng trong `OrderDetails`.
5. Tạo dòng trong `Payments` (`Pending`).

Nếu bước 3 thành công nhưng bước 4 bị lỗi mà không có Transaction thì vé đã bị trừ nhưng đơn không đủ chi tiết!  
Với `SqlTransaction`:
- Nếu tất cả đều thành công → gọi **`tran.Commit()`** để lưu vĩnh viễn.
- Nếu bất kỳ bước nào lỗi → gọi **`tran.Rollback()`** để SQL Server hoàn tác toàn bộ về như lúc chưa làm gì.

Tương tự, trong `OrderService.CancelOrder()`, ta khóa dòng đơn hàng bằng `WITH (UPDLOCK, ROWLOCK)` và chỉ hoàn vé khi câu lệnh `UPDATE Orders SET OrderStatus = N'Cancelled' WHERE OrderID = @OrderID AND OrderStatus <> N'Cancelled'` trả về **đúng 1 dòng**. Nhờ vậy nếu nhân viên bấm Hủy 2 lần thì **không bao giờ cộng trả vé 2 lần**.

### 4. API, HTTP GET, Request/Response, JSON, `HttpClient`, `async/await`

- **API (Application Programming Interface)** là "cổng giao tiếp" cho phép phần mềm WinForms hỏi thông tin từ một máy chủ khác (ví dụ cổng thanh toán).
- **HTTP GET** là phương thức gửi yêu cầu **lấy/kiểm tra dữ liệu** qua URL.  
  Ví dụ: `GET https://api.example-payment.com/api/payments/check?orderCode=ORD0001`
- **Request và Response**:
  - **Request**: Yêu cầu phần mềm gửi đi (URL + tham số `orderCode` + header `X-API-Key`).
  - **Response**: Kết quả server trả về (mã trạng thái HTTP như `200 OK`, `404 Not Found` và nội dung JSON).
- **JSON** là định dạng văn bản nhẹ, dễ đọc gồm cặp `"key": value`. Ví dụ:
  ```json
  {
    "orderCode": "ORD0001",
    "status": "SUCCESS",
    "amount": 14500000,
    "transactionId": "TXN001",
    "message": "Payment successful"
  }
  ```
- **`HttpClient`** là class có sẵn trong `System.Net.Http` dùng để gửi HTTP Request và nhận Response.
- **Deserialize JSON thành Object**: Dùng `JavaScriptSerializer` (có sẵn trong `System.Web.Extensions`) để chuyển chuỗi JSON thành đối tượng C# `PaymentApiResponse`:
  ```csharp
  JavaScriptSerializer serializer = new JavaScriptSerializer();
  PaymentApiResponse apiData = serializer.Deserialize<PaymentApiResponse>(json);
  string status = apiData.status; // Lấy trực tiếp trường "status"
  ```
- **`async / await`**: Việc gọi mạng API có thể mất vài giây. Nếu gọi đồng bộ, cả cửa sổ WinForms sẽ bị "đơ" không bấm được gì. Thêm từ khóa `async` vào hàm `btnCheckApi_Click` và `await` khi gọi API giúp giao diện vẫn mượt trong lúc chờ phản hồi từ server.

---

## PHẦN B. GIẢI THÍCH TẤT CẢ 9 FORM (ĐỦ 12 MỤC / FORM)

---

### 1. `FrmLogin` (`Forms\FrmLogin.cs`)

1. **Chức năng:** Màn hình đăng nhập đầu tiên của chương trình; kiểm tra kết nối SQL Server và xác thực tài khoản Admin/Staff.
2. **Các Control cần tạo:** `Label`, `TextBox`, `CheckBox`, `Button`, `StatusStrip`, `GroupBox`.
3. **Tên từng Control:** `lblTitle`, `lblSubTitle`, `grpLogin`, `lblUsername`, `txtUsername`, `lblPassword`, `txtPassword`, `chkShowPassword`, `btnLogin`, `btnExit`, `lblHint`, `statusStrip1`, `lblStatus`.
4. **Công dụng từng Control:** `txtUsername`/`txtPassword` nhập tài khoản; `chkShowPassword` bật/tắt ẩn mật khẩu (`UseSystemPasswordChar`); `btnLogin` xác nhận đăng nhập; `btnExit` thoát; `lblStatus` hiện trạng thái kết nối SQL Server.
5. **Event sử dụng:** `FrmLogin_Load`, `chkShowPassword_CheckedChanged`, `btnLogin_Click`, `btnExit_Click`.
6. **Khi nhấn `btnLogin`:** Chạy `btnLogin_Click()`.
7. **Lấy dữ liệu:** `txtUsername.Text.Trim()` và `txtPassword.Text`.
8. **Chuyển thành Object:** Nhận về đối tượng `User loggedInUser` từ `UserService.Login(...)`.
9. **Gọi class nào:** `DatabaseConnection.TestConnection()` và `UserService.Login()`.
10. **Truyền dữ liệu giữa Form:** `FrmMain frmMain = new FrmMain(loggedInUser);` (truyền object `User` qua constructor giống cách truyền `List<HopDong>` trong project mẫu `Form2(hd)`).
11. **Truy vấn DB ở đâu:** Trong `UserService.Login()` (câu `SELECT ... FROM dbo.Users WHERE Username = @Username AND Password = @Password`).
12. **Hiển thị kết quả:** Form này không có `ListView`; kết quả hiển thị qua `lblStatus` và `MessageBox`, đăng nhập đúng thì ẩn `FrmLogin` và mở `FrmMain`.

---

### 2. `FrmMain` (`Forms\FrmMain.cs`)

1. **Chức năng:** Màn hình menu điều hướng chính và áp dụng phân quyền Admin/Staff.
2. **Các Control cần tạo:** `Label`, `GroupBox`, `Button`, `StatusStrip`.
3. **Tên từng Control:** `lblTitle`, `lblWelcome`, `lblRoleInfo`, `lblPermissionNote`, `grpMenu`, `btnEvent`, `btnTicket`, `btnCustomer`, `btnOrder`, `btnPayment`, `btnStatistics`, `btnUser`, `btnLogout`, `btnExit`, `statusStrip1`, `lblStatusUser`, `lblStatusTime`.
4. **Công dụng:** Mỗi Button mở một Form nghiệp vụ tương ứng; `btnLogout` đăng xuất quay lại `FrmLogin`; `btnExit` thoát ứng dụng.
5. **Event sử dụng:** `FrmMain_Load`, `btnEvent_Click`, `btnTicket_Click`, `btnCustomer_Click`, `btnOrder_Click`, `btnPayment_Click`, `btnStatistics_Click`, `btnUser_Click`, `btnLogout_Click`, `btnExit_Click`.
6. **Khi nhấn Button:** Chạy event click tương ứng, tạo Form con và gọi `f.ShowDialog()`.
7. **Lấy dữ liệu:** Đọc từ biến `currentUser` đã nhận qua constructor.
8. **Chuyển Object:** Không tạo object mới; giữ nguyên `currentUser`.
9. **Gọi class nào:** Gọi mở các Form con `FrmEvent`, `FrmTicket`, `FrmCustomer`, `FrmOrder`, `FrmPayment`, `FrmStatistics`, `FrmUser`.
10. **Truyền dữ liệu giữa Form:** Truyền `currentUser` vào constructor của mọi Form con để Form con biết ai đang thao tác và kiểm tra quyền. Khi bấm `btnLogout`, gán `this.DialogResult = DialogResult.Retry;` để `FrmLogin` biết cần hiển thị lại màn hình đăng nhập.
11. **Truy vấn DB ở đâu:** `FrmMain` không truy vấn DB trực tiếp.
12. **Hiển thị dữ liệu:** Hiển thị lời chào, quyền hạn và thời gian đăng nhập lên `Label` và `StatusStrip`. Nếu `currentUser.IsAdmin()` là `false`, ẩn và khóa `btnUser`, `btnStatistics`.

---

### 3. `FrmUser` (`Forms\FrmUser.cs`)

1. **Chức năng:** Dành riêng cho Admin để thêm, sửa, tìm kiếm và khóa/mở khóa tài khoản `Admin`/`Staff`.
2. **Các Control cần tạo:** `Label`, `TextBox`, `ComboBox`, `CheckBox`, `Button`, `GroupBox`, `ListView`, `StatusStrip`.
3. **Tên từng Control:** `txtUserID`, `txtUsername`, `txtPassword`, `txtFullName`, `cbxRole`, `chkIsActive`, `lblPasswordNote`, `btnAdd`, `btnUpdate`, `btnToggleActive`, `btnClear`, `txtSearch`, `cbxFilterRole`, `btnSearch`, `btnRefresh`, `lsvUser`, `btnClose`, `lblTotalCount`.
4. **Công dụng:** Nhập thông tin tài khoản ở `grpInfo`, tìm kiếm/lọc theo quyền ở `grpSearch`, hiển thị danh sách ở `lsvUser`.
5. **Event sử dụng:** `FrmUser_Load`, `lsvUser_SelectedIndexChanged`, `btnAdd_Click`, `btnUpdate_Click`, `btnToggleActive_Click`, `btnClear_Click`, `btnSearch_Click`, `btnRefresh_Click`, `btnClose_Click`.
6. **Khi nhấn `btnAdd` / `btnUpdate` / `btnToggleActive`:** Gọi `userService.Insert()` / `userService.Update()` / `userService.ToggleActive()`.
7. **Lấy dữ liệu:** Từ `txtUsername.Text.Trim()`, `txtPassword.Text`, `txtFullName.Text.Trim()`, `cbxRole.Text`, `chkIsActive.Checked`.
8. **Chuyển Object:** Tạo `User u = new User()` rồi gán các thuộc tính.
9. **Gọi class nào:** `UserService`.
10. **Truyền dữ liệu giữa Form:** Nhận `User user` từ `FrmMain` để kiểm tra quyền Admin và tránh việc Admin tự khóa chính mình.
11. **Truy vấn DB ở đâu:** Trong `UserService` (`GetAll`, `Search`, `Insert`, `Update`, `ToggleActive`, `IsUsernameExists`).
12. **Đổ lên `ListView`:** Duyệt `foreach (User u in list)`, tạo `ListViewItem item = new ListViewItem(u.UserID.ToString())`, thêm các `SubItems` (Username, FullName, Role, Trạng thái, Ngày tạo), lưu `item.Tag = u` để khi click dòng lấy lại object `User` dễ dàng.

---

### 4. `FrmEvent` (`Forms\FrmEvent.cs`)

1. **Chức năng:** Quản lý danh sách sự kiện (Admin: thêm, sửa, đổi trạng thái, xóa/hủy; Staff: chỉ xem và tìm kiếm).
2. **Các Control cần tạo:** `Label`, `TextBox`, `ComboBox`, `DateTimePicker`, `CheckBox`, `Button`, `GroupBox`, `ListView`, `StatusStrip`.
3. **Tên từng Control:** `lblMode`, `txtEventID`, `txtEventName`, `txtLocation`, `dtpStartDate`, `cbxEventStatus`, `txtDescription`, `btnAdd`, `btnUpdate`, `btnChangeStatus`, `btnDelete`, `btnClear`, `txtSearch`, `cbxFilterStatus`, `chkFilterDate`, `dtpFilterDate`, `btnSearch`, `btnRefresh`, `lsvEvent`, `btnClose`, `lblTotalCount`.
4. **Công dụng:** Nhập thông tin sự kiện, chọn ngày tổ chức bằng `DateTimePicker`, lọc theo từ khóa/trạng thái/ngày, hiển thị danh sách ở `lsvEvent`.
5. **Event sử dụng:** `FrmEvent_Load`, `lsvEvent_SelectedIndexChanged`, `btnAdd_Click`, `btnUpdate_Click`, `btnChangeStatus_Click`, `btnDelete_Click`, `btnClear_Click`, `chkFilterDate_CheckedChanged`, `btnSearch_Click`, `btnRefresh_Click`, `btnClose_Click`.
6. **Khi nhấn `btnAdd` / `btnDelete`:** `btnAdd_Click` gọi `eventService.Insert()`; `btnDelete_Click` gọi `eventService.DeleteOrCancel()` (nếu đã có đơn hàng sẽ tự chuyển trạng thái `Cancelled`, không xóa).
7. **Lấy dữ liệu:** Từ `txtEventName.Text.Trim()`, `txtLocation.Text.Trim()`, `dtpStartDate.Value`, `txtDescription.Text.Trim()`, `cbxEventStatus.Text`.
8. **Chuyển Object:** Tạo `Event ev = new Event()` rồi gán thuộc tính.
9. **Gọi class nào:** `EventService`.
10. **Truyền dữ liệu giữa Form:** Nhận `User user` từ `FrmMain` để khóa các ô nhập và nút sửa/xóa nếu là Staff.
11. **Truy vấn DB ở đâu:** Trong `EventService` (`GetAll`, `Search`, `Insert`, `Update`, `UpdateStatus`, `HasOrders`, `DeleteOrCancel`).
12. **Đổ lên `ListView`:** Duyệt `foreach (Event ev in list)`, thêm các cột `EventID`, `EventName`, `Location`, `StartDate`, `Status`, `Description` và gán `item.Tag = ev`.

---

### 5. `FrmTicket` (`Forms\FrmTicket.cs`)

1. **Chức năng:** Quản lý các loại vé thuộc từng sự kiện (Admin: thêm, sửa; Staff: chỉ xem và lọc).
2. **Các Control cần tạo:** `Label`, `TextBox`, `ComboBox`, `Button`, `GroupBox`, `ListView`, `StatusStrip`.
3. **Tên từng Control:** `lblMode`, `txtTicketTypeID`, `cbxEvent`, `txtTicketName`, `txtUnitPrice`, `txtTotalQuantity`, `txtRemainingQuantity`, `btnAdd`, `btnUpdate`, `btnClear`, `cbxFilterEvent`, `txtSearch`, `btnSearch`, `btnRefresh`, `lsvTicket`, `btnClose`, `lblTotalCount`.
4. **Công dụng:** Chọn sự kiện từ `cbxEvent`, nhập tên loại vé, giá vé (`TryParse` sang `decimal`), tổng số lượng (`TryParse` sang `int`), xem số vé đã bán/còn lại. `KeyPress` chỉ cho gõ số.
5. **Event sử dụng:** `FrmTicket_Load`, `lsvTicket_SelectedIndexChanged`, `txtUnitPrice_KeyPress`, `txtTotalQuantity_KeyPress`, `btnAdd_Click`, `btnUpdate_Click`, `btnClear_Click`, `btnSearch_Click`, `btnRefresh_Click`, `btnClose_Click`.
6. **Khi nhấn `btnAdd` / `btnUpdate`:** Kiểm tra `decimal.TryParse` cho giá vé `> 0`, `int.TryParse` cho tổng SL `> 0`, gọi `ticketService.Insert()` / `ticketService.Update()`.
7. **Lấy dữ liệu:** Lấy `Event selectedEvent = cbxEvent.SelectedItem as Event;` để có `selectedEvent.EventID`, lấy text từ các `TextBox`.
8. **Chuyển Object:** Tạo `TicketType t = new TicketType()`.
9. **Gọi class nào:** `EventService` (để nạp danh sách sự kiện vào `ComboBox`) và `TicketService`.
10. **Truyền dữ liệu giữa Form:** Nhận `User user` từ `FrmMain` để phân quyền chỉ xem cho Staff.
11. **Truy vấn DB ở đâu:** Trong `TicketService` (`GetAll`, `Search`, `Insert`, `Update` — khi sửa luôn đọc lại DB để chặn giảm `TotalQuantity` thấp hơn số vé đã bán/đang giữ).
12. **Đổ lên `ListView`:** Duyệt `foreach (TicketType t in list)` hiển thị `TicketTypeID`, `EventName`, `EventStatus`, `TicketName`, `UnitPrice.ToString("N0")`, `TotalQuantity`, `SoldQuantity`, `RemainingQuantity`.

---

### 6. `FrmCustomer` (`Forms\FrmCustomer.cs`)

1. **Chức năng:** Quản lý thông tin khách hàng (Admin và Staff đều sử dụng được).
2. **Các Control cần tạo:** `Label`, `TextBox`, `Button`, `GroupBox`, `ListView`, `StatusStrip`.
3. **Tên từng Control:** `txtCustomerID`, `txtFullName`, `txtPhone`, `txtEmail`, `txtAddress`, `btnAdd`, `btnUpdate`, `btnClear`, `txtSearch`, `btnSearch`, `btnRefresh`, `lsvCustomer`, `btnClose`, `lblTotalCount`.
4. **Công dụng:** Nhập thông tin khách, tìm kiếm theo họ tên/SĐT/Email, hiển thị danh sách khách hàng.
5. **Event sử dụng:** `FrmCustomer_Load`, `lsvCustomer_SelectedIndexChanged`, `txtPhone_KeyPress`, `btnAdd_Click`, `btnUpdate_Click`, `btnClear_Click`, `btnSearch_Click`, `btnRefresh_Click`, `btnClose_Click`.
6. **Khi nhấn `btnAdd` / `btnUpdate`:** Gọi `customerService.Insert()` / `customerService.Update()`.
7. **Lấy dữ liệu:** Từ `txtFullName`, `txtPhone`, `txtEmail`, `txtAddress`.
8. **Chuyển Object:** Tạo `Customer c = new Customer()`.
9. **Gọi class nào:** `CustomerService`.
10. **Truyền dữ liệu giữa Form:** Nhận `User user` từ `FrmMain` hoặc `FrmOrder` (nút **Thêm KH...** ở `FrmOrder` mở `FrmCustomer` dạng `ShowDialog()`, đóng lại thì `FrmOrder` gọi `LoadCustomers()`).
11. **Truy vấn DB ở đâu:** Trong `CustomerService` (`GetAll`, `Search`, `IsPhoneExists`, `Insert`, `Update`).
12. **Đổ lên `ListView`:** Duyệt `foreach (Customer c in list)`, thêm các cột `CustomerID`, `FullName`, `Phone`, `Email`, `Address`, gán `item.Tag = c`.

---

### 7. `FrmOrder` (`Forms\FrmOrder.cs`)

1. **Chức năng:** Nghiệp vụ quan trọng nhất — chọn sự kiện/loại vé, kiểm tra tồn kho, tạo giỏ vé, tạo đơn hàng bằng SQL Transaction (`Pending`), chuyển sang `FrmPayment`, tra cứu đơn và hủy đơn hoàn vé.
2. **Các Control cần tạo:** `Label`, `TextBox`, `ComboBox`, `Button`, `GroupBox`, `ListView`, `StatusStrip`.
3. **Tên từng Control:** `cbxEvent`, `cbxTicketType`, `lblPriceInfo`, `lblRemainingInfo`, `txtQuantity`, `btnAddToCart`, `lsvCart`, `btnRemoveFromCart`, `btnClearCart`, `cbxCustomer`, `btnManageCustomer`, `lblCartTotal`, `btnCreateOrder`, `txtSearchOrder`, `cbxFilterStatus`, `btnSearchOrder`, `btnRefreshOrder`, `lsvOrders`, `lsvOrderDetails`, `btnOpenPayment`, `btnCancelOrder`, `btnClose`, `lblTotalOrders`.
4. **Công dụng:** Khối bên trái (`grpCreateOrder`) để lập đơn mới; khối bên phải (`grpOrderList`) để tra cứu đơn cũ, xem chi tiết dòng vé, mở thanh toán hoặc hủy đơn.
5. **Event sử dụng:** `FrmOrder_Load`, `cbxEvent_SelectedIndexChanged`, `cbxTicketType_SelectedIndexChanged`, `txtQuantity_KeyPress`, `btnAddToCart_Click`, `btnRemoveFromCart_Click`, `btnClearCart_Click`, `btnManageCustomer_Click`, `btnCreateOrder_Click`, `lsvOrders_SelectedIndexChanged`, `btnSearchOrder_Click`, `btnRefreshOrder_Click`, `btnOpenPayment_Click`, `btnCancelOrder_Click`, `btnClose_Click`.
6. **Khi nhấn `btnCreateOrder`:** Kiểm tra đã chọn khách hàng và giỏ không rỗng → gọi `orderService.CreateOrder()` → nếu thành công thì mở `FrmPayment(currentUser, createdOrder.OrderID)` → đóng thanh toán xong tự tải lại tồn kho và danh sách đơn.
7. **Lấy dữ liệu:** Lấy `Event`, `TicketType`, `Customer` từ các `ComboBox` (`SelectedItem as ...`), số lượng từ `int.TryParse(txtQuantity.Text)`.
8. **Chuyển Object:** Tạo các object `OrderDetail` đưa vào `List<OrderDetail> cartItems`.
9. **Gọi class nào:** `EventService`, `TicketService`, `CustomerService`, `OrderService`.
10. **Truyền dữ liệu giữa Form:** Nhận `User user` từ `FrmMain`; truyền `(currentUser, createdOrder.OrderID)` sang `FrmPayment` để Form thanh toán chọn sẵn đơn vừa tạo.
11. **Truy vấn DB ở đâu:** Trong `OrderService` (`CreateOrder` dùng `SqlTransaction` đọc giá thật từ DB và trừ tồn kho; `CancelOrder` dùng `SqlTransaction` hoàn vé đúng 1 lần; `GetAllOrders`, `SearchOrders`, `GetOrderDetails`).
12. **Đổ lên `ListView`:** Form có 3 `ListView` là `lsvCart` (đổ từ `cartItems`), `lsvOrders` (đổ từ `orderService.GetAllOrders()`), và `lsvOrderDetails` (đổ từ `orderService.GetOrderDetails(orderId)` khi chọn dòng trên `lsvOrders`).

---

### 8. `FrmPayment` (`Forms\FrmPayment.cs`)

1. **Chức năng:** Thanh toán cho đơn hàng theo 2 phương thức: Tiền mặt (Admin xác nhận) và kiểm tra qua HTTP GET API (`Demo Mode` hoặc `Real API Mode`), hiển thị lịch sử giao dịch và hủy đơn hoàn vé.
2. **Các Control cần tạo:** `Label`, `TextBox`, `ComboBox`, `RadioButton`, `Button`, `GroupBox`, `ListView`, `StatusStrip`.
3. **Tên từng Control:** `txtSearch`, `cbxFilterStatus`, `btnSearch`, `btnRefresh`, `lsvOrders`, `txtOrderCode`, `txtOrderStatus`, `txtCustomerName`, `txtAmount`, `btnCancelOrder`, `btnConfirmCash`, `lblCashNote`, `rdbDemoMode`, `rdbRealMode`, `cbxDemoScenario`, `lblRealApiConfig`, `btnCheckApi`, `txtRawJson`, `lsvPayments`, `btnClose`, `lblStatus`.
4. **Công dụng:** Chọn đơn ở `lsvOrders`, xem thông tin ở `grpOrderInfo`, xác nhận tiền mặt ở `grpCash`, kiểm tra API ở `grpApi`, xem raw JSON ở `txtRawJson`, xem lịch sử thanh toán ở `lsvPayments`.
5. **Event sử dụng:** `FrmPayment_Load`, `lsvOrders_SelectedIndexChanged`, `rdbDemoMode_CheckedChanged`, `rdbRealMode_CheckedChanged`, `btnSearch_Click`, `btnRefresh_Click`, `btnConfirmCash_Click`, `btnCheckApi_Click` (**`async void`**), `btnCancelOrder_Click`, `btnClose_Click`.
6. **Khi nhấn `btnCheckApi`:** Khóa tạm nút `btnCheckApi` → gọi `await paymentService.CheckAndProcessApiPaymentAsync(selectedOrderId, useDemoMode, demoScenario)` → hiển thị JSON vào `txtRawJson` → hiện thông báo → tải lại `lsvOrders` và `lsvPayments` → mở khóa nút trong `finally`.
7. **Lấy dữ liệu:** `selectedOrderId` từ `lsvOrders`, chế độ từ `rdbDemoMode.Checked`, kịch bản từ `cbxDemoScenario.Text`.
8. **Chuyển Object:** Bên trong `PaymentService`, `JavaScriptSerializer` chuyển JSON thành `PaymentApiResponse`, kết quả trả về cho Form là đối tượng `PaymentCheckResult`.
9. **Gọi class nào:** `OrderService` và `PaymentService`.
10. **Truyền dữ liệu giữa Form:** Có 2 constructor: `FrmPayment(User user)` (mở từ `FrmMain`) và `FrmPayment(User user, int orderIdToSelect)` (mở từ `FrmOrder` để tự chọn sẵn đơn hàng).
11. **Truy vấn DB ở đâu:** Trong `PaymentService` (`ConfirmCashPayment`, `CheckAndProcessApiPaymentAsync` → `UpdateOrderPaymentFromApi`, `GetPaymentsByOrderId`).
12. **Đổ lên `ListView`:** `lsvOrders` hiển thị mã đơn, khách, tổng tiền, trạng thái; `lsvPayments` hiển thị các giao dịch `Payment` của đơn đang chọn (ID, Method, Amount, Status, TransactionID, Date, Note).

---

### 9. `FrmStatistics` (`Forms\FrmStatistics.cs`)

1. **Chức năng:** Dành riêng cho Admin xem báo cáo tổng quan và doanh thu theo từng sự kiện.
2. **Các Control cần tạo:** `Label`, `GroupBox`, `ListView`, `Button`, `StatusStrip`.
3. **Tên từng Control:** `lblTotalEventsVal`, `lblTotalSoldVal`, `lblTotalRemainingVal`, `lblTotalOrdersVal`, `lblTotalRevenueVal`, `lblTotalRefundedVal`, `lblNote`, `lsvRevenueByEvent`, `btnRefresh`, `btnClose`, `lblUpdatedTime`.
4. **Công dụng:** Hiển thị 6 chỉ số tổng quan (tách riêng doanh thu `Success` và tiền hoàn `Refunded`) và bảng doanh thu theo từng sự kiện.
5. **Event sử dụng:** `FrmStatistics_Load`, `btnRefresh_Click`, `btnClose_Click`.
6. **Khi nhấn `btnRefresh`:** Gọi `LoadStatistics()` để truy vấn lại số liệu mới nhất từ SQL Server.
7. **Lấy dữ liệu:** Không cần nhập liệu; tự lấy trực tiếp từ `StatisticsService`.
8. **Chuyển Object:** Danh sách `List<EventRevenueReport>` từ `GetRevenueByEvent()`.
9. **Gọi class nào:** `StatisticsService`.
10. **Truyền dữ liệu giữa Form:** Nhận `User user` từ `FrmMain` để kiểm tra quyền Admin.
11. **Truy vấn DB ở đâu:** Trong `StatisticsService` dùng `COUNT`, `SUM`, `GROUP BY`, `EXISTS`.
12. **Đổ lên `ListView`:** Duyệt `foreach (EventRevenueReport r in list)` đổ các cột `EventID`, `EventName`, `StartDate`, `Status`, `TicketsSold`, `TicketsRemaining`, `Revenue.ToString("N0")`.

---

## PHẦN C. TÓM TẮT CÁC CLASS MODEL & SERVICE

### 1. Models (`Models\`)
- `User.cs`: Thuộc tính tài khoản (`UserID`, `Username`, `Password`, `FullName`, `Role`, `IsActive`, `CreatedDate`), hàm `IsAdmin()`.
- `Event.cs`: Thuộc tính sự kiện (`EventID`, `EventName`, `Location`, `StartDate`, `Description`, `Status`), ghi đè `ToString()`.
- `TicketType.cs`: Thuộc tính loại vé (`TicketTypeID`, `EventID`, `TicketName`, `UnitPrice`, `TotalQuantity`, `RemainingQuantity`), thuộc tính tính toán `SoldQuantity`.
- `Customer.cs`: Thuộc tính khách hàng (`CustomerID`, `FullName`, `Phone`, `Email`, `Address`).
- `Order.cs`: Thuộc tính đơn hàng (`OrderID`, `OrderCode`, `CustomerID`, `CreatedByUserID`, `CreatedDate`, `TotalAmount`, `OrderStatus`).
- `OrderDetail.cs`: Thuộc tính chi tiết đơn (`OrderDetailID`, `OrderID`, `TicketTypeID`, `Quantity`, `UnitPrice`, `SubTotal`).
- `Payment.cs`: Thuộc tính giao dịch (`PaymentID`, `OrderID`, `PaymentMethod`, `Amount`, `PaymentDate`, `TransactionID`, `PaymentStatus`, `Note`).
- `PaymentApiResponse.cs`: Hứng dữ liệu JSON từ API (`orderCode`, `status`, `amount`, `transactionId`, `message`) + class `PaymentCheckResult`.
- `EventRevenueReport.cs`: Dòng dữ liệu thống kê doanh thu theo từng sự kiện.

### 2. Data (`Data\`)
- `DatabaseConnection.cs`: `GetConnection()`, `TestConnection()`, `ExecuteQuery()`, `ExecuteNonQuery()`, `ExecuteScalar()`.

### 3. Services (`Services\`)
- `UserService.cs`: `Login()`, `GetAll()`, `GetById()`, `Search()`, `IsUsernameExists()`, `Insert()`, `Update()`, `ToggleActive()`.
- `EventService.cs`: `GetAll()`, `GetAvailableForSale()`, `GetById()`, `Search()`, `Insert()`, `Update()`, `UpdateStatus()`, `HasOrders()`, `DeleteOrCancel()`.
- `TicketService.cs`: `GetAll()`, `GetByEventId()`, `GetById()`, `Search()`, `Insert()`, `Update()`.
- `CustomerService.cs`: `IsValidEmail()`, `GetAll()`, `GetById()`, `Search()`, `IsPhoneExists()`, `Insert()`, `Update()`.
- `OrderService.cs`: `GetAllOrders()`, `SearchOrders()`, `GetOrderById()`, `GetOrderByCode()`, `GetOrderDetails()`, `CreateOrder()` (`SqlTransaction`), `CancelOrder()` (`SqlTransaction`, chống hoàn vé 2 lần).
- `PaymentService.cs`: `GetApiMode()`, `GetApiBaseUrl()`, `GetApiCheckEndpoint()`, `GetApiKey()`, `GetApiTimeoutSeconds()`, `GetPaymentsByOrderId()`, `GetAllPayments()`, `ConfirmCashPayment()`, `CheckAndProcessApiPaymentAsync()`, `DeserializePaymentJson()`.
- `StatisticsService.cs`: `GetTotalEvents()`, `GetTotalTicketsSold()`, `GetTotalTicketsRemaining()`, `GetTotalOrders()`, `GetTotalSuccessfulRevenue()`, `GetTotalRefundedAmount()`, `GetRevenueByEvent()`.
