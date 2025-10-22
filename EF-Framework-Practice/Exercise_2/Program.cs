using Exercise_2.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_2
{
    /// <summary>
    /// This project is demonstrate the Library Mangement System using EF - DB First Approach
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //Application Start
                Console.ForegroundColor= ConsoleColor.Magenta;
                Console.WriteLine("***********************************");
                Console.WriteLine("LIBRARY MANGEMENT SYSTEM");
                Console.WriteLine("***********************************");
                Console.ResetColor();

                
                // Main program started here
                UserChoice.Choice();

                // Application end
                Console.WriteLine("***********************************");
                Console.WriteLine("Application Closed !");
                Console.WriteLine("***********************************");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Main program !");
                Console.WriteLine("ERROR : {0}",ex.Message);
            }
        }
    }
}
