#requires -Version 5.1
param(
    [Parameter(Mandatory)][string]$Carpeta,
    [string]$Caso,
    [string]$Fallo,
    [double]$Segundos = 0
)
$ErrorActionPreference = 'Stop'
$casos = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Casos.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$archivoTrx = Join-Path $Carpeta 'resultado.trx'
$resultados = @{}
if (Test-Path -LiteralPath $archivoTrx) {
    [xml]$trx = Get-Content -LiteralPath $archivoTrx -Raw -Encoding UTF8
    foreach ($resultado in $trx.SelectNodes("//*[local-name()='UnitTestResult']")) {
        $resultados[$resultado.testName] = $resultado
    }
}
function Html($texto) { [System.Net.WebUtility]::HtmlEncode([string]$texto) }
$filas = foreach ($escenario in $casos) {
    $id = $escenario.id
    $resultado = $resultados[$id]
    $estado = switch ($resultado.outcome) {
        'Passed' { 'Exitosa' }
        'Failed' { 'Fallida' }
        'NotExecuted' { 'Omitida' }
        default {
            if ($resultado) { 'Omitida' }
            elseif ($Caso -and $Caso -ne $id) { 'Fuera del filtro' }
            else { 'Sin ejecutar' }
        }
    }
    $captura = "capturas/$id.png"
    if (!(Test-Path -LiteralPath (Join-Path $Carpeta $captura))) { $captura = '' }
    $obtenido = switch ($estado) {
        'Exitosa' { "Se verificó el resultado esperado: $($escenario.esperado)" }
        { $_ -in 'Fallida','Omitida' } {
            if ($resultado.ErrorInfo) { [string]$resultado.ErrorInfo.Message }
            elseif ($resultado.Output.ErrorInfo) { [string]$resultado.Output.ErrorInfo.Message }
            elseif ($resultado.Output.StdOut) { [string]$resultado.Output.StdOut }
            else { [string]$resultado.outcome }
        }
        default { '' }
    }
    [pscustomobject]@{
        Id=$id; Historia=$escenario.historia; Criterios=($escenario.criterios -join ', '); Escenario=$escenario.nombre
        Tipo=$escenario.tipo; Metodo="PruebasSelenium/Flujos.cs :: $id"; Esperado=$escenario.esperado
        Obtenido=$obtenido; Estado=$estado; Duracion=[string]$resultado.duration; Evidencia=$captura
    }
}
$filas | Export-Csv -LiteralPath (Join-Path $Carpeta 'trazabilidad.csv') -NoTypeInformation -Encoding utf8
$realizadas = @($filas | Where-Object Estado -in 'Exitosa','Fallida','Omitida')
$exitosas = @($filas | Where-Object Estado -eq 'Exitosa').Count
$fallidas = @($filas | Where-Object Estado -eq 'Fallida').Count
$omitidas = @($filas | Where-Object Estado -eq 'Omitida').Count
$pendientes = @($filas | Where-Object Estado -eq 'Sin ejecutar').Count
$evidencias = @($filas | Where-Object Evidencia -ne '').Count
$erroresInfra = if ($Fallo) { "<p class='error' role='alert'>$(Html $Fallo)</p>" } else { '' }
$tabla = foreach ($fila in $filas | Where-Object Estado -ne 'Fuera del filtro') {
    $link = if ($fila.Evidencia) { "<a href='$(Html $fila.Evidencia)'>Ver captura PNG</a>" } else { 'Sin captura' }
    "<tr><th scope='row'>$(Html $fila.Historia)<br>$(Html $fila.Id)</th><td>$(Html $fila.Escenario)<br><small>$(Html $fila.Tipo)</small></td><td>$(Html $fila.Estado)<br>$(Html $fila.Duracion)</td><td>$(Html $fila.Esperado)</td><td>$(Html $fila.Obtenido)</td><td>$link</td></tr>"
}
$html = @"
<!doctype html>
<html lang="es">
<head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><title>Pruebas del Sistema de Control de Autobuses</title>
<style>body{font:16px system-ui,sans-serif;background:#f1f6f6;color:#18383b;margin:clamp(1rem,4vw,3rem)}table{width:100%;border-collapse:collapse;background:white}th,td{padding:.65rem;border:1px solid #bed2d4;text-align:left;vertical-align:top}thead{background:#0d5356;color:#fff} .error{background:#fee5e5;padding:1rem}a{color:#07578b} .tabla{overflow:auto}</style></head>
<body><h1>Reporte de pruebas Selenium</h1><p>$(Html (Split-Path $Carpeta -Leaf))</p>
<p>Total informado por NUnit <strong>$($realizadas.Count)</strong> · Exitosas <strong>$exitosas</strong> · Fallidas <strong>$fallidas</strong> · Omitidas <strong>$omitidas</strong> · Sin ejecutar <strong>$pendientes</strong> · Capturas <strong>$evidencias</strong></p>
<p>Duración del proceso $(Html ([Math]::Round($Segundos,2))) segundos. <a href="trazabilidad.csv">Descargar trazabilidad CSV</a></p>
$erroresInfra
<div class="tabla"><table><thead><tr><th>Id</th><th>Escenario</th><th>Estado</th><th>Esperado</th><th>Obtenido o error</th><th>Evidencia</th></tr></thead>
<tbody>$($tabla -join [Environment]::NewLine)</tbody></table></div></body></html>
"@
Set-Content -LiteralPath (Join-Path $Carpeta 'reporte.html') -Value $html -Encoding utf8
