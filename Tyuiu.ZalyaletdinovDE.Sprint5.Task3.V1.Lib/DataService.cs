using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ZalyaletdinovDE.Sprint5.Task3.V1.Lib
{
    public class DataService : ISprint5Task3V1
    {
        public string SaveToFileTextData(int x)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");

            double res = (Math.Pow(x, 3) - 8) / (double)(2 * Math.Pow(x, 2));
            res = Math.Round(res, 3);

            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.OpenOrCreate), Encoding.UTF8))
            {
                writer.Write(BitConverter.GetBytes(res));
            }
            return path;
        }
    }
}
