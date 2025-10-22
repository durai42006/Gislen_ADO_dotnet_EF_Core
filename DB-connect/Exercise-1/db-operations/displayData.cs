

using Exercise_1.db_path;
using Microsoft.Data.SqlClient;

namespace Exercise_1.db_operations
{
    /// <summary>
    /// This Class is used to get the all rows from particular table
    /// </summary>
    public class displayData
    {
        static string connString = db_Path.Main();
        public static void DisplayAll(string inputValue)
        {
            try
            {
                using (SqlConnection connPath = new SqlConnection(connString))
                {
                    connPath.Open();
                    string cmdText = $"Select * from {inputValue}";
                    SqlCommand cmd = new SqlCommand(cmdText, connPath);


                    //Fetch and Display all details
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("----------------------------------------");
                        // Get column name
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            Console.Write("|" + reader.GetName(i) + "\t");
                        }
                        Console.WriteLine(" ");
                        Console.WriteLine("----------------------------------------");

                        // Get column values
                        while (reader.Read())
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                Console.Write("|" + reader[i] + "\t" );
                            }
                            Console.WriteLine(" ");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(" -Error is thrown from db display class-");
                throw;
            }
            finally
            {
                Console.WriteLine("");
            }
        }
    }
}
