using System.IO;
using Tyuiu.YuschenkovDP.Sprint5.Task2.V24.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task2.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedSaveToFileTextData()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[3, 3]
            {
                { 6, 0, 6 },
                { -1, -8, 7 },
                { 5, 1, 0 }
            };

            string path = ds.SaveToFileTextData(matrix);

            FileInfo fileInfo = new FileInfo(path);
            Assert.IsTrue(fileInfo.Exists);

            string actualContent = File.ReadAllText(path);
            string expectedContent = "1;0;1\r\n0;0;1\r\n1;1;0";

            Assert.AreEqual(expectedContent, actualContent);
        }
    }
}
