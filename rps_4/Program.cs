using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4rps
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles(); //Включает визуальные стили для приложения
            Application.SetCompatibleTextRenderingDefault(false); //Создание картинки по разработанной 3D-сцене
            Application.Run(new MainForm()); //Запускает MainForm
    }
    }
}
