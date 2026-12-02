#requires -Version 5.1
[CmdletBinding()]
param(
    [ValidatePattern('^CP\d{4}$')][string]$Caso,
    [string]$ServidorSql = 'lpc:.\SQLEXPRESS',
    [int]$Puerto = 5194,
    [ValidateSet('edge','chrome')][string]$Navegador = 'edge',
    [string]$WebDriver,
    [switch]$Visible
)
$ErrorActionPreference = 'Stop'
$raiz = Split-Path $PSScriptRoot
$ejecucion = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [guid]::NewGuid().ToString('N').Substring(0, 6)
$carpeta = Join-Path $raiz ".artifacts/qa/$ejecucion"
$capturas = Join-Path $carpeta 'capturas'
$compilacion = Join-Path $carpeta 'compilacion'
New-Item -ItemType Directory -Path $capturas -Force | Out-Null
$base = 'Autobuses_QA_' + [guid]::NewGuid().ToString('N')
$instancia = [guid]::NewGuid().ToString('N')
$url = "http://127.0.0.1:$Puerto"
$cadena = "Data Source=$ServidorSql;Initial Catalog=$base;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
$proceso = $null
$crearConfirmado = $false
$fallo = $null
$codigo = 1
$inicio = [Diagnostics.Stopwatch]::StartNew()
$variables = @{
    AUTOBUSES_TEST_SQL = $cadena
    AUTOBUSES_TEST_URL = $url
    AUTOBUSES_TEST_CAPTURAS = $capturas
    AUTOBUSES_QA_INSTANCIA = $instancia
    AUTOBUSES_BROWSER = $Navegador
    AUTOBUSES_WEBDRIVER = $WebDriver
    AUTOBUSES_BROWSER_VISIBLE = $(if ($Visible) { '1' } else { '0' })
    ConnectionStrings__ConexionDB = $cadena
    Demostracion = 'true'
    ASPNETCORE_ENVIRONMENT = 'Production'
    SE_AVOID_STATS = 'true'
}
$originales = @{}
foreach ($nombre in $variables.Keys) {
    $originales[$nombre] = [Environment]::GetEnvironmentVariable($nombre)
    [Environment]::SetEnvironmentVariable($nombre, $variables[$nombre])
}

function Ejecutar-Dotnet([string[]]$Argumentos) {
    & dotnet @Argumentos
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($Argumentos[0]) terminó con código $LASTEXITCODE." }
}

function Ejecutar-Sql([string]$Catalogo, [string[]]$Argumentos) {
    & sqlcmd -S $ServidorSql -E -C -b -f 65001 -l 5 -d $Catalogo @Argumentos
    if ($LASTEXITCODE -ne 0) { throw "sqlcmd terminó con código $LASTEXITCODE." }
}

Push-Location $raiz
try {
    $casos = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Casos.json') -Raw -Encoding UTF8 | ConvertFrom-Json
    if ($Caso -and $Caso -notin $casos.id) { throw "No existe el caso $Caso." }
    if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) { throw 'Instala la utilidad sqlcmd.' }
    $opcionesBuild = @('--artifacts-path', $compilacion, '--configuration', 'Debug',
        '--disable-build-servers', '-m:1', '-p:UseSharedCompilation=false', '--nologo')
    Ejecutar-Dotnet (@('build', 'CapaWeb/CapaWeb.csproj') + $opcionesBuild)
    Ejecutar-Dotnet (@('build', 'PruebasSelenium/PruebasSelenium.csproj') + $opcionesBuild)
    Ejecutar-Sql 'master' @('-Q', "CREATE DATABASE [$base];")
    $crearConfirmado = $true
    foreach ($archivo in @('CrearEsquema.sql','ActualizarAsignaciones.sql','ActualizarAltas.sql')) {
        Ejecutar-Sql $base @('-i', (Join-Path $raiz "BaseDeDatos/$archivo"))
    }

    $dll = Join-Path $compilacion 'bin/CapaWeb/debug/CapaWeb.dll'
    Ejecutar-Dotnet @($dll, '--preparar-usuarios')
    $proceso = Start-Process -FilePath 'dotnet' -ArgumentList @('"' + $dll + '"', '--urls', $url) -WindowStyle Hidden -PassThru `
        -WorkingDirectory (Join-Path $raiz 'CapaWeb') -RedirectStandardOutput (Join-Path $carpeta 'servidor.log') `
        -RedirectStandardError (Join-Path $carpeta 'servidor-error.log')

    $listo = $false
    $limite = (Get-Date).AddSeconds(25)
    do {
        $proceso.Refresh()
        if ($proceso.HasExited) { throw 'El servidor se cerró durante el arranque. Consulta servidor-error.log.' }
        try {
            $respuesta = Invoke-WebRequest "$url/_qa/instancia/$instancia" -UseBasicParsing -TimeoutSec 2 -MaximumRedirection 0
            $listo = $respuesta.StatusCode -eq 204
        } catch { Start-Sleep -Milliseconds 250 }
    } until ($listo -or (Get-Date) -gt $limite)
    if (!$listo) { throw 'La aplicación web no respondió en el puerto de pruebas.' }

    $argumentos = @('test','PruebasSelenium/PruebasSelenium.csproj','--no-build','--no-restore',
        '--artifacts-path',$compilacion,'--configuration','Debug',
        '--results-directory',$carpeta,'--logger','trx;LogFileName=resultado.trx')
    if ($Caso) { $argumentos += @('--filter', "FullyQualifiedName=PruebasSelenium.Flujos.$Caso") }
    & dotnet @argumentos
    $codigo = $LASTEXITCODE
    if ($codigo -ne 0) { $fallo = "NUnit terminó con código $codigo. Revisa el detalle de los escenarios." }
    if ($codigo -eq 0) {
        [xml]$trx = Get-Content -LiteralPath (Join-Path $carpeta 'resultado.trx') -Raw -Encoding UTF8
        $esperados = if ($Caso) { 1 } else { $casos.Count }
        $registrados = $trx.SelectNodes("//*[local-name()='UnitTestResult']").Count
        $imagenes = @(Get-ChildItem -LiteralPath $capturas -Filter '*.png' -File).Count
        if ($registrados -ne $esperados -or $imagenes -ne $esperados) {
            $codigo = 1
            $fallo = "Se esperaban $esperados resultados y capturas. Se generaron $registrados resultados y $imagenes capturas."
        }
    }
}
catch {
    $codigo = 1
    $fallo = $_.Exception.Message
    Write-Warning $fallo
}
finally {
    if ($proceso -and !$proceso.HasExited) {
        Stop-Process -InputObject $proceso -ErrorAction SilentlyContinue
        [void]$proceso.WaitForExit(5000)
    }
    try {
        if ($crearConfirmado -and $base -cmatch '^Autobuses_QA_[a-f0-9]{32}$') {
            Ejecutar-Sql 'master' @('-Q', "ALTER DATABASE [$base] SET SINGLE_USER WITH ROLLBACK IMMEDIATE`nDROP DATABASE [$base];")
        }
    } catch {
        $codigo = 1
        $fallo = @($fallo, "No se pudo retirar la base de pruebas $base.") -join ' '
        Write-Warning $_
    }
    try {
        if (Test-Path -LiteralPath $compilacion) {
            $ruta = (Resolve-Path -LiteralPath $compilacion).ProviderPath
            $esperada = [IO.Path]::GetFullPath($compilacion)
            if ($ruta -ne $esperada -or
                !$ruta.StartsWith($raiz.TrimEnd('\') + '\', [StringComparison]::OrdinalIgnoreCase) -or
                ((Get-Item -LiteralPath $ruta -Force).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
                throw 'La ruta de compilación no coincide con la salida temporal de las pruebas.'
            }
            Remove-Item -LiteralPath $ruta -Recurse -Force
        }
    } catch {
        Write-Warning "No se pudo retirar la compilación temporal. $($_.Exception.Message)"
    }
    foreach ($nombre in $originales.Keys) {
        [Environment]::SetEnvironmentVariable($nombre, $originales[$nombre])
    }
    Pop-Location
    $inicio.Stop()
    & (Join-Path $PSScriptRoot 'GenerarReporte.ps1') -Carpeta $carpeta -Caso $Caso -Fallo $fallo -Segundos $inicio.Elapsed.TotalSeconds
}
Write-Host "Reporte: $(Join-Path $carpeta 'reporte.html')"
exit $codigo
