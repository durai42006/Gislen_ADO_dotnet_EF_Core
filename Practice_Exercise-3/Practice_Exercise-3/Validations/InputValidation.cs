using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Practice_Exercise_3.Validations
{
    internal class InputValidation
    {
        // User choice validation - return false if not fulfill condition, otherwise return true
        public static bool ChoiceValidation(string userInput)
        {
            return !string .IsNullOrEmpty(userInput) && Regex.IsMatch(userInput, "^[0-9]|1[0-4]$");
        }
    }
}
