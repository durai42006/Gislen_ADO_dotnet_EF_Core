using Exercise_3.DataAccess;
using Exercise_3.MainModel;
using Exercise_3.UI.Validations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3.Operations
{
    internal class InsertMultipleValues
    {
        public static void EntrollStudentCourse()
        {
            try
            {
                // Get First Name
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter Student Firstname > ");
                Console.ResetColor();
                string firstName = Console.ReadLine();
                bool isFirstName = Validation.NameValidation(firstName);
                while (!isFirstName)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter valid name");
                    Console.ResetColor();
                    Console.Write(">");
                    firstName = Console.ReadLine();
                    isFirstName = Validation.NameValidation(firstName);
                }

                // Get Last name
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter Student Secondname > ");
                Console.ResetColor();
                string lastName = Console.ReadLine();
                bool isLastName = Validation.NameValidation(lastName);
                while (!isLastName)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter valid name");
                    Console.ResetColor();
                    Console.Write("> ");
                    lastName = Console.ReadLine();
                    isLastName = Validation.NameValidation(lastName);
                }

                // Get DOB
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter Student DOB > ");
                Console.ResetColor();
                string userDOB = Console.ReadLine();
                DateTime? DOB = Validation.DOBValidation(userDOB);
                while (DOB == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter valid DOB");
                    Console.ResetColor();
                    Console.Write("> ");
                    userDOB = Console.ReadLine();
                    DOB = Validation.DOBValidation(userDOB);
                }


                // Get Mail
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter Student Email > ");
                Console.ResetColor();
                string userMail = Console.ReadLine();
                bool isMail = Validation.MailValidation(userMail);
                while (!isMail)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter valid Mail");
                    Console.ResetColor();
                    Console.Write("> ");
                    userMail = Console.ReadLine();
                    isMail = Validation.MailValidation(userMail);
                }

                // Get Address
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter Student Address > ");
                Console.ResetColor();
                string userAddress = Console.ReadLine();
                bool isAddress = Validation.AddressValidation(userAddress);
                while (!isAddress)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Min 15 characters required");
                    Console.ResetColor();
                    Console.Write("> ");
                    userAddress = Console.ReadLine();
                    isAddress = Validation.AddressValidation(userAddress);
                }


                // Get City
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter Student City > ");
                Console.ResetColor();
                string userCity = Console.ReadLine();
                bool isCity = Validation.CityStateValidation(userCity);
                while (!isCity)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter valid City");
                    Console.ResetColor();
                    Console.Write("> ");
                    userCity = Console.ReadLine();
                    isCity = Validation.CityStateValidation(userCity);
                }

                // Get State
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter Student State > ");
                Console.ResetColor();
                string userState = Console.ReadLine();
                bool isState = Validation.CityStateValidation(userState);
                while (!isState)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter valid State");
                    Console.ResetColor();
                    Console.Write("> ");
                    userState = Console.ReadLine();
                    isState = Validation.CityStateValidation(userState);
                }

                // Get Zipcode
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter Student ZipCode > ");
                Console.ResetColor();
                string userZipCode = Console.ReadLine();
                bool isZipCode = Validation.PinCodeValidation(userZipCode);
                while (!isZipCode)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter valid zipcode");
                    Console.ResetColor();
                    Console.Write("> ");
                    userZipCode = Console.ReadLine();
                    isZipCode = Validation.PinCodeValidation(userZipCode);
                }


                // Get Course ID
                Console.ForegroundColor = ConsoleColor.Magenta;
                Display.GetCourseDetails(); // display the course details
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Enter Course ID > ");
                Console.ResetColor();
                string userCourseID = Console.ReadLine();
                int? courseID = Validation.CourseIDValidation(userCourseID);
                while (courseID == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter valid Course ID");
                    Console.ResetColor();
                    Console.Write("> ");
                    userCourseID = Console.ReadLine();
                    courseID = Validation.CourseIDValidation(userCourseID);
                }

                // Get Amount
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Enter Amount > ");
                Console.ResetColor();
                string userAmount = Console.ReadLine();
                decimal? courseAmount = Validation.AmountValidation(userAmount);
                while (courseAmount == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter valid amount");
                    Console.ResetColor();
                    Console.Write("> ");
                    userAmount = Console.ReadLine();
                    courseAmount = Validation.AmountValidation(userAmount);
                }


                // Get Payment modes
                Console.ForegroundColor = ConsoleColor.Magenta;
                Display.ShowPaymentModes();
                Console.ResetColor();


                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Enter Payment Mode [ex : Cash] > ");
                Console.ResetColor();
                string userPaymentMode = Console.ReadLine();
                bool isPaymentMode = Validation.Paymentvalidation(userPaymentMode);
                while (!isPaymentMode)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter valid payment mode !");
                    Console.ResetColor();
                    Console.Write("> ");
                    userPaymentMode = Console.ReadLine();
                    isPaymentMode = Validation.Paymentvalidation(userPaymentMode);
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("All details are entered successfully :)");
                Console.ResetColor();



                Console.ForegroundColor= ConsoleColor.Yellow;
                Console.WriteLine("Inserting into DB operation Begins........");
                Console.ResetColor();

                using (MainContext context = new MainContext())
                {
                    var newStudent = new Student()
                    {
                        FirstName = firstName, 
                        LastName = lastName,
                        DOB = DOB,
                        Email = userMail,
                        StudentAddresses = new List<StudentAddress> { new StudentAddress { AddressLine1 = userAddress, City = userCity, State = userState, ZipCode = userZipCode } },
                        StudentCourses = new List<StudentCours> { new StudentCours { CourseID = courseID, EnrollmentDate= DateTime.Now } },
                        Payments = new List<Payment> { new Payment { Amount = courseAmount, PaymentDate= DateTime.Now, PaymentMode=userPaymentMode } }
                    };
                    context.Students.Add(newStudent);

                    context.SaveChanges();
                }

                

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Inserting into DB operation ends)");
                Console.ResetColor();

            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error occured at Getting value from user :(");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }
    }
}
