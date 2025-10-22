using PracticeExercise.DataGet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PracticeExercise.Validation
{
    internal class UserInputValidations
    {
        // User choice validaiton
        public static bool UserChoiceValidation(string userInput)
        {
            return !string.IsNullOrEmpty(userInput) && Regex.IsMatch(userInput, @"^(1[0-8]|[1-9])$");
        }



        // Customer ID validation
        public static bool CustomerIDValidation(string userInput)
        {
            List<int> customerIds = CustomerIDs.GetCustomerIDs();
            return !string.IsNullOrEmpty(userInput.Trim()) && int.TryParse(userInput,out int input) && customerIds.Contains(input);
        }
    }
}
