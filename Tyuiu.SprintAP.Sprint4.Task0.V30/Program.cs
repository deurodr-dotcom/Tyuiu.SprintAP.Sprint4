using Tyuiu.SprintAP.Sprint4.Task0.V30.Lib;

namespace Tyuiu.SprintAP.Sprint4.Task0.V30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            int[] array = new int[15];

            Console.Title = "Спринт #4 | Выполнил: Alceu. P. R | ИИПБ-23-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Одномерные массивы                                                *");
            Console.WriteLine("* Задание #0                                                              *");
            Console.WriteLine("* Вариант #30                                                             *");
            Console.WriteLine("* Выполнил: Alceu Paulo Rodrigues| ИИПБ-23-1                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан одномерный целочисленный массив на 15 элементов, заполненный        *");
            Console.WriteLine("* значениями с клавиатуры в диапазоне от 5 до 9. Подсчитать               *");
            Console.WriteLine("* произведение четных элементов массива.                                  *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            for (int i = 0; i < array.Length; i++)
            {
                while (true)
                {
                    Console.Write($"Введите {i + 1}-й элемент массива (от 5 до 9): ");

                    if (int.TryParse(Console.ReadLine(), out int value) && value >= 5 && value <= 9)
                    {
                        array[i] = value;
                        break;
                    }

                    Console.WriteLine("Некорректное значение. Введите целое число от 5 до 9.");
                }
            }

            Console.WriteLine("Массив: " + string.Join(", ", array));

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.GetMultEvenArrEl(array));

            Console.ReadLine();
        }
    }
}
