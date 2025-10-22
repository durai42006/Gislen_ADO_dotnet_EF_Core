using PracticeExercise.DataGet;
using PracticeExercise.DTO;
using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_6
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var orders = context.SalesOrderHeaders.Select(o => new 
                    { o.SalesOrderId, o.OrderDate, o.TotalDue, o.CustomerId 
                    })
                                        .Join(
                                            context.SalesOrderDetails,
                                            h => h.SalesOrderId,
                                            d => d.SalesOrderId,
                                            (header, details) => new { header, details }
                                        )
                                        .Join(
                                            context.Products,
                                            d => d.details.ProductId,
                                            p => p.ProductId,
                                            (productDetail, product) => new { productDetail, product }
                                        )
                                        .Join(
                                            context.People,
                                            x => x.productDetail.header.CustomerId,
                                            p => p.BusinessEntityId,
                                            (headerCustomer, peopleCustomer) => new { headerCustomer, peopleCustomer }
                                        )
                                        
                                        .GroupBy(x => new 
                                        {
                                            x.headerCustomer.productDetail.header.SalesOrderId,
                                            x.headerCustomer.productDetail.header.TotalDue,
                                            x.headerCustomer.productDetail.header.OrderDate,
                                            CustomerId = x.peopleCustomer.BusinessEntityId,
                                            CustomerName = x.peopleCustomer.FirstName
                                        })
                                        .Select(orders => new CustomerOrdersDTO
                                        {
                                            CustomerID = orders.Key.CustomerId ,
                                            CustomerName = orders.Key.CustomerName,
                                            OrderID = orders.Key.SalesOrderId,
                                            OrderDate = orders.Key.OrderDate,
                                            Products = orders.Select(x => x.headerCustomer.product).ToList(),
                                            TotalAmount = orders.Key.TotalDue,
                                        })
                                        .OrderByDescending(o => o.OrderDate)
                                        .Take(5);



                    if (orders.Count() <= 0)
                    {
                        Console.ForegroundColor= ConsoleColor.Red;
                        Console.WriteLine("No data is found");
                        Console.ResetColor();
                    }
                    else
                    {
                        foreach(var order in orders)
                        {
                            Console.WriteLine("Order ID : {0}",order.OrderID);
                            Console.WriteLine("Order Date : {0}", order.OrderDate);
                            Console.WriteLine("Customer Name : {0}",order.CustomerName);
                            Console.WriteLine("PRODUCTS");
                            int index = 1;
                            foreach(var item in order.Products)
                            {
                                Console.WriteLine($"{index}. {item.Name}");
                                index++;
                            }
                            Console.WriteLine("------------------------------------------------------");
                            Console.WriteLine();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 6");
                Console.WriteLine(ex);
            }
        }
    }
}
