using System;
using System.IO;
using Tyuiu.YuschenkovDP.Sprint5.Task6.V3.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task6.V3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Таск #5.6 | Выполнил: Ющенков Д. П. | ПКТб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка текстовых файлов                                        *");
            Console.WriteLine("* Задание #6                                                               *");
            Console.WriteLine("* Вариант #3                                                               *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                 *");
            Console.WriteLine("* Найти количество латинских букв в заданной строке из файла.             *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask6V3.txt");
            Console.WriteLine($"Путь к файлу: {path}");

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не найден!");
                Console.ReadKey();
                return;
            }

            int res = ds.LoadFromDataFile(path);
            Console.WriteLine($"Количество латинских букв: {res}");

            Console.ReadKey();
        }
    }
}
