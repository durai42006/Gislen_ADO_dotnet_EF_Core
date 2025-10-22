using Microsoft.IdentityModel.Tokens;
using System;
using System.Configuration;

namespace Exercise_1.db_path
{
    class db_Path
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
                throw;
            }
        }
    }
}
