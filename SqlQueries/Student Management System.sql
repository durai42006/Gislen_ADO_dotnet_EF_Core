CREATE TABLE Students
(
    StudentID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50) NOT NULL,
    DateOfBirth DATE,
    Email NVARCHAR(50)
);


CREATE TABLE Addresses
(
    AddressID INT PRIMARY KEY IDENTITY(1,1),
    StudentID INT UNIQUE,  -- 1-to-1 relationship
    Street NVARCHAR(100),
    City NVARCHAR(50),
    ZipCode NVARCHAR(10),
    FOREIGN KEY (StudentID) REFERENCES Students(StudentID)
);


CREATE TABLE Courses
(
    CourseID INT PRIMARY KEY IDENTITY(1,1),
    CourseName NVARCHAR(50) NOT NULL,
    Credits INT
);


CREATE TABLE StudentCourses
(
    StudentID INT,
    CourseID INT,
    EnrollmentDate DATE,
    PRIMARY KEY (StudentID, CourseID),
    FOREIGN KEY (StudentID) REFERENCES Students(StudentID),
    FOREIGN KEY (CourseID) REFERENCES Courses(CourseID)
);


INSERT INTO Students (Name, DateOfBirth, Email) VALUES
('Alice', '2000-05-12', 'alice@example.com'),
('Bob', '1999-11-23', 'bob@example.com'),
('Charlie', '2001-01-15', 'charlie@example.com');


INSERT INTO Addresses (StudentID, Street, City, ZipCode) VALUES
(1, '123 Main St', 'New York', '10001'),
(2, '456 Maple Ave', 'Los Angeles', '90001'),
(3, '789 Oak Blvd', 'Chicago', '60007');


INSERT INTO Courses (CourseName, Credits) VALUES
('Mathematics', 4),
('Physics', 3),
('Chemistry', 3),
('Biology', 2),
('Computer Science', 4);


INSERT INTO StudentCourses (StudentID, CourseID, EnrollmentDate) VALUES
(1, 1, '2025-01-10'),  -- Alice -> Mathematics
(1, 5, '2025-01-12'),  -- Alice -> Computer Science
(2, 2, '2025-01-11'),  -- Bob -> Physics
(2, 3, '2025-01-13'),  -- Bob -> Chemistry
(3, 1, '2025-01-12'),  -- Charlie -> Mathematics
(3, 4, '2025-01-14');  -- Charlie -> Biology


