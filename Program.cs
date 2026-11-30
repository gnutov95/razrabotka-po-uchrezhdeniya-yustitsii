using System;
using System.Windows.Forms;

namespace JusticeRegistry
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Инициализация БД при первом запуске (создание схемы и демо-данных).
                Database.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось инициализировать базу данных:\r\n" + ex.Message,
                    "Ошибка запуска",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new MainForm());
        }
    }
}
