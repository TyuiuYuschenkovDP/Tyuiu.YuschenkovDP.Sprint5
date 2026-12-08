using tyuiu.cources.programming.interfaces.Sprint5;


    namespace Tyuiu.YuschenkovDP.Sprint5.Task0.V24.Lib
    {
        public class DataService : ISprint5Task0V24
        {
            public string SaveToFileTextData(int x)
            {
                double numerator = Math.Pow(x, 3) - 8;
                double denominator = 2 * Math.Pow(x, 2);
                double y = numerator / denominator;

                double result = Math.Round(y, 3);

                string path = Path.GetTempFileName();

                File.WriteAllText(path, result.ToString());

                return path;
            }
        }
    }

