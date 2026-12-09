using Tyuiu.YuschenkovDP.Sprint5.Task1.V16.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task1.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedSaveToFileTextData()
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            string path = ds.SaveToFileTextData(startValue, stopValue);

            FileInfo fileInfo = new FileInfo(path);
            Assert.IsTrue(fileInfo.Exists);

            string[] lines = File.ReadAllLines(path);
            Assert.AreEqual(11, lines.Length); // значений от -5 до 5 включительно ровно 11
        }
    }
}
