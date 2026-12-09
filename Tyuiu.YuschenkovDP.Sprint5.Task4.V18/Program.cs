using System;
using System.IO;
using Tyuiu.YuschenkovDP.Sprint5.Task4.V18.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task4.V18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Таск #5.4 | Выполнил: Ющенков Д. П. | ПКТб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение данных из текстового файла                                 *");
            Console.WriteLine("* Задание #4                                                               *");
            Console.WriteLine("* Вариант #18                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                 *");
            Console.WriteLine("* Прочитать значение из файла и подставить вместо X в формулу              *");
            Console.WriteLine("* y = cos(x) + x^2 / 2. Вычислить значение и округлить до 3 знаков.      *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask4V0.txt");
            Console.WriteLine($"Путь к файлу: {path}");

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не найден!");
                Console.ReadKey();
                return;
            }

            double res = ds.LoadFromDataFile(path);
            Console.WriteLine($"Результат вычисления: {res}");

            Console.ReadKey();
        }
    }
}
