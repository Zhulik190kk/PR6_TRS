using System;
using System.Threading;
using System.Threading.Tasks;

namespace Paral_Invoke2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\t\tОсновний потік запущений");
            Parallel.Invoke(() =>
            {
                Console.WriteLine("Вираз #1 запущений");
                for (int count = 0; count < 5; count++)
                {
                    Thread.Sleep(500);
                    Console.WriteLine("У виразі #1 підрахунок = " + count); 
                }
                Console.WriteLine("Вираз #1 завершений");
            },
            () =>
            {
                Console.WriteLine("\tВираз #2 запущений");
                for (int count = 0; count < 5; count++)
                {
                    Thread.Sleep(500);
                    Console.WriteLine("\tУ виразі #2 підрахунок = " + count);
                }
                Console.WriteLine("\tВираз #2 завершений");
            });
            Console.WriteLine("Основний потік завершений");
            Console.ReadLine();
        }
    }
}