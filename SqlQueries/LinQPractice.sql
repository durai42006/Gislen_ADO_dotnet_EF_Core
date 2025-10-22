create database LinqPractice;

use LinqPractice;

CREATE TABLE Customers (
    CustomerId INT PRIMARY KEY,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    Email NVARCHAR(100),
    City NVARCHAR(50),
    Country NVARCHAR(50)
);

INSERT INTO Customers VALUES
(1, 'John', 'Doe', 'john.doe@email.com', 'New York', 'USA'),
(2, 'Jane', 'Smith', 'jane.smith@email.com', 'Chicago', 'USA'),
(3, 'Raj', 'Kumar', 'raj.kumar@email.com', 'Delhi', 'India'),
(4, 'Maria', 'Gomez', 'maria.gomez@email.com', 'Madrid', 'Spain'),
(5, 'Liu', 'Wei', 'liu.wei@email.com', 'Beijing', 'China');


CREATE TABLE Orders (
    OrderId INT PRIMARY KEY,
    CustomerId INT FOREIGN KEY REFERENCES Customers(CustomerId),
    OrderDate DATE,
    TotalAmount DECIMAL(10,2),
    Status NVARCHAR(20)
);

INSERT INTO Orders VALUES
(101, 1, '2025-08-01', 250.00, 'Completed'),
(102, 1, '2025-08-10', 120.00, 'Pending'),
(103, 2, '2025-07-21', 450.00, 'Completed'),
(104, 3, '2025-06-15', 300.00, 'Shipped'),
(105, 4, '2025-08-22', 700.00, 'Completed');


CREATE TABLE Products (
    ProductId INT PRIMARY KEY,
    Name NVARCHAR(100),
    Category NVARCHAR(50),
    Price DECIMAL(10,2),
    Stock INT
);

INSERT INTO Products VALUES
(201, 'Laptop', 'Electronics', 800.00, 50),
(202, 'Mouse', 'Electronics', 20.00, 200),
(203, 'Keyboard', 'Electronics', 45.00, 150),
(204, 'Desk Chair', 'Furniture', 120.00, 40),
(205, 'Notebook', 'Stationery', 5.00, 500);


CREATE TABLE OrderDetails (
    OrderDetailId INT PRIMARY KEY,
    OrderId INT FOREIGN KEY REFERENCES Orders(OrderId),
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
    Quantity INT,
    UnitPrice DECIMAL(10,2)
);

INSERT INTO OrderDetails VALUES
(1001, 101, 201, 1, 800.00),
(1002, 101, 202, 2, 20.00),
(1003, 102, 205, 10, 5.00),
(1004, 103, 201, 1, 800.00),
(1005, 103, 204, 2, 120.00),
(1006, 104, 203, 3, 45.00),
(1007, 105, 201, 2, 800.00),
(1008, 105, 202, 5, 20.00);


CREATE TABLE Employees (
    EmployeeId INT PRIMARY KEY,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    Department NVARCHAR(50),
    Salary DECIMAL(10,2),
    ManagerId INT NULL
);

INSERT INTO Employees VALUES
(301, 'Alice', 'Johnson', 'Sales', 60000, NULL),   -- Manager
(302, 'Bob', 'Williams', 'Sales', 40000, 301),
(303, 'Charlie', 'Brown', 'IT', 75000, NULL),     -- Manager
(304, 'David', 'Miller', 'IT', 50000, 303),
(305, 'Eve', 'Davis', 'HR', 45000, NULL);


CREATE TABLE Suppliers (
    SupplierId INT PRIMARY KEY,
    Name NVARCHAR(100),
    Country NVARCHAR(50)
);

INSERT INTO Suppliers VALUES
(401, 'Tech Distributors Inc', 'USA'),
(402, 'Global Furnitures Ltd', 'Spain'),
(403, 'PaperWorld', 'China');


CREATE TABLE ProductSuppliers (
    ProductSupplierId INT PRIMARY KEY,
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
    SupplierId INT FOREIGN KEY REFERENCES Suppliers(SupplierId)
);

INSERT INTO ProductSuppliers VALUES
(501, 201, 401),
(502, 202, 401),
(503, 204, 402),
(504, 205, 403),
(505, 203, 401);



--You can now practice all LINQ query levels:

--?? Beginner Queries

--Select customer names from USA.

--Find products under ?100.

--Get all orders with status = "Completed".

--?? Intermediate Queries

--Join Customers with Orders.

--Group products by category and find average price.

--Count how many orders each customer has placed.

--?? Advanced Queries

--Get top 3 customers by total spending.

--Find employees who are managers (self-join).

--Find suppliers who provide more than 1 product.

--Get orders that contain both "Laptop" and "Mouse".

--Use nested queries: Customers who ordered products supplied by "Tech Distributors".