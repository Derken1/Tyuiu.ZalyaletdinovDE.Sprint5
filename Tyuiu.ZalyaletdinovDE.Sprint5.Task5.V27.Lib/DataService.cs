using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ZalyaletdinovDE.Sprint5.Task5.V27.Lib
{
    public class DataService : ISprint5Task5V27
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] strings = text.Split(' ');
            List<int> nums = new List<int>();

            for (int i = 0; i < strings.Length; i++)
            {
                if (int.TryParse(strings[i], out int number) && number % 6 == 0)
                {
                    nums.Add(number);
                }
            }
            return Math.Round((double)nums.Sum() / nums.Count, 3);
        }
    }
}
