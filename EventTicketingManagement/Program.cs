using System;
using System.Windows.Forms;
using EventTicketingManagement.Forms;

namespace EventTicketingManagement
{
    internal static class Program
    {
        /// <summary>
        /// Điểm bắt đầu của chương trình WinForms.
        /// Mở FrmLogin đầu tiên để người dùng đăng nhập.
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
