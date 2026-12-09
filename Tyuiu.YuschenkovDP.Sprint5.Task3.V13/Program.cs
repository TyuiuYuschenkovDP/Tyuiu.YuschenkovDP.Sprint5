using System;
using System.IO;
using System.Text;
using Tyuiu.YuschenkovDP.Sprint5.Task3.V13.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task3.V13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт 5 | Выполнил: Ющенков Д. П. | ПКТб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Потоковый метод записи данных в бинарный файл                     *");
            Console.WriteLine("* Задание 3                                                               *");
            Console.WriteLine("* Вариант #13                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                 *");
            Console.WriteLine("* Дано выражение, вычислить его значение при x = 3, результат сохранить в  *");
            Console.WriteLine("* бинарный файл OutPutFileTask3.bin и вывести на консоль. Округлить до    *");
            Console.WriteLine("* трёх знаков после запятой.                                             *");
            Console.WriteLine("***************************************************************************");

            int x = 3;
            Console.WriteLine($"X = {x}");

            string path = ds.SaveToFileTextData(x);

            double valueFromFile;
            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open), Encoding.UTF8))
            {
                valueFromFile = reader.ReadDouble();
            }

            Console.WriteLine($"Файл сохранён: {path}");
            Console.WriteLine($"Результат (из файла): {valueFromFile}");

            Console.ReadKey();
        }
    }
}
