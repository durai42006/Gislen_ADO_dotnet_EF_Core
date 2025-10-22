using Exercise_3.DataAccess;
using Exercise_3.MainModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3.Operations
{
    internal class Display
    {
        // Show Student and Course details
        public static void ShowStudentCourses()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var studentCourses = context.StudentCourses.ToList();

                    int index = 1;
                    foreach(var item in studentCourses)
                    {

                        Console.WriteLine("{0,-4}{1,-15}{2,-25}",index,item.Student.FirstName,item.Cours.CourseName);
                        index++;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor= ConsoleColor.Red;
                Console.WriteLine("Error occured at ShowStudentCourses !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Get Course details
        public static void GetCourseDetails()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var courses = context.Courses.ToList();
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("-------------- -*- AVAILABLE COURSES -*- ---------------");
                    Console.ResetColor();
                    Console.WriteLine($"{"Course ID",-10}{"Course Name",-10}");
                    foreach (var item in courses)
                    {
                        Console.WriteLine("{0,-10}{1,-10}", item.CourseID, item.CourseName);
                    }
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("----------------------------------------------");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error occured at Getting course details");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }


        // Show Payment modes
        public static void ShowPaymentModes()
        {
            try
            {
                List<string> modes = GetPaymentModes.PaymentModes();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("-------------- -*- AVAILABLE COURSES -*- ---------------");
                Console.ResetColor();
                foreach (var item in modes)
                {
                    Console.WriteLine("{0}",item);
                }
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("----------------------------------------------");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error occured at Getting payment mode details");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }
    }
}
