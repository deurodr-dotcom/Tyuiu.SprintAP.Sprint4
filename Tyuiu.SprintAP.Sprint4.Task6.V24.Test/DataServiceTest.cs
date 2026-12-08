using Tyuiu.SprintAP.Sprint4.Task6.V24.Lib;

namespace Tyuiu.SprintAP.Sprint4.Task6.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CalculateTest()
        {
            DataService ds = new DataService();
            string[] array = { "Компьютер", "Телефон", "Планшет", "Принтер", "Сканер", "Монитор", "Клавиатура" };
            string[] expected = { "Компьютер", "Клавиатура" };

            var res = ds.Calculate(array);

            CollectionAssert.AreEqual(expected, res);
        }

        [TestMethod]
        public void CalculateExactlySevenTest()
        {
            DataService ds = new DataService();
            string[] array = { "Телефон", "Планшет", "Монитор" };
            string[] expected = Array.Empty<string>();

            var res = ds.Calculate(array);

            CollectionAssert.AreEqual(expected, res);
        }

        [TestMethod]
        public void CalculateNoMatchesTest()
        {
            DataService ds = new DataService();
            string[] array = { "Кот", "Дом", "Стол" };
            string[] expected = Array.Empty<string>();

            var res = ds.Calculate(array);

            CollectionAssert.AreEqual(expected, res);
        }

        [TestMethod]
        public void CalculateAllMatchesTest()
        {
            DataService ds = new DataService();
            string[] array = { "Клавиатура", "Компьютер" };
            string[] expected = { "Клавиатура", "Компьютер" };

            var res = ds.Calculate(array);

            CollectionAssert.AreEqual(expected, res);
        }

        [TestMethod]
        public void CalculateEmptyTest()
        {
            DataService ds = new DataService();
            string[] array = Array.Empty<string>();
            string[] expected = Array.Empty<string>();

            var res = ds.Calculate(array);

            CollectionAssert.AreEqual(expected, res);
        }
    }
}
