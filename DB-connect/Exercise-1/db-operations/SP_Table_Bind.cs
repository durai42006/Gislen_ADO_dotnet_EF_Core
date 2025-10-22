

using Exercise_1.db_path;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Exercise_1.db_operations
{
    public class SP_Table_Bind
    {
        static string connString = db_Path.Main();

        public static void GetAllTableData()
        {
            try
            {
                using (SqlConnection connPath = new SqlConnection(connString))
                {
                    //open connection
                    connPath.Open();

                    string cmdText = "DisplayAllTable";
                    SqlCommand cmd = new SqlCommand(cmdText, connPath);
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        //read multiple result set from select query
                        do
                        {
                            Console.WriteLine();
                            //read each result from select query
                            while (reader.Read())
                            {
                                for(int i=0;i<reader.FieldCount;i++)
                                {
                                    Console.Write(reader[i]+"\t"+"|");
                                }
                                Console.WriteLine();
                            }
                        } while (reader.NextResult());  // NextResult() - 
                        
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error at SP_AllTable");
                Console.WriteLine(ex);
            }
        }
    }
}
