# Sistema de Control de Autobuses

Proyecto de escritorio (Windows Forms) para la gestión de choferes, autobuses, rutas y asignaciones.

Descripción breve
- Aplicación .NET 8 (Windows Forms) organizada en capas: `CapaPresentacion`, `CapaNegocio`, `CapaDatos`, `CapaEntidad`.
- Uso de procedimientos almacenados para todas las operaciones CRUD.
- Patrón de diseño: se recomienda implementar `Repository` en la `CapaDatos`.
- Autenticación con dos tipos de usuario: `Administrador` y `Generico`.

Estructura de proyectos
- `CapaPresentacion` (WinForms) — interfaz y arranque (contiene `App.config` con la cadena de conexión).
- `CapaNegocio` — lógica y validaciones.
- `CapaDatos` — acceso a base de datos; usa `Microsoft.Data.SqlClient` y `System.Configuration.ConfigurationManager`.
- `CapaEntidad` — clases DTO/Modelos.

Dependencias (recomendadas)
- En `CapaDatos`: instalar via NuGet:
  - `Microsoft.Data.SqlClient`
  - `System.Configuration.ConfigurationManager`

Configuración
1. Crear la base de datos en SQL Server (ver la sección "Script de creación de la base de datos" más abajo).
2. Actualizar la cadena de conexión en `App.config` de `CapaPresentacion`. Ejemplo:

```
<connectionStrings>
  <add name="ConexionDB"
       connectionString="Data Source=localhost;Initial Catalog=SistemaDeControlDeAutobuses;Integrated Security=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

3. Instalar las dependencias NuGet en `CapaDatos`.
4. Compilar la solución y ejecutar.

Uso rápido
- Iniciar la aplicación, hacer login con un usuario existente.
- Usuarios de ejemplo incluidos en el script (admin/usuario) para pruebas.

Script de creación de la base de datos

A continuación se incluye el script SQL para crear la base de datos, tablas, procedimientos almacenados y usuarios de ejemplo. Ejecuta el script en tu instancia de SQL Server (por ejemplo, desde SQL Server Management Studio).

```
CREATE DATABASE SistemaDeControlDeAutobuses;
GO

USE SistemaDeControlDeAutobuses;
GO

-- Tabla de Usuarios
CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Usuario NVARCHAR(50) NOT NULL UNIQUE,
    Clave NVARCHAR(100) NOT NULL,
    TipoUsuario NVARCHAR(20) NOT NULL -- 'Administrador' o 'Generico'
);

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

-- CRUD Usuarios
CREATE PROCEDURE sp_Usuario_Insertar
    @Usuario NVARCHAR(50),
    @Clave NVARCHAR(100),
    @TipoUsuario NVARCHAR(20)
AS
BEGIN
    INSERT INTO Usuarios (Usuario, Clave, TipoUsuario)
    VALUES (@Usuario, @Clave, @TipoUsuario)
END
GO

CREATE PROCEDURE sp_Usuario_ObtenerPorUsuario
    @Usuario NVARCHAR(50)
AS
BEGIN
    SELECT * FROM Usuarios WHERE Usuario = @Usuario
END
GO

-- CRUD Choferes
CREATE PROCEDURE sp_Chofer_Insertar
    @Nombre NVARCHAR(50),
    @Apellido NVARCHAR(50),
    @FechaNacimiento DATE,
    @Cedula NVARCHAR(20)
AS
BEGIN
    INSERT INTO Choferes (Nombre, Apellido, FechaNacimiento, Cedula)
    VALUES (@Nombre, @Apellido, @FechaNacimiento, @Cedula)
END
GO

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

CREATE PROCEDURE sp_Chofer_Eliminar
    @Id INT
AS
BEGIN
    UPDATE Choferes SET Activo = 0 WHERE Id = @Id
END
GO

CREATE PROCEDURE sp_Chofer_Listar
AS
BEGIN
    SELECT * FROM Choferes WHERE Activo = 1
END
GO

CREATE PROCEDURE sp_Chofer_Disponibles
AS
BEGIN
    SELECT c.*
    FROM Choferes c
    WHERE c.Activo = 1
      AND c.Id NOT IN (
        SELECT IdChofer FROM Asignaciones WHERE Activa = 1
      )
END
GO

-- CRUD Autobuses
CREATE PROCEDURE sp_Autobus_Insertar
    @Marca NVARCHAR(50),
    @Modelo NVARCHAR(50),
    @Placa NVARCHAR(20),
    @Color NVARCHAR(30),
    @Anio INT
AS
BEGIN
    INSERT INTO Autobuses (Marca, Modelo, Placa, Color, Anio)
    VALUES (@Marca, @Modelo, @Placa, @Color, @Anio)
END
GO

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

CREATE PROCEDURE sp_Autobus_Eliminar
    @Id INT
AS
BEGIN
    UPDATE Autobuses SET Activo = 0 WHERE Id = @Id
END
GO

CREATE PROCEDURE sp_Autobus_Listar
AS
BEGIN
    SELECT * FROM Autobuses WHERE Activo = 1
END
GO

CREATE PROCEDURE sp_Autobus_Disponibles
AS
BEGIN
    SELECT a.*
    FROM Autobuses a
    WHERE a.Activo = 1
      AND a.Id NOT IN (
        SELECT IdAutobus FROM Asignaciones WHERE Activa = 1
      )
END
GO

-- CRUD Rutas
CREATE PROCEDURE sp_Ruta_Insertar
    @Nombre NVARCHAR(100)
AS
BEGIN
    INSERT INTO Rutas (Nombre)
    VALUES (@Nombre)
END
GO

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

CREATE PROCEDURE sp_Ruta_Eliminar
    @Id INT
AS
BEGIN
    UPDATE Rutas SET Activo = 0 WHERE Id = @Id
END
GO

CREATE PROCEDURE sp_Ruta_Listar
AS
BEGIN
    SELECT * FROM Rutas WHERE Activo = 1
END
GO

CREATE PROCEDURE sp_Ruta_Disponibles
AS
BEGIN
    SELECT r.*
    FROM Rutas r
    WHERE r.Activo = 1
      AND r.Id NOT IN (
        SELECT IdRuta FROM Asignaciones WHERE Activa = 1
      )
END
GO

-- CRUD Asignaciones
CREATE PROCEDURE sp_Asignacion_Insertar
    @IdChofer INT,
    @IdAutobus INT,
    @IdRuta INT
AS
BEGIN
    -- Desactivar asignaciones previas de los mismos elementos
    UPDATE Asignaciones SET Activa = 0 WHERE IdChofer = @IdChofer OR IdAutobus = @IdAutobus OR IdRuta = @IdRuta AND Activa = 1

    INSERT INTO Asignaciones (IdChofer, IdAutobus, IdRuta, Activa)
    VALUES (@IdChofer, @IdAutobus, @IdRuta, 1)
END
GO

CREATE PROCEDURE sp_Asignacion_Finalizar
    @Id INT
AS
BEGIN
    UPDATE Asignaciones SET Activa = 0 WHERE Id = @Id
END
GO

CREATE PROCEDURE sp_Asignacion_Listar
AS
BEGIN
    SELECT a.Id, c.Nombre + ' ' + c.Apellido AS Chofer, ab.Placa AS Autobus, r.Nombre AS Ruta, a.FechaAsignacion, a.Activa
    FROM Asignaciones a
    INNER JOIN Choferes c ON a.IdChofer = c.Id
    INNER JOIN Autobuses ab ON a.IdAutobus = ab.Id
    INNER JOIN Rutas r ON a.IdRuta = r.Id
END
GO

INSERT INTO Usuarios (Usuario, Clave, TipoUsuario)
VALUES ('admin', 'admin123', 'Administrador'),
       ('usuario', 'usuario123', 'Generico');
```

Notas y recomendaciones
- Las contraseñas en el script son de ejemplo en texto plano. En producción se debe almacenar un hash seguro.
- Ajusta la cadena de conexión según tu servidor SQL.