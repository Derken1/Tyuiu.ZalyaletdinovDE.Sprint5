using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ZalyaletdinovDE.Sprint5.Task6.V19.Lib
{
    public class DataService : ISprint5Task6V19
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] strings = text.Split(" ");
            int count = 0;
            for (int i = 0; i < strings.Length; i++)
            {
                if (int.TryParse(strings[i], out int number) && strings[i].Length == 2)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
