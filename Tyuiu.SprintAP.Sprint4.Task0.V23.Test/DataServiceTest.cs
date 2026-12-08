using Tyuiu.SprintAP.Sprint4.Task0.V23.Lib;

namespace Tyuiu.SprintAP.Sprint4.Task0.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void GetMultOddArrElTest()
        {
            DataService ds = new DataService();
            int[] array = { 9, 3, 7, 1, 5, 5, 3, 2, 1, 7 };

            var res = ds.GetMultOddArrEl(array);

            Assert.AreEqual(99225, res);
        }

        [TestMethod]
        public void GetMultOddArrElOnlyOddTest()
        {
            DataService ds = new DataService();
            int[] array = { 1, 3, 5, 7, 9 };

            var res = ds.GetMultOddArrEl(array);

            Assert.AreEqual(945, res);
        }

        [TestMethod]
        public void GetMultOddArrElWithEvenTest()
        {
            DataService ds = new DataService();
            int[] array = { 3, 4, 5 };

            var res = ds.GetMultOddArrEl(array);

            Assert.AreEqual(15, res);
        }

        [TestMethod]
        public void GetMultOddArrElWithZeroTest()
        {
            DataService ds = new DataService();
            int[] array = { 0, 1, 7 };

            var res = ds.GetMultOddArrEl(array);

            Assert.AreEqual(7, res);
        }

        [TestMethod]
        public void GetMultOddArrElNoOddTest()
        {
            DataService ds = new DataService();
            int[] array = { 2, 4, 6, 8 };

            var res = ds.GetMultOddArrEl(array);

            Assert.AreEqual(1, res);
        }

        [TestMethod]
        public void GetMultOddArrElSingleOddTest()
        {
            DataService ds = new DataService();
            int[] array = { 5 };

            var res = ds.GetMultOddArrEl(array);

            Assert.AreEqual(5, res);
        }
    }
}
