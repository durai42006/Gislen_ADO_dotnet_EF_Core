--use Exercise_1;


--create table Departments
--(
--	DeptID int primary key,
--	DeptName varchar(50)
--)


--create table Employee_Details
--(
--	ID int primary key,
--	Fullname varchar(50),
--	Department int constraint fk_EmployeeDetails_Department references Departments(DeptID),

--)

--create table Employee_Personal_Details
--(
--	EmpID int primary key constraint fk_EmployeePersonalDetails_fk references Employee_Details(ID),
--	DOB date,
--	City varchar(30),
--	District varchar(30),
--	BloodGroup varchar(3),
--	MaritalStatus varchar(10)
--)

--INSERT INTO Departments (DeptID, DeptName)
--VALUES
--(1, 'Human Resources'),
--(2, 'Finance'),
--(3, 'IT'),
--(4, 'Marketing'),
--(5, 'Sales');


--INSERT INTO Employee_Details (ID, Fullname, Department)
--VALUES
--(101, 'Arun Kumar', 3),
--(102, 'Priya Ramesh', 1),
--(103, 'Suresh Babu', 2),
--(104, 'Meena Lakshmi', 4),
--(105, 'Karthik Subramanian', 5),
--(106, 'Divya Shankar', 3),
--(107, 'Vignesh Raj', 2),
--(108, 'Anitha Varma', 1),
--(109, 'Ravi Chandran', 4),
--(110, 'Lakshmi Narayanan', 5);

--INSERT INTO Employee_Personal_Details
--(EmpID, DOB, City, District, BloodGroup, MaritalStatus)
--VALUES
--(101, '1990-05-12', 'Thiruvaiyaru', 'Thanjavur', 'O+', 'Married'),
--(102, '1988-09-25', 'Kumbakonam', 'Thanjavur', 'A+', 'Married'),
--(103, '1992-11-14', 'Pollachi', 'Coimbatore', 'B+', 'Single'),
--(104, '1985-03-09', 'Srirangam', 'Tiruchirappalli', 'O-', 'Married'),
--(105, '1993-07-20', 'Yercaud', 'Salem', 'AB+', 'Single'),
--(106, '1991-01-30', 'Perundurai', 'Erode', 'B-', 'Married'),
--(107, '1989-06-18', 'Palayamkottai', 'Tirunelveli', 'A-', 'Married'),
--(108, '1994-04-05', 'Ambur', 'Vellore', 'O+', 'Single'),
--(109, '1987-12-11', 'Kayalpattinam', 'Thoothukudi', 'B+', 'Married'),
--(110, '1995-02-27', 'Sriperumbudur', 'Kanchipuram', 'AB-', 'Single');

--Select * from Employee_Personal_Details;
--SELECT name
--FROM sys.tables

--select * from Employee_Details;


--create or alter procedure displayTable
--(
--@tableName sysname
--)
--as
--begin
--declare @sql nvarchar(100);
--set @sql = N'select * from '+QUOTENAME(@tableName);
--exec sp_executesql @sql; 

--end



--EXEC displayTable @tableName = 'Employee_Personal_Details';



--create or alter procedure DisplayAllTable
--as
--begin
--	select * from Departments;
--	select * from Employee_Details;
--	select * from Employee_Personal_Details;
--end

--go

--exec DisplayAllTable;


--CREATE OR ALTER PROCEDURE displayEmployeeDetails
--AS
--BEGIN
--    SELECT * FROM Employee_Details;
--END



--SELECT * FROM Employee_Details;
--select * from Employee_Personal_Details;


-- Create Projects Table
--CREATE TABLE Projects
--(
--    ProjectID INT PRIMARY KEY,
--    ProjectName VARCHAR(100),
--    DeptID INT CONSTRAINT fk_Projects_Departments REFERENCES Departments(DeptID),
--    StartDate DATE,
--    EndDate DATE
--);

---- Insert sample data into Projects
--INSERT INTO Projects (ProjectID, ProjectName, DeptID, StartDate, EndDate)
--VALUES
--(201, 'Payroll System Upgrade', 2, '2024-01-15', '2024-12-31'),
--(202, 'Employee Portal Development', 3, '2024-02-01', '2024-11-30'),
--(203, 'Marketing Campaign 2024', 4, '2024-03-01', '2024-08-30'),
--(204, 'Sales CRM Integration', 5, '2024-04-15', '2024-10-31'),
--(205, 'HR Recruitment Drive', 1, '2024-05-01', '2024-07-31');


--insert into Projects(ProjectID, ProjectName, DeptID, StartDate, EndDate)
--values
--(206,'Aptitude management system',1,'2024-06-01', '2024-08-29');

--delete from Projects where ProjectID=206;

--    -- Create Employee_Project_Assignments Table
--    CREATE TABLE Employee_Project_Assignments
--    (
--        AssignmentID INT PRIMARY KEY,
--        EmpID INT CONSTRAINT fk_Assignments_Employee REFERENCES Employee_Details(ID),
--        ProjectID INT CONSTRAINT fk_Assignments_Projects REFERENCES Projects(ProjectID),
--        Role VARCHAR(50),
--        AssignedDate DATE
--    );

--    -- Insert sample data into Employee_Project_Assignments
--    INSERT INTO Employee_Project_Assignments (AssignmentID, EmpID, ProjectID, Role, AssignedDate)
--    VALUES
--    (301, 101, 202, 'Developer', '2024-02-10'),
--    (302, 106, 202, 'Tester', '2024-02-15'),
--    (303, 103, 201, 'Financial Analyst', '2024-01-20'),
--    (304, 104, 203, 'Marketing Lead', '2024-03-05'),
--    (305, 105, 204, 'Sales Executive', '2024-04-20'),
--    (306, 102, 205, 'HR Coordinator', '2024-05-05'),
--    (307, 108, 205, 'HR Assistant', '2024-05-10'),
--    (308, 109, 203, 'Designer', '2024-03-08'),
--    (309, 110, 204, 'Sales Support', '2024-04-25'),
--    (310, 107, 201, 'Accountant', '2024-01-22');

--    ALTER TABLE Employee_Project_Assignments
--    ADD Rating VARCHAR(20);

--drop table Employee_Project_Assignments;




---- Rating value
--UPDATE Employee_Project_Assignments
--SET Rating = 'Good'
--WHERE AssignmentID = 301;

--UPDATE Employee_Project_Assignments
--SET Rating = 'Average'
--WHERE AssignmentID = 302;

--UPDATE Employee_Project_Assignments
--SET Rating = 'Good'
--WHERE AssignmentID = 303;

--UPDATE Employee_Project_Assignments
--SET Rating = 'Normal'
--WHERE AssignmentID = 304;

--UPDATE Employee_Project_Assignments
--SET Rating = 'Good'
--WHERE AssignmentID = 305;

--UPDATE Employee_Project_Assignments
--SET Rating = 'Bad'
--WHERE AssignmentID = 306;

--UPDATE Employee_Project_Assignments
--SET Rating = 'Normal'
--WHERE AssignmentID = 307;

--UPDATE Employee_Project_Assignments
--SET Rating = 'Good'
--WHERE AssignmentID = 308;

--UPDATE Employee_Project_Assignments
--SET Rating = 'Average'
--WHERE AssignmentID = 309;

--UPDATE Employee_Project_Assignments
--SET Rating = 'Good'
--WHERE AssignmentID = 310;
