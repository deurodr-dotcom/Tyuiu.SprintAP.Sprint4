using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.SprintAP.Sprint4.Task2.V14.Lib
{
    public class DataService : ISprint4Task2V14
    {
        public int Calculate(int[] array)
        {
            int product = 1;

            foreach (int value in array)
            {
                if (value % 2 != 0)
                {
                    product *= value;
                }
            }

            return product;
        }
    }
}
