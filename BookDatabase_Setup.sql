-- =============================================
-- ASI Basecode Book Database Setup Script
-- Description: Creates book table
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
-- Create Books Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Books')
BEGIN
    CREATE TABLE Books (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Title VARCHAR(100) NOT NULL,
        Author VARCHAR(100) NULL,
        Description VARCHAR(500) NULL,
        CreatedBy VARCHAR(50) NOT NULL,
        CreatedTime DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedBy VARCHAR(50) NOT NULL,
        UpdatedTime DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_Books_Title UNIQUE (Title)
    );
    PRINT '✓ Books table created successfully';
END
ELSE
BEGIN
    PRINT '✓ Books table already exists';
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
SELECT 'Books Table', COUNT(*) FROM Books;
PRINT '========================================';
PRINT '';
PRINT '✓ Setup completed successfully!';
PRINT '';
GO
