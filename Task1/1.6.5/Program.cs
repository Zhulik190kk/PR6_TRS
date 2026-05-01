using System;
using System.Threading.Tasks;

namespace Lab6_Ex6_5
{
    class Program
    {
        static int[] arr;

        static void Calculations(int i, ParallelLoopState pls)
        {
            if (arr[i] < 0) 
            {
                Console.WriteLine($"Знайдено від'ємне значення на ітерації {i}. Перериваємо...");
                pls.Break();
            }
            
            if (arr[i] > 0) arr[i] = (int)Math.Sqrt(arr[i]);
        }

        static void Main(string[] args)
        {
            arr = new int[1000000];
            for (int i = 0; i < arr.Length; i++) arr[i] = i;
            
            arr[500] = -10;

            Console.WriteLine("Запуск паралельного циклу з можливістю переривання...");
            
            ParallelLoopResult result = Parallel.For(0, arr.Length, Calculations);
            if (!result.IsCompleted)
            {
                Console.WriteLine($"Цикл був перерваний. Найнижчий індекс Break: {result.LowestBreakIteration}");
            }
            
            Console.ReadLine();
        }
    }
}