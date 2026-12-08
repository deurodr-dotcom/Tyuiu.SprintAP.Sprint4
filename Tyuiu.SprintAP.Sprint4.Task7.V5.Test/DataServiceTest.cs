using Tyuiu.SprintAP.Sprint4.Task7.V5.Lib;

namespace Tyuiu.SprintAP.Sprint4.Task7.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CalculateTest()
        {
            DataService ds = new DataService();

            var res = ds.Calculate(3, 3, "246813579");

            Assert.AreEqual(4, res);
        }

        [TestMethod]
        public void CalculateAllEvenTest()
        {
            DataService ds = new DataService();

            var res = ds.Calculate(3, 3, "222222222");

            Assert.AreEqual(9, res);
        }

        [TestMethod]
        public void CalculateAllOddTest()
        {
            DataService ds = new DataService();

            var res = ds.Calculate(3, 3, "135791357");

            Assert.AreEqual(0, res);
        }

        [TestMethod]
        public void CalculateDifferentDimensionsTest()
        {
            DataService ds = new DataService();

            var res = ds.Calculate(2, 3, "123456");

            Assert.AreEqual(3, res);
        }

        [TestMethod]
        public void CalculateZeroIsEvenTest()
        {
            DataService ds = new DataService();

            var res = ds.Calculate(1, 1, "0");

            Assert.AreEqual(1, res);
        }
    }
}
