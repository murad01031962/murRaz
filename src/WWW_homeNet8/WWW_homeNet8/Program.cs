using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WWW_homeNet8
{
    public static class Program
    {
        static public DialogResult result = DialogResult.Cancel;
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Login logF = new Login();
            logF.ShowDialog();
            if(result == DialogResult.OK)
                Application.Run(new MF());
        }
    }
}