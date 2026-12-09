using System.IO;
using Tyuiu.YuschenkovDP.Sprint5.Task6.V3.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task6.V3.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadFromDataFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V3.txt");
            File.WriteAllText(path, "Hello, Мир! Это is my first program.");

            DataService ds = new DataService();
            int actual = ds.LoadFromDataFile(path);
            int expected = 21;

            Assert.AreEqual(expected, actual);
        }
    }
}
