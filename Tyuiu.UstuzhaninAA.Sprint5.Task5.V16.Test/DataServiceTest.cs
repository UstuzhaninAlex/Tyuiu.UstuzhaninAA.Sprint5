using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.UstuzhaninAA.Sprint5.Task5.V16.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint5.Task5.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = @"C:\Users\Andre\source\repos\Tyuiu.UstuzhaninAA.Sprint5\Tyuiu.UstuzhaninAA.Sprint5.Task5.V16\InPutDataFileTask5V16.txt.txt";

            double res = ds.LoadFromDataFile(path);
            double wait = -10;

            Assert.AreEqual(wait, res);
        }
    }
}
