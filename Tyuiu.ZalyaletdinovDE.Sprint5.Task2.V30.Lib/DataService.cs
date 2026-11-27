using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
namespace Tyuiu.ZalyaletdinovDE.Sprint5.Task2.V30.Lib
{
    public class DataService : ISprint5Task2V30
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");

            FileInfo fileinfo = new FileInfo(path);
            if (fileinfo.Exists)
            {
                File.Delete(path);
            }

            int rows = matrix.GetUpperBound(1) + 1;
            int columns = matrix.Length / rows;

            for (int i = 0; i < columns; i++)
            {
                for (int j = 0; j < rows; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        matrix[i, j] = 1;
                    } else
                    {
                        matrix[i, j] = 0;
                    }
                }
            }

            string str = "";

            for (int i = 0;i < columns; i++)
            {
                for (int j = 0;j < rows; j++)
                {
                    if (j != columns - 1)
                    {
                        str = str + matrix[i, j] + ";";
                    } else
                    {
                        str = str + matrix[i, j];
                    }
                }

                if (i != rows - 1) 
                {
                    File.AppendAllText(path, str + "\n");
                } else
                {
                    File.AppendAllText(path, str);
                }
                str = "";
            }

            return path;
        }
    }
}
