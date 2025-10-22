using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Data;

namespace StudentManagement
{
    class Update
    {

        static void Main()
        {
            string connstring = ConfigurationManager.ConnectionStrings["dbString"].ConnectionString;
            try
            {
                using (SqlConnection conn = new SqlConnection(connstring))
                {
                    conn.Open();
                    Console.WriteLine("Connection open");
                    string updateString = @"Update student set sname=@Name, salary=@Salary where studid=@id";
                    
                    using (SqlCommand cmd = new SqlCommand(updateString, conn))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = 1;
                        cmd.Parameters.Add("@Name", SqlDbType.VarChar,100).Value = "Bob";
                        cmd.Parameters.Add("@salary",SqlDbType.Decimal).Value = 2000.45;

                        int rowAffected = cmd.ExecuteNonQuery();
                        Console.WriteLine($"{rowAffected} rows affected");
                        Console.WriteLine("Value updated Successfully");
                    }
                    Console.WriteLine("Connection Close");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occured !");
                Console.WriteLine(ex.Message);
            }

    }

}
}
