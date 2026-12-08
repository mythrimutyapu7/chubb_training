Use JoinsDB;
GO
CREATE TABLE Employees (
    EmployeeID INT PRIMARY KEY,
    EmployeeName VARCHAR(100),
    DepartmentID INT,
    Salary DECIMAL(10,2)
);

CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY,
    DepartmentName VARCHAR(100)
);

INSERT INTO Employees VALUES
(1, 'Rahul', 101, 60000),
(2, 'Priya', 102, 55000),
(3, 'Arjun', 101, 75000),
(4, 'Sneha', 103, 45000),
(5, 'David', NULL, 50000),
(6, 'Kiran', 999, 65000);

INSERT INTO Departments VALUES
(101, 'IT'),
(102, 'HR'),
(103, 'Finance'),
(104, 'Marketing'),
(105, 'Sales');
GO

select e.EmployeeName,d.DepartmentName from Employees e left join 
Departments d on e.DepartmentID=d.DepartmentID;
GO

select e.EmployeeName,d.DepartmentName from Employees e full outer join 
Departments d on e.DepartmentID=d.DepartmentID;

with EmployeeDetails as (
    select e.EmployeeName, e.Salary, d.DepartmentName
    from Employees e join Departments d on 
    e.DepartmentID=d.DepartmentID
)
select * from EmployeeDetails where DepartmentName='IT';

create PROCEDURE GetAllEmployees
AS
BEGIN
select * from Employees;
END;

exec GetAllEmployees;
GO

create PROCEDURE GetEmployeesByDepartment
@DepartmentID int 
AS
BEGIN 
select * from Employees where DepartmentID=@DepartmentID;
END
GO

exec GetEmployeesByDepartment 101;
go

create PROCEDURE GetEmployeesBySalary
@MinSalary DECIMAL(10,2),
@MaxSalary DECIMAL(10,2)
AS
BEGIN
select * from Employees where Salary between 
@MinSalary and @MaxSalary;
END;
GO

exec GetEmployeesBySalary 45000,75000;
go

CREATE PROCEDURE GetHighSalaryEmployees
@MinSalary DECIMAL(10,2)=50000
AS
BEGIN
select * from Employees where Salary>@MinSalary;
END;
GO

exec GetHighSalaryEmployees;
exec GetHighSalaryEmployees 70000;
GO

create PROCEDURE AddEmployees
@EmployeeID INT,
@EmployeeName VARCHAR(100),
@Salary DECIMAL(10,2),
@DepartmentID INT
AS
BEGIN
insert into Employees(EmployeeID,EmployeeName,Salary,DepartmentID)
VALUES (@EmployeeID,@EmployeeName,@Salary,@DepartmentID);
end;
GO

exec AddEmployees 7,'Mythri', 90000, 2;
GO

create PROCEDURE FindEmployee
@EmployeeID int 
AS
BEGIN
IF EXISTS(
    select 1 from Employees where EmployeeID=@EmployeeID
)
BEGIN
select * from Employees where EmployeeID=@EmployeeID;
END
ELSE
BEGIN
PRINT 'Employee Not found';
END
end;

exec FindEmployee 7;
exec FindEmployee 999;
