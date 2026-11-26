using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
namespace Tyuiu.ZalyaletdinovDE.Sprint5.Task0.V5.Lib
{
    public class DataService : ISprint5Task0V5
    {
        public string SaveToFileTextData(int x)
        {
            //string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt";
            string path = Path.Combine(Directory.GetCurrentDirectory(), "OutPutFileTask0.txt");
            double res = Math.Log((x + 1) / (double)(x + 2));
            res = Math.Round(res, 3);
            File.WriteAllText(path, res.ToString());
            return path;
        }
    }
}
