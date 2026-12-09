using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.YuschenkovDP.Sprint5.Task5.V27.Lib
{
    public class DataService : ISprint5Task5V27
    {
        public double LoadFromDataFile(string path)
        {
            string content = File.ReadAllText(path);
            string[] tokens = content.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            double sum = 0;
            int count = 0;

            foreach (string token in tokens)
            {
                if (int.TryParse(token, out int number) && number % 5 == 0)
                {
                    sum += number;
                    count++;
                }
            }

            if (count == 0)
            {
                return 0;
            }

            double average = sum / count;
            return Math.Round(average, 3);
        }
    }
}
