using System;
using System.IO;
using Tyuiu.YuschenkovDP.Sprint5.Task7.V7.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task7.V7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Таск #5.7 | Выполнил: Ющенков Д. П. | ПКТб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #7                                                               *");
            Console.WriteLine("* Вариант #7                                                               *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                 *");
            Console.WriteLine("* Удалить все заглавные русские буквы из файла. Результат сохранить в     *");
            Console.WriteLine("* файл OutPutDataFileTask7V7.txt и вывести на консоль.                     *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask7V7.txt");
            Console.WriteLine($"Исходный файл: {path}");

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не найден!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Исходные данные:");
            Console.WriteLine(File.ReadAllText(path));

            string outputPath = ds.LoadDataAndSave(path);

            Console.WriteLine();
            Console.WriteLine($"Результат сохранён в файл: {outputPath}");
            Console.WriteLine("Содержимое результирующего файла:");
            Console.WriteLine(File.ReadAllText(outputPath));

            Console.ReadKey();
        }
    }
}