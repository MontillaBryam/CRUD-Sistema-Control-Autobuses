# Casos de prueba

Cada escenario empieza con datos independientes en SQL Server. El resultado obtenido, estado, duración y evidencia se escriben al ejecutar la prueba en `reporte.html` y `trazabilidad.csv`.

## CP0101 · Navegar y crear cuenta

**Historia** HU-01 · **Tipo** Camino feliz · **Criterios** A1

**Precondiciones** Sesión cerrada y base vacía de usuarios genéricos.

**Datos** María José, Peña, Prueba@123.

**Pasos**

1. Abre login y pulsa Crear cuenta.
2. Verifica que el campo de clave esté enmascarado.
3. Vuelve a login y abre el registro de nuevo.
4. Envía los campos.

**Resultado esperado** Se puede alternar entre páginas y el registro abre Panel de consulta.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0102 · Duplicado exacto

**Historia** HU-01 · **Tipo** Negativa · **Criterios** R2, A2

**Precondiciones** No hay cuentas genéricas antes del escenario.

**Datos** María José, Peña, Prueba@123 y Prueba@456.

**Pasos**

1. Registra la primera cuenta.
2. Cierra sesión y repite el registro.
3. Comprueba el aviso y usa la segunda clave.

**Resultado esperado** El duplicado muestra Usuario ya registrado. La clave distinta permite crear la cuenta.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0103 · Longitudes de nombre y clave

**Historia** HU-01 · **Tipo** Límite · **Criterios** A2, R1

**Precondiciones** Formulario de registro sin sesión.

**Datos** Nombre con 51 y 50 letras A; clave con 129 y 128 letras A.

**Pasos**

1. Envía el nombre de 51 letras.
2. Prueba 50 letras con clave de 129.
3. Repite con clave de 128.

**Resultado esperado** Se muestran los límites de 50 y 128. Los valores máximos válidos permiten el registro.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0104 · Caracteres y campos obligatorios

**Historia** HU-01 · **Tipo** Negativa · **Criterios** R1

**Precondiciones** Formulario de registro sin sesión.

**Datos** Ana2; Peña-; Prueba!; apellido vacío.

**Pasos**

1. Envía los datos alterando un campo cada vez.
2. Lee el aviso después de cada envío.

**Resultado esperado** Se rechazan el número, el signo en el apellido, el signo en la clave y el apellido vacío.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0201 · Administrador predeterminado

**Historia** HU-02 · **Tipo** Camino feliz · **Criterios** A1

**Precondiciones** Administrador de demostración preparado.

**Datos** admin, apellido vacío, admin123.

**Pasos**

1. Abre el login.
2. Completa nombre y contraseña.
3. Envía el formulario.

**Resultado esperado** Abre Panel de administración y permite navegar a Choferes.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0202 · Acceso genérico

**Historia** HU-02 · **Tipo** Camino feliz · **Criterios** A2

**Precondiciones** Cuenta creada dentro del escenario.

**Datos** María José, Peña, Prueba@123.

**Pasos**

1. Crea la cuenta.
2. Cierra sesión.
3. Inicia sesión con las tres credenciales.

**Resultado esperado** Abre Panel de consulta.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0203 · Contraseña incorrecta

**Historia** HU-02 · **Tipo** Negativa · **Criterios** R1

**Precondiciones** Sesión cerrada.

**Datos** admin, apellido vacío, incorrecta.

**Pasos**

1. Completa los datos.
2. Envía el login.

**Resultado esperado** Muestra Usuario no registrado.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0204 · Credenciales vacías y longitud del nombre

**Historia** HU-02 · **Tipo** Límite · **Criterios** R2

**Precondiciones** Sesión cerrada.

**Datos** Apellido vacío, nombre vacío, clave vacía y nombre de 51 caracteres.

**Pasos**

1. Prueba cada combinación por separado.
2. Lee el mensaje bajo el botón.

**Resultado esperado** Los campos requeridos se rechazan y el nombre de 51 caracteres no permite acceder.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0301 · CRUD de choferes

**Historia** HU-03 · **Tipo** Camino feliz · **Criterios** A1

**Precondiciones** Administrador con catálogo vacío.

**Datos** Andrea Mora, CEDULA-QA, 2000-01-01; edición Ana.

**Pasos**

1. Crea el chofer.
2. Verifica la fila.
3. Edita el nombre.
4. Confirma la baja.

**Resultado esperado** Los cambios se ven en la lista y al eliminar aparece el estado vacío.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0302 · Cédula activa duplicada

**Historia** HU-03 · **Tipo** Negativa · **Criterios** R1

**Precondiciones** Administrador con catálogo vacío.

**Datos** CEDULA-QA repetida.

**Pasos**

1. Crea el primer chofer.
2. Intenta repetir la cédula.
3. Revisa lista y aviso.

**Resultado esperado** Se explica el duplicado de cédula y se conserva una fila.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0303 · Fecha de nacimiento máxima

**Historia** HU-03 · **Tipo** Límite · **Criterios** A2, R2

**Precondiciones** Administrador y reloj del entorno de pruebas.

**Datos** Mañana y hoy.

**Pasos**

1. Envía la fecha de mañana.
2. Repite con la fecha de hoy.

**Resultado esperado** Mañana se rechaza y hoy se guarda.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0401 · CRUD de autobuses

**Historia** HU-04 · **Tipo** Camino feliz · **Criterios** A1

**Precondiciones** Administrador con catálogo vacío.

**Datos** Marca QA, Modelo QA, PLACA-QA, Blanco, 2020; edición Verde.

**Pasos**

1. Crea el autobús.
2. Verifica la lista.
3. Edita el color.
4. Confirma la baja.

**Resultado esperado** El color cambia y la lista se vacía al eliminar.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0402 · Placa activa duplicada

**Historia** HU-04 · **Tipo** Negativa · **Criterios** R1

**Precondiciones** Administrador con catálogo vacío.

**Datos** PLACA-QA repetida.

**Pasos**

1. Crea el primer autobús.
2. Intenta repetir la placa.
3. Revisa el aviso.

**Resultado esperado** Se conserva una fila y el aviso identifica la placa.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0403 · Año máximo del autobús

**Historia** HU-04 · **Tipo** Límite · **Criterios** A2, R2

**Precondiciones** Administrador y reloj del entorno de pruebas.

**Datos** Año actual más uno; año actual.

**Pasos**

1. Envía el año futuro.
2. Repite con el año actual.

**Resultado esperado** El futuro se rechaza y el año actual se guarda.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0501 · CRUD y reactivación de Churchill

**Historia** HU-05 · **Tipo** Camino feliz · **Criterios** A1

**Precondiciones** Administrador con catálogo vacío.

**Datos** Churchill QA, Churchill editada.

**Pasos**

1. Agrega la ruta.
2. Edita su nombre y anota el ID.
3. Da de baja la ruta.
4. Agrega el último nombre de nuevo.

**Resultado esperado** Reaparece una sola ruta con el mismo ID.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0502 · Duplicado y cancelación de baja

**Historia** HU-05 · **Tipo** Negativa · **Criterios** R1

**Precondiciones** Administrador con catálogo vacío.

**Datos** Churchill QA repetida.

**Pasos**

1. Agrega dos veces el nombre.
2. Abre la confirmación de baja.
3. Pulsa Cancelar.

**Resultado esperado** Aparece el aviso y la ruta permanece activa.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0503 · Longitud máxima de ruta

**Historia** HU-05 · **Tipo** Límite · **Criterios** A2, R2

**Precondiciones** Administrador con catálogo vacío.

**Datos** 101 y 100 letras R.

**Pasos**

1. Envía el nombre de 101 caracteres.
2. Repite con 100.

**Resultado esperado** El primero se rechaza y el segundo se muestra en la lista.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0601 · Crear y finalizar asignación

**Historia** HU-06 · **Tipo** Camino feliz · **Criterios** A1

**Precondiciones** Administrador y un recurso disponible de cada tipo.

**Datos** Andrea Mora, PLACA-QA, Churchill QA.

**Pasos**

1. Selecciona los tres recursos.
2. Guarda.
3. Finaliza la asignación.

**Resultado esperado** Pasa de Activa a Finalizada y vuelve la ruta al selector.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0602 · Bloquear recursos ocupados

**Historia** HU-06 · **Tipo** Negativa · **Criterios** R1

**Precondiciones** Administrador y recursos sin asignar al inicio.

**Datos** La misma combinación de chofer, autobús y ruta.

**Pasos**

1. Crea la asignación.
2. Comprueba que los recursos no se ofrecen.
3. Simula una selección anterior a la reserva y envía.

**Resultado esperado** Se rechaza el guardado y permanece una asignación.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0603 · Disponibilidad de cero y un recurso por tipo

**Historia** HU-06 · **Tipo** Límite · **Criterios** A2, R2

**Precondiciones** Administrador con catálogos vacíos.

**Datos** Selección 0, después un recurso de cada tipo.

**Pasos**

1. Intenta guardar sin recursos.
2. Prepara una combinación válida.
3. Selecciona y guarda.

**Resultado esperado** Se rechaza la selección 0 y se acepta la combinación válida.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0604 · Editar y eliminar asignación

**Historia** HU-06 · **Tipo** Camino feliz · **Criterios** A2

**Precondiciones** Administrador y recursos disponibles.

**Datos** La combinación de prueba.

**Pasos**

1. Crea una asignación.
2. Abre Editar y guarda los valores seleccionados.
3. Elimina la fila.

**Resultado esperado** El cambio se guarda, la fila desaparece y la ruta se libera.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0605 · Baja relacionada y reactivación

**Historia** HU-06 · **Tipo** Camino feliz · **Criterios** A3

**Precondiciones** Administrador y recursos disponibles.

**Datos** Churchill QA asignada.

**Pasos**

1. Crea la asignación.
2. Da de baja la ruta.
3. Reactívala por nombre.
4. Consulta asignaciones.

**Resultado esperado** El listado sigue vacío y la ruta queda disponible.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0701 · Consultar con rol genérico

**Historia** HU-07 · **Tipo** Camino feliz · **Criterios** A1, R1

**Precondiciones** Ruta y asignación activa preparadas en SQL de pruebas.

**Datos** Churchill QA, cuenta genérica.

**Pasos**

1. Registra la cuenta.
2. Abre Ver rutas.
3. Abre Ver asignaciones.
4. Revisa que no aparezcan los controles de gestión.

**Resultado esperado** Se ven la ruta y la asignación. Los controles de gestión están ocultos.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0702 · Permisos de servidor

**Historia** HU-07 · **Tipo** Negativa · **Criterios** R1

**Precondiciones** Sesión genérica.

**Datos** URL de choferes y de edición; POST Finalizar con token válido.

**Pasos**

1. Abre las direcciones de gestión.
2. Envía una solicitud de finalización autenticada.
3. Verifica el estado HTTP.

**Resultado esperado** El servidor deniega los accesos. El POST devuelve 403.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

## CP0703 · Listado de asignaciones vacío

**Historia** HU-07 · **Tipo** Límite · **Criterios** A2

**Precondiciones** Sesión genérica y cero asignaciones.

**Datos** Base de prueba sin asignaciones.

**Pasos**

1. Abre Ver asignaciones.
2. Verifica el mensaje y el conteo de filas.

**Resultado esperado** Se muestra No hay asignaciones y cero filas.

**Resultado obtenido, estado y evidencia** Consulta la fila de este caso en el reporte de la ejecución.

