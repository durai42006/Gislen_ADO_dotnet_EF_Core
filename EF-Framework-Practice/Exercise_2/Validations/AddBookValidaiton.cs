using Exercise_2.Retreive_Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_2.Validations
{
    internal class AddBookValidaiton
    {
        // Book ID validation
        public static bool IsValidID(string userInput)
        {
            int bookID;
            if(string.IsNullOrEmpty(userInput))
            {
                return false;
            }
            else if(int.TryParse(userInput,out bookID))
            {
                List<int> bookIDs =  GetBookID.BookIDs();
                if(bookIDs.Contains(bookID))
                    {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return false;
            }
        }

        //Book title validation
        public static bool IsValidTitle(string userInput)
        {
            if(userInput.Length>5 && userInput.Length<50)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //Author ID validation
        public static bool isValidAuthorID(string userInput)
        {
            int authorID;
            if (string.IsNullOrEmpty(userInput))
            {
                return false;
            }
            else if (int.TryParse(userInput, out authorID))
            {
                List<int> authorIDs = GetAuthorID.AuthorIDs();
                if (authorIDs.Contains(authorID))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        // Book Genre validation
        public static bool IsValidGenre(string userInput)
        {
            if(userInput.Length>2 && userInput.Length<30)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // Book Publication year
        public static bool IsValidYear(string userInput)
        {
            if(int.TryParse(userInput,out int userYear))
            {
                int currentYear = DateTime.Now.Year;
                if(userYear>1900 && userYear<=currentYear)
                {
                    return true;
                }
                
            }
            return false;
        }

        // Copies Available validation
        public static bool IsValidCount(string userInput)
        {
            if(int.TryParse(userInput, out int stockCount))
            {
                if (stockCount > 0 && stockCount<=50)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
