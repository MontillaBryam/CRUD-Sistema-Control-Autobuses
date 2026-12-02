# Historias de usuario · Sistema de Control de Autobuses

Las tres épicas agrupan siete historias con sus criterios de aceptación y rechazo, casos de prueba y subtareas de verificación. El [archivo CSV](Jira.csv) contiene la misma jerarquía en formato compatible con Jira. La [matriz de trazabilidad](Trazabilidad.md) vincula los criterios con las pruebas automatizadas.

### Épica · Identidad y acceso

#### HU-01 · Registrar cuenta

Como visitante, quiero registrarme con nombre, apellido y contraseña, para entrar como usuario genérico.

**Prioridad** Alta

**Aceptación**

- A1. Acepta letras, espacios, tildes y ñ, y permite @ en la clave. El campo de clave es de tipo contraseña. La navegación entre formularios funciona y el alta inicia sesión como genérico.
- A2. Acepta hasta 50 caracteres en nombre o apellido y hasta 128 en la clave. Permite el mismo nombre completo con una contraseña distinta.

**Rechazo**

- R1. Rechaza campos vacíos, números o signos en los nombres y signos distintos de @ en la contraseña. Los valores superiores a los límites no se guardan.
- R2. Rechaza la combinación exacta existente y muestra «Usuario ya registrado».

**Casos**

- CP0101 · Navegar y crear cuenta
- CP0102 · Duplicado exacto
- CP0103 · Longitudes de nombre y clave
- CP0104 · Caracteres y campos obligatorios

**Subtareas**

- Revisar interfaz y permisos. Verificar el formulario, las validaciones y los permisos de esta historia.
- Ejecutar escenarios Selenium. Ejecutar y revisar CP0101, CP0102, CP0103, CP0104.
- Vincular resultados. Adjuntar el reporte, las capturas y los defectos confirmados.

#### HU-02 · Iniciar sesión

Como usuario, quiero acceder con mis credenciales, para llegar al panel correspondiente.

**Prioridad** Alta

**Aceptación**

- A1. admin con apellido vacío y la clave de demostración accede al panel administrativo.
- A2. Las tres credenciales correctas de una cuenta genérica permiten acceder al panel de consulta.

**Rechazo**

- R1. Una clave incorrecta muestra «Usuario no registrado».
- R2. Rechaza credenciales vacías, incluido el apellido de un usuario genérico, y nombres de más de 50 caracteres.

**Casos**

- CP0201 · Administrador predeterminado
- CP0202 · Acceso genérico
- CP0203 · Contraseña incorrecta
- CP0204 · Credenciales vacías y longitud del nombre

**Subtareas**

- Revisar interfaz y permisos. Verificar el formulario, las validaciones y los permisos de esta historia.
- Ejecutar escenarios Selenium. Ejecutar y revisar CP0201, CP0202, CP0203, CP0204.
- Vincular resultados. Adjuntar el reporte, las capturas y los defectos confirmados.

### Épica · Catálogos operativos

#### HU-03 · Gestionar choferes

Como administrador, quiero crear, consultar, editar y eliminar choferes, para mantener actualizados los conductores.

**Prioridad** Alta

**Aceptación**

- A1. Un chofer guardado aparece en la lista, se puede editar y desaparece al confirmar su baja.
- A2. La fecha de hoy es válida.

**Rechazo**

- R1. Rechaza una cédula activa duplicada con un aviso en pantalla y conserva un solo registro.
- R2. Rechaza fechas posteriores a hoy.

**Casos**

- CP0301 · CRUD de choferes
- CP0302 · Cédula activa duplicada
- CP0303 · Fecha de nacimiento máxima

**Subtareas**

- Revisar interfaz y permisos. Verificar el formulario, las validaciones y los permisos de esta historia.
- Ejecutar escenarios Selenium. Ejecutar y revisar CP0301, CP0302, CP0303.
- Vincular resultados. Adjuntar el reporte, las capturas y los defectos confirmados.

#### HU-04 · Gestionar autobuses

Como administrador, quiero crear, consultar, editar y eliminar autobuses, para mantener actualizada la flota.

**Prioridad** Alta

**Aceptación**

- A1. Un autobús guardado aparece en la lista, se puede editar y desaparece al confirmar su baja.
- A2. El año actual es válido.

**Rechazo**

- R1. Rechaza una placa activa duplicada con un aviso en pantalla y conserva un solo registro.
- R2. Rechaza un año posterior al actual.

**Casos**

- CP0401 · CRUD de autobuses
- CP0402 · Placa activa duplicada
- CP0403 · Año máximo del autobús

**Subtareas**

- Revisar interfaz y permisos. Verificar el formulario, las validaciones y los permisos de esta historia.
- Ejecutar escenarios Selenium. Ejecutar y revisar CP0401, CP0402, CP0403.
- Vincular resultados. Adjuntar el reporte, las capturas y los defectos confirmados.

#### HU-05 · Gestionar rutas

Como administrador, quiero crear, consultar, editar y eliminar rutas, para mantener disponibles los recorridos vigentes.

**Prioridad** Alta

**Aceptación**

- A1. Una ruta guardada se puede consultar, editar y dar de baja. Agregar el nombre de una ruta dada de baja reactiva su registro original.
- A2. Acepta exactamente 100 caracteres en el nombre.

**Rechazo**

- R1. Rechaza el nombre de una ruta activa y mantiene el registro si se cancela la baja.
- R2. Rechaza un nombre de 101 caracteres con un aviso.

**Casos**

- CP0501 · CRUD y reactivación de Churchill
- CP0502 · Duplicado y cancelación de baja
- CP0503 · Longitud máxima de ruta

**Subtareas**

- Revisar interfaz y permisos. Verificar el formulario, las validaciones y los permisos de esta historia.
- Ejecutar escenarios Selenium. Ejecutar y revisar CP0501, CP0502, CP0503.
- Vincular resultados. Adjuntar el reporte, las capturas y los defectos confirmados.

### Épica · Asignaciones y consulta

#### HU-06 · Gestionar asignaciones

Como administrador, quiero asignar y liberar choferes, autobuses y rutas, para organizar el servicio sin reservas dobles.

**Prioridad** Alta

**Aceptación**

- A1. Una asignación nace activa. Finalizarla la deja visible como finalizada y devuelve sus recursos al selector.
- A2. Una sola combinación válida permite guardar. Una asignación existente se puede editar y eliminar.
- A3. Dar de baja una ruta elimina sus asignaciones. Reactivar esa ruta conserva disponible el recurso.

**Rechazo**

- R1. Los recursos ocupados no aparecen en el selector y una selección que quedó desactualizada se rechaza al guardar.
- R2. Sin una selección válida de chofer, autobús o ruta no se crea la asignación.

**Casos**

- CP0601 · Crear y finalizar asignación
- CP0602 · Bloquear recursos ocupados
- CP0603 · Disponibilidad de cero y un recurso por tipo
- CP0604 · Editar y eliminar asignación
- CP0605 · Baja relacionada y reactivación

**Subtareas**

- Revisar interfaz y permisos. Verificar el formulario, las validaciones y los permisos de esta historia.
- Ejecutar escenarios Selenium. Ejecutar y revisar CP0601, CP0602, CP0603, CP0604, CP0605.
- Vincular resultados. Adjuntar el reporte, las capturas y los defectos confirmados.

#### HU-07 · Consultar asignaciones y aplicar permisos

Como usuario genérico, quiero consultar rutas y asignaciones desde la web, para informarme con permisos de solo lectura.

**Prioridad** Alta

**Aceptación**

- A1. El usuario genérico ve nombres de rutas y asignaciones en modo de consulta.
- A2. Sin asignaciones, se muestra un aviso y la tabla tiene cero filas.

**Rechazo**

- R1. El usuario genérico no ve acciones de gestión. Los accesos directos a edición y las solicitudes de escritura se rechazan con 403.

**Casos**

- CP0701 · Consultar con rol genérico
- CP0702 · Permisos de servidor
- CP0703 · Listado de asignaciones vacío

**Subtareas**

- Revisar interfaz y permisos. Verificar el formulario, las validaciones y los permisos de esta historia.
- Ejecutar escenarios Selenium. Ejecutar y revisar CP0701, CP0702, CP0703.
- Vincular resultados. Adjuntar el reporte, las capturas y los defectos confirmados.

