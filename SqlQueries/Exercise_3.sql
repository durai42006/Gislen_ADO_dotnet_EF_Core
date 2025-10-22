create database Exercise_3;
go

use Exercise_3;
go

-- Student basic info
CREATE TABLE Students (
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    DOB DATE,
    Email NVARCHAR(100)
);

-- Student Address
CREATE TABLE StudentAddresses (
    AddressID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT FOREIGN KEY REFERENCES Students(StudentID),
    AddressLine1 NVARCHAR(100),
    City NVARCHAR(50),
    State NVARCHAR(50),
    ZipCode NVARCHAR(10)
);

-- Courses available
CREATE TABLE Courses (
    CourseID INT IDENTITY(1,1) PRIMARY KEY,
    CourseName NVARCHAR(100),
    Credits INT
);

-- Student-Course mapping (enrollment)
CREATE TABLE StudentCourses (
    StudentCourseID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT FOREIGN KEY REFERENCES Students(StudentID),
    CourseID INT FOREIGN KEY REFERENCES Courses(CourseID),
    EnrollmentDate DATETIME DEFAULT GETDATE()
);

-- Payments for enrollment
CREATE TABLE Payments (
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT FOREIGN KEY REFERENCES Students(StudentID),
    Amount DECIMAL(10,2),
    PaymentDate DATETIME DEFAULT GETDATE(),
    PaymentMode NVARCHAR(20) -- e.g. Cash, Card, UPI
);



INSERT INTO Courses (CourseName, Credits) VALUES
('Computer Science', 4),
('Mechanical Engineering', 3),
('Electrical Engineering', 3),
('Civil Engineering', 3),
('Business Administration', 2),
('Mathematics', 4);

INSERT INTO Students (FirstName, LastName, DOB, Email) VALUES
('John', 'Doe', '2002-05-15', 'john.doe@example.com'),
('Emma', 'Smith', '2003-08-21', 'emma.smith@example.com'),
('Michael', 'Brown', '2001-12-10', 'michael.brown@example.com'),
('Sophia', 'Taylor', '2002-03-30', 'sophia.taylor@example.com'),
('Liam', 'Wilson', '2004-01-05', 'liam.wilson@example.com');

INSERT INTO StudentAddresses (StudentID, AddressLine1, City, State, ZipCode) VALUES
(1, '123 Main Street', 'New York', 'NY', '10001'),
(2, '45 Park Avenue', 'Los Angeles', 'CA', '90001'),
(3, '67 Lake View Road', 'Chicago', 'IL', '60007'),
(4, '89 Hilltop Lane', 'Houston', 'TX', '77001'),
(5, '12 River Drive', 'Miami', 'FL', '33101');


INSERT INTO StudentCourses (StudentID, CourseID) VALUES
(1, 1),  -- John -> Computer Science
(1, 6),  -- John -> Mathematics
(2, 2),  -- Emma -> Mechanical Engineering
(3, 3),  -- Michael -> Electrical Engineering
(4, 4),  -- Sophia -> Civil Engineering
(5, 5);  -- Liam -> Business Administration


INSERT INTO Payments (StudentID, Amount, PaymentMode) VALUES
(1, 1500.00, 'Card'),
(2, 1200.00, 'Cash'),
(3, 1800.00, 'UPI'),
(4, 1100.00, 'Card'),
(5, 1000.00, 'Cash');


-- A custom type to hold all admission info in one row
CREATE TYPE StudentAdmissionType AS TABLE
(
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    DOB DATE,
    Email NVARCHAR(100),
    AddressLine1 NVARCHAR(100),
    City NVARCHAR(50),
    State NVARCHAR(50),
    ZipCode NVARCHAR(10),
    CourseID INT,
    Amount DECIMAL(10,2),
    PaymentMode NVARCHAR(20)
);
go


CREATE or alter PROCEDURE InsertStudentAdmissions1
    @Admissions StudentAdmissionType READONLY
AS
BEGIN
    SET NOCOUNT ON;

    -- Insert Students first
    INSERT INTO Students (FirstName, LastName, DOB, Email)
    SELECT DISTINCT FirstName, LastName, DOB, Email
    FROM @Admissions;

    -- Insert Addresses
    INSERT INTO StudentAddresses (StudentID, AddressLine1, City, State, ZipCode)
    SELECT s.StudentID, a.AddressLine1, a.City, a.State, a.ZipCode
    FROM @Admissions a
    INNER JOIN Students s
        ON s.Email = a.Email;  -- Email used as natural key to map student

    -- Insert StudentCourses
    INSERT INTO StudentCourses (StudentID, CourseID)
    SELECT s.StudentID, a.CourseID
    FROM @Admissions a
    INNER JOIN Students s
        ON s.Email = a.Email;

    -- Insert Payments
    INSERT INTO Payments (StudentID, Amount, PaymentMode)
    SELECT s.StudentID, a.Amount, a.PaymentMode
    FROM @Admissions a
    INNER JOIN Students s
        ON s.Email = a.Email;

END;
GO

select * from Students;
select * from StudentCourses;
select * from Payments;
select * from Students;
 

