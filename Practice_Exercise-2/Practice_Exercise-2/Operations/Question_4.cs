using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_4
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {

                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 4");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
