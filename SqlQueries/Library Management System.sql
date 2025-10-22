-- Members Table
CREATE TABLE Members (
    MemberID INT PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE,
    Phone NVARCHAR(15),
    JoinDate DATE NOT NULL
);

INSERT INTO Members (MemberID, FullName, Email, Phone, JoinDate) VALUES
(1, 'Alice Johnson', 'alice.johnson@example.com', '9876543210', '2023-01-10'),
(2, 'Bob Smith', 'bob.smith@example.com', '9876543211', '2023-02-15'),
(3, 'Charlie Brown', 'charlie.brown@example.com', '9876543212', '2023-03-01'),
(4, 'Diana Evans', 'diana.evans@example.com', '9876543213', '2023-03-20');
go

--Authors Table
CREATE TABLE Authors (
    AuthorID INT PRIMARY KEY,
    AuthorName NVARCHAR(100) NOT NULL
);

INSERT INTO Authors (AuthorID, AuthorName) VALUES
(1, 'J.K. Rowling'),
(2, 'George R.R. Martin'),
(3, 'Harper Lee'),
(4, 'Dan Brown');
go

--Books table
CREATE TABLE Books (
    BookID INT PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    AuthorID INT FOREIGN KEY REFERENCES Authors(AuthorID),
    Genre NVARCHAR(50),
    PublishedYear INT,
    CopiesAvailable INT NOT NULL
);

INSERT INTO Books (BookID, Title, AuthorID, Genre, PublishedYear, CopiesAvailable) VALUES
(101, 'Harry Potter and the Philosopher''s Stone', 1, 'Fantasy', 1997, 5),
(102, 'Harry Potter and the Chamber of Secrets', 1, 'Fantasy', 1998, 3),
(103, 'A Game of Thrones', 2, 'Fantasy', 1996, 4),
(104, 'To Kill a Mockingbird', 3, 'Classic', 1960, 2),
(105, 'The Da Vinci Code', 4, 'Thriller', 2003, 6);
go

--Borrow record table
CREATE TABLE BorrowRecords (
    BorrowID INT PRIMARY KEY,
    MemberID INT FOREIGN KEY REFERENCES Members(MemberID),
    BookID INT FOREIGN KEY REFERENCES Books(BookID),
    BorrowDate DATE NOT NULL,
    DueDate DATE NOT NULL,
    ReturnDate DATE NULL
);

INSERT INTO BorrowRecords (BorrowID, MemberID, BookID, BorrowDate, DueDate, ReturnDate) VALUES
(1001, 1, 101, '2023-04-01', '2023-04-15', '2023-04-12'),
(1002, 2, 103, '2023-04-05', '2023-04-20', NULL),
(1003, 3, 105, '2023-04-07', '2023-04-21', '2023-04-18'),
(1004, 1, 104, '2023-04-10', '2023-04-25', NULL);
go

--Fine amount table
CREATE TABLE Fines (
    FineID INT PRIMARY KEY,
    BorrowID INT FOREIGN KEY REFERENCES BorrowRecords(BorrowID),
    FineAmount DECIMAL(8,2),
    Paid BIT DEFAULT 0
);

INSERT INTO Fines (FineID, BorrowID, FineAmount, Paid) VALUES
(1, 1002, 50.00, 0),
(2, 1004, 20.00, 1);
go



select * from Books;