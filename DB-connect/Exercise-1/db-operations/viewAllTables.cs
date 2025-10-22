using Exercise_1.db_path;
using Microsoft.Data.SqlClient;

namespace Exercise_1.db_operations
{
    public class viewAllTables
    {
        static string connString = db_Path.Main();
        public static List<string> viewTables()
        {
            using (SqlConnection connPath = new SqlConnection(connString))
            {
                connPath.Open();
                string cmdText = $"Select name from sys.tables";
                SqlCommand cmd = new SqlCommand(cmdText, connPath);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    List<string> tables = new List<string>();
                    Console.WriteLine("---------------AVAILABLE TABLES----------------");

                        while (reader.Read())
                        {
                            tables.Add(reader["name"].ToString());
                        }
                        return tables;                 
                }
            }
        }
        }
}
