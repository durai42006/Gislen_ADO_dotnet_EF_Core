using Microsoft.EntityFrameworkCore;
using PracticeExercise.Models;
using PracticeExercise.Questions;
using PracticeExercise.Validation;

class Program
{
    public static void Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("-----------------------------------------");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("APPLICATION STARTS");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("-----------------------------------------");
        Console.ResetColor();

        do
        {
            Console.ForegroundColor= ConsoleColor.DarkCyan;
            Console.WriteLine("----------------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                        OPERATIONS                        ");
            Console.WriteLine("----------------------------------------------------------");
            Console.ResetColor();

            Console.WriteLine("1. Products (Name, ProductNumber, ListPrice)");

            Console.WriteLine("2. Employees hired after 2010");

            Console.WriteLine("3. Top 10 most expensive products");

            Console.WriteLine("4. Customers from London (ordered by LastName)");

            Console.WriteLine("5. Products out of stock (SafetyStockLevel = 0)");

            Console.WriteLine("6. 5 most recent orders placed");

            Console.WriteLine("7. Orders for a given customer (OrderDate, Product Names, TotalDue)");

            Console.WriteLine("8. Employees along with their managers’ names");

            Console.WriteLine("9. Department name for each employee");

            Console.WriteLine("10. Total sales for each year");

            Console.WriteLine("11. Average list price of products in each subcategory");

            Console.WriteLine("12. Best-selling product by total quantity sold");

            Console.WriteLine("13. Top 5 salespeople with highest sales in 2013");

            Console.WriteLine("14. Customers who have never placed an order");

            Console.WriteLine("15. Territory-wise total sales amount and number of customers");

            Console.WriteLine("16. Execute stored procedure uspGetEmployeeManagers");

            Console.WriteLine("17. Run raw SQL query to get products with ListPrice > 1000");

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("----------------------------------------------------------");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Choose your operation [ex: press 1] > ");
            Console.ResetColor();
            string userChoice = Console.ReadLine();
            bool isUserChoice = UserInputValidations.UserChoiceValidation(userChoice);

            while(!isUserChoice)
            {
                Console.ForegroundColor=ConsoleColor.Red;
                Console.Write("Enter valid Choice > ");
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
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Exit Successfully !");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("-----------------------------------------");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("APPLICATION CLOSED");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("-----------------------------------------");
                    Console.ResetColor();
                    return;

                default:
                    Console.WriteLine("Something went wrong");
                    break;
            }


        } while (true);

        
    }
}
