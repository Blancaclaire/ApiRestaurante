
CREATE DATABASE RestauranteDB;
GO  


SELECT name, database_id, create_date 
FROM sys.databases 
WHERE name = 'RestauranteDB';
GO

USE RestauranteDB;
GO


CREATE TABLE PlatoPrincipal (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio >= 0),
    Ingredientes NVARCHAR(MAX) NOT NULL
);
GO

CREATE TABLE Bebida (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL UNIQUE,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio >= 0),
    EsAlcoholica BIT NOT NULL
);
GO

CREATE TABLE Postre (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL UNIQUE,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio >= 0),
    Calorias INT NOT NULL CHECK (Calorias >= 0)
);
GO

CREATE TABLE Pedido (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FechaPedido DATETIME2(0) NOT NULL DEFAULT GETDATE(),
    Descuento DECIMAL(5, 2) NOT NULL CHECK (Descuento >= 0 AND Descuento <= 1),
    Impuesto DECIMAL(5, 2) NOT NULL CHECK (Impuesto >= 0)
);
GO


INSERT INTO Bebida (Nombre, Precio, EsAlcoholica) VALUES 
('Coca-Cola', 2.50, 0),
('Cerveza (Lager)', 3.50, 1),
('Zumo de Naranja', 2.80, 0),
('Tinto de Verano', 3.00, 1);
GO

INSERT INTO Postre (Nombre, Precio, Calorias) VALUES 
('Tiramisú', 5.50, 380),
('Fruta de Temporada', 3.00, 80),
('Helado de Vainilla', 4.00, 250);
GO

INSERT INTO Pedido (Descuento, Impuesto) VALUES 
(0.10, 0.21),
(0.00, 0.21),
(0.05, 0.10);
GO

INSERT INTO PlatoPrincipal (Nombre, Precio, Ingredientes) VALUES 
('Hamburguesa Gourmet', 12.50, N'Carne de ternera, queso de cabra, cebolla caramelizada, pan brioche.'),
('Paella Valenciana', 15.00, N'Arroz, pollo, conejo, judías verdes, azafrán.'),
('Ensalada de Atún', 8.00, N'Lechuga, tomate, cebolla, atún, maíz, aderezo de mostaza.');
GO
