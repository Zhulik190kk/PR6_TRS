using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Lab6_Ex1
{
    class Program
    {
        static void Meth() {
            Console.WriteLine("Meth запущений");
            for (int i = 0; i < 5; i++) { Thread.Sleep(500); Console.WriteLine("Meth: " + i); }
            Console.WriteLine("Meth завершений");
        }
        static void Meth2() {
            Console.WriteLine("\tMeth2 запущений");
            for (int i = 0; i < 5; i++) { Thread.Sleep(500); Console.WriteLine("\tMeth2: " + i); }
            Console.WriteLine("\tMeth2 завершений");
        }

        static void Main() {
            Stopwatch sw = new Stopwatch();
            Console.WriteLine("--- Послідовно ---");
            sw.Start(); Meth(); Meth2(); sw.Stop();
            double sTime = sw.Elapsed.TotalSeconds;

            Console.WriteLine("\n--- Паралельно (Invoke) ---");
            sw.Restart();
            Parallel.Invoke(Meth, Meth2);
            sw.Stop();
            double pTime = sw.Elapsed.TotalSeconds;

            Console.WriteLine($"\nЕфективність: Прискорення у {sTime / pTime:F2} рази.");
        }
    }
}