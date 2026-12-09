using System.IO;
using Tyuiu.YuschenkovDP.Sprint5.Task2.V24.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task2.V24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт 5 | Выполнил: Ющенков Д. П. | ПКТб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Класс File. Запись структурированных данных в текстовый файл      *");
            Console.WriteLine("* Задание #5.2                                                             *");
            Console.WriteLine("* Вариант #24                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                 *");
            Console.WriteLine("* Дан двумерный целочисленный массив 3 на 3 элементов, заполненный с       *");
            Console.WriteLine("* клавиатуры. Заменить положительные элементы на 1, отрицательные на 0.    *");
            Console.WriteLine("* Результат сохранить в файл OutPutFileTask2.csv и вывести на консоль.     *");
            Console.WriteLine("***************************************************************************");

            const int rows = 3;
            const int columns = 3;
            int[,] matrix = new int[rows, columns];

            Console.WriteLine("Введите элементы массива 3x3:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"Элемент [{i}, {j}]: ");
                    while (!int.TryParse(Console.ReadLine(), out matrix[i, j]))
                    {
                        Console.Write($"Некорректный ввод. Повторите ввод [{i}, {j}]: ");
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine("Исходный массив:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"{matrix[i, j],4}");
                }
                Console.WriteLine();
            }

            string path = ds.SaveToFileTextData(matrix);

            Console.WriteLine();
            Console.WriteLine($"Файл сохранён: {path}");
            Console.WriteLine("Результат из файла (после преобразования):");
            Console.WriteLine(File.ReadAllText(path));

            Console.ReadKey();
        }
    }
}