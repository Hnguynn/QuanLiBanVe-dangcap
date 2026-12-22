using System;
using System.Windows.Forms;
using EventTicketingManagement.Forms;

namespace EventTicketingManagement
{
    internal static class Program
    {
        /// <summary>
        /// Điểm bắt đầu của chương trình WinForms.
        /// Hiện mở sẵn FrmLogin để bạn kiểm tra bộ khung build và chạy được ngay.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmLogin());
        }
    }
}
