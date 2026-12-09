using System;
using System.IO;
using Tyuiu.YuschenkovDP.Sprint5.Task1.V16.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task1.V16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Ющенков Д. П. | АСОИУб-24-1"; // поправь ФИО/группу при необходимости
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Класс File. Запись набора данных в текстовый файл                 *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #16                                                             *");
            Console.WriteLine("* Выполнил: Ющенков Д. П. | АСОИУб-24-1                                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дана функция F(x) = sin(x) + 2x/3 - cos(x)*4x на диапазоне [-5; 5]     *");
            Console.WriteLine("* с шагом 1. Результат сохранить в текстовый файл OutPutFileTask1.txt и   *");
            Console.WriteLine("* вывести на консоль в таблицу. Округлить до двух знаков после запятой.   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int startValue = -5;
            int stopValue = 5;

            Console.WriteLine("Старт шага = " + startValue);
            Console.WriteLine("Конец шага = " + stopValue);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.SaveToFileTextData(startValue, stopValue);
            string[] lines = File.ReadAllLines(res);

            Console.WriteLine("+----------+----------+");
            Console.WriteLine("|    X     |   F(x)   |");
            Console.WriteLine("+----------+----------+");

            int currentX = startValue;
            for (int i = 0; i < lines.Length; i++)
            {
                Console.WriteLine("|{0,6:d}    |  {1,6}  |", currentX, lines[i]);
                currentX++;
            }

            Console.WriteLine("+----------+----------+");
            Console.WriteLine("Файл: " + res);
            Console.WriteLine("Создан!");
            Console.ReadKey();
        }
    }
}