using System;
using System.Threading.Tasks;

namespace paral_for
{
    class Program
    {
        static int[] arr;

        static void Calculations(int i)
        {
            if ((0 < arr[i]) && (arr[i] < 9999999))
                arr[i] = 1;
            
            if ((999999 < arr[i]) && (arr[i] < 1999999))
                arr[i] = 10;
            
            if ((1999999 < arr[i]) && (arr[i] < 123999999))
                arr[i] = 100;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Основний поток запущений.");

            arr = new int[100000000];

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = i;
            }

            Parallel.For(0, arr.Length, Calculations);

            Console.WriteLine("Основний потік завершений.");
            Console.ReadLine();
        }
    }
}