using Exercise_3.Operations;
using Exercise_3.UI.Validations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3.UI
{
    internal class Entrollment
    {
        public static void GetInput()
        {

            try
            {
                string usercontinue;
                do
                {
                    Console.WriteLine("\t 1.View Student and their Courses ");
                    Console.WriteLine("\t 2.Entroll course");
                    Console.WriteLine("\t 3.Exit");
                    Console.WriteLine();
                    Console.WriteLine("Choose one operation > [ex: press 1]");
                    Console.Write("> ");

                    string userOperation = Console.ReadLine();
                    bool isUserOperation = Validation.UserOperation(userOperation);

                    while (!isUserOperation)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Enter valid operation number !");
                        Console.ResetColor();

                        Console.Write("> ");
                        userOperation = Console.ReadLine();
                        isUserOperation = Validation.UserOperation(userOperation);
                    }

                    switch (userOperation)
                    {
                        case "1":
                            {
                                Console.WriteLine();
                                Display.ShowStudentCourses();
                                Console.WriteLine();
                                break;
                            }
                        case "2":
                            {
                                InsertMultipleValues.EntrollStudentCourse();
                                Console.WriteLine();
                                break;
                            }
                        case "3":
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("Exited....");
                                Console.ResetColor();
                                return;
                            }
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid operation.");
                            Console.ResetColor();   
                            break;
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Continue perform operation ? [yes - press 'y']");
                    Console.ResetColor();
                    Console.Write("> ");
                    usercontinue = Console.ReadLine();

                    while (!string.IsNullOrEmpty(usercontinue) && usercontinue != "y" && usercontinue != "n")
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Please enter only 'y' or 'n'.");
                        Console.ResetColor();
                        Console.Write("> ");
                        usercontinue = Console.ReadLine();
                    }

                } while (usercontinue == "y");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error occured at Entrollment");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }
    }
}
