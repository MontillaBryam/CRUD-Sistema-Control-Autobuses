-- Instalación en una instancia de SQL Server para una base nueva o vacía.
-- Ejecuta el archivo completo en SSMS. Los lotes de esquema se ejecutan dentro de una transacción.
-- Reúne CrearEsquema.sql, ActualizarAsignaciones.sql y ActualizarAltas.sql, más la cuenta académica.
USE [master];
GO
IF DB_ID(N'SistemaDeControlDeAutobuses') IS NULL
    CREATE DATABASE [SistemaDeControlDeAutobuses];
GO
USE [SistemaDeControlDeAutobuses];
GO

SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

BEGIN TRY
    IF DB_NAME() <> N'SistemaDeControlDeAutobuses'
        THROW 51020, N'La instalación no puede continuar en esta base de datos.', 1;

    BEGIN TRANSACTION;
    IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
        THROW 51021, N'La base ya contiene tablas. Usa las instrucciones de actualización del README.', 1;

    EXEC sys.sp_executesql N'-- Ejecutar en una base vacía. Preparar el administrador con la aplicación.
CREATE TABLE dbo.Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Apellido NVARCHAR(50) NOT NULL,
    ClaveHash NVARCHAR(150) NOT NULL,
    TipoUsuario NVARCHAR(20) NOT NULL
);
CREATE INDEX IX_Usuarios_NombreApellido ON dbo.Usuarios (Nombre, Apellido);';

    EXEC sys.sp_executesql N'-- Tabla de Choferes
CREATE TABLE dbo.Choferes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Apellido NVARCHAR(50) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Cedula NVARCHAR(20) NOT NULL UNIQUE,
    Activo BIT NOT NULL DEFAULT 1
);

-- Tabla de Autobuses
CREATE TABLE dbo.Autobuses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Marca NVARCHAR(50) NOT NULL,
    Modelo NVARCHAR(50) NOT NULL,
    Placa NVARCHAR(20) NOT NULL UNIQUE,
    Color NVARCHAR(30) NOT NULL,
    Anio INT NOT NULL,
    Activo BIT NOT NULL DEFAULT 1
);

-- Tabla de Rutas
CREATE TABLE dbo.Rutas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL UNIQUE,
    Activo BIT NOT NULL DEFAULT 1
);

-- Tabla de Asignaciones
CREATE TABLE dbo.Asignaciones (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IdChofer INT NOT NULL,
    IdAutobus INT NOT NULL,
    IdRuta INT NOT NULL,
    FechaAsignacion DATETIME NOT NULL DEFAULT GETDATE(),
    Activa BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (IdChofer) REFERENCES dbo.Choferes(Id),
    FOREIGN KEY (IdAutobus) REFERENCES dbo.Autobuses(Id),
    FOREIGN KEY (IdRuta) REFERENCES dbo.Rutas(Id)
);

-- =========================
-- PROCEDIMIENTOS ALMACENADOS
-- =========================';

    EXEC sys.sp_executesql N'-- CRUD Choferes
CREATE PROCEDURE dbo.sp_Chofer_Actualizar
    @Id INT,
    @Nombre NVARCHAR(50),
    @Apellido NVARCHAR(50),
    @FechaNacimiento DATE,
    @Cedula NVARCHAR(20)
AS
BEGIN
    UPDATE dbo.Choferes
    SET Nombre = @Nombre,
        Apellido = @Apellido,
        FechaNacimiento = @FechaNacimiento,
        Cedula = @Cedula
    WHERE Id = @Id
END';

    EXEC sys.sp_executesql N'CREATE PROCEDURE dbo.sp_Chofer_Listar
AS
BEGIN
    SELECT * FROM dbo.Choferes WHERE Activo = 1
END';

    EXEC sys.sp_executesql N'-- CRUD Autobuses
CREATE PROCEDURE dbo.sp_Autobus_Actualizar
    @Id INT,
    @Marca NVARCHAR(50),
    @Modelo NVARCHAR(50),
    @Placa NVARCHAR(20),
    @Color NVARCHAR(30),
    @Anio INT
AS
BEGIN
    UPDATE dbo.Autobuses
    SET Marca = @Marca,
        Modelo = @Modelo,
        Placa = @Placa,
        Color = @Color,
        Anio = @Anio
    WHERE Id = @Id
END';

    EXEC sys.sp_executesql N'CREATE PROCEDURE dbo.sp_Autobus_Listar
AS
BEGIN
    SELECT * FROM dbo.Autobuses WHERE Activo = 1
END';

    EXEC sys.sp_executesql N'-- CRUD Rutas
CREATE PROCEDURE dbo.sp_Ruta_Actualizar
    @Id INT,
    @Nombre NVARCHAR(100)
AS
BEGIN
    UPDATE dbo.Rutas
    SET Nombre = @Nombre
    WHERE Id = @Id
END';

    EXEC sys.sp_executesql N'CREATE PROCEDURE dbo.sp_Ruta_Listar
AS
BEGIN
    SELECT * FROM dbo.Rutas WHERE Activo = 1
END';

    EXEC sys.sp_executesql N'-- CRUD Asignaciones
CREATE PROCEDURE dbo.sp_Asignacion_Finalizar
    @Id INT
AS
BEGIN
    UPDATE dbo.Asignaciones SET Activa = 0 WHERE Id = @Id
END';

    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.sp_Asignacion_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.Id, a.IdChofer, a.IdAutobus, a.IdRuta,
           c.Nombre + '' '' + c.Apellido AS Chofer, ab.Placa AS Autobus,
           r.Nombre AS Ruta, a.FechaAsignacion, a.Activa
    FROM dbo.Asignaciones AS a
    INNER JOIN dbo.Choferes AS c ON a.IdChofer = c.Id
    INNER JOIN dbo.Autobuses AS ab ON a.IdAutobus = ab.Id
    INNER JOIN dbo.Rutas AS r ON a.IdRuta = r.Id
    WHERE c.Activo = 1 AND ab.Activo = 1 AND r.Activo = 1;
END;';

    EXEC sys.sp_executesql N'CREATE OR ALTER VIEW dbo.vw_AsignacionesActivas
AS
    SELECT a.Id, a.IdChofer, a.IdAutobus, a.IdRuta
    FROM dbo.Asignaciones AS a
    INNER JOIN dbo.Choferes AS c ON a.IdChofer = c.Id
    INNER JOIN dbo.Autobuses AS ab ON a.IdAutobus = ab.Id
    INNER JOIN dbo.Rutas AS r ON a.IdRuta = r.Id
    WHERE a.Activa = 1 AND c.Activo = 1 AND ab.Activo = 1 AND r.Activo = 1;';

    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.sp_Asignacion_Guardar
    @Id INT = NULL,
    @IdChofer INT,
    @IdAutobus INT,
    @IdRuta INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    -- Al reservar los recursos, las demás altas, ediciones y bajas esperan su turno.
    IF NOT EXISTS (SELECT 1 FROM dbo.Choferes WITH (UPDLOCK, HOLDLOCK) WHERE Id = @IdChofer AND Activo = 1)
        THROW 50001, N''Uno de los recursos seleccionados ya no está disponible.'', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Autobuses WITH (UPDLOCK, HOLDLOCK) WHERE Id = @IdAutobus AND Activo = 1)
        THROW 50001, N''Uno de los recursos seleccionados ya no está disponible.'', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Rutas WITH (UPDLOCK, HOLDLOCK) WHERE Id = @IdRuta AND Activo = 1)
        THROW 50001, N''Uno de los recursos seleccionados ya no está disponible.'', 1;

    DECLARE @Activa BIT = 1;
    IF @Id IS NOT NULL
    BEGIN
        SELECT @Activa = Activa
        FROM dbo.Asignaciones WITH (UPDLOCK)
        WHERE Id = @Id;

        IF @@ROWCOUNT = 0
            THROW 50002, N''La asignación seleccionada ya no existe.'', 1;
    END;

    IF @Activa = 1 AND EXISTS (
        SELECT 1
        FROM dbo.vw_AsignacionesActivas
        WHERE (@Id IS NULL OR Id <> @Id)
          AND (IdChofer = @IdChofer OR IdAutobus = @IdAutobus OR IdRuta = @IdRuta)
    )
        THROW 50003, N''El chofer, el autobús o la ruta ya tiene una asignación activa.'', 1;

    IF @Id IS NULL
        INSERT INTO dbo.Asignaciones (IdChofer, IdAutobus, IdRuta)
        VALUES (@IdChofer, @IdAutobus, @IdRuta);
    ELSE
        UPDATE dbo.Asignaciones
        SET IdChofer = @IdChofer, IdAutobus = @IdAutobus, IdRuta = @IdRuta
        WHERE Id = @Id;

    COMMIT TRANSACTION;
END;';

    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.sp_Asignacion_Insertar
    @IdChofer INT,
    @IdAutobus INT,
    @IdRuta INT
AS
BEGIN
    SET NOCOUNT ON;

    EXEC dbo.sp_Asignacion_Guardar @IdChofer = @IdChofer, @IdAutobus = @IdAutobus, @IdRuta = @IdRuta;
END;';

    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.sp_Asignacion_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Asignaciones WHERE Id = @Id;

    IF @@ROWCOUNT = 0
        THROW 50002, N''La asignación seleccionada ya no existe.'', 1;
END;';

    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.sp_Chofer_Disponibles
    @IdAsignacion INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT recurso.*
    FROM dbo.Choferes AS recurso
    WHERE recurso.Activo = 1
      AND (
          EXISTS (SELECT 1 FROM dbo.Asignaciones WHERE Id = @IdAsignacion AND Activa = 0)
          OR NOT EXISTS (
              SELECT 1 FROM dbo.vw_AsignacionesActivas
              WHERE IdChofer = recurso.Id
                AND (@IdAsignacion IS NULL OR Id <> @IdAsignacion)
          )
      );
END;';

    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.sp_Chofer_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    UPDATE dbo.Choferes SET Activo = 0 WHERE Id = @Id;
    DELETE FROM dbo.Asignaciones WHERE IdChofer = @Id;

    COMMIT TRANSACTION;
END;';

    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.sp_Autobus_Disponibles
    @IdAsignacion INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT recurso.*
    FROM dbo.Autobuses AS recurso
    WHERE recurso.Activo = 1
      AND (
          EXISTS (SELECT 1 FROM dbo.Asignaciones WHERE Id = @IdAsignacion AND Activa = 0)
          OR NOT EXISTS (
              SELECT 1 FROM dbo.vw_AsignacionesActivas
              WHERE IdAutobus = recurso.Id
                AND (@IdAsignacion IS NULL OR Id <> @IdAsignacion)
          )
      );
END;';

    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.sp_Autobus_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    UPDATE dbo.Autobuses SET Activo = 0 WHERE Id = @Id;
    DELETE FROM dbo.Asignaciones WHERE IdAutobus = @Id;

    COMMIT TRANSACTION;
END;';

    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.sp_Ruta_Disponibles
    @IdAsignacion INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT recurso.*
    FROM dbo.Rutas AS recurso
    WHERE recurso.Activo = 1
      AND (
          EXISTS (SELECT 1 FROM dbo.Asignaciones WHERE Id = @IdAsignacion AND Activa = 0)
          OR NOT EXISTS (
              SELECT 1 FROM dbo.vw_AsignacionesActivas
              WHERE IdRuta = recurso.Id
                AND (@IdAsignacion IS NULL OR Id <> @IdAsignacion)
          )
      );
END;';

    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.sp_Ruta_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    UPDATE dbo.Rutas SET Activo = 0 WHERE Id = @Id;
    DELETE FROM dbo.Asignaciones WHERE IdRuta = @Id;

    COMMIT TRANSACTION;
END;';

    EXEC sys.sp_executesql N'-- Ejecutar en la base SistemaDeControlDeAutobuses después del script de creación.

CREATE OR ALTER PROCEDURE dbo.sp_Ruta_Insertar
    @Nombre NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @Id INT;
    SELECT @Id = Id
    FROM dbo.Rutas WITH (UPDLOCK, HOLDLOCK)
    WHERE Nombre = @Nombre AND Activo = 0;

    IF @Id IS NULL
        INSERT INTO dbo.Rutas (Nombre)
        VALUES (@Nombre);
    ELSE
    BEGIN
        UPDATE dbo.Rutas
        SET Nombre = @Nombre,
            Activo = 1
        WHERE Id = @Id;

        -- Cerrar asignaciones antiguas si el registro se dio de baja antes del borrado en cascada.
        UPDATE dbo.Asignaciones SET Activa = 0 WHERE IdRuta = @Id AND Activa = 1;
    END;

    COMMIT TRANSACTION;
END;';

    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.sp_Autobus_Insertar
    @Marca NVARCHAR(50),
    @Modelo NVARCHAR(50),
    @Placa NVARCHAR(20),
    @Color NVARCHAR(30),
    @Anio INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @Id INT;
    SELECT @Id = Id
    FROM dbo.Autobuses WITH (UPDLOCK, HOLDLOCK)
    WHERE Placa = @Placa AND Activo = 0;

    IF @Id IS NULL
        INSERT INTO dbo.Autobuses (Marca, Modelo, Placa, Color, Anio)
        VALUES (@Marca, @Modelo, @Placa, @Color, @Anio);
    ELSE
    BEGIN
        UPDATE dbo.Autobuses
        SET Marca = @Marca,
            Modelo = @Modelo,
            Placa = @Placa,
            Color = @Color,
            Anio = @Anio,
            Activo = 1
        WHERE Id = @Id;

        -- Cerrar asignaciones antiguas si el registro se dio de baja antes del borrado en cascada.
        UPDATE dbo.Asignaciones SET Activa = 0 WHERE IdAutobus = @Id AND Activa = 1;
    END;

    COMMIT TRANSACTION;
END;';

    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.sp_Chofer_Insertar
    @Nombre NVARCHAR(50),
    @Apellido NVARCHAR(50),
    @FechaNacimiento DATE,
    @Cedula NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @Id INT;
    SELECT @Id = Id
    FROM dbo.Choferes WITH (UPDLOCK, HOLDLOCK)
    WHERE Cedula = @Cedula AND Activo = 0;

    IF @Id IS NULL
        INSERT INTO dbo.Choferes (Nombre, Apellido, FechaNacimiento, Cedula)
        VALUES (@Nombre, @Apellido, @FechaNacimiento, @Cedula);
    ELSE
    BEGIN
        UPDATE dbo.Choferes
        SET Nombre = @Nombre,
            Apellido = @Apellido,
            FechaNacimiento = @FechaNacimiento,
            Cedula = @Cedula,
            Activo = 1
        WHERE Id = @Id;

        -- Cerrar asignaciones antiguas si el registro se dio de baja antes del borrado en cascada.
        UPDATE dbo.Asignaciones SET Activa = 0 WHERE IdChofer = @Id AND Activa = 1;
    END;

    COMMIT TRANSACTION;
END;';

    -- Cuenta académica de la aplicación. El valor almacenado es un hash PBKDF2 con sal.
    EXEC sys.sp_executesql
        N'INSERT INTO dbo.Usuarios (Nombre, Apellido, ClaveHash, TipoUsuario)
          VALUES (N''admin'', N'''', @Hash, N''Administrador'');',
        N'@Hash NVARCHAR(150)', @Hash = N'600000.mKvd71FyAhkkTQKs9tITAw==.+6LgwYba1p+WAAnzthsdRStSid/rpVtejPghuiO2i5c=';

    COMMIT TRANSACTION;
    PRINT N'Base de datos instalada. La cuenta académica admin está disponible.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
