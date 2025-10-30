using System;
using System.Reflection;
using System.Windows.Forms;
using DAL.Models;


namespace TESTDOAN
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            AppDomain.CurrentDomain.SetData("DataDirectory", AppDomain.CurrentDomain.BaseDirectory);

            // Ép EF tạo DB trước khi mở form
            using (var db = new PassDB())
            {
                db.Database.Initialize(force: true);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}
