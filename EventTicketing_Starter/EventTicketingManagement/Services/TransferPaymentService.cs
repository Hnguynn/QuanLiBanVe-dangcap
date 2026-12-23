using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using EventTicketingManagement.Data;

namespace EventTicketingManagement.Services
{
    public class TransferPaymentService
    {
        public const string DefaultBankQr = "00020101021138540010A00000072701240006970422011008465895980208QRIBFTTA53037045802VN6304147d";
        static string Setting(string key) { return (ConfigurationManager.AppSettings[key] ?? "").Trim(); }
        static string Field(string id, string value)
        {
            if (value.Length > 99 || value.Any(c => c > 127)) throw new Exception("Trường QR không hợp lệ.");
            return id + value.Length.ToString("D2") + value;
        }
        static Dictionary<string,string> Parse(string text)
        {
            var fields = new Dictionary<string,string>();
            for (int i = 0; i < text.Length;)
            {
                if (i + 4 > text.Length || !int.TryParse(text.Substring(i+2,2), out int n) || i+4+n > text.Length)
                    throw new Exception("QR không đúng định dạng VietQR.");
                string id = text.Substring(i,2);
                if (fields.ContainsKey(id)) throw new Exception("QR chứa trường trùng.");
                fields.Add(id, text.Substring(i+4,n)); i += 4+n;
            }
            return fields;
        }
        static string Crc(string s)
        {
            int crc = 0xffff;
            foreach (byte b in Encoding.ASCII.GetBytes(s))
            {
                crc ^= b << 8;
                for (int j=0;j<8;j++) crc = (crc & 0x8000) != 0 ? ((crc << 1) ^ 0x1021) & 0xffff : (crc << 1) & 0xffff;
            }
            return crc.ToString("X4");
        }
        public static string BankQr(string input, decimal amount, string orderCode)
        {
            if (string.IsNullOrEmpty(input) || input.Length < 8 || input.Substring(input.Length-8,4) != "6304" ||
                !string.Equals(Crc(input.Substring(0,input.Length-4)),input.Substring(input.Length-4),StringComparison.OrdinalIgnoreCase))
                throw new Exception("Ảnh phải chứa VietQR hợp lệ có CRC.");
            var f = Parse(input);
            if (!f.ContainsKey("38") || !f.ContainsKey("53") || f["53"] != "704")
                throw new Exception("Chỉ hỗ trợ VietQR chuyển khoản VND.");
            var merchant = Parse(f["38"]);
            if (!merchant.ContainsKey("00") || merchant["00"] != "A000000727" ||
                !merchant.ContainsKey("02") || merchant["02"] != "QRIBFTTA" || !merchant.ContainsKey("01"))
                throw new Exception("Vui lòng chọn VietQR chuyển khoản đến tài khoản ngân hàng.");
            var account = Parse(merchant["01"]);
            if (!account.ContainsKey("00") || !account.ContainsKey("01") ||
                account["00"].Length != 6 || !account["00"].All(char.IsDigit) ||
                !account["01"].All(char.IsDigit) || account["01"].Length < 6)
                throw new Exception("Thông tin tài khoản trong QR không hợp lệ.");
            if (amount <= 0 || decimal.Truncate(amount) != amount) throw new Exception("Số tiền VND phải là số nguyên dương.");

            f.Remove("63"); f.Remove("54");
            f["01"] = "12";
            f["54"] = amount.ToString("0",CultureInfo.InvariantCulture);
            f["62"] = Field("08","Thanh toan " + orderCode);
            var sb = new StringBuilder();
            foreach (var kv in f.OrderBy(x=>x.Key,StringComparer.Ordinal)) sb.Append(Field(kv.Key,kv.Value));
            sb.Append("6304"); return sb.ToString() + Crc(sb.ToString());
        }
        static string Sign(string text, string secret)
        {
            using (var h = new HMACSHA512(Encoding.UTF8.GetBytes(secret)))
                return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-","").ToLowerInvariant();
        }
        static string Encode(string s) { return HttpUtility.UrlEncode(s,Encoding.UTF8); }
        static string VnpUrl(string code, decimal amount, string date)
        {
            if (!string.Equals(Setting("PaymentApiMode"),"Real",StringComparison.OrdinalIgnoreCase)) throw new Exception("Đặt PaymentApiMode thành Real để dùng VNPay.");
            string tm=Setting("VnpayTmnCode"), secret=Setting("VnpayHashSecret"), ret=Setting("VnpayReturnUrl");
            string url=Setting("VnpayPaymentUrl");
            if (tm.Length != 8 || secret.Length == 0 || !Uri.TryCreate(ret,UriKind.Absolute,out Uri returnUri) ||
                (returnUri.Scheme != "https" && returnUri.Scheme != "http") ||
                !Uri.TryCreate(url,UriKind.Absolute,out Uri payUri) || payUri.Scheme != "https")
                throw new Exception("Cần cấu hình VnpayTmnCode, VnpayHashSecret, VnpayReturnUrl và URL HTTPS trong App.config.");
            decimal units = amount * 100;
            if (units <= 0 || units > 999999999999m || units != decimal.Truncate(units)) throw new Exception("Số tiền VNPay không hợp lệ.");
            var p = new SortedDictionary<string,string>(StringComparer.Ordinal) {
                {"vnp_Version","2.1.0"},{"vnp_Command","pay"},{"vnp_TmnCode",tm},
                {"vnp_Amount",units.ToString("0",CultureInfo.InvariantCulture)},{"vnp_CurrCode","VND"},
                {"vnp_TxnRef",code},{"vnp_OrderInfo","Thanh toan " + code},{"vnp_OrderType","other"},
                {"vnp_Locale","vn"},{"vnp_ReturnUrl",ret},{"vnp_IpAddr","127.0.0.1"},{"vnp_CreateDate",date}
            };
            string query=string.Join("&",p.Select(k=>Encode(k.Key)+"="+Encode(k.Value)));
            return url + "?" + query + "&vnp_SecureHash=" + Sign(query,secret);
        }
        public string Prepare(int orderId, string method, string uploadedQr)
        {
            if (method != "Bank" && method != "VNPay") throw new Exception("Phương thức không hợp lệ.");
            using (var conn=DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var tx=conn.BeginTransaction())
                {
                    try
                    {
                        string code,status,existing="",date="";
                        decimal total,discount;
                        using (var cmd=new SqlCommand("SELECT OrderCode,OrderStatus,TotalAmount,DiscountAmount FROM dbo.Orders WITH (UPDLOCK,HOLDLOCK) WHERE OrderID=@id",conn,tx))
                        {
                            cmd.Parameters.AddWithValue("@id",orderId);
                            using (var r=cmd.ExecuteReader())
                            {
                                if (!r.Read()) throw new Exception("Không tìm thấy đơn.");
                                code=r.GetString(0); status=r.GetString(1); total=r.GetDecimal(2); discount=r.GetDecimal(3);
                            }
                        }
                        if (status != "Pending") throw new Exception("Chỉ thanh toán đơn Pending.");
                        using (var cmd=new SqlCommand("SELECT TOP 1 PaymentMethod,GatewayCreateDate FROM dbo.Payments WITH (UPDLOCK,HOLDLOCK) WHERE OrderID=@id ORDER BY PaymentID DESC",conn,tx))
                        {
                            cmd.Parameters.AddWithValue("@id",orderId);
                            using (var r=cmd.ExecuteReader())
                            {
                                if (r.Read()) { existing=r.GetString(0); date=r.IsDBNull(1) ? "" : r.GetString(1); }
                            }
                        }
                        bool hasMethod = existing == "Bank" || existing == "VNPay";
                        if (hasMethod && existing != method)
                        {
                            DateTime created;
                            if (DateTime.TryParseExact(date,"yyyyMMddHHmmss",CultureInfo.InvariantCulture,
                                DateTimeStyles.None,out created) &&
                                DateTime.UtcNow.AddHours(7) < created.AddSeconds(30))
                                throw new Exception("Chưa hết thời gian đổi phương thức.");
                        }
                        if (!hasMethod || existing != method)
                        {
                            decimal originalTotal = total + discount;
                            discount = method == "VNPay" ? Math.Round(originalTotal * 0.05m,0,MidpointRounding.AwayFromZero) : 0;
                            total = originalTotal - discount;
                            date=DateTime.UtcNow.AddHours(7).ToString("yyyyMMddHHmmss",CultureInfo.InvariantCulture);
                        }
                        if (date.Length != 14) date=DateTime.UtcNow.AddHours(7).ToString("yyyyMMddHHmmss",CultureInfo.InvariantCulture);
                        string payload = BankQr(DefaultBankQr,total,code);
                        using (var cmd=new SqlCommand("UPDATE dbo.Orders SET TotalAmount=@total,DiscountAmount=@discount WHERE OrderID=@id; UPDATE dbo.Payments SET PaymentMethod=@method,Amount=@total,GatewayCreateDate=@date,Note=N'Chờ chuyển khoản qua VietQR' WHERE PaymentID=(SELECT TOP 1 PaymentID FROM dbo.Payments WHERE OrderID=@id ORDER BY PaymentID DESC);",conn,tx))
                        {
                            cmd.Parameters.AddWithValue("@id",orderId); cmd.Parameters.AddWithValue("@total",total);
                            cmd.Parameters.AddWithValue("@discount",discount); cmd.Parameters.AddWithValue("@method",method);
                            cmd.Parameters.AddWithValue("@date",date); cmd.ExecuteNonQuery();
                        }
                        tx.Commit(); return payload;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }
        public sealed class QrWindow
        {
            public string Method { get; set; }
            public DateTime CreatedUtc { get; set; }
        }
        public QrWindow GetQrWindow(int orderId)
        {
            using (var conn=DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var cmd=new SqlCommand(@"SELECT TOP 1 PaymentMethod,GatewayCreateDate
                    FROM dbo.Payments WHERE OrderID=@id AND PaymentStatus=N'Pending'
                    AND PaymentMethod IN (N'Bank',N'VNPay') AND Note=N'Chờ chuyển khoản qua VietQR'
                    ORDER BY PaymentID DESC",conn))
                {
                    cmd.Parameters.AddWithValue("@id",orderId);
                    using (var r=cmd.ExecuteReader())
                    {
                        if (!r.Read() || r.IsDBNull(1)) return null;
                        DateTime local;
                        if (!DateTime.TryParseExact(r.GetString(1),"yyyyMMddHHmmss",CultureInfo.InvariantCulture,
                            DateTimeStyles.None,out local)) return null;
                        return new QrWindow { Method=r.GetString(0),
                            CreatedUtc=DateTime.SpecifyKind(local.AddHours(-7),DateTimeKind.Utc) };
                    }
                }
            }
        }
        public async System.Threading.Tasks.Task<string> VerifyVnpayAsync(int orderId, bool isAdmin)
        {
            if (!isAdmin) throw new Exception("Chỉ Admin được đối soát.");
            string code, date;
            decimal total;
            using (var conn=DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var cmd=new SqlCommand(@"SELECT o.OrderCode,o.TotalAmount,p.GatewayCreateDate
                    FROM dbo.Orders o JOIN dbo.Payments p ON p.OrderID=o.OrderID
                    WHERE o.OrderID=@id AND o.OrderStatus=N'Pending' AND p.PaymentMethod=N'VNPay' AND p.PaymentStatus=N'Pending'",conn))
                {
                    cmd.Parameters.AddWithValue("@id",orderId);
                    using (var r=cmd.ExecuteReader())
                    {
                        if (!r.Read() || r.IsDBNull(2)) throw new Exception("Chưa có yêu cầu VNPay đang chờ.");
                        code=r.GetString(0); total=r.GetDecimal(1); date=r.GetString(2);
                    }
                }
            }
            string tm=Setting("VnpayTmnCode"), secret=Setting("VnpayHashSecret"), endpoint=Setting("VnpayQueryUrl");
            if (tm.Length!=8 || secret.Length==0 || !Uri.TryCreate(endpoint,UriKind.Absolute,out Uri uri) || uri.Scheme!="https")
                throw new Exception("Thiếu cấu hình truy vấn VNPay HTTPS.");
            string id=Guid.NewGuid().ToString("N"), now=DateTime.UtcNow.AddHours(7).ToString("yyyyMMddHHmmss",CultureInfo.InvariantCulture);
            string info="Query transaction " + code, ip="127.0.0.1";
            string data=string.Join("|",new[]{id,"2.1.0","querydr",tm,code,date,now,ip,info});
            var body=new Dictionary<string,string> {
                {"vnp_RequestId",id},{"vnp_Version","2.1.0"},{"vnp_Command","querydr"},{"vnp_TmnCode",tm},
                {"vnp_TxnRef",code},{"vnp_TransactionDate",date},{"vnp_CreateDate",now},{"vnp_IpAddr",ip},
                {"vnp_OrderInfo",info},{"vnp_SecureHash",Sign(data,secret)}
            };
            var serializer=new System.Web.Script.Serialization.JavaScriptSerializer();
            using (var client=new System.Net.Http.HttpClient())
            using (var content=new System.Net.Http.StringContent(serializer.Serialize(body),Encoding.UTF8,"application/json"))
            {
                client.Timeout=TimeSpan.FromSeconds(15);
                using (var response=await client.PostAsync(uri,content))
                {
                    response.EnsureSuccessStatusCode();
                    var fields=serializer.Deserialize<Dictionary<string,string>>(await response.Content.ReadAsStringAsync());
                    Func<string,string> get=k=>fields.ContainsKey(k) ? fields[k] ?? "" : "";
                    string signed=string.Join("|",new[]{"vnp_ResponseId","vnp_Command","vnp_ResponseCode","vnp_Message",
                        "vnp_TmnCode","vnp_TxnRef","vnp_Amount","vnp_BankCode","vnp_PayDate","vnp_TransactionNo",
                        "vnp_TransactionType","vnp_TransactionStatus","vnp_OrderInfo","vnp_PromotionCode","vnp_PromotionAmount"}.Select(get));
                    string expected=Sign(signed,secret), actual=get("vnp_SecureHash").ToLowerInvariant();
                    int diff=expected.Length ^ actual.Length;
                    for(int i=0;i<Math.Min(expected.Length,actual.Length);i++) diff |= expected[i]^actual[i];
                    if(diff!=0 || get("vnp_TmnCode")!=tm || get("vnp_TxnRef")!=code || get("vnp_Command")!="querydr")
                        throw new Exception("Chữ ký hoặc mã giao dịch VNPay không hợp lệ.");
                    if(get("vnp_ResponseCode")!="00" || get("vnp_TransactionStatus")!="00" || get("vnp_TransactionType")!="01")
                        return "VNPay chưa xác nhận thanh toán. Mã phản hồi " + get("vnp_ResponseCode") + ", trạng thái " + get("vnp_TransactionStatus");
                    if(get("vnp_Amount")!=(total*100).ToString("0",CultureInfo.InvariantCulture) || string.IsNullOrWhiteSpace(get("vnp_TransactionNo")))
                        throw new Exception("Số tiền hoặc mã giao dịch VNPay không khớp.");
                    ConfirmTransfer(orderId,true,"VNPay",get("vnp_TransactionNo"));
                    return "Đã xác minh VNPay và xác nhận đơn.";
                }
            }
        }
        public void ConfirmTransfer(int orderId, bool isAdmin, string method, string transactionId = null, bool bankQr = false, bool simulate = false)
        {
            if (!isAdmin) throw new Exception("Chỉ Admin được xác nhận tiền đã nhận.");
            if (simulate && !bankQr) throw new Exception("Chỉ mô phỏng VietQR đang chờ.");
            using (var conn=DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var tx=conn.BeginTransaction())
                {
                    using (var cmd=new SqlCommand(@"UPDATE dbo.Orders WITH (UPDLOCK) SET OrderStatus=N'Confirmed'
                        WHERE OrderID=@id AND OrderStatus=N'Pending' AND EXISTS
                        (SELECT 1 FROM dbo.Payments WHERE OrderID=@id AND PaymentMethod=@method AND PaymentStatus=N'Pending' AND (@bankQr=0 OR Note=N'Chờ chuyển khoản qua VietQR'));
                        IF @@ROWCOUNT <> 1 THROW 50001, 'Order is not pending transfer', 1;
                        UPDATE dbo.Payments SET PaymentStatus=N'Success',PaymentDate=GETDATE(),TransactionID=COALESCE(@tx,TransactionID),Note=N'Đã xác nhận chuyển khoản'
                        WHERE OrderID=@id AND PaymentMethod=@method AND PaymentStatus=N'Pending';",conn,tx))
                    { cmd.Parameters.AddWithValue("@id",orderId); cmd.Parameters.AddWithValue("@method",method); cmd.Parameters.AddWithValue("@tx",(object)transactionId ?? DBNull.Value); cmd.Parameters.AddWithValue("@bankQr",bankQr); cmd.ExecuteNonQuery(); }
                    if (simulate)
                    {
                        using (var check=new SqlCommand(@"SELECT COUNT(*) FROM dbo.Orders o
                            JOIN dbo.Payments p ON p.OrderID=o.OrderID WHERE o.OrderID=@id
                            AND o.OrderStatus=N'Confirmed' AND p.PaymentMethod=@method
                            AND p.PaymentStatus=N'Success' AND p.TransactionID=@tx",conn,tx))
                        {
                            check.Parameters.AddWithValue("@id",orderId);
                            check.Parameters.AddWithValue("@method",method);
                            check.Parameters.AddWithValue("@tx",(object)transactionId ?? DBNull.Value);
                            if (Convert.ToInt32(check.ExecuteScalar())<1) throw new Exception("Kiểm thử cập nhật trạng thái thất bại.");
                        }
                        tx.Rollback();
                    }
                    else tx.Commit();
                }
            }
        }
    }
}









