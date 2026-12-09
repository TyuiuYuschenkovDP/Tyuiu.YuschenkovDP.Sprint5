using System;
using System.IO;
using Tyuiu.YuschenkovDP.Sprint5.Task5.V27.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task5.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadFromDataFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V27.txt");
            File.WriteAllText(path, "-6 6 20 15.33 -0.67 11 4.06 -1.61 -9.48 -6 -4.93 -3.61 8 -1 17 19 19.92 8 -5 -3.35");

            DataService ds = new DataService();
            double actual = ds.LoadFromDataFile(path);
            double expected = 7.5;

            Assert.AreEqual(expected, actual);
        }
    }
}
