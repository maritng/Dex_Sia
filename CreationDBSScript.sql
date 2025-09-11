
--Script de creacion de Base de Datos

-- 1) Base de datos (opcional)
 CREATE DATABASE DexProductDb;
 GO
 USE DexProductDb;
 GO

-- 2) Esquema
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'dbo')
    EXEC('CREATE SCHEMA dbo');
GO

-- 3) Tablas
IF OBJECT_ID('dbo.ProductCategory', 'U') IS NOT NULL DROP TABLE dbo.ProductCategory;
IF OBJECT_ID('dbo.Product', 'U') IS NOT NULL DROP TABLE dbo.Product;
IF OBJECT_ID('dbo.Category', 'U') IS NOT NULL DROP TABLE dbo.Category;
GO

CREATE TABLE dbo.Product (
    ProductID     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name          NVARCHAR(150)     NOT NULL,
    Description   NVARCHAR(MAX)     NULL,
    Image         NVARCHAR(2048)    NULL
);
GO

--CREATE UNIQUE INDEX UX_Product_Name ON dbo.Product(Name);

CREATE TABLE dbo.Category (
    CategoryID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name       NVARCHAR(100)     NOT NULL
);
GO

--CREATE UNIQUE INDEX UX_Category_Name ON dbo.Category(Name);

CREATE TABLE dbo.ProductCategory (
    ProductID  INT NOT NULL,
    CategoryID INT NOT NULL,
    CONSTRAINT PK_ProductCategory PRIMARY KEY (ProductID, CategoryID),
    CONSTRAINT FK_ProductCategory_Product FOREIGN KEY (ProductID) REFERENCES dbo.Product(ProductID) ON DELETE CASCADE,
    CONSTRAINT FK_ProductCategory_Category FOREIGN KEY (CategoryID) REFERENCES dbo.Category(CategoryID) ON DELETE CASCADE
);
GO

-- Datos en Category
INSERT INTO dbo.Category(Name) VALUES ('Smartphones'),('Laptops'),('Accesorios');


