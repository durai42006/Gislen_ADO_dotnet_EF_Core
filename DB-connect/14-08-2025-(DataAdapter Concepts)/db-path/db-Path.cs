using Microsoft.IdentityModel.Tokens;
using System;
using System.Configuration;

namespace _14_08_2025__DataAdapter_Concepts_.dbPath
{
     public class db_Path
    {
        public static string Main()
        {
            string connPath;
            try
            {
                connPath = ConfigurationManager.ConnectionStrings["dbPath"].ConnectionString;
                if(string.IsNullOrWhiteSpace(connPath))
                {
                    throw new Exception("Connection string is Invalid or Something wrong with path");
                }

                return connPath;
            }
            catch (Exception ex)
            {
                Console.WriteLine(" -Error is thrown from db path code-");
                Console.WriteLine(ex);
                throw;
            }
        }
    }
}
