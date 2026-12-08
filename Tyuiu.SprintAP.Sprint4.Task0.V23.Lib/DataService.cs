using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.SprintAP.Sprint4.Task0.V23.Lib
{
    public class DataService : ISprint4Task0V23
    {
        public int GetMultOddArrEl(int[] array)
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
