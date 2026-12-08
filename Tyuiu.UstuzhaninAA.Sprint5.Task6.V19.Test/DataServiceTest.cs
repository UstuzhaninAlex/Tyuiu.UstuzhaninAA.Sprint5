using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.UstuzhaninAA.Sprint5.Task6.V19.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint5.Task6.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V19.txt");
            File.WriteAllText(path, "abc 12 def 345 gh 67 ij 8 kl 90");

            int res = ds.LoadFromDataFile(path);
            int wait = 3;

            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V19.txt");
            File.WriteAllText(path, "10 20 30");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}
