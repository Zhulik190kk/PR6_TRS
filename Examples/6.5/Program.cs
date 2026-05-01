using System;
using System.Threading.Tasks;

namespace Paral_break
{
    class Program
    {
        static int[] arr = null!;

        static void Calculations(int i, ParallelLoopState pls)
        {
            if (arr[i] < 0)
            {
                pls.Break();
                return;              
            }

            if ((0 < arr[i]) && (arr[i] < 999999))
                arr[i] = 1;
            else if ((999999 < arr[i]) && (arr[i] < 1999999))
                arr[i] = 10;
            else if ((1999999 < arr[i]) && (arr[i] < 123999999))
                arr[i] = 100;
        }

        static void Main(string[] args)
        {
            arr = new int[100000000];

            for (int i = 0; i < arr.Length; i++)
                arr[i] = i;

            arr[1000] = -10;

            Console.WriteLine("Початок виконання паралельного циклу...\n");

            ParallelLoopResult loopResult = Parallel.For(0, arr.Length, Calculations);

            if (!loopResult.IsCompleted && loopResult.LowestBreakIteration.HasValue)
            {
                Console.WriteLine("Цикл завершився передчасно через від'ємне значення!");
                Console.WriteLine($"Найменший індекс, на якому було викликано Break: {loopResult.LowestBreakIteration}");
            }
            else
            {
                Console.WriteLine("Цикл завершився повністю.");
            }

            Console.WriteLine("\nОсновний потік завершено.");
            Console.ReadLine();
        }
    }
}