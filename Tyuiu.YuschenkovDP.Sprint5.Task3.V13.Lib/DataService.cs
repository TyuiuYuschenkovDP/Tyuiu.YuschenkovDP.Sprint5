using System;
using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.YuschenkovDP.Sprint5.Task3.V13.Lib
{
    public class DataService : ISprint5Task3V13
    {
        

        public string SaveToFileTextData(int x)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");

            double y = Math.Round((3 * Math.Pow(x, 4) + 1) / (Math.Pow(x, 3)), 3);

            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.OpenOrCreate), Encoding.UTF8))
            {
                writer.Write(BitConverter.GetBytes(y));
            }
            return path;
        
    }
    }
}
