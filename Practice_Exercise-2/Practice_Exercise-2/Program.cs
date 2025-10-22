using Practice_Exercise_2.Models;
using Practice_Exercise_2.Operations;
using Practice_Exercise_2.Validations;

namespace Practice_Exercise_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("----------------------------------------------");
                Console.ForegroundColor= ConsoleColor.Cyan;
                Console.WriteLine("              APPLICATION STARTS              ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("----------------------------------------------");
                Console.ResetColor();
                Console.WriteLine();


                do
                {
                    Console.WriteLine("Select an operation:");
                    Console.WriteLine("1. Place new order - Input from Console (CustomerID, EmployeeID, Multiple products)");
                    Console.WriteLine("2. Create new category with multiple products");
                    Console.WriteLine("3. Add a new employee with manager (both new)");
                    Console.WriteLine("4. Add a new employee to existing manager");
                    Console.WriteLine("5. Update existing employee to new manager");
                    Console.WriteLine("6. Find customers who placed orders in 1997 but not in 1998");
                    Console.WriteLine("7. List customers and their most recent order date");
                    Console.WriteLine("8. Show all customers whose total order value exceeds 50000");
                    Console.WriteLine("9. List each category with the average unit price of products");
                    Console.WriteLine("10. Show products that have never been ordered");
                    Console.WriteLine("11. Find the top 3 most ordered products (by total quantity sold)");
                    Console.WriteLine("12. List products along with their supplier name and category name");
                    Console.WriteLine("13. Display all products where UnitPrice > Category Average Price");
                    Console.WriteLine("14. List employees with the total sales amount they handled");
                    Console.WriteLine("15. Show the employee who handled the most orders in 1997");
                    Console.WriteLine("16. Find employees who share the same territory");
                    Console.WriteLine("17. Display each employee with the number of distinct customers they served");
                    Console.WriteLine("18. List employees along with the first order they ever handled");
                    Console.WriteLine("19. For each shipper, calculate the average delivery time");
                    Console.WriteLine("20. List orders that took more than 30 days to deliver");
                    Console.WriteLine("21. Find the top shipper based on the number of orders shipped");
                    Console.WriteLine("22. Show the top employee per year based on total sales");
                    Console.WriteLine("23. Find all products that were ordered by every customer");
                    Console.WriteLine("24. Find suppliers who supply more than 5 products");
                    Console.WriteLine("25. List the customer(s) with the single highest order value");
                    Console.WriteLine("26. List customers who have ordered all products in a given category (e.g., Beverages)");
                    Console.WriteLine("27. Show the most profitable product (highest total sales revenue)");
                    Console.WriteLine("28. Exit from Application");
                    Console.WriteLine();
                    Console.WriteLine("----------------------------------------------------------------");
                    Console.WriteLine();


                    Console.Write("Choose operation [ex: press 1] > ");
                    string userChoice = Console.ReadLine();
                    bool isUserChoice = UserInputValidations.UserChoiceValidation(userChoice);

                    while(!isUserChoice)
                    {
                        Console.ForegroundColor= ConsoleColor.Red;
                        Console.Write("Enter valid operation > ");
                        Console.ResetColor();
                        userChoice = Console.ReadLine();
                        isUserChoice = UserInputValidations.UserChoiceValidation(userChoice);
                    }


                    switch (userChoice)
                    {
                        case "1":
                            Question_1.Answer();
                            break;
                        case "2":
                            Question_2.Answer();
                            break;
                        case "3":
                            Question_3.Answer();
                            break;
                        case "4":
                            Question_4.Answer();
                            break;
                        case "5":
                            Question_5.Answer();
                            break;
                        case "6":
                            Question_6.Answer();
                            break;
                        case "7":
                            Question_7.Answer();
                            break;
                        case "8":
                            Question_8.Answer();
                            break;
                        case "9":
                            Question_9.Answer();
                            break;
                        case "10":
                            Question_10.Answer();
                            break;
                        case "11":
                            Question_11.Answer();
                            break;
                        case "12":
                            Question_12.Answer();
                            break;
                        case "13":
                            Question_13.Answer();
                            break;
                        case "14":
                            Question_14.Answer();
                            break;
                        case "15":
                            Question_15.Answer();
                            break;
                        case "16":
                            Question_16.Answer();
                            break;
                        case "17":
                            Question_17.Answer();
                            break;
                        case "18":
                            Question_18.Answer();
                            break;
                        case "19":
                            Question_19.Answer();
                            break;
                        case "20":
                            Question_20.Answer();
                            break;
                        case "21":
                            Question_21.Answer();
                            break;
                        case "22":
                            Question_22.Answer();
                            break;
                        case "23":
                            Question_23.Answer();
                            break;
                        case "24":
                            Question_24.Answer();
                            break;
                        case "25":
                            Question_25.Answer();
                            break;
                        case "26":
                            Question_26.Answer();
                            break;
                        case "27":
                            Question_27.Answer();
                            break;
                        case "28":
                            Console.ForegroundColor= ConsoleColor.Green;
                            Console.WriteLine("Exiting successfully...");
                            Console.ResetColor();
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("----------------------------------------------");
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("              APPLICATION STARTS              ");
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("----------------------------------------------");
                            Console.ResetColor();

                            return;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }


                } while (true);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Main function");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
