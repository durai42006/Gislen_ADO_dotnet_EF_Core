using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_8
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    Console.ForegroundColor= ConsoleColor.Red;
                    Console.WriteLine("Temporarily this operations does nothing !");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question ");
                Console.WriteLine(ex);
            }
        }
    }
}
