using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.YuschenkovDP.Sprint5.Task1.V16.Lib
{
    public class DataService : ISprint5Task1V16
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.GetTempFileName();

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            StringBuilder sb = new StringBuilder();

            for (int x = startValue; x <= stopValue; x++)
            {
                double y;
                double denominator = 3.0;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    double rawY = Math.Sin(x) + (2.0 * x) / denominator - Math.Cos(x) * 4.0 * x;
                    y = Math.Round(rawY, 2);
                }

                if (x == stopValue)
                {
                    sb.Append(y.ToString("F2"));
                }
                else
                {
                    sb.AppendLine(y.ToString("F2"));
                }
            }

            File.WriteAllText(path, sb.ToString());
            return path;
        }
    }
}
