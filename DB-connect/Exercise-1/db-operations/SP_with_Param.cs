

using Exercise_1.db_path;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Exercise_1.db_operations
{
    public class SP_with_Param
    {
        static string connString = db_Path.Main();

        public static void CallSp(string inputValue)
        {
            try
            {
                using (SqlConnection connPath = new SqlConnection(connString))
                {
                    //open connection
                    connPath.Open();


                    //Command
                    string cmdText = "displayTable";
                    SqlCommand cmd=new SqlCommand(cmdText, connPath);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@tableName", inputValue);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        for(int i=0;i<reader.FieldCount;i++)
                        {
                            Console.Write(reader.GetName(i)+"\t"+"|");
                        }
                        Console.WriteLine("------------------------------------s");
                        while(reader.Read())
                        {
                            for(int i=0; i<reader.FieldCount;i++)
                            {
                                Console.Write(reader[i]+"\t"+"|");
                            }
                            Console.WriteLine();
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error : at SP Call");
                Console.WriteLine(ex);
            }
            
        }
    }
}
