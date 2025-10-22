using _14_08_2025__DataAdapter_Concepts_.dbPath;
using Microsoft.Data.SqlClient;
using System.Data;

namespace _14_08_2025__DataAdapter_Concepts_.Operations
{
    public class DataTableOperation
    {
        static string connString = db_Path.Main();
        public static void DataTable()
        {
            try
            {
                using (SqlConnection connPath = new SqlConnection(connString))
                {
                    connPath.Open();
                    string cmdText = "Select * from Departments";

                    SqlCommand cmd = new SqlCommand(cmdText, connPath);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    adapter.Fill(dt);


                    foreach (DataRow dr in dt.Rows)
                    {
                        for (int i = 0; i < dr.ItemArray.Length; i++)
                        {
                            Console.Write(dr[i]+"\t");
                        }
                        Console.WriteLine();
                    }



                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error at : {0}",ex.StackTrace);
                Console.WriteLine(ex);
            }
        }
    }
}
