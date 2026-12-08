using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.UstuzhaninAA.Sprint5.Task5.V16.Lib
{
    public class DataService : ISprint5Task5V16
    {
        public double LoadFromDataFile(string path)
        {
            double maxVal = double.MinValue;
            bool found = false;

            string content = File.ReadAllText(path);
            string[] tokens = content.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                string normalized = token.Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                {
                    val = Math.Round(val, 3);
                    if (val % 1 == 0 && val != 0 && (long)val % 10 == 0)
                    {
                        if (!found || val > maxVal)
                        {
                            maxVal = val;
                            found = true;
                        }
                    }
                }
            }

            return found ? Math.Round(maxVal, 3) : 0;
        }
    }
}
