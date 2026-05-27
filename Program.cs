using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniTool
{
    static class Program
    {
        public static OracleHelper.OracleSupport Oracle = new OracleHelper.OracleSupport();
        public static LibHIS.AccessData dal;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            dal = new LibHIS.AccessData(Oracle);
            Application.Run(new frmMain());
        }
    }
}
