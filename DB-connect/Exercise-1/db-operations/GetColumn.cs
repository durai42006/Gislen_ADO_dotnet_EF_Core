using Exercise_1.db_path;
using Microsoft.Data.SqlClient;

namespace Exercise_1.db_operations
{
    /// <summary>
    /// This class is used to get the all columns from particular table
    /// </summary>
    public class GetColumn
    {
        static string connString = db_Path.Main();
        public static List<string> GetColumns(string inputValue)
        {
            List<string> columns = new List<string>();
            try
            {


                using (SqlConnection connPath = new SqlConnection(connString))
                {
                    connPath.Open();

                    string cmdText = $"Select * from {inputValue}";
                    SqlCommand cmd = new SqlCommand(cmdText, connPath);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        for(int i=0;i<reader.FieldCount;i++)
                        {
                            columns.Add(reader.GetName(i));
                        }
                    }
                }
                return columns;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error : {0}",ex);
                Console.WriteLine(ex.Message);
                
            }

            return columns;
        }
    }
}
