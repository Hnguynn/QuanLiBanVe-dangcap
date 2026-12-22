# HƯỚNG DẪN CÀI ĐẶT, CẤU HÌNH VÀ CHẠY CHƯƠNG TRÌNH

**Dự án:** Event Ticketing Management System (Hệ thống Quản lý và Bán vé Sự kiện)  
**Công nghệ:** C# Windows Forms (.NET Framework 4.7.2) + Microsoft SQL Server (ADO.NET)

---

## 1. Cấu trúc thư mục bàn giao

```text
Ticket System/
├── Database.sql                        # Script tạo Database EventTicketingDB & dữ liệu mẫu
├── EventTicketingManagement.sln        # File Solution mở bằng Visual Studio
├── HUONG_DAN_CAI_DAT_VA_CHAY.md        # Tài liệu này
├── HUONG_DAN_LAP_TRINH_CHI_TIET.md     # Giải thích kiến thức mới, 9 Form (12 mục/Form), Models & Services
└── EventTicketingManagement/
    ├── EventTicketingManagement.csproj
    ├── App.config                      # Cấu hình chuỗi kết nối SQL Server & API thanh toán
    ├── Program.cs                      # Điểm bắt đầu chạy ứng dụng (mở FrmLogin)
    ├── Data/
    │   └── DatabaseConnection.cs
    ├── Models/
    │   ├── User.cs
    │   ├── Event.cs
    │   ├── TicketType.cs
    │   ├── Customer.cs
    │   ├── Order.cs
    │   ├── OrderDetail.cs
    │   ├── Payment.cs
    │   ├── PaymentApiResponse.cs
    │   └── EventRevenueReport.cs
    ├── Services/
    │   ├── UserService.cs
    │   ├── EventService.cs
    │   ├── TicketService.cs
    │   ├── CustomerService.cs
    │   ├── OrderService.cs
    │   ├── PaymentService.cs
    │   └── StatisticsService.cs
    └── Forms/
        ├── FrmLogin.cs (.Designer.cs, .resx)
        ├── FrmMain.cs (.Designer.cs, .resx)
        ├── FrmUser.cs (.Designer.cs, .resx)
        ├── FrmEvent.cs (.Designer.cs, .resx)
        ├── FrmTicket.cs (.Designer.cs, .resx)
        ├── FrmCustomer.cs (.Designer.cs, .resx)
        ├── FrmOrder.cs (.Designer.cs, .resx)
        ├── FrmPayment.cs (.Designer.cs, .resx)
        └── FrmStatistics.cs (.Designer.cs, .resx)
```

> **Lưu ý:** Toàn bộ thư viện đều có sẵn trong `.NET Framework 4.7.2` (`System.Configuration`, `System.Net.Http`, `System.Web.Extensions`). **Không cần cài thêm bất kỳ NuGet Package nào.**

---

## 2. Hướng dẫn tạo Database bằng SQL Server Management Studio (SSMS)

1. Mở **SQL Server Management Studio (SSMS)**.
2. Kết nối tới SQL Server trên máy (ví dụ: `.`, `localhost`, `.\SQLEXPRESS`, hoặc `(localdb)\MSSQLLocalDB`).
3. Chọn **File → Open → File...** và mở file `Database.sql`.
4. Nhấn **Execute** (hoặc phím **F5**).
5. Sau khi chạy xong, kiểm tra cửa sổ kết quả bên dưới thấy 7 bảng với số lượng dữ liệu mẫu:
   - `Users`: 3 dòng
   - `Events`: 4 dòng
   - `TicketTypes`: 7 dòng
   - `Customers`: 3 dòng
   - `Orders`: 4 dòng
   - `OrderDetails`: 5 dòng
   - `Payments`: 4 dòng
6. Nhấn chuột phải vào **Databases → Refresh** sẽ thấy database `EventTicketingDB`.

> **Lưu ý khi chạy lại:** File `Database.sql` có thể chạy lại nhiều lần để reset dữ liệu về trạng thái mẫu ban đầu (lưu ý dữ liệu mới thêm sẽ bị xóa khi chạy lại).

---

## 3. Hướng dẫn cấu hình `App.config`

Mở file `EventTicketingManagement\App.config`.

### 3.1. Chuỗi kết nối SQL Server (`<connectionStrings>`)

```xml
<connectionStrings>
    <add name="EventTicketingDB"
         connectionString="Data Source=.;Initial Catalog=EventTicketingDB;Integrated Security=True"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

Tùy theo SQL Server cài trên máy bạn, sửa `Data Source` như sau:
- **SQL Server mặc định** (máy hiện tại đang dùng): `Data Source=.`
- **SQL Server Express**: `Data Source=.\SQLEXPRESS`
- **LocalDB**: `Data Source=(localdb)\MSSQLLocalDB`
- Nếu đăng nhập bằng tài khoản `sa`: thay `Integrated Security=True` bằng `User ID=sa;Password=MAT_KHAU_CUA_BAN`.

### 3.2. Cấu hình API thanh toán (`<appSettings>`)

```xml
<appSettings>
    <add key="PaymentApiMode" value="Demo" />
    <add key="PaymentApiBaseUrl" value="https://api.example-payment.com" />
    <add key="PaymentApiCheckEndpoint" value="/api/payments/check" />
    <add key="PaymentApiKey" value="YOUR_API_KEY_HERE" />
    <add key="PaymentApiTimeoutSeconds" value="10" />
</appSettings>
```

- `PaymentApiMode`:
  - `Demo`: Mặc định chọn chế độ giả lập để sinh viên kiểm thử các kịch bản `SUCCESS`, `PENDING`, `FAILED`, `AMOUNT_MISMATCH`, `ORDER_MISMATCH`, `INVALID_JSON`.
  - `Real`: Mặc định chọn chế độ gọi API thực tế qua HTTP GET.
- `PaymentApiBaseUrl`: Địa chỉ gốc của server API thanh toán thực tế sau này (không có dấu `/` ở cuối).
- `PaymentApiCheckEndpoint`: Đường dẫn endpoint kiểm tra giao dịch (mặc định `/api/payments/check`). Hệ thống sẽ gọi:  
  `GET {PaymentApiBaseUrl}{PaymentApiCheckEndpoint}?orderCode=ORD0001`
- `PaymentApiKey`: Khóa API (nếu có) gửi trong HTTP Header `X-API-Key`.
- `PaymentApiTimeoutSeconds`: Thời gian chờ tối đa (giây) trước khi báo lỗi Timeout.

> **Định dạng JSON mẫu mà Real API cần trả về:**
> ```json
> {
>   "orderCode": "ORD0001",
>   "status": "SUCCESS",
>   "amount": 14500000,
>   "transactionId": "TXN001",
>   "message": "Payment successful"
> }
> ```
> Hệ thống **không tự bịa API ngân hàng thật** và **không bao giờ mặc định API lỗi là thanh toán thành công**. Khi gặp lỗi mạng, timeout, JSON sai, lệch `orderCode` hoặc lệch `amount`, đơn hàng sẽ giữ nguyên trạng thái `Pending`.

---

## 4. Hướng dẫn mở và chạy bằng Visual Studio

1. Mở file `EventTicketingManagement.sln` bằng Visual Studio.
2. Chờ Visual Studio load project.
3. Có thể bấm đúp vào bất kỳ Form nào trong thư mục `Forms\` để mở **Windows Forms Designer** và chỉnh sửa giao diện trực quan.
4. Nhấn **Build → Rebuild Solution** (`Ctrl+Shift+B`) để kiểm tra biên dịch không có lỗi.
5. Nhấn **F5** (hoặc nút **Start**) để chạy chương trình.

> **Lưu ý khi không mở Visual Studio:** Trên máy này đã biên dịch sẵn file chạy tại `EventTicketingManagement\bin\Debug\EventTicketingManagement.exe`.

---

## 5. Danh sách tài khoản đăng nhập thử

| Tên đăng nhập | Mật khẩu | Vai trò | Quyền hạn chính |
|---|---|---|---|
| `admin` | `123456` | `Admin` | Toàn quyền: quản lý tài khoản, sự kiện, loại vé, khách hàng, đặt vé, xác nhận thanh toán tiền mặt, kiểm tra API, xem thống kê doanh thu |
| `staff` | `123456` | `Staff` | Xem sự kiện, tra cứu loại vé, quản lý khách hàng, tạo đơn hàng, tra cứu đơn, kiểm tra thanh toán API, hủy đơn (ẩn nút Quản lý tài khoản và Thống kê; khóa nút xác nhận tiền mặt) |
| `staff2` | `123456` | `Staff` | Giống `staff` |

---

## 6. Dữ liệu đơn hàng mẫu để thử nhanh

| Mã đơn | Nội dung | Tổng tiền | Trạng thái Order | Trạng thái Payment | Gợi ý kiểm thử |
|---|---|---|---|---|---|
| `ORD0001` | 2 VIP + 3 Standard (`The Weeknd Concert`) | `14,500,000 đ` | `Confirmed` | `Success` (API) | Xem chi tiết đơn & kiểm tra thống kê |
| `ORD0002` | 2 VIP (`Hội thảo Công nghệ AI 2027`) | `4,000,000 đ` | `Pending` | `Pending` (API) | Mở **Thanh toán & API** để test tiền mặt, Demo API hoặc Real API |
| `ORD0003` | 2 Standard (`Đêm nhạc Acoustic Mùa Thu`) | `1,600,000 đ` | `Confirmed` | `Success` (Cash) | Xem lịch sử thanh toán tiền mặt |
| `ORD0004` | 1 Premium (`The Weeknd Concert`) | `3,000,000 đ` | `Cancelled` | `Refunded` (API) | Kiểm chứng thống kê tách riêng tiền hoàn |

Số liệu thống kê ban đầu (khi chưa thao tác thêm):
- Tổng số sự kiện: `4`
- Tổng vé đã bán (đơn `Confirmed`): `7` (`2 + 3 + 2`)
- Tổng doanh thu (`Success`): `16,100,000 đ` (`14,500,000 + 1,600,000`)
- Tổng hoàn tiền (`Refunded`, tách riêng): `3,000,000 đ`

---

## 7. Hướng dẫn kiểm thử theo kịch bản đồ án

1. **Đăng nhập sai:** Nhập sai mật khẩu → báo lỗi và không vào được `FrmMain`.
2. **Phân quyền Staff:** Đăng nhập `staff` / `123456` → nút **Quản lý tài khoản** và **Thống kê doanh thu** bị ẩn; mở **Sự kiện/Loại vé** chỉ xem được; mở **Thanh toán** nút xác nhận tiền mặt bị khóa.
3. **Validate dữ liệu:**
   - Thêm sự kiện bỏ trống tên → báo lỗi.
   - Thêm loại vé giá `<= 0` hoặc số lượng `0` → báo lỗi.
   - Sửa `VIP` của `The Weeknd Concert` giảm tổng số lượng xuống `1` (trong khi đã bán `2`) → báo lỗi.
   - Thêm khách hàng trùng số điện thoại `0901234567` hoặc Email sai định dạng → báo lỗi.
4. **Xóa sự kiện đã có đơn:** Ở `FrmEvent`, chọn `The Weeknd Concert` → nhấn **Xóa / Hủy sự kiện** → không bị xóa khỏi DB, trạng thái chuyển sang `Cancelled`.
5. **Đặt vé & SQL Transaction:** Ở `FrmOrder`, chọn sự kiện `Upcoming`, thêm vé vượt tồn kho → bị chặn. Thêm vé hợp lệ → nhấn **Tạo đơn hàng**, đơn được tạo ở trạng thái `Pending`, tồn kho bị trừ ngay, tự động chuyển sang `FrmPayment`.
6. **Thanh toán API Demo Mode:** Chọn `ORD0002`, lần lượt thử kịch bản `PENDING`, `FAILED`, `AMOUNT_MISMATCH`, `ORDER_MISMATCH`, `INVALID_JSON` → đơn vẫn giữ `Pending`. Chọn `SUCCESS` → đơn chuyển `Confirmed`, hiển thị JSON trả về ở ô `txtRawJson`.
7. **Real API Mode không phản hồi:** Chọn `Real API Mode` với URL mẫu chưa có server → báo lỗi kết nối/timeout, **không xác nhận đơn hàng**.
8. **Hủy đơn & chống hoàn vé 2 lần:** Hủy một đơn `Pending` hoặc `Confirmed` → số vé được cộng lại kho, nếu đã thanh toán `Success` thì `PaymentStatus` chuyển `Refunded`. Bấm hủy lần 2 → bị chặn, **không cộng vé lần 2**.
"# QuanLiBanVe-dangcap" 
