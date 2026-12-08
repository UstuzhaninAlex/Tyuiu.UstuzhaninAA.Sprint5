using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.UstuzhaninAA.Sprint5.Task4.V21.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint5.Task4.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask4V0.txt");
            File.WriteAllText(path, "2.5");

            double res = ds.LoadFromDataFile(path);
            double wait = -7.518;

            Assert.AreEqual(wait, res);
        }
    }
}
