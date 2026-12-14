using System;
using System.Windows.Forms;

namespace Производственная_практика
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаем форму Авторизация (ваш Form6)
            Application.Run(new Авторизация());
        }
    }
}