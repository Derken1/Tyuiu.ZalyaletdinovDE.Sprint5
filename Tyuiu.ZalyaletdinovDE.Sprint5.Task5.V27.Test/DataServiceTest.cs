namespace Tyuiu.ZalyaletdinovDE.Sprint5.Task5.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string path = @"C:\DataSprint5\InPutDataFileTask5V27.txt";

            FileInfo file = new FileInfo(path);
            bool FileExists = file.Exists;
            bool wait = true;
            Assert.AreEqual(wait, FileExists);
        }
    }
}
