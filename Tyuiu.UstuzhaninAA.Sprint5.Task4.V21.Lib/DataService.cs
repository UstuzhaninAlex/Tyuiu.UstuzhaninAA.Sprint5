using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.UstuzhaninAA.Sprint5.Task4.V21.Lib
{
    public class DataService : ISprint5Task4V21
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Trim();
            strX = strX.Replace(',', '.');
            double x = double.Parse(strX, CultureInfo.InvariantCulture);

            double y = Math.Pow(x, 3) * Math.Cos(x) + 2 * x;
            return Math.Round(y, 3);
        }
    }
}
