using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Validations
{
    internal class UserInputValidations
    {
        // User choice validation
        public static bool UserChoiceValidation(string userInput)
        {
            return !string.IsNullOrEmpty(userInput) && Regex.IsMatch(userInput, @"^(1[0-9]|2[0-8]|[1-9])$");
        }
    }
}
