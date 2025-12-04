using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    internal class Program
    {
        static unsafe void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5 };


            Console.Write("До: ");
            foreach (var n in numbers)
                Console.Write(n + " ");
            Console.WriteLine();


            fixed (int* p = numbers)
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    *(p + i) += 10;
                }
            }
            Console.Write("После: ");
            foreach (var n in numbers)
                Console.Write(n + " ");
            Console.WriteLine();
        }
    }
}
