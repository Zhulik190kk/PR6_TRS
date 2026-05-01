using System;
using System.Threading.Tasks;

namespace Paral_foreach_break
{
    class Program
    {
        static int[] arr;
        static void DisplayArr(int v, ParallelLoopState pls)
        {
            if (v < 0) pls.Break();
            Console.WriteLine("Значення: " + v);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Основний потік запущено.");
            arr = new int[100000000];
            for (int i = 0; i < arr.Length; i++) arr[i] = i;
            arr[10000] = -10;
            ParallelLoopResult loopResult = Parallel.ForEach(arr, DisplayArr);
            if (!loopResult.IsCompleted)
            Console.WriteLine("\nЦикл завершився передчасно через те, " + "що знайдене від‘ємне значення \n" + 
            "на кроці циклу номер " + loopResult.LowestBreakIteration + ".\n");
            Console.WriteLine("Основний потік завершено.");
            Console.ReadLine();
        }
    }
}