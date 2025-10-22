using Microsoft.Data.SqlClient;
using Exercise_1.db_path;

namespace Exercise_1.db_operations
{
    /// <summary>
    /// This class is used to update the existing data in table using id
    /// </summary>
    public class updateData
    {
        static string connString = db_Path.Main();

        public static void updateValue(string tableName,string columnName,string value,string colIDName, string id)
        {
            try
            {
                using (SqlConnection connPath = new SqlConnection(connString))
                {
                    //open connection
                    connPath.Open();

                    //command
                    string cmdText = $@"Update {tableName} set {columnName} = @param1 where {colIDName}=@id";
                    SqlCommand cmd = new SqlCommand(cmdText,connPath);

                    cmd.Parameters.AddWithValue("@param1", value);
                    cmd.Parameters.AddWithValue("@id", id);

                    //affected rows
                    int rowAffected = cmd.ExecuteNonQuery();
                    Console.WriteLine("{0} rows are affected ",rowAffected);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error : at update data");
                Console.WriteLine(ex);
            }
        }
    }
}
