using Exercise_1.db_path;
using Microsoft.Data.SqlClient;

namespace Exercise_1.db_operations
{
    public class GetID
    {
        static string connString = db_Path.Main();
        public static List<string> Getid(string inputValue)
        {
            List<string> IDs = new List<string>();
            try
            {


                using (SqlConnection connPath = new SqlConnection(connString))
                {
                    connPath.Open();

                    string cmdText = $"Select * from {inputValue}";
                    SqlCommand cmd = new SqlCommand(cmdText, connPath);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            IDs.Add(reader[0].ToString());
                        }
                    }
                }
                return IDs;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error : {0}", ex);
                Console.WriteLine(ex.Message);

            }

            return IDs;
        }
    }
}
