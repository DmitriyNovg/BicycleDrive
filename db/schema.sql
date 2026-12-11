USE [master];
GO

IF DB_ID('BicycleDrive') IS NOT NULL
    DROP DATABASE [BicycleDrive];
GO

CREATE DATABASE [BicycleDrive];
GO

USE [BicycleDrive];
GO

-- Таблица ролей пользователей
CREATE TABLE [Roles] (
    [RoleID] INT IDENTITY(1,1) PRIMARY KEY,
    [RoleName] NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- Таблица пользователей
CREATE TABLE [Users] (
    [UserID] INT IDENTITY(1,1) PRIMARY KEY,
    [FullName] NVARCHAR(150) NOT NULL,
    [Login] NVARCHAR(100) NOT NULL UNIQUE,
    [Password] NVARCHAR(50) NOT NULL,
    [RoleID] INT NOT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY ([RoleID]) REFERENCES [Roles]([RoleID])
);
GO

-- Таблица товаров (велосипедов)
CREATE TABLE [Products] (
    [ProductID] INT IDENTITY(1,1) PRIMARY KEY,
    [ArticleNumber] NVARCHAR(20) NOT NULL UNIQUE,
    [ProductName] NVARCHAR(300) NOT NULL,
    [Unit] NVARCHAR(20) NOT NULL DEFAULT N'шт.',
    [Price] DECIMAL(18,2) NOT NULL,
    [Supplier] NVARCHAR(100),
    [Manufacturer] NVARCHAR(100),
    [Category] NVARCHAR(100),
    [DiscountPercent] INT NOT NULL DEFAULT 0,
    [QuantityInStock] INT NOT NULL DEFAULT 0,
    [Description] NVARCHAR(MAX),
    [ImageName] NVARCHAR(100)
);
GO

-- Таблица пунктов выдачи
CREATE TABLE [PickupPoints] (
    [PickupPointID] INT IDENTITY(1,1) PRIMARY KEY,
    [Address] NVARCHAR(255) NOT NULL
);
GO

-- Таблица заказов
CREATE TABLE [Orders] (
    [OrderID] INT IDENTITY(1,1) PRIMARY KEY,
    [OrderDate] DATE NOT NULL,
    [DeliveryDate] DATE,
    [PickupPointID] INT,
    [ClientFullName] NVARCHAR(150),
    [PickupCode] NVARCHAR(10),
    [Status] NVARCHAR(50) NOT NULL DEFAULT N'Новый',
    CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY ([PickupPointID]) REFERENCES [PickupPoints]([PickupPointID])
);
GO

-- Таблица состава заказа
CREATE TABLE [OrderItems] (
    [OrderItemID] INT IDENTITY(1,1) PRIMARY KEY,
    [OrderID] INT NOT NULL,
    [ProductID] INT NOT NULL,
    [Quantity] INT NOT NULL DEFAULT 1,
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY ([OrderID]) REFERENCES [Orders]([OrderID]),
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY ([ProductID]) REFERENCES [Products]([ProductID])
);
GO