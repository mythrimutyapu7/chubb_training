use BankingDB;

create table Accounts(
    AccountID int PRIMARY KEY,
    AccountHolder VARCHAR(100),
    Balance DECIMAL(10,2)
);
GO

INSERT INTO Accounts VALUES
(101, 'Rahul', 50000),
(102, 'Priya', 30000),
(103, 'Arjun', 75000);

SELECT * FROM Accounts;

BEGIN TRANSACTION;
UPDATE Accounts
SET Balance=Balance-1000
WHERE AccountID=101;

UPDATE Accounts
set Balance=Balance+1000
where AccountID=102;

COMMIT TRANSACTION;
SELECT * from Accounts;
