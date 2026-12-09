using System;
using System.IO;
using Tyuiu.YuschenkovDP.Sprint5.Task5.V27.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task5.V27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Таск #5.5 | Выполнил: Ющенков Д. П. | ПКТб26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение набора данных из текстового файла                          *");
            Console.WriteLine("* Задание #5.5                                                             *");
            Console.WriteLine("* Вариант #27                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                 *");
            Console.WriteLine("* Найти среднее значение всех целых чисел в файле, которые делятся на 5.    *");
            Console.WriteLine("* Полученный результат вывести на консоль (округлить до 3 знаков).          *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask5V27.txt");
            Console.WriteLine($"Путь к файлу: {path}");

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не найден!");
                Console.ReadKey();
                return;
            }

            double res = ds.LoadFromDataFile(path);
            Console.WriteLine($"Среднее значение целых чисел, кратных 5: {res}");

            Console.ReadKey();
        }
    }
}