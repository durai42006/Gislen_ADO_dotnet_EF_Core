using System.Configuration;
using Microsoft.Data.SqlClient;

namespace Sql_Server_Operations.Code_Files
{
    class Display_data
    {
        public static void DisplayTableData()
        {
            try
            {

                var setting = ConfigurationManager.ConnectionStrings["dbPath"];
                if(setting == null )
                {
                    Console.WriteLine("Connection path is Null");
                }
                else
                {
                    string connPath= setting.ConnectionString;
                    using (SqlConnection conn = new SqlConnection(connPath))
                    {
                        /* Open connection */
                        conn.Open();

                        /* Create command as object */
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conn;
                        cmd.CommandText = "Select * from jobs";

                        /* Execute Command */
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Console.WriteLine("Job ID : {0} ", reader[0].ToString());
                                Console.WriteLine("Job Description : {0}", reader[1].ToString());
                                Console.WriteLine("");
                            }
                        }

                        Console.WriteLine("-----------------------------------");
                        Console.WriteLine("All data are fetched successfully");
                        Console.WriteLine("-----------------------------------");

                    }
                }
                    
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occured !");
                Console.WriteLine("Error Message : {0}",ex.ToString());
                
            }
        }
       
    }
}
