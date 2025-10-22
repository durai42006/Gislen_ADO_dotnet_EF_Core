using Exercise_1.db_path;
using Microsoft.Data.SqlClient;

namespace Exercise_1.db_operations
{
    class DeleteData
    {
        static string connString = db_Path.Main();

        public static void DeleteRecord(string tableName, string colIDName, string id)
        {
            try
            {
                using (SqlConnection connPath = new SqlConnection(connString))
                {
                    //open connection
                    connPath.Open();

                    //command
                    string cmdText = $@"Delete from {tableName} where {colIDName}=@id";
                    SqlCommand cmd = new SqlCommand(cmdText, connPath);

                    cmd.Parameters.AddWithValue("@id", id);

                    //affected rows
                    int rowAffected = cmd.ExecuteNonQuery();
                    Console.WriteLine("{0} rows are affected ", rowAffected);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error : at delete data");
                Console.WriteLine(ex);
            }
        }
    }
}
