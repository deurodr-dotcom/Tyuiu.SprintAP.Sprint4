using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.SprintAP.Sprint4.Task6.V24.Lib
{
    public class DataService : ISprint4Task6V24
    {
        public string[] Calculate(string[] array)
        {
            return Array.FindAll(array, value => value.Length > 7);
        }
    }
}
