using System;
using System.IO;
using Tyuiu.YuschenkovDP.Sprint5.Task4.V18.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task4.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadFromDataFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask4V0.txt");
            File.WriteAllText(path, "1.79");

            DataService ds = new DataService();
            double actual = ds.LoadFromDataFile(path);

            double expected = Math.Round(Math.Cos(1.79) + (Math.Pow(1.79, 2) / 2.0), 3);
            Assert.AreEqual(expected, actual);
        }
    }
}
