using Tyuiu.YuschenkovDP.Sprint5.Task0.V24.Lib;


namespace Tyuiu.YuschenkovDP.Sprint5.Task0.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();
            int x = 3;

            string wait = "1,056";
            string res = ds.SaveToFileTextData(x);

            Assert.IsTrue(File.Exists(res));

            string actualContent = File.ReadAllText(res);

            Assert.AreEqual(wait, actualContent);
        }
    }
}