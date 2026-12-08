using Tyuiu.SprintAP.Sprint5.Task0.V1.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task0.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [Ignore("Ожидает реализации по условию задания.")]
        public void SaveToFileTextDataTest()
        {
            DataService ds = new DataService();

            var res = ds.SaveToFileTextData(1);

            Assert.IsNotNull(res);
        }
    }
}
