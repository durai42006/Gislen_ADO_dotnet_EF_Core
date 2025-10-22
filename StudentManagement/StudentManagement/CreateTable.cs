//using Microsoft.Data.SqlClient;
//using System.Configuration;

//namespace StudentManagement
//{
//    class CreateTable
//    {
//        static void Main()
//        {
//            string connstring = ConfigurationManager.ConnectionStrings["dbString"].ConnectionString;

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connstring))
//                {
//                    conn.Open();
//                    Console.WriteLine("Connection open");

//                    using (SqlCommand cmd = new SqlCommand(
//                        "CREATE TABLE student ( studid INT, sname VARCHAR(MAX), salary DECIMAL(6, 2) )", conn))
//                    {
//                        cmd.ExecuteNonQuery();
//                        Console.WriteLine("Table created successfully");
//                    }
//                }

//                Console.WriteLine("Connection Close");
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine(ex.Message);
//            }


//        }
//    }
//}
