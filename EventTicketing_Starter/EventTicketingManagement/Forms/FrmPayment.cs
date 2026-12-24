using System;
using System.Drawing;
using System.Windows.Forms;
using EventTicketingManagement.Models;
using EventTicketingManagement.Services;
using ZXing;
using ZXing.QrCode;

namespace EventTicketingManagement.Forms
{
    public partial class FrmPayment : Form
    {
        readonly User user;
        readonly int initial;
        readonly OrderService orders = new OrderService();
        readonly TransferPaymentService transfers = new TransferPaymentService();
        readonly ComboBox orderBox = new ComboBox(), method = new ComboBox();
        readonly Label amount = new Label(), status = new Label();
        readonly PictureBox qr = new PictureBox();
        readonly Button upload = new Button(), prepare = new Button(), confirm = new Button(), close = new Button();
        readonly Button testPayment = new Button();
        readonly Label countdown = new Label(), countdownNote = new Label();
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        DateTime? qrDeadline;
        bool restoring;
        string uploaded;
        public FrmPayment(User user) : this(user,0) { }
        public FrmPayment(User user, int orderId)
        {
            InitializeComponent(); this.user=user; initial=orderId;
            Text="Thanh toán chuyển khoản"; ClientSize=new Size(740,530);
            StartPosition=FormStartPosition.CenterParent;
            Controls.Add(new Label { Text="THANH TOÁN CHUYỂN KHOẢN", Font=new Font("Segoe UI",15,FontStyle.Bold), Location=new Point(20,15), AutoSize=true });
            AddLabel("Đơn hàng",20,65); orderBox.SetBounds(20,88,325,28); orderBox.DropDownStyle=ComboBoxStyle.DropDownList;
            orderBox.DisplayMember="OrderCode"; Controls.Add(orderBox);
            AddLabel("Phương thức chuyển khoản",20,130); method.SetBounds(20,153,325,28);
            method.DropDownStyle=ComboBoxStyle.DropDownList; method.Items.AddRange(new object[]{"Ngân hàng","VNPay"}); method.SelectedIndex=0; Controls.Add(method);
            amount.SetBounds(20,195,345,55); Controls.Add(amount);
            upload.Text="VietQR mặc định đã gán"; upload.Enabled=false; upload.SetBounds(20,250,220,32); Controls.Add(upload);
            prepare.Text="Tạo QR thanh toán"; prepare.SetBounds(20,292,220,34); Controls.Add(prepare);
            confirm.Text="Admin xác nhận đã nhận tiền"; confirm.SetBounds(20,336,260,34); Controls.Add(confirm);
            confirm.Enabled=user!=null && user.IsAdmin();
            testPayment.Text="Giao dịch test: giả lập tiền vào";
            testPayment.SetBounds(20,378,260,34); Controls.Add(testPayment);
            testPayment.Enabled=user!=null && user.IsAdmin();
            close.Text="Đóng"; close.SetBounds(20,465,100,30); Controls.Add(close);
            qr.SetBounds(385,65,330,330); qr.SizeMode=PictureBoxSizeMode.Zoom; qr.BorderStyle=BorderStyle.FixedSingle; Controls.Add(qr);
            countdown.SetBounds(385,399,330,22); countdown.TextAlign=ContentAlignment.MiddleCenter;
            countdown.Font=new Font("Segoe UI",11,FontStyle.Bold); Controls.Add(countdown);
            countdownNote.SetBounds(380,424,340,23); countdownNote.TextAlign=ContentAlignment.MiddleCenter;
            countdownNote.Font=new Font("Segoe UI",8); countdownNote.Text="Sau 30s bạn có thể đổi phương thức thanh toán";
            Controls.Add(countdownNote);
            status.SetBounds(385,450,330,72); Controls.Add(status);
            timer.Interval=250; timer.Tick+=(s,e)=>UpdateCountdown(); timer.Start();
            FormClosed+=(s,e)=>timer.Dispose();
            Load += (s,e)=>LoadOrders();
            orderBox.SelectedIndexChanged += (s,e)=>{ if(!restoring) RestoreWindow(); };
            method.SelectedIndexChanged += (s,e)=>{ if(!restoring) UpdateAmount(); };
            upload.Click += Upload; prepare.Click += Prepare; confirm.Click += Confirm; testPayment.Click += TestPayment;
            close.Click += (s,e)=>Close();
        }
        void AddLabel(string text,int x,int y)
        { Controls.Add(new Label { Text=text, AutoSize=true, Location=new Point(x,y) }); }
        void LoadOrders()
        {
            try
            {
                orderBox.Items.Clear();
                foreach (Order o in orders.GetAllOrders()) if (o.OrderStatus=="Pending") orderBox.Items.Add(o);
                for(int i=0;i<orderBox.Items.Count;i++) if (((Order)orderBox.Items[i]).OrderID==initial) { orderBox.SelectedIndex=i; break; }
                if(orderBox.SelectedIndex<0 && orderBox.Items.Count>0) orderBox.SelectedIndex=0;
                UpdateAmount();
            }
            catch(Exception ex) { status.Text=ex.Message; }
        }
        void UpdateCountdown()
        {
            if(!qrDeadline.HasValue)
            {
                countdown.Text=""; countdownNote.Visible=false; method.Enabled=true; return;
            }
            int seconds=Math.Max(0,(int)Math.Ceiling((qrDeadline.Value-DateTime.UtcNow).TotalSeconds));
            countdown.Text="Thời gian đổi phương thức: "+(seconds/60).ToString("00")+":"+(seconds%60).ToString("00");
            countdownNote.Visible=true;
            method.Enabled=seconds==0;
        }
        void RenderQr(string payload)
        {
            var writer=new BarcodeWriter { Format=BarcodeFormat.QR_CODE, Options=new QrCodeEncodingOptions { Width=330, Height=330, Margin=2 } };
            var bmp=writer.Write(payload);
            ClearQr(); qr.Image=bmp;
        }
        void RestoreWindow()
        {
            ClearQr(); qrDeadline=null;
            var o=orderBox.SelectedItem as Order;
            try
            {
                var window=o==null ? null : transfers.GetQrWindow(o.OrderID);
                if(window!=null)
                {
                    restoring=true;
                    method.SelectedIndex=window.Method=="VNPay" ? 1 : 0;
                    restoring=false;
                    qrDeadline=window.CreatedUtc.AddSeconds(30);
                    RenderQr(TransferPaymentService.BankQr(TransferPaymentService.DefaultBankQr,o.TotalAmount,o.OrderCode));
                    status.Text="Quét VietQR để chuyển khoản.";
                }
            }
            catch(Exception ex) { status.Text=ex.Message; }
            finally { restoring=false; UpdateAmount(); UpdateCountdown(); }
        }
        void ClearQr()
        {
            if(qr.Image!=null) { var old=qr.Image; qr.Image=null; old.Dispose(); }
            status.Text="";
        }
        void UpdateAmount()
        {
            var o=orderBox.SelectedItem as Order;
            bool vnp=method.SelectedIndex==1;
            bool isAdmin=user!=null && user.IsAdmin();
            upload.Enabled=false;
            confirm.Text="Admin xác nhận tiền vào ngân hàng";
            // Khoa cac nut thanh toan neu khong co don Pending nao trong ComboBox
            if(o==null)
            {
                prepare.Enabled=false;
                confirm.Enabled=false;
                testPayment.Enabled=false;
                amount.Text="Không có đơn Pending. Vui lòng tạo đơn mới ở mục Đặt vé.";
                return;
            }
            prepare.Enabled=true;
            confirm.Enabled=isAdmin;
            testPayment.Enabled=isAdmin;
            amount.Text="Tổng hiện tại: "+o.TotalAmount.ToString("N0")+" đ"+Environment.NewLine+(vnp ? "VNPay giảm 5%, nhận qua VietQR ngân hàng." : "Ngân hàng: không giảm giá.");
        }
        void Upload(object sender, EventArgs e)
        {
            using(var dlg=new OpenFileDialog { Filter="Ảnh QR|*.png;*.jpg;*.jpeg;*.bmp" })
            {
                if(dlg.ShowDialog()!=DialogResult.OK) return;
                try
                {
                    using(var bmp=new Bitmap(dlg.FileName))
                    {
                        var result=new BarcodeReader().Decode(bmp);
                        if(result==null || result.BarcodeFormat!=BarcodeFormat.QR_CODE) throw new Exception("Không đọc được QR.");
                        TransferPaymentService.BankQr(result.Text,1,"TEST");
                        uploaded=result.Text;
                    }
                    ClearQr(); status.Text="Đã đọc VietQR. Nhấn Tạo QR thanh toán.";
                }
                catch(Exception ex) { uploaded=null; MessageBox.Show(ex.Message); }
            }
        }
        void Prepare(object sender, EventArgs e)
        {
            var o=orderBox.SelectedItem as Order;
            if(o==null) return;
            try
            {
                string payload=transfers.Prepare(o.OrderID,method.SelectedIndex==1?"VNPay":"Bank",uploaded);
                RenderQr(payload);
                var window=transfers.GetQrWindow(o.OrderID);
                qrDeadline=window==null ? (DateTime?)null : window.CreatedUtc.AddSeconds(30);
                UpdateCountdown();
                var updated=orders.GetOrderById(o.OrderID); if(updated!=null) amount.Text="Số tiền thanh toán: "+updated.TotalAmount.ToString("N0")+" đ";
                status.Text="Quét VietQR để chuyển khoản. Admin kiểm tra tiền vào trước khi xác nhận.";
            }
            catch(Exception ex) { MessageBox.Show(ex.Message,"Không thể tạo QR"); }
        }
        void TestPayment(object sender, EventArgs e)
        {
            var o=orderBox.SelectedItem as Order;
            if(o==null) { status.Text="Chọn đơn Pending để kiểm thử."; return; }
            if(user==null || !user.IsAdmin()) return;
            try
            {
                string selected=method.SelectedIndex==1?"VNPay":"Bank";
                transfers.ConfirmTransfer(o.OrderID,true,selected,"TEST-"+o.OrderCode,true,true);
                status.Text="TEST thành công: đơn Confirmed, thanh toán Success. Đã hoàn tác, không chuyển tiền thật.";
            }
            catch(Exception ex) { status.Text="TEST: "+ex.Message; }
        }
        void Confirm(object sender, EventArgs e)
        {
            var o=orderBox.SelectedItem as Order;
            if(o==null) return;
            bool admin=user!=null && user.IsAdmin();
            if(!admin) return;
            if(MessageBox.Show("Bạn đã kiểm tra tiền thực nhận trong tài khoản ngân hàng?","Xác nhận",MessageBoxButtons.YesNo)!=DialogResult.Yes) return;
            try { transfers.ConfirmTransfer(o.OrderID,admin,method.SelectedIndex==1?"VNPay":"Bank",null,true); ClearQr(); qrDeadline=null; UpdateCountdown(); LoadOrders(); status.Text="Đã xác nhận chuyển khoản."; }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}





