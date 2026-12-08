use CompanyDB;
GO

create table Departments(
    DepartmentID INT PRIMARY KEY IDENTITY(1,1),
    DepartmentName VARCHAR(100) not null unique,
    Manager VARCHAR(50)
);
GO

CREATE table Employees(
    EmployeeID int PRIMARY KEY IDENTITY(1,1),
    EmployeeName varchar(100) not null,
    Salary DECIMAL(10,2),
    DepartmentID int not null,
    FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
);
GO

Create table Skills(
    SkillID int PRIMARY KEY IDENTITY(1,1),
    SkillName VARCHAR(100) not null UNIQUE
);
GO

CREATE TABLE EmployeeSkills (
    EmployeeID INT,
    SkillID INT,

    PRIMARY KEY (EmployeeID, SkillID),

    FOREIGN KEY (EmployeeID)
        REFERENCES Employees(EmployeeID),

    FOREIGN KEY (SkillID)
        REFERENCES Skills(SkillID)
);
GO

INSERT INTO Departments (DepartmentName, Manager)
VALUES
('IT', 'Suresh'),
('HR', 'Ramesh'),
('Finance', 'Rajesh'),
('Sales', 'Mahesh');

INSERT INTO Employees
(EmployeeName, Salary, DepartmentID)
VALUES
('Rahul', 65000, 1),
('Priya', 45000, 2),
('Arjun', 85000, 1),
('Sneha', 55000, 3),
('Neha', 75000, 1),
('Vikram', 40000, 4),
('Amit', 60000, 3),
('Sara', 48000, 2);

INSERT INTO Skills (SkillName)
VALUES
('C#'),
('SQL'),
('Java'),
('Python'),
('Excel'),
('Accounting'),
('Recruitment');

INSERT INTO EmployeeSkills
(EmployeeID, SkillID)
VALUES
(1, 1),
(1, 2),
(2, 5),
(2, 7),
(3, 3),
(3, 2),
(4, 5),
(4, 6),
(5, 4),
(5, 2);
GO

select * from Employees;
select * from Departments;
select * from Skills;
select * from EmployeeSkills;
GO




