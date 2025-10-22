using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revised_Practice.Classes
{
    internal static class NewClass
    {
        public static void Mul(this OldClass o ,int x, int y)
        {
            Console.WriteLine($"Answer is {x*y}");
        }
    }
}
