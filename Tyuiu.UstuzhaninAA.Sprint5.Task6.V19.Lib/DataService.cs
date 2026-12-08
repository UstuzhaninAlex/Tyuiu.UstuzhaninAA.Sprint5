using System;
using System.IO;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.UstuzhaninAA.Sprint5.Task6.V19.Lib
{
    public class DataService : ISprint5Task6V19
    {
        public int LoadFromDataFile(string path)
        {
            int count = 0;
            string content = File.ReadAllText(path);

            MatchCollection matches = Regex.Matches(content, @"\d+");
            foreach (Match match in matches)
            {
                if (match.Value.Length == 2)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
