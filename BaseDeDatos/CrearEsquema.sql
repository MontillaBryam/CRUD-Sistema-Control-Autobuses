-- Ejecutar en una base vacía. Preparar el administrador con la aplicación.
CREATE TABLE dbo.Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Apellido NVARCHAR(50) NOT NULL,
    ClaveHash NVARCHAR(150) NOT NULL,
    TipoUsuario NVARCHAR(20) NOT NULL
);
CREATE INDEX IX_Usuarios_NombreApellido ON dbo.Usuarios (Nombre, Apellido);
GO

-- Tabla de Choferes
CREATE TABLE Choferes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Apellido NVARCHAR(50) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Cedula NVARCHAR(20) NOT NULL UNIQUE,
    Activo BIT NOT NULL DEFAULT 1
);

-- Tabla de Autobuses
CREATE TABLE Autobuses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Marca NVARCHAR(50) NOT NULL,
    Modelo NVARCHAR(50) NOT NULL,
    Placa NVARCHAR(20) NOT NULL UNIQUE,
    Color NVARCHAR(30) NOT NULL,
    Anio INT NOT NULL,
    Activo BIT NOT NULL DEFAULT 1
);

-- Tabla de Rutas
CREATE TABLE Rutas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL UNIQUE,
    Activo BIT NOT NULL DEFAULT 1
);

-- Tabla de Asignaciones
CREATE TABLE Asignaciones (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IdChofer INT NOT NULL,
    IdAutobus INT NOT NULL,
    IdRuta INT NOT NULL,
    FechaAsignacion DATETIME NOT NULL DEFAULT GETDATE(),
    Activa BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (IdChofer) REFERENCES Choferes(Id),
    FOREIGN KEY (IdAutobus) REFERENCES Autobuses(Id),
    FOREIGN KEY (IdRuta) REFERENCES Rutas(Id)
);

-- =========================
-- PROCEDIMIENTOS ALMACENADOS
-- =========================

GO

-- CRUD Choferes
CREATE PROCEDURE sp_Chofer_Actualizar
    @Id INT,
    @Nombre NVARCHAR(50),
    @Apellido NVARCHAR(50),
    @FechaNacimiento DATE,
    @Cedula NVARCHAR(20)
AS
BEGIN
    UPDATE Choferes
    SET Nombre = @Nombre,
        Apellido = @Apellido,
        FechaNacimiento = @FechaNacimiento,
        Cedula = @Cedula
    WHERE Id = @Id
END
GO

CREATE PROCEDURE sp_Chofer_Listar
AS
BEGIN
    SELECT * FROM Choferes WHERE Activo = 1
END
GO

-- CRUD Autobuses
CREATE PROCEDURE sp_Autobus_Actualizar
    @Id INT,
    @Marca NVARCHAR(50),
    @Modelo NVARCHAR(50),
    @Placa NVARCHAR(20),
    @Color NVARCHAR(30),
    @Anio INT
AS
BEGIN
    UPDATE Autobuses
    SET Marca = @Marca,
        Modelo = @Modelo,
        Placa = @Placa,
        Color = @Color,
        Anio = @Anio
    WHERE Id = @Id
END
GO

CREATE PROCEDURE sp_Autobus_Listar
AS
BEGIN
    SELECT * FROM Autobuses WHERE Activo = 1
END
GO

-- CRUD Rutas
CREATE PROCEDURE sp_Ruta_Actualizar
    @Id INT,
    @Nombre NVARCHAR(100)
AS
BEGIN
    UPDATE Rutas
    SET Nombre = @Nombre
    WHERE Id = @Id
END
GO

CREATE PROCEDURE sp_Ruta_Listar
AS
BEGIN
    SELECT * FROM Rutas WHERE Activo = 1
END
GO

-- CRUD Asignaciones
CREATE PROCEDURE sp_Asignacion_Finalizar
    @Id INT
AS
BEGIN
    UPDATE Asignaciones SET Activa = 0 WHERE Id = @Id
END
GO
