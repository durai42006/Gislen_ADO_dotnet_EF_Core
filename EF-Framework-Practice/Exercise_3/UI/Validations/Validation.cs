using Exercise_3.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Exercise_3.UI.Validations
{
    internal class Validation
    {
        // User operation 
        public static bool UserOperation(string userInput)
        {
            return !string.IsNullOrEmpty(userInput) && Regex.IsMatch(userInput, @"^[1-3]$");
        }

        // Name validation
        public static bool NameValidation(string userInput)
        {
            return !string.IsNullOrEmpty(userInput) && Regex.IsMatch(userInput, @"^[a-zA-Z]{3,15}$");
        }

        // Date validation
        public static DateTime? DOBValidation(string userInput)
        {
            return DateTime.TryParse(userInput, out DateTime date) ? date : (DateTime?)null;
        }

        // Email Validation
        public static bool MailValidation(string userInput)
        {
            return !string.IsNullOrEmpty(userInput) && Regex.IsMatch(userInput, "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$");
        }

        // Address validation
        public static bool AddressValidation(string userInput)
        {
            return !string.IsNullOrEmpty(userInput) && userInput.Length > 15 && userInput.Length<30;
        }

        // City or State Validation
        public static bool CityStateValidation(string userInput)
        {
            return !string.IsNullOrEmpty(userInput) && userInput.Length > 2 && userInput.Length < 20;
        }

        // Pincode validation
        public static bool PinCodeValidation(string userInput)
        {
            return !string.IsNullOrEmpty(userInput) && Regex.IsMatch(userInput, "^[1-9][0-9]{5}$");
        }

        // Course ID validation
        public static int? CourseIDValidation(string userInput)
        {
            if (int.TryParse(userInput, out int courseId))
            {
                List<int> courseIDs = GetCourseId.GetCourseIDs();
                
                if(courseIDs.Contains(courseId))
                {
                    return courseId;
                }
            }

            return null;
        }

        // Amount validation
        public static decimal? AmountValidation(string userInput)
        {
            return decimal.TryParse(userInput,out decimal amount) && amount>0 ? amount : (decimal?)null;
        }

        // Payment validation 
        public static bool Paymentvalidation(string  userInput)
        {
            List<string> paymentModes = GetPaymentModes.PaymentModes();
            
           return paymentModes.Any(mode => string.Equals(mode, userInput, StringComparison.OrdinalIgnoreCase));
        }
    }
}
