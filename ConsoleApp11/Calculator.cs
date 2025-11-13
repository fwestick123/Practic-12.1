using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Calculator
    {
        internal static void Add(double a, double b)
        {
            Console.WriteLine($"{a} + {b} = {a + b}");
        }
        internal static void Subtract(double a, double b)
        {
            Console.WriteLine($"{a} - {b} = {a - b}");
        }
        internal static void Multiply(double a, double b)
        {
            Console.WriteLine($"{a} * {b} = {a * b}");
        }
        internal static void Division(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine(" ОШИБКА!\nЧто за гений делит на 0");
                return;
            }
            Console.WriteLine($"{a} / {b} = {a / b}");
        }
    }
}
