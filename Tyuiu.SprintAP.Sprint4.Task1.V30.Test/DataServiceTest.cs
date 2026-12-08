using Tyuiu.SprintAP.Sprint4.Task1.V30.Lib;

namespace Tyuiu.SprintAP.Sprint4.Task1.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CalculateTest()
        {
            DataService ds = new DataService();
            int[] array = { 6, 7, 8, 7, 6, 5, 6, 9, 9, 5, 7, 9, 7, 8, 7 };

            var res = ds.Calculate(array);

            Assert.AreEqual(13824, res);
        }

        [TestMethod]
        public void CalculateOnlyEvenTest()
        {
            DataService ds = new DataService();
            int[] array = { 2, 4, 6, 8 };

            var res = ds.Calculate(array);

            Assert.AreEqual(384, res);
        }

        [TestMethod]
        public void CalculateWithOddTest()
        {
            DataService ds = new DataService();
            int[] array = { 3, 4, 5 };

            var res = ds.Calculate(array);

            Assert.AreEqual(4, res);
        }

        [TestMethod]
        public void CalculateNoEvenTest()
        {
            DataService ds = new DataService();
            int[] array = { 1, 3, 5, 7, 9 };

            var res = ds.Calculate(array);

            Assert.AreEqual(1, res);
        }

        [TestMethod]
        public void CalculateSingleEvenTest()
        {
            DataService ds = new DataService();
            int[] array = { 8 };

            var res = ds.Calculate(array);

            Assert.AreEqual(8, res);
        }
    }
}
