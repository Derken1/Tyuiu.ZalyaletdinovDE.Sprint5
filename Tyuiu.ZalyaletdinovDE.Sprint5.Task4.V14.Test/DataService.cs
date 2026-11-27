namespace Tyuiu.ZalyaletdinovDE.Sprint5.Task4.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string path = @"C:\DataSprint5\InPutDataFileTask4V14.txt";

            FileInfo file = new FileInfo(path);
            bool FileExists = file.Exists;
            bool wait = true;
            Assert.AreEqual(wait, FileExists);
        }
    }
}
