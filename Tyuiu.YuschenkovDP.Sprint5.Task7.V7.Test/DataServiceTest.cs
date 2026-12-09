using System.IO;
using Tyuiu.YuschenkovDP.Sprint5.Task7.V7.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task7.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadDataAndSave()
        {
            string inputPath = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V7.txt");
            File.WriteAllText(inputPath, "Hello, Мир! Это Is My First Program.");

            DataService ds = new DataService();
            string outputPath = ds.LoadDataAndSave(inputPath);

            Assert.IsTrue(File.Exists(outputPath));

            string actual = File.ReadAllText(outputPath);
            string expected = "Hello, ир! то Is My First Program.";

            Assert.AreEqual(expected, actual);
        }
    }
}
