-- =====================================================================
-- GadgetStock database setup script (Microsoft SQL Server)
--
-- WARNING: running this script deletes the old tables of GadgetStockDB
-- and creates everything again with fresh dummy data.
--
-- How to run: open in SSMS, press F5 (Execute).
-- =====================================================================

USE master;
GO

IF DB_ID('GadgetStockDB') IS NULL
BEGIN
    CREATE DATABASE GadgetStockDB;
END
GO

USE GadgetStockDB;
GO

-- ---------------------------------------------------------------------
-- Remove old tables (this order is needed because of foreign keys)
-- ---------------------------------------------------------------------
DROP TABLE IF EXISTS StockLog;
DROP TABLE IF EXISTS Products;
DROP TABLE IF EXISTS Suppliers;
DROP TABLE IF EXISTS Categories;
DROP TABLE IF EXISTS Users;
DROP TABLE IF EXISTS Staff;
GO

-- ---------------------------------------------------------------------
-- Create tables
-- ---------------------------------------------------------------------
CREATE TABLE Users
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Email VARCHAR(100) NOT NULL,
    Phone VARCHAR(11) NOT NULL,
    Password VARCHAR(50) NOT NULL,
    DOB DATE NOT NULL,
    Gender VARCHAR(10) NOT NULL,
    Address VARCHAR(200) NOT NULL,
    Role VARCHAR(20) NOT NULL
        CHECK (Role IN ('Admin', 'Store Manager', 'Stock Keeper', 'Salesperson', 'Customer')),
    ExtraInfo VARCHAR(50)    -- Store Manager = Branch, Stock Keeper = Shift, Salesperson = Counter
);

CREATE TABLE Categories
(
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Suppliers
(
    SupplierId INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Phone VARCHAR(20)
);

CREATE TABLE Products
(
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Brand VARCHAR(50),
    Price DECIMAL(10,2) NOT NULL DEFAULT 0,
    Quantity INT NOT NULL DEFAULT 0,
    CategoryId INT NOT NULL REFERENCES Categories(CategoryId),
    SupplierId INT NOT NULL REFERENCES Suppliers(SupplierId)
);

CREATE TABLE StockLog
(
    LogId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL REFERENCES Products(ProductId),
    Type VARCHAR(3) NOT NULL CHECK (Type IN ('IN', 'OUT')),
    Quantity INT NOT NULL CHECK (Quantity > 0),
    LogDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ---------------------------------------------------------------------
-- Dummy data: Users (one user for every role)
-- Login: admin / admin123, manager / manager123, keeper / keeper123,
--        sales / sales123, customer / customer123
-- ---------------------------------------------------------------------
INSERT INTO Users (FullName, Username, Email, Phone, Password, DOB, Gender, Address, Role, ExtraInfo) VALUES
('System Admin',  'admin',    'admin@gadgetstock.com',    '01700000001', 'admin123',    '2000-01-01', 'Male',   'Dhaka',          'Admin',         NULL),
('Rahim Uddin',   'manager',  'manager@gadgetstock.com',  '01700000002', 'manager123',  '1995-05-10', 'Male',   'Mirpur, Dhaka',  'Store Manager', 'Mirpur Branch'),
('Karim Hossain', 'keeper',   'keeper@gadgetstock.com',   '01700000003', 'keeper123',   '1998-03-15', 'Male',   'Uttara, Dhaka',  'Stock Keeper',  'Day'),
('Salma Akter',   'sales',    'sales@gadgetstock.com',    '01700000004', 'sales123',    '1999-08-20', 'Female', 'Gulshan, Dhaka', 'Salesperson',   'Counter 1'),
('Nusrat Jahan',  'customer', 'customer@gadgetstock.com', '01700000005', 'customer123', '2001-11-02', 'Female', 'Savar, Dhaka',   'Customer',      NULL);
GO

-- ---------------------------------------------------------------------
-- Dummy data: Categories
-- ---------------------------------------------------------------------
INSERT INTO Categories (Name) VALUES
('Mobile'),
('Headphone'),
('Charger'),
('Power Bank'),
('Smart Watch');
GO

-- ---------------------------------------------------------------------
-- Dummy data: Suppliers
-- ---------------------------------------------------------------------
INSERT INTO Suppliers (Name, Phone) VALUES
('Dhaka Gadget Hub',      '01711000001'),
('Mirpur Mobile Traders', '01811000002'),
('Elephant Road Imports', '01911000003'),
('Gulshan Tech Supply',   '01611000004');
GO

-- ---------------------------------------------------------------------
-- Dummy data: Products (13 gadgets, every category used)
-- Quantity here is the current stock; it matches the StockLog below
-- ---------------------------------------------------------------------
INSERT INTO Products (Name, Brand, Price, Quantity, CategoryId, SupplierId)
SELECT v.Name, v.Brand, v.Price, v.Qty,
       (SELECT CategoryId FROM Categories WHERE Name = v.Cat),
       (SELECT SupplierId FROM Suppliers WHERE Name = v.Sup)
FROM (VALUES
    ('Redmi Note 13',               'Xiaomi',  21500, 15, 'Mobile',      'Mirpur Mobile Traders'),
    ('Samsung Galaxy A15',          'Samsung', 24500, 10, 'Mobile',      'Mirpur Mobile Traders'),
    ('Realme C55',                  'Realme',  18000,  8, 'Mobile',      'Mirpur Mobile Traders'),
    ('Redmi Buds 4',                'Xiaomi',   2500, 25, 'Headphone',   'Dhaka Gadget Hub'),
    ('JBL Tune 510BT',              'JBL',      4200, 12, 'Headphone',   'Dhaka Gadget Hub'),
    ('Soundcore R50i',              'Anker',    2200, 18, 'Headphone',   'Dhaka Gadget Hub'),
    ('Anker 20W Charger',           'Anker',    1200, 30, 'Charger',     'Elephant Road Imports'),
    ('Baseus 65W GaN Charger',      'Baseus',   3200, 14, 'Charger',     'Elephant Road Imports'),
    ('Samsung 25W Adapter',         'Samsung',  1500, 20, 'Charger',     'Elephant Road Imports'),
    ('Xiaomi Power Bank 20000mAh',  'Xiaomi',   3300,  9, 'Power Bank',  'Elephant Road Imports'),
    ('Anker PowerCore 10000',       'Anker',    3600, 11, 'Power Bank',  'Elephant Road Imports'),
    ('Amazfit Bip 5',               'Amazfit',  7500,  6, 'Smart Watch', 'Gulshan Tech Supply'),
    ('Xiaomi Smart Band 8',         'Xiaomi',   4500, 13, 'Smart Watch', 'Gulshan Tech Supply')
) AS v (Name, Brand, Price, Qty, Cat, Sup);
GO

-- ---------------------------------------------------------------------
-- Dummy data: StockLog (20 entries: first stock in, then some sales)
-- ---------------------------------------------------------------------
INSERT INTO StockLog (ProductId, Type, Quantity, LogDate)
SELECT (SELECT ProductId FROM Products WHERE Name = v.PName),
       v.Type, v.Qty, DATEADD(DAY, -v.DaysAgo, GETDATE())
FROM (VALUES
    ('Redmi Note 13',              'IN',  18, 30),
    ('Samsung Galaxy A15',         'IN',  12, 30),
    ('Realme C55',                 'IN',   8, 30),
    ('Redmi Buds 4',               'IN',  30, 28),
    ('JBL Tune 510BT',             'IN',  12, 28),
    ('Soundcore R50i',             'IN',  20, 28),
    ('Anker 20W Charger',          'IN',  30, 25),
    ('Baseus 65W GaN Charger',     'IN',  15, 25),
    ('Samsung 25W Adapter',        'IN',  20, 25),
    ('Xiaomi Power Bank 20000mAh', 'IN',  12, 22),
    ('Anker PowerCore 10000',      'IN',  11, 22),
    ('Amazfit Bip 5',              'IN',   6, 20),
    ('Xiaomi Smart Band 8',        'IN',  15, 20),
    ('Redmi Note 13',              'OUT',  3, 12),
    ('Samsung Galaxy A15',         'OUT',  2, 10),
    ('Redmi Buds 4',               'OUT',  5,  9),
    ('Soundcore R50i',             'OUT',  2,  7),
    ('Baseus 65W GaN Charger',     'OUT',  1,  6),
    ('Xiaomi Power Bank 20000mAh', 'OUT',  3,  4),
    ('Xiaomi Smart Band 8',        'OUT',  2,  2)
) AS v (PName, Type, Qty, DaysAgo);
GO

-- ---------------------------------------------------------------------
-- Check: expected totals are Users 5, Categories 5, Suppliers 4,
-- Products 13, StockLog 20
-- ---------------------------------------------------------------------
SELECT 'Users' AS TableName, COUNT(*) AS Total FROM Users
UNION ALL SELECT 'Categories', COUNT(*) FROM Categories
UNION ALL SELECT 'Suppliers', COUNT(*) FROM Suppliers
UNION ALL SELECT 'Products', COUNT(*) FROM Products
UNION ALL SELECT 'StockLog', COUNT(*) FROM StockLog;
GO

-- Check: Stock and FromHistory must be equal for every product
SELECT p.Name,
       p.Quantity AS Stock,
       ISNULL(SUM(CASE WHEN l.Type = 'IN' THEN l.Quantity ELSE -l.Quantity END), 0) AS FromHistory
FROM Products p
LEFT JOIN StockLog l ON p.ProductId = l.ProductId
GROUP BY p.Name, p.Quantity
ORDER BY p.Name;
GO
