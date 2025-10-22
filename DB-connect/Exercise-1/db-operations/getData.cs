using Exercise_1.db_path;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection.PortableExecutable;

namespace Exercise_1.db_operations
{
    /// <summary>
    /// This Class is used to filter the rows from particular table
    /// </summary>
    public class getData
    {
        static string connString = db_Path.Main();
        public static void getDetail(string tableName,string columnName, string value)
        {
            try
            {
                using (SqlConnection connPath = new SqlConnection(connString))
                {
                    //Connection open
                    connPath.Open();

                    //Command set and execute
                    string cmdText = $"Select * from {tableName} where {columnName}=@value";
                    SqlCommand cmd = new SqlCommand(cmdText, connPath);
                    cmd.Parameters.AddWithValue("@value", value);

                    // Read and display data
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            Console.WriteLine("No data found.");
                        }
                        else
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                Console.Write(reader.GetName(i)+"\t"+"|");
                            }
                            Console.WriteLine("--------------------------------------");
                            while (reader.Read())
                            {
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    Console.Write(reader[i] + "\t" + "|");
                                }
                                Console.WriteLine();
                            }
                        }
                            
                    }
                }
            }
            catch(Exception e)
            {
                Console.WriteLine("Error : {0}",e);
            }
            
        }
    }
}
