
using Tyuiu.YuschenkovDP.Sprint5.Task0.V24.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task0.V24.Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            int x = 3;

            string filePath = ds.SaveToFileTextData(x);
            string result = File.ReadAllText(filePath);

            Console.WriteLine(result);
            Console.ReadKey();
        }
    }
}