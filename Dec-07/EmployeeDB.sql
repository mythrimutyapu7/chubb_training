


CREATE DATABASE EmployeeDB;
GO


USE EmployeeDB;
GO


CREATE TABLE Employees (
    EmployeeID INT PRIMARY KEY IDENTITY(1,1),
    EmployeeName VARCHAR(100) NOT NULL,
    Department VARCHAR(100),
    Salary DECIMAL(20,2),
    City VARCHAR(50),
    JoiningDate DATE
);
GO


INSERT INTO Employees (EmployeeName, Department, Salary, City, JoiningDate)
VALUES
    ('Mythri', 'IT', 65000, 'Hyderabad', '2024-12-10'),
    ('Priya Reddy', 'HR', 45000, 'Bangalore', '2023-06-10'),
    ('Arjun Kumar', 'IT', 85000, 'Hyderabad', '2022-03-12'),
    ('Sneha Patel', 'Finance', 55000, 'Mumbai', '2024-02-20'),
    ('Vikram Singh', 'Sales', 40000, 'Delhi', '2025-01-10'),
    ('Neha Gupta', 'IT', 75000, 'Bangalore', '2023-07-15'),
    ('Amit Verma', 'Finance', 60000, 'Mumbai', '2022-11-25'),
    ('Sara Ahmed', 'HR', 48000, 'Hyderabad', '2024-08-12'),
    ('Rohit Das', 'Sales', 52000, 'Delhi', '2023-09-18'),
    ('Anjali Rao', 'IT', 95000, 'Hyderabad', '2021-05-22');
GO


SELECT * FROM Employees;
GO


UPDATE Employees SET Salary = 70000 WHERE EmployeeID = 1;
GO


SELECT * FROM Employees;
GO


UPDATE Employees SET Salary = 90000, City = 'Bangalore' WHERE EmployeeID = 2;
GO


UPDATE Employees SET Salary = Salary * 1.1 WHERE Department = 'IT';
GO


DELETE FROM Employees WHERE City = 'Delhi';
GO


SELECT * FROM Employees WHERE Department = 'Finance';
GO


SELECT * FROM Employees WHERE Salary > 50000;
GO


SELECT * FROM Employees WHERE City = 'Bangalore' AND Department = 'IT';
GO


