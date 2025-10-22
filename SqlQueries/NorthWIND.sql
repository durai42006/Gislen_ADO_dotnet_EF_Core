select * from Products;

select * from [Order Details];

select * from Suppliers;

select * from Employees;

select * from Orders;

select * from Categories;

select * from Shippers;

select * from Territories;

select * from EmployeeTerritories;


SELECT 
    s.CompanyName AS ShipperName,
    SUM(o.Freight + ISNULL(od.OrderValue, 0)) AS TotalRevenueHandled
FROM Shippers s
JOIN Orders o ON s.ShipperID = o.ShipVia
OUTER APPLY (
    SELECT SUM(od.UnitPrice * od.Quantity * (1 - od.Discount)) AS OrderValue
    FROM [Order Details] od
    WHERE od.OrderID = o.OrderID
) od
GROUP BY s.CompanyName
ORDER BY TotalRevenueHandled DESC;



