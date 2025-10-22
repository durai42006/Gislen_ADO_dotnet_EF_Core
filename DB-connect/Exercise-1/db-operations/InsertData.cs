using Microsoft.Data.SqlClient;
using Exercise_1.db_path;

namespace Exercise_1.db_operations
{
    class InsertData
    {

       static string connString = db_Path.Main();
       public static void Insert(string tableName, List<string> columns, List<string> values)
        {
            try
            {
                using (SqlConnection connPath = new SqlConnection(connString))
                {
                    //open connection
                    connPath.Open();

                    //Column creation
                    string columnNames = string.Join(", ", columns);

                    // Parameter string creation
                    string paraNames = "";
                    for(int i=1;i<=columns.Count;i++)
                    {
                        paraNames += "@param" + i;
                        if(i<columns.Count)
                        {
                            paraNames += ", ";
                        }
                    }

                    string cmdText = $"insert into {tableName}({columnNames}) values ({paraNames})";
                    SqlCommand cmd = new SqlCommand(cmdText,connPath);

                    // set parameter value for each parameter
                    for (int i=1;i<=values.Count;i++)
                    {
                        cmd.Parameters.AddWithValue("@param" + i, values[i - 1]);
                    }

                    int rowAffected = cmd.ExecuteNonQuery();

                    Console.WriteLine("{0} rows are affected",rowAffected);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(" -Error is thrown from db insertion class-");
                throw;
            }
        }
    }
}

