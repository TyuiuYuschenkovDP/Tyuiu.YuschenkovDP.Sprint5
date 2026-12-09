using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.YuschenkovDP.Sprint5.Task4.V18.Lib
{
    public class DataService : ISprint5Task4V18
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Trim();

            if (!double.TryParse(strX, NumberStyles.Any, CultureInfo.InvariantCulture, out double x))
            {
                strX = strX.Replace('.', ',');
                x = double.Parse(strX, NumberStyles.Any, CultureInfo.CurrentCulture);
            }

            double res = Math.Cos(x) + (Math.Pow(x, 2) / 2.0);
            return Math.Round(res, 3);
        }
    }
}
