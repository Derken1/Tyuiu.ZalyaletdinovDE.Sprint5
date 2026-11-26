using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
namespace Tyuiu.ZalyaletdinovDE.Sprint5.Task1.V8.Lib
{
    public class DataService : ISprint5Task1V8
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            double res;
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");
            FileInfo file = new FileInfo(path);
            if (file.Exists)
            {
                File.Delete(path);
            }
            for (int i = startValue; i <= stopValue; i++)
            {
                if (2 * i - 2 == 0)
                {
                    res = 0;
                } else
                {
                    res = 4 - 2 * i + (2 + Math.Cos(i)) / (2 * i - 2);
                }
                
                res = Math.Round(res, 2);

                if (i != stopValue)
                {
                    File.AppendAllText(path, res.ToString() + "\n");
                } else
                {
                    File.AppendAllText(path, res.ToString());
                }
                
            }
            return path;
        }
    }
}
