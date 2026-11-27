using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
namespace Tyuiu.ZalyaletdinovDE.Sprint5.Task4.V14.Lib
{
    public class DataService : ISprint5Task4V14
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Replace(".", ",");
            double res = Math.Sin(Math.Pow(Convert.ToDouble(strX), 3)) + 2 / Convert.ToDouble(strX);
            return Math.Round(res, 3);
        }
    }
}
