using System;
using System.Threading;
using System.Threading.Tasks;

namespace Paral_Invoke
{
    class Program
    {
        static void Meth()
        {
            Console.WriteLine("Meth запущений");
            for (int count = 0; count < 5; count++)
            {
                Thread.Sleep(500);
                Console.WriteLine("В методі Meth підрахунок = " + count);
            }
            Console.WriteLine("Meth завершений");
        }

        static void Meth2()
        {
            Console.WriteLine("\tMeth2 запущений");
            for (int count = 0; count < 5; count++)
            {
                Thread.Sleep(500);
                Console.WriteLine("\tВ методі Meth2 підрахунок = " + count);
            }
            Console.WriteLine("\tMeth2 завершений");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("\t\tОсновний потік запущений");
            Parallel.Invoke(Meth, Meth2);
            Console.WriteLine("\t\tОсновний потік завершений");
            Console.ReadLine();
        }
        
    }
}