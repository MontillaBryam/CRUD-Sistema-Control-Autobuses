-- Ejecutar en la base SistemaDeControlDeAutobuses después del script de creación.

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
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Autobus_Insertar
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
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Chofer_Insertar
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
END;
GO
