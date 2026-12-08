using Tyuiu.SprintAP.Sprint4.Task2.V14.Lib;

namespace Tyuiu.SprintAP.Sprint4.Task2.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CalculateTest()
        {
            DataService ds = new DataService();
            int[] array = { 2, 3, 4, 5, 6, 7, 8, 1, 2, 3, 4, 5 };

            var res = ds.Calculate(array);

            Assert.AreEqual(1575, res);
        }

        [TestMethod]
        public void CalculateOnlyOddTest()
        {
            DataService ds = new DataService();
            int[] array = { 1, 3, 5, 7 };

            var res = ds.Calculate(array);

            Assert.AreEqual(105, res);
        }

        [TestMethod]
        public void CalculateWithEvenTest()
        {
            DataService ds = new DataService();
            int[] array = { 1, 2, 3, 4, 5 };

            var res = ds.Calculate(array);

            Assert.AreEqual(15, res);
        }

        [TestMethod]
        public void CalculateNoOddTest()
        {
            DataService ds = new DataService();
            int[] array = { 2, 4, 6, 8 };

            var res = ds.Calculate(array);

            Assert.AreEqual(1, res);
        }

        [TestMethod]
        public void CalculateSingleOddTest()
        {
            DataService ds = new DataService();
            int[] array = { 7 };

            var res = ds.Calculate(array);

            Assert.AreEqual(7, res);
        }
    }
}
