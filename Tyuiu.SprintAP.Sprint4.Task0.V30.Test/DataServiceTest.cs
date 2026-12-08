using Tyuiu.SprintAP.Sprint4.Task0.V30.Lib;

namespace Tyuiu.SprintAP.Sprint4.Task0.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        // Product of even elements (assignment condition).

        [TestMethod]
        public void GetMultEvenArrElTest()
        {
            DataService ds = new DataService();
            int[] array = { 6, 7, 8, 7, 6, 5, 6, 9, 9, 5, 7, 9, 7, 8, 7 };

            var res = ds.GetMultEvenArrEl(array);

            Assert.AreEqual(13824, res);
        }

        [TestMethod]
        public void GetMultEvenArrElOnlyEvenTest()
        {
            DataService ds = new DataService();
            int[] array = { 2, 4, 6, 8 };

            var res = ds.GetMultEvenArrEl(array);

            Assert.AreEqual(384, res);
        }

        [TestMethod]
        public void GetMultEvenArrElWithOddTest()
        {
            DataService ds = new DataService();
            int[] array = { 3, 4, 5 };

            var res = ds.GetMultEvenArrEl(array);

            Assert.AreEqual(4, res);
        }

        [TestMethod]
        public void GetMultEvenArrElNoEvenTest()
        {
            DataService ds = new DataService();
            int[] array = { 1, 3, 5, 7, 9 };

            var res = ds.GetMultEvenArrEl(array);

            Assert.AreEqual(1, res);
        }

        [TestMethod]
        public void GetMultEvenArrElSingleEvenTest()
        {
            DataService ds = new DataService();
            int[] array = { 8 };

            var res = ds.GetMultEvenArrEl(array);

            Assert.AreEqual(8, res);
        }

        // Sum of even elements (official ISprint4Task0V30 interface method).

        [TestMethod]
        public void GetSumEvenArrElTest()
        {
            DataService ds = new DataService();
            int[] array = { 6, 7, 8, 7, 6, 5, 6, 9, 9, 5, 7, 9, 7, 8, 7 };

            var res = ds.GetSumEvenArrEl(array);

            Assert.AreEqual(34, res);
        }

        [TestMethod]
        public void GetSumEvenArrElWithOddTest()
        {
            DataService ds = new DataService();
            int[] array = { 3, 4, 5 };

            var res = ds.GetSumEvenArrEl(array);

            Assert.AreEqual(4, res);
        }

        [TestMethod]
        public void GetSumEvenArrElNoEvenTest()
        {
            DataService ds = new DataService();
            int[] array = { 1, 3, 5, 7, 9 };

            var res = ds.GetSumEvenArrEl(array);

            Assert.AreEqual(0, res);
        }

        [TestMethod]
        public void GetSumEvenArrElSingleEvenTest()
        {
            DataService ds = new DataService();
            int[] array = { 8 };

            var res = ds.GetSumEvenArrEl(array);

            Assert.AreEqual(8, res);
        }
    }
}
