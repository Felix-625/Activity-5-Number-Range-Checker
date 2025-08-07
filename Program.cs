using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Number_Range_Checker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = new int[10];
            int evencount = 0;
            int oddcount = 0;
            int divfive = 0;

            Console.WriteLine("Enter 10 Integers\n");
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Integer #{i + 1}: ");
                num[i] = int.Parse(Console.ReadLine());

                if (num[i]%2 == 0)
                {
                    evencount++;
                }
                else if (num[i]%5 == 0)
                {
                    divfive++;
                }
                else
                {
                    oddcount++;
                }
            }


            Console.WriteLine($"The user enter {evencount} even numbers");
            Console.WriteLine($"The user enter {oddcount} odd numbers");
            Console.WriteLine($"The user enter {divfive} divisible by 5 numbers");
        }
    }
}
