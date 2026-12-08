-- Đổi MSSV thành mã sinh viên thật (tất cả vị trí), trước khi chạy.
IF DB_ID(N'2200011808') IS NULL CREATE DATABASE [2200011808];
GO
USE [2200011808];
GO
IF OBJECT_ID(N'dbo.Accounts',N'U') IS NULL
CREATE TABLE dbo.Accounts (
 Id INT IDENTITY PRIMARY KEY, Username NVARCHAR(50) NOT NULL UNIQUE,
 PasswordSalt VARBINARY(16) NOT NULL, PasswordHash VARBINARY(32) NOT NULL
);
IF OBJECT_ID(N'dbo.Products',N'U') IS NULL
CREATE TABLE dbo.Products (
 Id INT IDENTITY PRIMARY KEY, Name NVARCHAR(100) NOT NULL,
 Price DECIMAL(18,2) NOT NULL CHECK (Price >= 0), Description NVARCHAR(500) NOT NULL
);
IF OBJECT_ID(N'dbo.Orders',N'U') IS NULL
CREATE TABLE dbo.Orders (
 Id INT IDENTITY PRIMARY KEY, AccountId INT NOT NULL REFERENCES dbo.Accounts(Id),
 CreatedAt DATETIME NOT NULL, Total DECIMAL(18,2) NOT NULL CHECK (Total >= 0)
);
IF OBJECT_ID(N'dbo.OrderDetails',N'U') IS NULL
CREATE TABLE dbo.OrderDetails (
 Id INT IDENTITY PRIMARY KEY, OrderId INT NOT NULL REFERENCES dbo.Orders(Id),
 ProductId INT NOT NULL REFERENCES dbo.Products(Id), ProductName NVARCHAR(100) NOT NULL,
 UnitPrice DECIMAL(18,2) NOT NULL CHECK (UnitPrice >= 0), Quantity INT NOT NULL CHECK (Quantity > 0)
);
GO
-- Tài khoản demo: demo / Trasua@123 (PBKDF2 SHA256, 600000 vòng)
IF NOT EXISTS (SELECT 1 FROM dbo.Accounts WHERE Username=N'demo')
 INSERT dbo.Accounts(Username,PasswordSalt,PasswordHash) VALUES(N'demo',0x5e8d06164a6036a0854691dc84b1b4a6,0x8d237136f4b01fe69d6089d753a5a3643bb77cf8336a84c331a041e20492845c);
IF NOT EXISTS (SELECT 1 FROM dbo.Products)
 INSERT dbo.Products(Name,Price,Description) VALUES
 (N'Trà sữa truyền thống',30000,N'Trà đen, sữa và trân châu đen.'),
 (N'Trà sữa matcha',40000,N'Matcha thơm nhẹ kết hợp với sữa.'),
 (N'Trà sữa socola',35000,N'Trà sữa vị socola đậm đà.'),
 (N'Trà sữa khoai môn',35000,N'Trà sữa vị khoai môn béo thơm.'),
 (N'Trà sữa ô long',45000,N'Trà ô long thơm và sữa tươi.'),
 (N'Sữa tươi trân châu đường đen',45000,N'Sữa tươi cùng trân châu đường đen.');
GO
SELECT Id,Name,Price FROM dbo.Products;
