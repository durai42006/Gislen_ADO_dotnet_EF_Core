using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3.DataAccess
{
    internal class GetPaymentModes
    {
        public static List<string> PaymentModes()
        {
            return new List<string>
        {
            "Cash",
            "Credit Card",
            "Debit Card",
            "Net Banking",
            "UPI",
            "Wallet",
            "Cheque",
            "Demand Draft",
            "Bank Transfer",
            "Crypto Currency"
        };
        }
    }
}
