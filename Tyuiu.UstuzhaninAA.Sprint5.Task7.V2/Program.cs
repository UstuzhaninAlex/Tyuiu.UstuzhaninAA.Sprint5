using System;
using System.IO;
using Tyuiu.UstuzhaninAA.Sprint5.Task7.V2.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint5.Task7.V2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Устюжанин А. А. | ИСПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #2                                                              *");
            Console.WriteLine("* Выполнил: Устюжанин Алексей Андрееич | ИСПб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл C:\\DataSprint5\\InPutDataFileTask7V2.txt в котором есть набор *");
            Console.WriteLine("* символьных данных. Заменить все цифры на символ \"#\".                  *");
            Console.WriteLine("* Полученный результат сохранить в файл OutPutDataFileTask7V2.txt.        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(@"C:\", "DataSprint5", "InPutDataFileTask7V2.txt");
            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string pathSaveFile = ds.LoadDataAndSave(path);
            Console.WriteLine("Результат сохранён в файл: " + pathSaveFile);
            Console.WriteLine("Содержимое файла: " + File.ReadAllText(pathSaveFile));

            Console.ReadKey();
        }
    }
}
