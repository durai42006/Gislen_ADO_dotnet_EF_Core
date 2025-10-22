using Exercise_3.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor= ConsoleColor.DarkMagenta;
            Console.WriteLine("************************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Course Entrollment Application");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("************************************");
            Console.ResetColor();

            Console.WriteLine();

            Entrollment.GetInput();

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("************************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Application Closed");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("************************************");
            Console.ResetColor();
        }
    }
}
