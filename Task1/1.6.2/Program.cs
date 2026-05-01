using System;
using System.Threading;
using System.Threading.Tasks;

namespace Lab6_Ex2
{
    class Program
    {
        static void Main() {
            Parallel.Invoke(
                () => {
                    Console.WriteLine("Вираз #1 запущений");
                    for (int i = 0; i < 5; i++) { Thread.Sleep(500); Console.WriteLine("Вираз #1: " + i); }
                     },
                () => {
                    Console.WriteLine("\tВираз #2 запущений");
                    for (int i = 0; i < 5; i++) { Thread.Sleep(500); Console.WriteLine("\tВираз #2: " + i); }
                     }
            );
        }
    }
}