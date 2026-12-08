using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.UstuzhaninAA.Sprint5.Task7.V2.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint5.Task7.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();

            string inputPath = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V2.txt");
            File.WriteAllText(inputPath, "Hello 123 World 45!");

            string savePath = ds.LoadDataAndSave(inputPath);

            FileInfo fileInfo = new FileInfo(savePath);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
            Assert.AreEqual("Hello ### World ##!", File.ReadAllText(savePath));
        }
    }
}
