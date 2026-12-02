-- Ejecutar en la base SistemaDeControlDeAutobuses después del script de creación.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Asignacion_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.Id, a.IdChofer, a.IdAutobus, a.IdRuta,
           c.Nombre + ' ' + c.Apellido AS Chofer, ab.Placa AS Autobus,
           r.Nombre AS Ruta, a.FechaAsignacion, a.Activa
    FROM dbo.Asignaciones AS a
    INNER JOIN dbo.Choferes AS c ON a.IdChofer = c.Id
    INNER JOIN dbo.Autobuses AS ab ON a.IdAutobus = ab.Id
    INNER JOIN dbo.Rutas AS r ON a.IdRuta = r.Id
    WHERE c.Activo = 1 AND ab.Activo = 1 AND r.Activo = 1;
END;
GO

CREATE OR ALTER VIEW dbo.vw_AsignacionesActivas
AS
    SELECT a.Id, a.IdChofer, a.IdAutobus, a.IdRuta
    FROM dbo.Asignaciones AS a
    INNER JOIN dbo.Choferes AS c ON a.IdChofer = c.Id
    INNER JOIN dbo.Autobuses AS ab ON a.IdAutobus = ab.Id
    INNER JOIN dbo.Rutas AS r ON a.IdRuta = r.Id
    WHERE a.Activa = 1 AND c.Activo = 1 AND ab.Activo = 1 AND r.Activo = 1;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Asignacion_Guardar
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
        THROW 50001, N'Uno de los recursos seleccionados ya no está disponible.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Autobuses WITH (UPDLOCK, HOLDLOCK) WHERE Id = @IdAutobus AND Activo = 1)
        THROW 50001, N'Uno de los recursos seleccionados ya no está disponible.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Rutas WITH (UPDLOCK, HOLDLOCK) WHERE Id = @IdRuta AND Activo = 1)
        THROW 50001, N'Uno de los recursos seleccionados ya no está disponible.', 1;

    DECLARE @Activa BIT = 1;
    IF @Id IS NOT NULL
    BEGIN
        SELECT @Activa = Activa
        FROM dbo.Asignaciones WITH (UPDLOCK)
        WHERE Id = @Id;

        IF @@ROWCOUNT = 0
            THROW 50002, N'La asignación seleccionada ya no existe.', 1;
    END;

    IF @Activa = 1 AND EXISTS (
        SELECT 1
        FROM dbo.vw_AsignacionesActivas
        WHERE (@Id IS NULL OR Id <> @Id)
          AND (IdChofer = @IdChofer OR IdAutobus = @IdAutobus OR IdRuta = @IdRuta)
    )
        THROW 50003, N'El chofer, el autobús o la ruta ya tiene una asignación activa.', 1;

    IF @Id IS NULL
        INSERT INTO dbo.Asignaciones (IdChofer, IdAutobus, IdRuta)
        VALUES (@IdChofer, @IdAutobus, @IdRuta);
    ELSE
        UPDATE dbo.Asignaciones
        SET IdChofer = @IdChofer, IdAutobus = @IdAutobus, IdRuta = @IdRuta
        WHERE Id = @Id;

    COMMIT TRANSACTION;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Asignacion_Insertar
    @IdChofer INT,
    @IdAutobus INT,
    @IdRuta INT
AS
BEGIN
    SET NOCOUNT ON;

    EXEC dbo.sp_Asignacion_Guardar @IdChofer = @IdChofer, @IdAutobus = @IdAutobus, @IdRuta = @IdRuta;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Asignacion_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Asignaciones WHERE Id = @Id;

    IF @@ROWCOUNT = 0
        THROW 50002, N'La asignación seleccionada ya no existe.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Chofer_Disponibles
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
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Chofer_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    UPDATE dbo.Choferes SET Activo = 0 WHERE Id = @Id;
    DELETE FROM dbo.Asignaciones WHERE IdChofer = @Id;

    COMMIT TRANSACTION;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Autobus_Disponibles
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
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Autobus_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    UPDATE dbo.Autobuses SET Activo = 0 WHERE Id = @Id;
    DELETE FROM dbo.Asignaciones WHERE IdAutobus = @Id;

    COMMIT TRANSACTION;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Ruta_Disponibles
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
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Ruta_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    UPDATE dbo.Rutas SET Activo = 0 WHERE Id = @Id;
    DELETE FROM dbo.Asignaciones WHERE IdRuta = @Id;

    COMMIT TRANSACTION;
END;
GO

