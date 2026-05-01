using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Lab6_Ex6_6
{
    class Program
    {
        static void Main(string[] args)
        {
            var dataList = Enumerable.Range(1, 10_000_000).ToList();
            Stopwatch sw = new Stopwatch();

            Console.WriteLine("--- Послідовний ForEach ---");
            sw.Start();
            foreach (var item in dataList)
            {
                double d = Math.Pow(item, 2);
            }
            sw.Stop();
            double seqTime = sw.Elapsed.TotalSeconds;
            Console.WriteLine($"Час: {seqTime} сек");

            Console.WriteLine("\n--- Паралельний Parallel.ForEach ---");
            sw.Restart();
            Parallel.ForEach(dataList, item =>
            {
                double d = Math.Pow(item, 2);
            });
            sw.Stop();
            double parTime = sw.Elapsed.TotalSeconds;
            Console.WriteLine($"Час: {parTime} сек");

            Console.WriteLine($"\nЕфективність ForEach: {seqTime / parTime:F2}x прискорення.");
            Console.ReadLine();
        }
    }
}