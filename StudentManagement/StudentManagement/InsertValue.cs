//using System;
//using Microsoft.Data.SqlClient;
//using System.Configuration;
//class InsertValue
//{
//    static void Main(string[] args)
//    {
//        string connstring = ConfigurationManager.ConnectionStrings["dbString"].ConnectionString;
//        try
//        {
//            using (SqlConnection conn = new SqlConnection(connstring))
//            {
//                conn.Open();
//                Console.WriteLine("Connection open");
//                using (SqlCommand cmd = new SqlCommand(
//                    "insert into student(studid,sname,salary) values(1,'Alice',1000.00)", conn))
//                {
//                    cmd.ExecuteNonQuery();
//                    Console.WriteLine("Value inserted Successfully");
//                }
//                Console.WriteLine("Connection Close");
//            }

//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine(ex.Message);
//        }

//    }
//}