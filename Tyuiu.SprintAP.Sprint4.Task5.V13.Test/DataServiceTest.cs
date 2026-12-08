using Tyuiu.SprintAP.Sprint4.Task5.V13.Lib;

namespace Tyuiu.SprintAP.Sprint4.Task5.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private static void AssertMatrixEqual(int[,] expected, int[,] actual)
        {
            Assert.AreEqual(expected.GetLength(0), actual.GetLength(0));
            Assert.AreEqual(expected.GetLength(1), actual.GetLength(1));

            for (int i = 0; i < expected.GetLength(0); i++)
            {
                for (int j = 0; j < expected.GetLength(1); j++)
                {
                    Assert.AreEqual(expected[i, j], actual[i, j], $"Элемент [{i}, {j}]");
                }
            }
        }

        [TestMethod]
        public void CalculateTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { -2, 0, 5 },
                { 3, -1, 4 },
                { 5, -2, 0 }
            };
            int[,] expected = {
                { 0, 0, 5 },
                { 3, 0, 4 },
                { 5, 0, 0 }
            };

            var res = ds.Calculate(array);

            AssertMatrixEqual(expected, res);
        }

        [TestMethod]
        public void CalculateNoNegativeTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 0, 1, 2 },
                { 3, 4, 5 }
            };
            int[,] expected = {
                { 0, 1, 2 },
                { 3, 4, 5 }
            };

            var res = ds.Calculate(array);

            AssertMatrixEqual(expected, res);
        }

        [TestMethod]
        public void CalculateAllNegativeTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { -2, -1 },
                { -5, -3 }
            };
            int[,] expected = {
                { 0, 0 },
                { 0, 0 }
            };

            var res = ds.Calculate(array);

            AssertMatrixEqual(expected, res);
        }

        [TestMethod]
        public void CalculateSingleNegativeTest()
        {
            DataService ds = new DataService();
            int[,] array = { { -2 } };
            int[,] expected = { { 0 } };

            var res = ds.Calculate(array);

            AssertMatrixEqual(expected, res);
        }

        [TestMethod]
        public void CalculateDoesNotMutateSourceTest()
        {
            DataService ds = new DataService();
            int[,] array = {
                { -2, 5 },
                { 4, -1 }
            };
            int[,] original = {
                { -2, 5 },
                { 4, -1 }
            };

            ds.Calculate(array);

            AssertMatrixEqual(original, array);
        }
    }
}
