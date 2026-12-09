using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.YuschenkovDP.Sprint5.Task2.V24.Lib
{
    public class DataService : ISprint5Task2V24
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");

            
            FileInfo fileInfo = new FileInfo(path);
            if (fileInfo.Exists)
            {
                fileInfo.Delete();
            }

            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.GetUpperBound(1) + 1;

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    int value = matrix[i, j];
                    int transformed;

                    if (value > 0)
                    {
                        transformed = 1;
                    }
                    else if (value < 0)
                    {
                        transformed = 0;
                    }
                    else
                    {
                        transformed = 0; // 0 остаётся 0
                    }

                    if (j != columns - 1)
                    {
                        sb.Append($"{transformed};");
                    }
                    else
                    {
                        sb.Append(transformed);
                    }
                }

                if (i != rows - 1)
                {
                    sb.AppendLine();
                }
            }

            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            return path;
        }
    }
}
