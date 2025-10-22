using PracticeExercise.DTO;
using PracticeExercise.Models;
using PracticeExercise.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_7
    {
        public static void Answer()
        {
            try
            {
                Console.Write("Enter Customer ID : ");

                string userID = Console.ReadLine();
                bool isUserID = UserInputValidations.CustomerIDValidation(userID);
                while(!isUserID)
                {
                    Console.Write("Enter valid CustomerID > ");
                    userID = Console.ReadLine();
                    isUserID = UserInputValidations.CustomerIDValidation(userID);
                }
                int customerID = Convert.ToInt32(userID);


                using (MainContext context = new MainContext())
                {
                    decimal totalAmount=0;



                    var orderDetails = context.SalesOrderHeaders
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
                                            (productDetail, product) => new { productDetail, product}
                                        )
                                        .Join(
                                            context.People,
                                            x=>x.productDetail.header.CustomerId,
                                            p=>p.BusinessEntityId,
                                            (headerCustomer,peopleCustomer) => new { headerCustomer,peopleCustomer }
                                        )
                                        .Where(x => x.headerCustomer.productDetail.header.CustomerId == customerID)
                                        .GroupBy(x => new { x.headerCustomer.productDetail.header.SalesOrderId, x.headerCustomer.productDetail.header.TotalDue, x.headerCustomer.productDetail.header.OrderDate, x.peopleCustomer})
                                        .Select( orders => new CustomerOrdersDTO
                                        {
                                            CustomerID= orders.Key.peopleCustomer.BusinessEntityId,
                                            CustomerName= orders.Key.peopleCustomer.FirstName,
                                            OrderID = orders.Key.SalesOrderId,
                                            OrderDate = orders.Key.OrderDate,
                                            Products = orders.Select(x=>x.headerCustomer.product).ToList(),
                                            TotalAmount = orders.Key.TotalDue,
                                        });

                    var personId = context.Customers.Where(p=>p.CustomerId==customerID).Select(p=>p.PersonId).FirstOrDefault();
                    var customerName = context.People.Where(e=> e.BusinessEntityId == personId).Select(e => e.FirstName).FirstOrDefault();
                    

                    Console.ForegroundColor= ConsoleColor.Yellow;
                    Console.WriteLine("CustomerName : {0}",customerName);

                    Console.WriteLine();
                    Console.ResetColor();
                    if(orderDetails.Count()<=0)
                    {
                        Console.ForegroundColor= ConsoleColor.Red;
                        Console.WriteLine("No data is found !");
                        Console.ResetColor();
                    }
                    else
                    {
                        foreach (var order in orderDetails)
                        {
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            Console.WriteLine($"{$"Order Id : {order.OrderID}",-20}{"Order Date :",-10}{order.OrderDate,-10}{"Total Amount :",-10}{order.TotalAmount}");
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("-----------------------------------------");
                            Console.ResetColor();
                            int index = 1;
                            foreach (var product in order.Products)
                            {
                                Console.WriteLine($"{index}. {product.Name}");
                                index++;
                            }
                            Console.WriteLine();
                        }
                    }
                    
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 7");
                Console.WriteLine(ex);
            }
        }
    }
}
