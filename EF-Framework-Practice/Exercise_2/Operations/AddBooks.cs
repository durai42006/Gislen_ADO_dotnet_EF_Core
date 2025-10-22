using Exercise_2.Validations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_2.Operations
{
    internal class AddBooks
    {
        public static Book AddBook()
        {   

            /* Get Book ID*/
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Enter Book ID : ");
            Console.ResetColor();

            string userBookID = Console.ReadLine();
            bool isBookID = AddBookValidaiton.IsValidID(userBookID);

            while(!isBookID)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Book id is invalid or already exists");
                Console.ResetColor();
                Console.Write("> ");
                userBookID = Console.ReadLine();
                isBookID = AddBookValidaiton.IsValidID(userBookID);
            }

            int.TryParse(userBookID, out int validBookID);



            /*Get Book Title*/
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Enter Book Title : ");
            Console.ResetColor();

            string userBookTitle = Console.ReadLine();
            bool isValidTitle = AddBookValidaiton.IsValidTitle(userBookTitle);

            while (!isValidTitle)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Min 5 characters and max upto 50 characters required");
                Console.ResetColor();
                Console.Write("> ");
                userBookTitle = Console.ReadLine();
                isValidTitle = AddBookValidaiton.IsValidTitle(userBookTitle);
            }


            /*Get Author ID*/
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Enter Author ID : ");
            Console.ResetColor();

            string userAuthorID = Console.ReadLine();
            bool isAuthorID = AddBookValidaiton.isValidAuthorID(userAuthorID);

            while(!isAuthorID)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Author ID is invalid or already exists");
                Console.ResetColor();
                Console.Write("> ");
                userAuthorID = Console.ReadLine();
                isAuthorID = AddBookValidaiton.isValidAuthorID(userAuthorID);
            }

            int.TryParse(userAuthorID, out int validAuthorID);



            /*Get Book Genre*/
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Enter Genre : ");
            Console.ResetColor();

            string userGenre = Console.ReadLine();
            bool isGenre = AddBookValidaiton.IsValidGenre(userGenre);
            while(!isGenre)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Genre name min 3 characters and max 30 characters");
                Console.ResetColor();
                Console.Write("> ");
                userGenre = Console.ReadLine();
                isGenre = AddBookValidaiton.IsValidGenre(userGenre);
            }


            /*Book published year*/
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Enter pulished year : ");
            Console.ResetColor();

            string userPublishedYear = Console.ReadLine();
            bool isPublishedYear = AddBookValidaiton.IsValidYear(userPublishedYear);
            while (!isPublishedYear)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Enter valid year !");
                Console.ResetColor();
                Console.Write("> ");
                userPublishedYear = Console.ReadLine();
                isPublishedYear = AddBookValidaiton.IsValidYear(userPublishedYear);
            }

            int.TryParse(userPublishedYear, out int validPublishedYear);


            /*Get stock count*/
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Enter stock count : ");
            Console.ResetColor();

            string userCopiesAvailable = Console.ReadLine();
            bool isCopiesAvailable = AddBookValidaiton.IsValidCount(userCopiesAvailable);
            while (!isCopiesAvailable)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Enter valid stock count [1 to 50]!");
                Console.ResetColor();
                Console.Write("> ");
                userCopiesAvailable = Console.ReadLine();
                isCopiesAvailable = AddBookValidaiton.IsValidCount(userCopiesAvailable);
            }

            int.TryParse(userCopiesAvailable, out int stockCount);

            /* Return all user input data as object list */

            return new Book
            {
                BookID = validBookID,
                Title = userBookTitle,
                AuthorID = validAuthorID,
                Genre = userGenre,
                PublishedYear = validPublishedYear,
                CopiesAvailable = stockCount
            };

        }
    }
}
