using Microsoft.EntityFrameworkCore;
using Practice_Exercise_3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_3.Operations
{
    public class UserOperation
    {
        // Answer 1
        public static void Answer_1()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var employeeTerritories = context.Employees
                        .Select(x=>
                        new
                        {
                            EmpID = x.EmployeeId,
                            EmpName = x.FirstName+" "+x.LastName,
                            Territories = x.Territories.Select(x=>x.TerritoryDescription.Trim())
                        })
                        
                        .ToList();

                    if(employeeTerritories.Any())
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"EmpID",-10} | {"Employee Name",-20} | Territories");
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine(new string('-', 80));
                        Console.ResetColor();

                        foreach (var item in employeeTerritories)
                        {
                            Console.WriteLine($"{item.EmpID,-10} | {item.EmpName,-20} | {string.Join(", ", item.Territories)}");
                        }
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Nothing to show !");
                        Console.ResetColor();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 1 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 2
        public static void Answer_2()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var orders = context.Orders
                        .Where(x=> !x.OrderDetails.Any())
                        .Select(x => new
                        {
                            OrderID = x.OrderId,
                            CustomerID = x.CustomerId,
                            OrderDate = x.OrderDate,
                        })
                        .ToList();

                    

                    if(orders.Any())
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"OrderID",-10} | {"CustID",-15} | {"OrderDate",-15}");
                        Console.WriteLine(new string('-', 80));
                        Console.ResetColor();

                        foreach (var item in orders)
                        {
                            Console.WriteLine($"{item.OrderID,-10} | {item.CustomerID,-15} | {item.OrderDate,-15}");
                        }
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Nothing to show !");
                        Console.ResetColor();
                    }

                    
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 2 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 3 
        public static void Answer_3()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    //var category = context.OrderDetails
                    //    .GroupBy(g => g.ProductId)
                    //    .Select(x => new
                    //    {
                    //        ProductID = x.Key,
                    //        Quantity = x.Sum(y => y.Quantity),
                    //        CategoryID = x.Select(y => y.Product.CategoryId),
                    //        CategoryName = x.Select(y => y.Product.Category.CategoryName)
                    //    })
                    //    .GroupBy(g => g.CategoryID)
                    //    .Select(x => new
                    //    {
                    //        CategoryName = x.Select(y => y.CategoryName),
                    //        Quantity = x.Sum(y => y.Quantity)
                    //    })
                    //    .OrderByDescending(x => x.Quantity)
                    //    .Take(1);

                    var category = context.OrderDetails
                        .GroupBy(g=>g.Product.Category.CategoryName)
                        .Select(x=>new
                        {
                            CategoryName = x.Key,
                            Quantity = x.Sum(x=>x.Quantity)
                        })
                        .OrderByDescending(x=>x.Quantity)
                        .Take(1)
                        .ToList();

                    if(category.Any())
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"CategoryName",-25} | {"TotalQuantity"}");
                        Console.WriteLine(new string('-',80));
                        Console.ResetColor();

                        foreach (var x in category)
                        {
                            Console.WriteLine($"{x.CategoryName,-25} | {x.Quantity}");
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Something went wrong !");
                        Console.ResetColor();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 3 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 4 - Not completed
        public static void Answer_4()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    /* GPT answer */

                    //var result = context.Customers
                    //                .Select(c => new
                    //                {
                    //                    c.CustomerId,
                    //                    c.CompanyName,
                    //                    Orders = context.Orders
                    //                        .Where(o => o.CustomerId == c.CustomerId)
                    //                        .OrderBy(o => o.OrderDate)
                    //                        .Select(o => o.OrderDate)
                    //                        .ToList()
                    //                })
                    //                .AsEnumerable() // switch to in-memory LINQ
                    //                .Select(c => new
                    //                {
                    //                    c.CustomerId,
                    //                    c.CompanyName,
                    //                    AvgDaysBetweenOrders = c.Orders.Count > 1
                    //                        ? c.Orders.Zip(c.Orders.Skip(1), (d1, d2) => (d2 - d1).TotalDays).Average()
                    //                        : 0
                    //                })
                    //                .OrderBy(r => r.AvgDaysBetweenOrders)
                    //                .ToList();

                    Console.ForegroundColor= ConsoleColor.Red;
                    Console.WriteLine("This operation is temporarily not work");
                    Console.ResetColor();

                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 4 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 5
        public static void Answer_5()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var shippers = context.Shippers
                        .Select(x => new
                        {
                            ShipperName = x.CompanyName,
                            OrderCount = x.Orders.Sum(y => y.Freight+  y.OrderDetails.Sum(z => z.UnitPrice * z.Quantity * (1 - (decimal)z.Discount))) 
                        })
                        .ToList();


                    if(shippers.Any())
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"ShipperName",-25} | {"TotalRevenue"}");
                        Console.WriteLine(new string('-', 80));
                        Console.ResetColor();

                        foreach (var x in shippers)
                        {
                            Console.WriteLine($"{x.ShipperName,-25} | {x.OrderCount}");
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("No data is found !");
                        Console.ResetColor();
                    }

                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 5 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 6
        public static void Answer_6()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var products = context.Products
                        .Where(x => !x.OrderDetails.Any())
                        .Select(x => new
                        {
                            ProductID = x.ProductId,
                            ProdcutName = x.ProductName,
                            CategoryName = x.Category.CategoryName
                        })
                        .ToList();

                    if(products.Any())
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"ProductId",-25} | {"ProductName",-25} | {"CategoryName"}");
                        Console.WriteLine(new string('-', 80));
                        Console.ResetColor();

                        foreach(var item in products)
                        {
                            Console.WriteLine($"{item.ProductID} | {item.ProdcutName} | {item.CategoryName}");
                        }

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("No data is found !");
                        Console.ResetColor();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 6 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 7
        public static void Answer_7()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var employees = context.Employees

                        .Select(x => new
                        {
                            EmpName = x.FirstName + " " + x.LastName,
                            TotalSales = x.Orders
                                    .Where(y => y.OrderDate.HasValue && y.OrderDate.Value.Year == 1998)
                                    .SelectMany(y => y.OrderDetails)
                                    .Sum(z => z.UnitPrice * z.Quantity * (1 - (decimal)z.Discount))
                        })
                        .OrderByDescending(x => x.TotalSales)
                        .ToList();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{"EmployeeName",-25} | {"Rank",-10} | {"TotalSales"}");
                    Console.WriteLine(new string('-',80));
                    Console.ResetColor();

                    int rank = 1;
                    for (int i= 0; i<employees.Count;i++)
                    {
                        if (i+1<employees.Count  && employees[i+1].TotalSales == employees[i].TotalSales)
                        {
                            Console.WriteLine($"{employees[i].EmpName,-25} | {rank, -10} | {employees[i].TotalSales}");
                        }
                        else
                        {
                            Console.WriteLine($"{employees[i].EmpName,-25} | {rank,-10} | {employees[i].TotalSales}");
                            rank++;
                        }
                            
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 7 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 8
        public static void Answer_8()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var monthReport = context.Orders
                        .Where(x=> x.OrderDate.Value.Year == 1997)
                        .Select(x => new
                        {
                            Month = x.OrderDate.Value.Month,
                            TotalSales = x.OrderDetails.Sum(z => z.UnitPrice * z.Quantity * (1 - (decimal)z.Discount))
                        })
                        .GroupBy(g=>g.Month)
                        .Select(x => new
                        {
                            Month = new DateTime(2000, x.Key, 1).ToString("MMMM"),
                            TotalSales = x.Sum(y=>y.TotalSales)
                        })
                        .ToList();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{"Month",-15} | {"TotalSales"}");
                    Console.WriteLine(new string('-', 80));
                    Console.ResetColor();

                    foreach (var item in monthReport)
                    {
                        Console.WriteLine($"{item.Month,-15} | {item.TotalSales}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 8 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 9 - Not completed
        public static void Answer_9()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    Console.WriteLine("Temporarily this operation is not available");
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 9 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 10
        public static void Answer_10()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var products = context.Products
                        .Where(x => (x.UnitsInStock + x.UnitsOnOrder) < x.ReorderLevel)
                        .Select(x => new
                        {
                            ID = x.ProductId,
                            Name = x.ProductName,
                            UnitInStock = x.UnitsInStock,
                            UnitOnOrder = x.UnitsOnOrder,
                            ReOrderLevel = x.ReorderLevel
                        })
                        .ToList();

                    if(products.Any())
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"ProductID",-20} | {"Name",-25} | {"UnitsInStock", -25} | {"UnitsOnOrder",-25} | {"ReorderLevel"}");
                        Console.ResetColor();

                        foreach(var item in products)
                        {
                            Console.WriteLine($"{item.ID,-20} | {item.Name,-25} | {item.UnitInStock,-25} | {item.UnitOnOrder,-25} | {item.ReOrderLevel}");
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("No products available !");
                        Console.ResetColor();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 10 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 11 - Not completed
        public static void Answer_11()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    /* This is GPT answer for reference */

                    //var query = (from od1 in context.OrderDetails
                    //             from od2 in context.OrderDetails
                    //             where od1.OrderID == od2.OrderID && od1.ProductID < od2.ProductID
                    //             group od2 by new { od1.ProductID, od2.ProductID } into g
                    //             select new
                    //             {
                    //                 ProductID = g.Key.ProductID,
                    //                 AlsoBoughtProductID = g.Key.ProductID1,
                    //                 Frequency = g.Count()
                    //             })
                    //            .GroupBy(x => x.ProductID)
                    //            .SelectMany(g => g
                    //                .OrderByDescending(x => x.Frequency)
                    //                .Take(3)
                    //                .Select(x => new
                    //                {
                    //                    ProductName = context.Products
                    //                        .Where(p => p.ProductID == x.ProductID)
                    //                        .Select(p => p.ProductName)
                    //                        .FirstOrDefault(),
                    //                    AlsoBoughtProductName = context.Products
                    //                        .Where(p => p.ProductID == x.AlsoBoughtProductID)
                    //                        .Select(p => p.ProductName)
                    //                        .FirstOrDefault(),
                    //                    x.Frequency
                    //                }))
                    //            .ToList();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("This operation is temporarily not available");
                    Console.ResetColor();

                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 11 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 12
        public static void Answer_12()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var orders = context.OrderDetails
                        .Where(od => od.Order.Customer.Country == "Germany" && od.Order.OrderDate.Value.Year == 1997)
                        .ToList();

                    // Before change
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Before Change >>>>");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{"OrderID",-20} | {"ProductID",-20} | {"Discount",-20}");
                    Console.ResetColor();
                    foreach (var item in orders)
                    {
                        Console.WriteLine($"{item.OrderId,-20} | {item.ProductId,-20} | {item.Discount,-20}");
                    }

                    foreach (var item in orders)
                    {
                        item.Discount = (float)0.1m;
                    }

                    context.SaveChanges();

                    // After change
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("After Change >>>>");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{"OrderID",-20} | {"ProductID",-20} | {"Discount",-20}");
                    Console.ResetColor();
                    foreach (var item in orders)
                    {
                        Console.WriteLine($"{item.OrderId,-20} | {item.ProductId,-20} | {item.Discount,-20}");
                    }

                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 12 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 13
        public static void Answer_13()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var orders = context.Orders
                        .Where(x=>x.ShippedDate == null)
                        .Include(x=>x.OrderDetails)
                        .ToList();

                    if(orders.Any())
                    {
                        /* Before Delete */

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Before Delete >>>>>");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"OrderID",-20}{"ShippedDate"}");
                        Console.ResetColor();

                        foreach (var item in orders)
                        {
                            Console.WriteLine($"{item.OrderId,-20} | {item.ShippedDate}");
                        }


                        /*Delete operations*/
                        foreach (var item in orders)
                        {
                            context.OrderDetails.RemoveRange(item.OrderDetails);
                        }
                        context.RemoveRange(orders);

                        context.SaveChanges();

                        /* After Delete */
                        var deletedOrders = context.Orders
                        .Where(x => x.ShippedDate == null)
                        .Include(x => x.OrderDetails)
                        .ToList();


                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("After Delete >>>>>");
                        
                        
                        if(!deletedOrders.Any())
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("No Product is available");
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("So, those products are Deleted succuessfully");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Products are not deleted properly");
                            Console.ResetColor();

                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("No orders !");
                        Console.ResetColor();
                    }

                     
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 13 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

        // Answer 14
        public static void Answer_14()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    
                    var customer = context.Customers.First(c => c.CustomerId == "ALFKI");

                    
                    var newOrder = new Order
                    {
                        CustomerId = customer.CustomerId,
                        EmployeeId = 1, 
                        OrderDate = DateTime.Now,
                        RequiredDate = DateTime.Now.AddDays(7),
                        ShipName = "Gislen",
                        ShipAddress = "Obere Str. 57",
                        ShipCity = "Chennai",
                        ShipCountry = "India"
                    };


                    newOrder.OrderDetails = new List<OrderDetail>
                    {
                        new OrderDetail
                        {
                            ProductId = 1,   
                            UnitPrice = 18.00m,
                            Quantity = 5,
                            Discount = 0
                        },
                        new OrderDetail
                        {
                            ProductId = 2,   
                            UnitPrice = 19.00m,
                            Quantity = 3,
                            Discount = 0
                        }
                    };


                    context.Orders.Add(newOrder);


                    context.SaveChanges();

                    Console.WriteLine("Added successfully");


                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Answer 14 !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }

    }
}
