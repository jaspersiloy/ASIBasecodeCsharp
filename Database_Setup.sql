-- =============================================
-- ASI Basecode Database Setup Script
-- Description: Creates database and all required tables
-- =============================================

USE master;
GO

-- Create Database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AsiBasecodeDB')
BEGIN
    CREATE DATABASE AsiBasecodeDB;
    PRINT '✓ Database AsiBasecodeDB created successfully';
END
ELSE
BEGIN
    PRINT '✓ Database AsiBasecodeDB already exists';
END
GO

USE AsiBasecodeDB;
GO

-- =============================================
-- Create Users Table (if not exists)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId VARCHAR(50) NOT NULL UNIQUE,
        Name VARCHAR(50) NOT NULL,
        Password VARCHAR(50) NOT NULL,
        CreatedBy VARCHAR(50) NOT NULL,
        CreatedTime DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedBy VARCHAR(50) NOT NULL,
        UpdatedTime DATETIME NOT NULL DEFAULT GETDATE()
    );
    PRINT '✓ Users table created successfully';

    -- Insert default admin user (password is encrypted, but plain text is "admin123")
    INSERT INTO Users (UserId, Name, Password, CreatedBy, CreatedTime, UpdatedBy, UpdatedTime)
    VALUES ('admin', 'Administrator', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'System', GETDATE(), 'System', GETDATE());
    PRINT '✓ Default admin user created (UserId: admin, Password: admin123)';
END
ELSE
BEGIN
    PRINT '✓ Users table already exists';
END
GO

-- =============================================
-- Create Products Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
BEGIN
    CREATE TABLE Products (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ProductCode VARCHAR(50) NOT NULL,
        ProductName VARCHAR(100) NOT NULL,
        Description VARCHAR(500) NULL,
        Price DECIMAL(18,2) NOT NULL,
        StockQuantity INT NOT NULL DEFAULT 0,
        Category VARCHAR(50) NULL,
        CreatedBy VARCHAR(50) NOT NULL,
        CreatedTime DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedBy VARCHAR(50) NOT NULL,
        UpdatedTime DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_Products_ProductCode UNIQUE (ProductCode)
    );
    PRINT '✓ Products table created successfully';
END
ELSE
BEGIN
    PRINT '✓ Products table already exists';
END
GO

-- =============================================
-- Insert Sample Products Data
-- =============================================
IF NOT EXISTS (SELECT * FROM Products)
BEGIN
    INSERT INTO Products (ProductCode, ProductName, Description, Price, StockQuantity, Category, CreatedBy, CreatedTime, UpdatedBy, UpdatedTime)
    VALUES
        ('LAPTOP001', 'Dell XPS 15', 'High-performance laptop with Intel i7, 16GB RAM, 512GB SSD', 1299.99, 25, 'Electronics', 'System', GETDATE(), 'System', GETDATE()),
        ('LAPTOP002', 'MacBook Pro 14"', 'Apple M2 Pro chip, 16GB RAM, 512GB SSD', 1999.99, 15, 'Electronics', 'System', GETDATE(), 'System', GETDATE()),
        ('MOUSE001', 'Logitech MX Master 3', 'Wireless ergonomic mouse with precision scrolling', 99.99, 150, 'Accessories', 'System', GETDATE(), 'System', GETDATE()),
        ('MOUSE002', 'Razer DeathAdder V2', 'Gaming mouse with 20K DPI optical sensor', 69.99, 200, 'Accessories', 'System', GETDATE(), 'System', GETDATE()),
        ('KEYBOARD001', 'Keychron K2', 'Mechanical gaming keyboard with RGB backlight', 89.99, 75, 'Accessories', 'System', GETDATE(), 'System', GETDATE()),
        ('KEYBOARD002', 'Logitech K380', 'Compact wireless keyboard for multiple devices', 39.99, 120, 'Accessories', 'System', GETDATE(), 'System', GETDATE()),
        ('MONITOR001', 'LG 27" 4K UHD', '27-inch 4K IPS display with HDR support', 449.99, 40, 'Electronics', 'System', GETDATE(), 'System', GETDATE()),
        ('MONITOR002', 'Samsung Odyssey G7', '32-inch curved gaming monitor, 240Hz', 699.99, 20, 'Electronics', 'System', GETDATE(), 'System', GETDATE()),
        ('CHAIR001', 'Herman Miller Aeron', 'Ergonomic office chair with lumbar support', 1395.00, 12, 'Furniture', 'System', GETDATE(), 'System', GETDATE()),
        ('CHAIR002', 'Secretlab TITAN Evo', 'Premium gaming chair with adjustable armrests', 549.00, 30, 'Furniture', 'System', GETDATE(), 'System', GETDATE()),
        ('DESK001', 'FlexiSpot Standing Desk', 'Electric height-adjustable standing desk 60x30"', 499.99, 18, 'Furniture', 'System', GETDATE(), 'System', GETDATE()),
        ('HEADSET001', 'Sony WH-1000XM5', 'Wireless noise-cancelling headphones', 399.99, 85, 'Audio', 'System', GETDATE(), 'System', GETDATE()),
        ('WEBCAM001', 'Logitech C920', 'HD Pro webcam with auto-focus', 79.99, 95, 'Electronics', 'System', GETDATE(), 'System', GETDATE()),
        ('TABLET001', 'iPad Pro 12.9"', 'Apple M2 chip, 128GB storage, WiFi', 1099.00, 22, 'Electronics', 'System', GETDATE(), 'System', GETDATE()),
        ('SPEAKER001', 'Bose Companion 2', 'Desktop computer speakers', 99.00, 60, 'Audio', 'System', GETDATE(), 'System', GETDATE());

    PRINT '✓ Sample products data inserted successfully (15 products)';
END
ELSE
BEGIN
    PRINT '✓ Products table already contains data';
END
GO

-- =============================================
-- Verify Tables and Data
-- =============================================
PRINT '';
PRINT '========================================';
PRINT 'Database Setup Summary';
PRINT '========================================';
PRINT 'Database: AsiBasecodeDB';
SELECT 'Users Table' as [Table], COUNT(*) as [Row Count] FROM Users
UNION ALL
SELECT 'Products Table', COUNT(*) FROM Products;
PRINT '========================================';
PRINT '';
PRINT '✓ Setup completed successfully!';
PRINT '';
PRINT 'Login Credentials:';
PRINT '  UserId: admin';
PRINT '  Password: admin123';
PRINT '';
GO
