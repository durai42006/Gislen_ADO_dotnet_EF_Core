//using Microsoft.Data.SqlClient;
//using System.Configuration;

//namespace StudentManagement
//{
//    class DataRetrieve
//    {
//        static void Main(string[] args)
//        {
//            try
//            {
//                string constr = ConfigurationManager.ConnectionStrings["pubString"].ConnectionString;
//                using (SqlConnection conn = new SqlConnection(constr))
//                {
//                    conn.Open();
//                    string cmdString = "Select * from authors";
//                    using (SqlCommand cmd = new SqlCommand(cmdString, conn))
//                    {
//                        Console.WriteLine("Data fetch started !");
//                        SqlDataReader reader = cmd.ExecuteReader();
//                        while (reader.Read())
//                        {
//                            Console.WriteLine($"{reader["au_fname"]}");
//                        }
//                        Console.WriteLine("Data are retrieved !");
//                    }
//                }

//            }
//            catch (Exception e)
//            {
//                Console.WriteLine("Error Occured !");
//                Console.WriteLine(e.Message);
//            }
//        }
//    }
//}
