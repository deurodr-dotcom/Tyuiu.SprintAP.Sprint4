using Tyuiu.SprintAP.Sprint4.Task4.V25.Lib;

namespace Tyuiu.SprintAP.Sprint4.Task4.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CalculateTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 3, 2, 4, 4, 4 },
                { 2, 6, 6, 3, 2 },
                { 4, 2, 5, 5, 3 },
                { 5, 5, 6, 4, 3 },
                { 2, 6, 5, 6, 2 }
            };

            var res = ds.Calculate(array);

            Assert.AreEqual(62, res);
        }

        [TestMethod]
        public void CalculateOnlyEvenTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 2, 4 },
                { 6, 2 }
            };

            var res = ds.Calculate(array);

            Assert.AreEqual(14, res);
        }

        [TestMethod]
        public void CalculateWithOddTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 2, 3 },
                { 4, 5 }
            };

            var res = ds.Calculate(array);

            Assert.AreEqual(6, res);
        }

        [TestMethod]
        public void CalculateNoEvenTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 3, 5 },
                { 5, 3 }
            };

            var res = ds.Calculate(array);

            Assert.AreEqual(0, res);
        }

        [TestMethod]
        public void CalculateSingleEvenTest()
        {
            DataService ds = new DataService();
            int[,] array = { { 6 } };

            var res = ds.Calculate(array);

            Assert.AreEqual(6, res);
        }
    }
}
