using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Exercise_2.Validations
{
    internal class UserInputValidation
    {
        // Choice validation for user input
        public static bool ChoiceValidation(string choice)
        {
            string pattern = @"^[1-9]$";

            if (string.IsNullOrEmpty(choice))
            {
                return false;
            }
            else if(Regex.IsMatch(choice,pattern))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //
    }
}
