using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.SprintAP.Sprint4.Task7.V5.Lib
{
    public class DataService : ISprint4Task7V5
    {
        public int Calculate(int n, int m, string value)
        {
            int[,] matrix = new int[n, m];
            int index = 0;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    matrix[i, j] = value[index] - '0';
                    index++;
                }
            }

            int count = 0;

            foreach (int number in matrix)
            {
                if (number % 2 == 0)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
