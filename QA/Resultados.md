# Resultados de Selenium

## Ejecución de verificación del 2 de diciembre de 2026

La versión web se probó con Selenium WebDriver en Microsoft Edge, NUnit y una base temporal de SQL Server. Selenium terminó en 1 minuto y 28 segundos.

| Resultado | Cantidad |
|---|---:|
| Casos ejecutados | 25 |
| Exitosos | 25 |
| Fallidos | 0 |
| Omitidos | 0 |
| Capturas verificadas | 25 |

La ejecución cubrió las siete historias de [Jira](Jira.md). Para consultar las precondiciones, los pasos y los resultados esperados de cada escenario, abre los [casos de prueba](Casos.md) y la [matriz de trazabilidad](Trazabilidad.md).

## Cómo reproducir la ejecución

Desde la raíz del proyecto, ejecuta:

```powershell
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File ./QA/EjecutarPruebas.ps1
```

La terminal indica la carpeta de la ejecución en `.artifacts/qa/`. Abre `reporte.html` para revisar el resultado y las imágenes. Los enlaces del reporte apuntan a la carpeta `capturas/` ubicada junto al HTML. La ejecución también guarda `resultado.trx` y `trazabilidad.csv`.
