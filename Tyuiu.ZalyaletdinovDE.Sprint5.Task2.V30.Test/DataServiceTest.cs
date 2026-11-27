using Tyuiu.ZalyaletdinovDE.Sprint5.Task2.V30.Lib;
namespace Tyuiu.ZalyaletdinovDE.Sprint5.Task2.V30.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            string path = @"C:\Users\Admin\source\repos\Tyuiu.ZalyaletdinovDE.Sprint5\Tyuiu.ZalyaletdinovDE.Sprint5.Task0.V5\bin\Debug\net8.0\OutPutFileTask2.csv";

            FileInfo file = new FileInfo(path);
            bool FileExists = file.Exists;
            bool wait = true;
            Assert.AreEqual(wait, FileExists);
        }
    }
}
