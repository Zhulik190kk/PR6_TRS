using System;
using System.Threading.Tasks;
using System.Diagnostics;

namespace paral_for2
{
    class Program
    {
        static int[] arr;

        static void Calculations(int i)
        {
            if ((0 < arr[i]) && (arr[i] < 999999))
                arr[i] = 1;
            
            if ((999999 < arr[i]) && (arr[i] < 1999999))
                arr[i] = 10;
            
            if ((1999999 < arr[i]) && (arr[i] < 123999999))
                arr[i] = 100;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Основний потік запущено.");

            Stopwatch sw = new Stopwatch();
            arr = new int[100000000];

            sw.Start();
            Parallel.For(0, arr.Length, (i) => arr[i] = i);
            sw.Stop();
            Console.WriteLine("Паралельно виконуємий цикл ініціалізації: {0} секунд", sw.Elapsed.TotalSeconds);

            sw.Reset();

            sw.Start();
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = i;
            }
            sw.Stop();
            Console.WriteLine("Послідовно виконуємий цикл ініціалізації: {0} секунд", sw.Elapsed.TotalSeconds);

            Console.WriteLine();

            sw.Reset();
            sw.Start();
            Parallel.For(0, arr.Length, Calculations);
            sw.Stop();
            Console.WriteLine("Паралельно виконуємий цикл перетворення: {0} секунд", sw.Elapsed.TotalSeconds);

            sw.Reset();
            sw.Start();
            for (int i = 0; i < arr.Length; i++)
            {
                Calculations(i);
            }
            sw.Stop();
            Console.WriteLine("Послідовно виконуємий цикл перетворення: {0} секунд", sw.Elapsed.TotalSeconds);

            Console.WriteLine("Основний потік завершено.");
            Console.ReadLine();
        }
    }
}