using System;
using System.IO;
using System.Text;
using Tyuiu.YuschenkovDP.Sprint5.Task3.V13.Lib;

namespace Tyuiu.YuschenkovDP.Sprint5.Task3.V13.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedSaveToFileData()
        {
            DataService ds = new DataService();
            int x = 3;

            string path = ds.SaveToFileTextData(x);

            FileInfo fileInfo = new FileInfo(path);
            Assert.IsTrue(fileInfo.Exists);

            double actual;
            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open), Encoding.UTF8))
            {
                actual = reader.ReadDouble();
            }

            
            double expected = 207;
            Assert.AreEqual(expected, actual);
        }
    }
}
