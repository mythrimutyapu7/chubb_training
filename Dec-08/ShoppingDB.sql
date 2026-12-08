use ShoppingDB;
GO

create table Customers(
    CustomerID int PRIMARY KEY IDENTITY(1,1),
    CustomerName VARCHAR(100) not null,
    Email VARCHAR(100) not null unique,
    City VARCHAR(100) NOT NULL
);
GO

create table Orders(
    OrderID int PRIMARY KEY IDENTITY(101,1),
    CustomerID int not null,
    OrderDate DATE,
    Amount DECIMAL(10,2),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);
GO

INSERT INTO Customers (CustomerName, Email, City)
VALUES
    ('Kiran', 'kiran@example.com', 'Hyderabad'),
    ('Meera', 'meera@example.com', 'Mumbai'),
    ('David', 'david@example.com', 'Bangalore'),
    ('Farhan', 'farhan@example.com', 'Delhi'),
    ('Kavya', 'kavya@example.com', 'Chennai');
GO

INSERT INTO Orders (CustomerID, OrderDate, Amount)
VALUES
    (1, '2026-12-01', 15000),
    (2, '2026-12-02', 8500),
    (1, '2026-12-03', 22000),
    (3, '2026-12-04', 4500),
    (4, '2026-12-05', 12000),
    (2, '2026-12-06', 7500);
GO

select * from Customers;
SELECT * from Orders;

update Customers set City='Hyderabad' where CustomerID=2;
select * from Customers;
