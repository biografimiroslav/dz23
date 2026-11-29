USE master;
GO

IF DB_ID('SalesDb') IS NOT NULL
BEGIN
    ALTER DATABASE SalesDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SalesDb;
END
GO

CREATE DATABASE SalesDb;
GO

USE SalesDb;
GO

CREATE TABLE Customers (
    Id int IDENTITY(1,1) NOT NULL,
    Name nvarchar(100) NOT NULL,
    Surname nvarchar(100) NOT NULL,

    CONSTRAINT PK_Customers PRIMARY KEY (Id),
    CONSTRAINT CK_Customers_Name_NotEmpty CHECK (Name <> ''),
    CONSTRAINT CK_Customers_Surname_NotEmpty CHECK (Surname <> '')
);
GO

CREATE TABLE Sellers (
    Id int IDENTITY(1,1) NOT NULL,
    Name nvarchar(100) NOT NULL,
    Surname nvarchar(100) NOT NULL,

    CONSTRAINT PK_Sellers PRIMARY KEY (Id),
    CONSTRAINT CK_Sellers_Name_NotEmpty CHECK (Name <> ''),
    CONSTRAINT CK_Sellers_Surname_NotEmpty CHECK (Surname <> '')
);
GO

CREATE TABLE Sales (
    Id int IDENTITY(1,1) NOT NULL,
    CustomerId int NOT NULL,
    SellerId int NOT NULL,
    Amount money NOT NULL,
    SaleDate date NOT NULL,

    CONSTRAINT PK_Sales PRIMARY KEY (Id),
    CONSTRAINT CK_Sales_Amount CHECK (Amount > 0),
    CONSTRAINT FK_Sales_CustomerId FOREIGN KEY (CustomerId) REFERENCES Customers (Id) ON DELETE CASCADE,
    CONSTRAINT FK_Sales_SellerId FOREIGN KEY (SellerId) REFERENCES Sellers (Id) ON DELETE CASCADE
);
GO

INSERT INTO Customers (Name, Surname) VALUES 
(N'Олександр', N'Петренко'),
(N'Марія', N'Ковальчук'),
(N'Іван', N'Мельник'),
(N'Ольга', N'Шевченко');
GO

INSERT INTO Sellers (Name, Surname) VALUES 
(N'Дмитро', N'Бондар'),
(N'Анна', N'Лисенко'),
(N'Максим', N'Ткаченко');
GO

INSERT INTO Sales (CustomerId, SellerId, Amount, SaleDate) VALUES 
(1, 1, 1500.00, '2026-11-01'),
(2, 1, 2300.50, '2026-11-05'),
(3, 2, 750.00, '2026-11-10'),
(1, 3, 3100.00, '2026-11-15'),
(4, 2, 1200.00, '2026-11-20'),
(2, 3, 4500.00, '2026-11-25');
GO
