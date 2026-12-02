# Sistema de Control de Autobuses

Aplicación web en C# para gestionar choferes, autobuses, rutas y asignaciones. La presentación usa ASP.NET Core Razor Pages y se apoya en las capas de negocio, datos y entidad. El administrador gestiona los recursos y el usuario genérico consulta las rutas y las asignaciones.

## Cuenta de demostración ya registrada

| Campo | Valor |
|---|---|
| **Nombre** | **`admin`** |
| Apellido | Déjalo vacío |
| Contraseña | `admin123` |
| Rol | Administrador |

El script de instalación crea esta cuenta para la demostración académica. La cuenta corresponde al formulario de la aplicación. En SQL Server usa tus propias credenciales o la autenticación de Windows.

## Requisitos

- SDK de .NET 10 o un SDK compatible.
- SQL Server Express y `sqlcmd` para automatizar la preparación de la base de pruebas. Para los scripts de la base de desarrollo también puedes usar SSMS.
- Windows PowerShell 5.1 o PowerShell 7, un navegador Edge o Chrome y permiso SQL para crear bases temporales de prueba.
- Visual Studio con la carga de trabajo **ASP.NET y desarrollo web**, si quieres trabajar desde el IDE.

## Base de datos

**Base nueva.** Conéctate a SQL Server en SSMS con una cuenta que pueda crear bases de datos, abre [CrearBaseDeDatos.sql](BaseDeDatos/CrearBaseDeDatos.sql) y pulsa **Ejecutar**. El archivo crea `SistemaDeControlDeAutobuses`, sus tablas, los procedimientos y la cuenta de demostración. Si la base ya contiene tablas, el instalador se detiene para conservar los datos. El archivo se ejecuta completo desde una ventana de consulta normal.

**Base existente de una versión anterior.** Selecciona `SistemaDeControlDeAutobuses` en SSMS y ejecuta [ActualizarAsignaciones.sql](BaseDeDatos/ActualizarAsignaciones.sql) y [ActualizarAltas.sql](BaseDeDatos/ActualizarAltas.sql). Para migrar la tabla de usuarios, configura `ConnectionStrings__ConexionDB` como se muestra abajo, establece `$env:Demostracion = 'true'` y ejecuta `dotnet run --project .\CapaWeb --no-launch-profile -- --preparar-usuarios`. La migración conserva las cuentas, convierte las claves anteriores en hashes y asigna `Legado` como apellido a las cuentas anteriores, excepto al administrador predeterminado.

## Ejecutar la web

**Desde Visual Studio.** Abre `SistemaDeControlDeAutobuses.sln`, selecciona **CapaWeb** en el menú de inicio y pulsa **F5**. El perfil de desarrollo abre el navegador en `http://localhost:57919` y usa autenticación de Windows con la instancia local `SQLEXPRESS`.

**Desde la terminal.** Ejecuta estos comandos desde la raíz del proyecto. Ajusta `Server` si tu instancia de SQL Server tiene otro nombre.

```powershell
$env:ConnectionStrings__ConexionDB = 'Server=lpc:.\SQLEXPRESS;Database=SistemaDeControlDeAutobuses;Integrated Security=True;TrustServerCertificate=True'
dotnet run --project .\CapaWeb --no-launch-profile -- --urls http://127.0.0.1:5190
```

Cuando la terminal indique `Now listening on`, abre `http://127.0.0.1:5190` en el navegador. Inicia sesión con la cuenta de demostración o elige **Crear cuenta** para probar el rol genérico. Si tu instancia de SQL Server tiene otro nombre, ajusta el valor de `Server`.

## Reglas cubiertas

- El registro acepta nombres y apellidos de hasta 50 caracteres con letras y espacios, incluidas tildes y ñ. Acepta contraseñas de hasta 128 caracteres con letras, dígitos y el símbolo `@`.
- La web valida la fecha de nacimiento entre el 1 de enero de 1900 y hoy, y el año del autobús entre 1900 y el año actual. El nombre de una ruta admite hasta 100 caracteres.
- Agregar una ruta, autobús o chofer con el mismo nombre, placa o cédula de un registro dado de baja lo reactiva. Si sigue activo, la aplicación muestra un aviso.
- Al dar de baja un chofer, un autobús o una ruta se eliminan sus asignaciones relacionadas. Una asignación finalizada libera los recursos.

## Selenium WebDriver

Las pruebas usan **C# y NUnit** para compartir el entorno .NET con la aplicación. Usan WebDriver, esperas explícitas e identificadores HTML estables. NuGet instala los paquetes de NUnit y Selenium. Selenium Manager puede preparar el controlador del navegador al primer uso. También se admite un controlador local que coincida con la versión del navegador.

```powershell
dotnet restore SistemaDeControlDeAutobuses.sln
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File ./QA/EjecutarPruebas.ps1
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File ./QA/EjecutarPruebas.ps1 -Caso CP0501
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File ./QA/EjecutarPruebas.ps1 -Visible
```

Por defecto se usa Edge y `lpc:.\SQLEXPRESS`. Usa `-ServidorSql` si tu instancia tiene otro nombre, `-Navegador chrome` si usas Chrome, `-WebDriver` con la ruta absoluta a un controlador ya instalado o `-Puerto` para cambiar el puerto de pruebas. La suite compila en una carpeta propia, inicia su servidor local y crea una base SQL exclusiva por ejecución. Limpia los datos entre escenarios y elimina la base temporal al terminar.

Los artefactos se guardan en `.artifacts/qa/<ejecución>/`.

- `reporte.html` muestra totales, duración, resultados y los enlaces a las capturas.
- `capturas/CPxxxx.png` contiene la imagen del estado final de cada escenario con navegador iniciado.
- `resultado.trx` conserva los resultados originales de NUnit.
- `trazabilidad.csv` relaciona historias, criterios, métodos, resultados y evidencias.

Los informes se generan localmente y están excluidos del repositorio.

Consulta el [resumen de la ejecución verificada](QA/Resultados.md) para ver el resultado de la suite.

## Estructura del proyecto

| Carpeta | Contenido |
|---|---|
| `CapaEntidad`, `CapaNegocio`, `CapaDatos` | Modelos, reglas compartidas y acceso a SQL Server |
| `CapaWeb` | Interfaz web ASP.NET Core Razor Pages |
| `BaseDeDatos` | Esquema y procedimientos de SQL Server |
| `PruebasSelenium` | Escenarios NUnit y automatización del navegador |
| `QA` | Scripts de ejecución, casos de prueba y resultados |

## Documentación de pruebas

- [Historias de usuario y criterios de aceptación](QA/Jira.md) · [Historias en CSV](QA/Jira.csv)
- [Casos de prueba](QA/Casos.md) · [Matriz de trazabilidad](QA/Trazabilidad.md)
