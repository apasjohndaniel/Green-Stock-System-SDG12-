-- =========================================
-- CREATE DATABASE
-- =========================================
CREATE DATABASE GreenStockDB;
GO

USE GreenStockDB;
GO

-- =========================================
-- USERS TABLE
-- =========================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
BEGIN
    CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),

    Username VARCHAR(50) NOT NULL,

    Password VARCHAR(50) NOT NULL,

    UserRole VARCHAR(20) NOT NULL
    )
END
GO

-- =========================================
-- PRODUCTS TABLE
-- =========================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' AND xtype='U')
BEGIN
    CREATE TABLE Products (
    ProductID INT PRIMARY KEY IDENTITY(1,1),

    ProductName VARCHAR(100) NOT NULL,

    Category VARCHAR(50) NOT NULL,

    Quantity INT NOT NULL,

    Price DECIMAL(10,2) NOT NULL,

    ExpirationDate DATE NOT NULL
    )
END
GO
-- =========================================
-- INSERT ADMIN ACCOUNT
-- =========================================

INSERT INTO Users
VALUES ('admin', '1234', 'Admin');

-- =========================================
-- INSERT SAMPLE PRODUCTS
-- =========================================

INSERT INTO Products
(ProductName, Category, Quantity, Price, ExpirationDate)

VALUES
('Rice', 'Food', 100, 50.00, '2026-12-31'),

('Milk', 'Dairy', 20, 80.00, '2026-10-10'),

('Bread', 'Bakery', 15, 45.00, '2026-06-01');

-- =========================================
-- VIEW USERS
-- =========================================

SELECT * FROM Users;

-- =========================================
-- VIEW PRODUCTS
-- =========================================

SELECT * FROM Products;

-- =========================================
-- UPDATE PRODUCT
-- =========================================

UPDATE Products
SET
    ProductName = 'Organic Rice',
    Category = 'Food',
    Quantity = 120,
    Price = 60.00,
    ExpirationDate = '2026-12-31'
WHERE ProductID = 1;

-- =========================================
-- DELETE PRODUCT
-- =========================================

DELETE FROM Products
WHERE ProductID = 3;

-- =========================================
-- SEARCH PRODUCT
-- =========================================

SELECT *
FROM Products
WHERE ProductName LIKE '%Rice%';

-- =========================================
-- LOW STOCK PRODUCTS
-- =========================================

SELECT *
FROM Products
WHERE Quantity < 10;

Drop database GreenStockDB;
