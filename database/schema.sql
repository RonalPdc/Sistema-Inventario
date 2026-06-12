-- DDL para el Sistema de Gestión de Inventario

-- 1. Tabla Categorias
CREATE TABLE Categorias (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL UNIQUE,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    FechaModificacion DATETIME NULL,
    Activo BIT NOT NULL DEFAULT 1
);
GO

-- 2. Tabla Suplidores
CREATE TABLE Suplidores (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NombreEmpresa NVARCHAR(150) NOT NULL UNIQUE,
    NombreContacto NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    SitioWeb NVARCHAR(200) NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    FechaModificacion DATETIME NULL,
    Activo BIT NOT NULL DEFAULT 1
);
GO

-- 3. Tabla Productos
CREATE TABLE Productos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(150) NOT NULL UNIQUE,
    PrecioUnitario DECIMAL(18,2) NOT NULL CHECK (PrecioUnitario >= 0),
    CategoriaId INT NOT NULL,
    SuplidorId INT NOT NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    FechaModificacion DATETIME NULL,
    Activo BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id),
    FOREIGN KEY (SuplidorId) REFERENCES Suplidores(Id)
);
GO

-- 4. Tabla FotosCategorias
CREATE TABLE FotosCategorias (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CategoriaId INT NOT NULL,
    RutaFoto NVARCHAR(500) NOT NULL,
    FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id) ON DELETE CASCADE
);
GO
