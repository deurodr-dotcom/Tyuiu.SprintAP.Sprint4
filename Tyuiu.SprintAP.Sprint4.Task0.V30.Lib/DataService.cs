using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.SprintAP.Sprint4.Task0.V30.Lib
{
    public class DataService : ISprint4Task0V30
    {
        // Метод интерфейса варианта 30 (официальная DLL): сумма четных элементов.
        public int GetSumEvenArrEl(int[] array)
        {
            int sum = 0;

            foreach (int value in array)
            {
                if (value % 2 == 0)
                {
                    sum += value;
                }
            }

            return sum;
        }

        // Условие задания: произведение четных элементов.
        public int GetMultEvenArrEl(int[] array)
        {
            int product = 1;

            foreach (int value in array)
            {
                if (value % 2 == 0)
                {
                    product *= value;
                }
            }

            return product;
        }
    }
}
