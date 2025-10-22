using LinQPractice.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinQPractice.Practice
{
    internal class Hard
    {
        // Get top 3 customers by total spending.
        public static void Top3Customers()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var customers = context.Customers.
                         Join(context.Orders,
                         c => c.CustomerId,
                         o => o.CustomerId,
                         (customer, order) => new { customer, order })
                         .GroupBy(s => s.customer.CustomerId)
                         .Select(x =>
                        new
                        {
                            x.Key,
                            Orders = x.Sum(x=>x.order.TotalAmount)
                        })
                         .OrderByDescending(x=>x.Orders)
                         .Take(3);

                    foreach (var customer in customers)
                    {
                        Console.WriteLine(customer.Key);

                        Console.WriteLine(customer.Orders);
                    }
                    
                         
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }


        // Find employees who are managers
        public static void FindManagers()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var managers = context.Employees
                        .Select(x => x.ManagerId)
                        .Distinct()
                        .Join(context.Employees,
                        m => m.Value,
                        e => e.EmployeeId,
                        (m, e) => new 
                        {
                            e.EmployeeId,
                            e.FirstName
                        })
                        .ToList();
                foreach(var manager in managers)
                    {
                        Console.Write(manager.EmployeeId+"\t");
                        Console.WriteLine(manager.FirstName);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        // Find suppliers who provide more than 1 product.
        public static void FindSuppliers()
        {

            try
            {
                using (MainContext context = new MainContext())
                {
                    var suppliers = context.ProductSuppliers
                        .GroupBy(g => g.SupplierId)
                        .Select(x =>
                        new
                        {
                            SupplierID = x.Key,
                            ProductCount = x.Count()
                        })
                        .OrderByDescending(x=>x.ProductCount)
                        .Take(1).ToList();

                    foreach(var suppplier in suppliers)
                    {
                        Console.WriteLine(suppplier.SupplierID);
                        Console.WriteLine(suppplier.ProductCount);
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        // Get orders that contain both "Laptop" and "Mouse".
        public static void GetOrder()
        {
            try
            {
                using(MainContext context = new MainContext())
                {
                    var orders = context.Orders
                        .Where(x => x.OrderDetails.Any(y => y.Product.Name == "Laptop")
                        && x.OrderDetails.Any(z => z.Product.Name == "Mouse"))
                        .Select(x => x.OrderId);

                    foreach(var order in orders)
                    {
                        Console.WriteLine(order);
                    }
                    


                }
            }
            catch (Exception ex)
            {

            }
        }

        // Customers who ordered products supplied by "Tech Distributors".
        public static void FindCustomers()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    

                    var products = context.ProductSuppliers
                        .GroupBy(g => g.SupplierId)
                        .Where(x => x.Key == 401)
                        .Select(y => y.Select(c => c.ProductId));

                    var customers = context.Customers
                        .Where(w => w.Orders
                        .Any(x => x.OrderDetails
                        .Any(y => y.Product.ProductSuppliers
                        .Any(z => z.Supplier.Name == "Tech Distributors Inc"))))
                        .Select(c => c.FirstName);
                        //.Select(c=>c.Select(x=>x.c.FirstName))
                 foreach(var customer in customers)
                    {
                        Console.WriteLine(customer);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }
}
