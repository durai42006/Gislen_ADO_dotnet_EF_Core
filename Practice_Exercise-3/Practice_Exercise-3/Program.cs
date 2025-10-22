using Azure;

using Practice_Exercise_3.Validations;
using Practice_Exercise_3.Operations;

namespace Practice_Exercise_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("------------------------------------------------------------");
                Console.ForegroundColor=ConsoleColor.Yellow;
                Console.WriteLine("APPLICATION STARTS");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("------------------------------------------------------------");
                Console.ResetColor();
                Console.WriteLine();

                do
                {
                    Console.WriteLine();

                    Console.ForegroundColor= ConsoleColor.Magenta;
                    Console.WriteLine("==========================================");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine(" Operations");
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("==========================================");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("0. Exit");
                    Console.WriteLine("1.  List each employee’s full name with all territories (comma-separated)");
                    Console.WriteLine("2.  Find orders with no related OrderDetails");
                    Console.WriteLine("3.  Product category with the highest total quantity ordered");
                    Console.WriteLine("4.  For each customer, average days between their orders");
                    Console.WriteLine("5.  All shippers with total order value handled (Freight + details)");
                    Console.WriteLine("6.  Products that were never included in any order");
                    Console.WriteLine("7.  Rank employees by total sales amount in 1998");
                    Console.WriteLine("8.  Total sales per month for the year 1997");
                    Console.WriteLine("9.  Customer with the longest gap between two consecutive orders");
                    Console.WriteLine("10. Products where UnitsInStock + UnitsOnOrder < ReorderLevel");
                    Console.WriteLine("11. For each product, top 3 other products most frequently ordered together");
                    Console.WriteLine("12. Apply 10% discount to 1997 orders by customers from Germany (EF Core Update)");
                    Console.WriteLine("13. Delete all orders that were never shipped (ShippedDate IS NULL)");
                    Console.WriteLine("14. Insert a new order (with 2+ details) for an existing customer (EF Core Save)");
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("------------------------------------------");
                    Console.ResetColor();
                    Console.WriteLine();


                    Console.WriteLine("Enter your choice (0-14) > ");
                    string userChoice = Console.ReadLine();
                    bool isUserChoice = InputValidation.ChoiceValidation(userChoice);
                    
                    while(!isUserChoice)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Enter Valid Choice > ");
                        Console.ResetColor();
                        userChoice = Console.ReadLine();
                        isUserChoice = InputValidation.ChoiceValidation(userChoice);
                    }


                    switch (userChoice)
                    {
                        case "0":
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Exit Successfully");
                            Console.WriteLine();

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("------------------------------------------------------------");
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("APPLICATION CLOSED");
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("------------------------------------------------------------");
                            Console.ResetColor();
                            return;

                        case "1":
                            Console.WriteLine();
                            UserOperation.Answer_1();
                            break;

                        case "2":
                            Console.WriteLine();
                            UserOperation.Answer_2();
                            break;

                        case "3":
                            Console.WriteLine();
                            UserOperation.Answer_3();
                            break;

                        case "4":
                            Console.WriteLine();
                            UserOperation.Answer_4();
                            break;

                        case "5":
                            Console.WriteLine();
                            UserOperation.Answer_5();
                            break;

                        case "6":
                            Console.WriteLine();
                            UserOperation.Answer_6();
                            break;

                        case "7":
                            Console.WriteLine();
                            UserOperation.Answer_7();
                            break;

                        case "8":
                            Console.WriteLine();
                            UserOperation.Answer_8();
                            break;

                        case "9":
                            Console.WriteLine();
                            UserOperation.Answer_9();
                            break;

                        case "10":
                            Console.WriteLine();
                            UserOperation.Answer_10();
                            break;

                        case "11":
                            Console.WriteLine();
                            UserOperation.Answer_11();
                            break;

                        case "12":
                            Console.WriteLine();
                            UserOperation.Answer_12();
                            break;

                        case "13":
                            Console.WriteLine();
                            UserOperation.Answer_13();
                            break;

                        case "14":
                            Console.WriteLine();
                            UserOperation.Answer_14();
                            break;

                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid choice! Please enter a number between 0 and 14.");
                            Console.ResetColor();
                            break;
                    }


                } while (true);
                
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error occured at Main function");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }
    }
}
