using Exercise_2.Validations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_2.Operations
{
    internal class UserChoice
    {
        public static void Choice()
        {
            try
            {
                //Available choices
                Console.WriteLine("1. Add New Book");
                Console.WriteLine("2. View All Books");
                Console.WriteLine("3. Update Book");
                Console.WriteLine("4. Delete Book");
                Console.WriteLine("5. Register New Member");
                Console.WriteLine("6. Issue Book to Member");
                Console.WriteLine("7. Return Book");
                Console.WriteLine("8. View Borrow Records");
                Console.WriteLine("9. Exit");
                Console.WriteLine();


                //Get user choice
                Console.Write("Enter your choice: ");
                string userChoice = Console.ReadLine();
                bool isChoice= UserInputValidation.ChoiceValidation(userChoice);
                while(!isChoice)
                {
                    Console.ForegroundColor= ConsoleColor.Red;
                    Console.WriteLine("Enter valid choice !");
                    Console.ResetColor();
                    Console.Write("> ");
                    userChoice = Console.ReadLine();
                    isChoice = UserInputValidation.ChoiceValidation(userChoice);
                }

                Console.WriteLine("Selected choice is {0}",userChoice);

                //Operations
                switch (userChoice)
                {
                    case "1":
                        

                        try
                        {
                            using (Library_Management_SystemEntities context = new Library_Management_SystemEntities())
                            {
                                List<Book> allNewBooks = new List<Book>();
                                string userContinue;
                                do
                                {
                                    allNewBooks.Add(AddBooks.AddBook());
                                    Console.WriteLine("Add more books ? [Yes : press 'y', No : press 'n']");
                                    userContinue = Console.ReadLine();
                                    while (userContinue.ToLower() != "y" && userContinue.ToLower() != "n")
                                    {
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine("Enter valid input !");
                                        Console.ResetColor();
                                        Console.Write("> ");
                                        userContinue = Console.ReadLine();
                                    }
                                } while (userContinue.ToLower() == "y");


                                /* -One by one insertion- */
                                //foreach (var book in allNewBooks)
                                //{
                                //    context.Books.Add(book);
                                //}

                                /* -Bulk insertion- */
                                context.BulkInsert(allNewBooks);
                                context.SaveChanges();

                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("All books added successfully!");
                                Console.ResetColor();
                            }
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }

                        break;

                    case "2":
                        //ViewBooks();
                        break;

                    case "3":
                        //LibraryOperations.UpdateBooks();
                        break;

                    case "4":
                        //LibraryOperations.DeleteBooks();
                        break;

                    case "5":
                        //LibraryOperations.AddMembers();
                        break;

                    case "6":
                        //LibraryOperations.IssueBook();
                        break;

                    case "7":
                        //LibraryOperations.ReturnBook();
                        break;

                    case "8":
                        //LibraryOperations.ViewBorrowRecords();
                        break;

                    case "9":
                        
                        Console.WriteLine("Exiting... Goodbye!");
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice, try again.");
                        Console.ResetColor();
                        break;
                }


            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at User Choice !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }
    }
}
