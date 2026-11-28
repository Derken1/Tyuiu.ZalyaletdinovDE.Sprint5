using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ZalyaletdinovDE.Sprint5.Task7.V5.Lib
{
    public class DataService : ISprint5Task7V5
    {
        public string LoadDataAndSave(string path)
        {
            string pathSaveFile = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V5.txt");
            FileInfo fileInfo = new FileInfo(pathSaveFile);
            if (fileInfo.Exists )
            {
                File.Delete(pathSaveFile);
            }
            string strLine = "";
            string latinChar = "QWERTYUIOPASDFGHJKLZXCVBNMqwertyuiopasdfghjklzxcvbnm";
            string text = File.ReadAllText(path);

            for (int i = 0; i < text.Length; i++)
            {
                if (!latinChar.Contains(text[i]))
                {
                    strLine += text[i];
                }
            }
            while (strLine.Contains("  "))
            {
                strLine = strLine.Replace("  ", " ");
            }
            strLine = strLine
                .Replace(" .", ".")
                .Replace(" ,", ",")
                .Replace(" !", "!")
                .Replace(" ?", "?")
                .Trim();
            File.WriteAllText(pathSaveFile, strLine);
            return pathSaveFile;
        }
    }
}
