using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.YuschenkovDP.Sprint5.Task7.V7.Lib
{
    public class DataService : ISprint5Task7V7
    {
        public string LoadDataAndSave(string path)
        {
            string outputPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V7.txt");

            FileInfo fileInfo = new FileInfo(outputPath);
            if (fileInfo.Exists)
            {
                fileInfo.Delete();
            }

            string content = File.ReadAllText(path);
            StringBuilder sb = new StringBuilder(content.Length);

            foreach (char c in content)
            {
                bool isUpperRussian = (c >= 'А' && c <= 'Я') || c == 'Ё';
                if (!isUpperRussian)
                {
                    sb.Append(c);
                }
            }

            string result = sb.ToString();
            File.WriteAllText(outputPath, result, Encoding.UTF8);

            return outputPath;
        }
    }
}
