using _14_08_2025__DataAdapter_Concepts_.dbPath;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _14_08_2025__DataAdapter_Concepts_.Operations
{
    public class DataSetOperations
    {
        static string connString = db_Path.Main();
        public static void DataSet()
        {
            try
            {
                using (SqlConnection connPath = new SqlConnection(connString))
                {
                    connPath.Open();
                    
                    DataSet ds = new DataSet();

                    //Customer Table creation
                    DataTable customer = new DataTable("Customer");
                    customer.Columns.Add("ID",typeof(int));
                    customer.Columns.Add("Name", typeof(string));
                    customer.Columns.Add("Age",typeof(Int32));

                    customer.Rows.Add(101, "ALice", 20);
                    customer.Rows.Add(102, "Bob", 22);
                    customer.Rows.Add(103, "Charlie", 40);

                    //Order table creation
                    DataTable orders = new DataTable("Orders");
                    orders.Columns.Add("OrderID",typeof(int));
                    orders.Columns.Add("CustomerID",typeof(int));
                    orders.Columns.Add("OrderDate",typeof(DateTime));


                    orders.Rows.Add(1, 101, new DateTime(2025, 8, 14));
                    orders.Rows.Add(2, 102, new DateTime(2025, 8, 15));
                    orders.Rows.Add(3, 103, DateTime.Today);

                    //Add tables with Dataset
                    ds.Tables.Add(customer);
                    ds.Tables.Add(orders);

                    //View table
                    foreach(DataTable table in ds.Tables)
                    {
                        Console.WriteLine("Table Name > {0}",table.TableName);
                    }
                    Console.WriteLine();


                    //view table data
                    foreach (DataTable table in ds.Tables)
                    {
                        Console.WriteLine("Table Name > {0}", table.TableName);

                        foreach(DataRow row in table.Rows)
                        {
                            foreach(var item in row.ItemArray)
                            {
                                Console.Write(item+"\t");
                            }
                            Console.WriteLine();
                        }
                        Console.WriteLine("----------------------------------------");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at : {0}", ex.StackTrace);
                Console.WriteLine(ex);
            }
        }
    }
}
