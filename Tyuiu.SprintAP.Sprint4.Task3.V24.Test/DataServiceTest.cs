using Tyuiu.SprintAP.Sprint4.Task3.V24.Lib;

namespace Tyuiu.SprintAP.Sprint4.Task3.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CalculateTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 3, 6, 1, 7, 3 },
                { 2, 3, 7, 1, 1 },
                { 1, 2, 5, 5, 1 },
                { 7, 6, 7, 6, 2 },
                { 7, 6, 4, 5, 8 }
            };

            var res = ds.Calculate(array);

            Assert.AreEqual(2, res);
        }

        [TestMethod]
        public void CalculateMinInFirstRowTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 1, 3, 1 },
                { 1, 5, 1 },
                { 1, 7, 1 }
            };

            var res = ds.Calculate(array);

            Assert.AreEqual(3, res);
        }

        [TestMethod]
        public void CalculateMinInLastRowTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 1, 8, 1 },
                { 1, 6, 1 },
                { 1, 4, 1 }
            };

            var res = ds.Calculate(array);

            Assert.AreEqual(4, res);
        }

        [TestMethod]
        public void CalculateAllSameTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 1, 5, 1 },
                { 1, 5, 1 },
                { 1, 5, 1 }
            };

            var res = ds.Calculate(array);

            Assert.AreEqual(5, res);
        }

        [TestMethod]
        public void CalculateSingleRowTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 1, 4, 1 }
            };

            var res = ds.Calculate(array);

            Assert.AreEqual(4, res);
        }
    }
}
