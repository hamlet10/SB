# Sistema de Gestión de Pagos de Empleados
### Superintendencia de Bancos — República Dominicana

Aplicación web full-stack para calcular los pagos semanales de los empleados de una
compañía, administrar su información, generar reportes con el desglose del cálculo y
mantener el listado de entidades gubernamentales de la República Dominicana.

| | |
|---|---|
| **Backend** | .NET 8 · ASP.NET Core Web API · Entity Framework Core 8 |
| **Frontend** | React 19 + TypeScript (Vite) |
| **Base de datos** | SQL Server (empleados y usuarios) · archivo de texto plano (entidades gubernamentales) |
| **Arquitectura** | Onion Architecture con la nomenclatura `[SB].[NombreProyecto].[Capa]` |
| **Seguridad** | JWT (`Authorization: Bearer`) con permisos por rol |
| **Logs** | Serilog (consola + archivo, con identificador de correlación) |
| **Documentación** | Swagger con autorización Bearer integrada |

---

## 1. Ejecución rápida

Requisitos: **.NET SDK 8** (o superior) y **Node.js 20+**. No hace falta instalar un motor
de base de datos para probar la solución: viene configurada con un proveedor de archivo
local. Vea la sección 4 para conectarla a SQL Server.

### 1.0 Arranque con un solo comando

Los scripts `iniciar.ps1` (Windows) e `iniciar.sh` (Git Bash, Linux y macOS) verifican los
requisitos, instalan las dependencias del frontend si faltan, levantan los dos proyectos y
esperan a que la API responda antes de abrir la aplicación web.

```powershell
.\iniciar.ps1
```

```bash
./iniciar.sh
```

Opciones disponibles en ambos: iniciar solo un proyecto (`-SoloBackend` / `--solo-backend`,
`-SoloFrontend` / `--solo-frontend`) y cambiar los puertos (`-PuertoApi` / `--puerto-api`,
`-PuertoWeb` / `--puerto-web`). En PowerShell, `-SinNavegador` evita abrir el navegador.
Ctrl+C detiene ambos proyectos. Las secciones siguientes describen el arranque manual.

### 1.1 Backend

```bash
cd src/SB.GestionPagos.Api
dotnet run
```

- API: <http://localhost:5080>
- Swagger: <http://localhost:5080/swagger>

Al arrancar, la aplicación crea el esquema y siembra los usuarios y los empleados de
ejemplo automáticamente. La siembra es idempotente: reiniciar no duplica registros.

### 1.2 Frontend

En otra terminal:

```bash
cd sb-gestion-pagos-web
npm install
npm run dev
```

- Aplicación web: <http://localhost:5173>

La URL de la API se configura en `sb-gestion-pagos-web/.env` (`VITE_URL_API`).

### 1.3 Credenciales iniciales

| Usuario | Contraseña | Rol | Permisos |
|---|---|---|---|
| `administrador` | `Admin*2025` | Administrador | Consulta, crea, edita y elimina empleados, entidades y usuarios |
| `usuario` | `Usuario*2025` | Usuario | Consulta empleados y entidades, y genera reportes |

### 1.4 Pruebas unitarias

```bash
dotnet test
```

---

## 2. Arquitectura

Onion Architecture con las cuatro capas que nombra la normativa de la SB, más un
proyecto de presentación que actúa como host y raíz de composición.

```
SB.GestionPagos.sln
├── src/
│   ├── SB.GestionPagos.Domain           Entidades, jerarquía de empleados, reglas de cálculo
│   ├── SB.GestionPagos.Application      Contratos (puertos), DTOs y excepciones de caso de uso
│   ├── SB.GestionPagos.Services         Orquestación de los casos de uso
│   ├── SB.GestionPagos.Infrastructure   EF Core, repositorios, archivo plano, JWT, hashing
│   └── SB.GestionPagos.Api              Controladores, middleware, Swagger, JWT
├── tests/
│   └── SB.GestionPagos.Tests            Pruebas unitarias y de integración
├── sb-gestion-pagos-web/                Frontend React + TypeScript
├── database/                            Scripts .sql (esquema y datos de ejemplo)
└── recursos/                            Logo, ícono y listado de entidades gubernamentales
```

**Dirección de las dependencias** — todas apuntan hacia el dominio:

```
Api ──► Services ──► Application ──► Domain
 │                        ▲
 └──► Infrastructure ─────┘
```

El **Dominio no referencia ningún paquete de infraestructura**: su archivo de proyecto no
tiene una sola dependencia externa. La Infraestructura y los Servicios implementan los
contratos declarados en Aplicación, y solo `Program.cs` los conoce a todos.

### 2.1 Patrones aplicados

| Patrón | Dónde |
|---|---|
| Repository | `IRepositorioEmpleados`, `IRepositorioUsuarios`, `IRepositorioEntidadesGubernamentales` |
| Unit of Work | `IUnidadDeTrabajo` sobre el seguimiento de cambios de EF Core |
| Strategy + Factory | `IDefinicionTipoEmpleado` y `IRegistroTiposEmpleado` |
| DTO / Mapper | `Dtos/` y `Services/Mapeadores/` |
| Inyección de dependencias | `RegistroServicios` y `RegistroInfraestructura` |
| Middleware | Manejo global de excepciones y correlación de solicitudes |

---

## 3. Cómo se cumple el requisito de escalabilidad (RNF-02)

El requisito pide poder **agregar nuevos tipos de empleado y cálculos sin modificar el
código existente**. La solución lo resuelve por polimorfismo, no con un `switch`:

1. **El cálculo vive en la entidad.** `Empleado` declara
   `public abstract DetallePagoSemanal CalcularPagoSemanal()`. Cada tipo la implementa con
   su propia fórmula y devuelve además el desglose por conceptos.

2. **La captura la describe cada tipo.** `IDefinicionTipoEmpleado` publica los campos que
   ese tipo necesita (clave, etiqueta, naturaleza, límites y texto de ayuda), y sabe
   construir la entidad y leer sus valores.

3. **El catálogo se arma solo.** `RegistroTiposEmpleado` recibe por inyección todas las
   definiciones registradas y las indexa. No conoce ningún tipo en concreto.

4. **La interfaz se construye sola.** El endpoint `GET /api/tipos-empleado` publica esos
   metadatos y el formulario de React se genera a partir de ellos.

5. **La base de datos se configura sola.** `ContextoBaseDatos` descubre por reflexión las
   subclases de `Empleado` y sus valores de discriminador.

**Resultado:** agregar un quinto tipo de empleado son dos clases nuevas y **una línea** en
`RegistroServicios.RegistrarTiposEmpleado`. Ni el dominio existente, ni los servicios, ni
los controladores, ni el frontend cambian.

Esto no es una afirmación de diseño: está **verificado por pruebas**. El archivo
`tests/SB.GestionPagos.Tests/Extensibilidad/NuevoTipoEmpleadoTests.cs` define un quinto
tipo ("Por Proyecto") que no existe en el código de producción, lo registra con esa única
línea y comprueba que el sistema lo publica, lo construye y lo calcula correctamente.

---

## 4. Base de datos

### 4.1 Decisión: dos almacenes, uno por dominio

La prueba técnica pide SQL Server con Entity Framework Core; las especificaciones de la
API piden que "la base de datos utilizada **para este propósito**" (el mantenimiento de
entidades gubernamentales) sea un archivo de texto plano dentro del proyecto. Se cumplen
ambas exigencias asignando cada almacén a su dominio:

| Datos | Almacén |
|---|---|
| Empleados, usuarios y nómina | SQL Server con EF Core (migraciones versionadas) |
| Entidades gubernamentales (181 registros) | `src/SB.GestionPagos.Infrastructure/Data/entidades-gubernamentales.json` |

### 4.2 Conectar SQL Server

La cadena de conexión vive en `AppSettings.json`, como exige la normativa. Cambie el
proveedor y ejecute:

```jsonc
// src/SB.GestionPagos.Api/AppSettings.json
"ProveedorBaseDatos": "SqlServer",
"ConnectionStrings": {
  "ConexionPrincipal": "Server=localhost;Database=SB_GestionPagos;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
}
```

Con `SqlServer` la aplicación **aplica las migraciones automáticamente** al arrancar. Si
prefiere hacerlo a mano:

```bash
dotnet tool restore
dotnet dotnet-ef database update --project src/SB.GestionPagos.Infrastructure --startup-project src/SB.GestionPagos.Api
```

### 4.3 Scripts SQL

Alternativa a las migraciones, en la carpeta `database/`:

| Script | Contenido |
|---|---|
| `01-crear-esquema.sql` | Crea tablas, índices y la tabla de historial de migraciones. Es idempotente. |
| `02-datos-ejemplo.sql` | Inserta los dos usuarios y siete empleados de ejemplo, e incluye una consulta que recalcula el pago en SQL para contrastarlo con la API. |

Las contraseñas del script están derivadas con el mismo algoritmo que usa la aplicación
(PBKDF2-SHA256, 100,000 iteraciones, sal de 16 bytes por usuario), por lo que el inicio de
sesión funciona igual si la base se puebla con los scripts.

### 4.4 Proveedor de respaldo para evaluar sin infraestructura

Por defecto el proyecto viene con `"ProveedorBaseDatos": "Sqlite"`, que guarda los datos en
un archivo local dentro del propio proyecto. Existe solo para que la solución se pueda
ejecutar y evaluar sin instalar un motor de base de datos; **SQL Server es el proveedor
objetivo** y es el que tiene las migraciones versionadas. El cambio es una línea de
configuración porque toda la persistencia está detrás de los repositorios.

### 4.5 Modelo de datos

Los empleados se persisten con la estrategia **una tabla por jerarquía**: la tabla
`Empleados` tiene los campos comunes, la columna discriminadora `TipoEmpleado` y las
columnas propias de cada tipo. Los tipos hermanos que comparten un concepto (las ventas
brutas del empleado por comisión y del asalariado por comisión) **comparten la misma
columna**, en lugar de duplicarla.

Índices creados para sostener los filtros de la pantalla de consulta:

| Índice | Propósito |
|---|---|
| `IX_Empleados_NumeroSeguroSocial` (único) | Unicidad del identificador del empleado |
| `IX_Empleados_Departamento` | Filtro por departamento |
| `IX_Empleados_Estado` | Filtro por estado |
| `IX_Empleados_Nombre` | Búsqueda por apellido y nombre |
| `IX_Usuarios_NombreUsuario` (único) | Autenticación |

El filtrado, el conteo y la paginación se resuelven en el motor de base de datos: la
consulta se compone sobre `IQueryable` y se traduce a SQL, sin traer el conjunto completo a
memoria.

---

## 5. Fórmulas de cálculo (RF-03)

| Tipo | Fórmula |
|---|---|
| Asalariado | `pago = salarioSemanal` |
| Por Horas (≤ 40 h) | `pago = sueldoPorHora × horasTrabajadas` |
| Por Horas (> 40 h) | `pago = (sueldoPorHora × 40) + (sueldoPorHora × 1.5 × (horasTrabajadas − 40))` |
| Por Comisión | `pago = ventasBrutas × tarifaComision` |
| Asalariado por Comisión | `pago = (ventasBrutas × tarifaComision) + salarioBase + (salarioBase × 0.10)` |

Ningún literal aparece en el código. Todos son constantes con nombre en
`SB.GestionPagos.Domain/Comun/ConstantesCalculoPago.cs`:

```csharp
public const decimal HORAS_SEMANALES_REGULARES     = 40m;
public const decimal FACTOR_HORAS_EXTRA            = 1.5m;
public const decimal PORCENTAJE_BONO_SALARIO_BASE  = 0.10m;
public const int     DECIMALES_MONTO_MONETARIO     = 2;
```

Cada cálculo devuelve además su **desglose**, que es lo que permite al reporte mostrar el
detalle por tipo de contrato en lugar de solo el monto final.

---

## 6. API

Todos los endpoints salvo el inicio de sesión requieren `Authorization: Bearer <token>`.

| Método | Ruta | Rol | Descripción |
|---|---|---|---|
| POST | `/api/autenticacion/iniciar-sesion` | Anónimo | Valida credenciales y emite el token |
| GET | `/api/autenticacion/perfil` | Autenticado | Datos del usuario del token |
| GET | `/api/tipos-empleado` | Autenticado | Tipos disponibles y sus campos de captura |
| GET | `/api/empleados` | Autenticado | Listado con filtros por nombre, departamento, estado y tipo |
| GET | `/api/empleados/departamentos` | Autenticado | Departamentos existentes |
| GET | `/api/empleados/{id}` | Autenticado | Empleado con su pago y desglose |
| POST | `/api/empleados` | Administrador | Crea un empleado |
| PUT | `/api/empleados/{id}` | Administrador | Actualiza y recalcula el pago |
| DELETE | `/api/empleados/{id}` | Administrador | Elimina un empleado |
| GET | `/api/reportes/semanal` | Autenticado | Reporte semanal con desglose y totales por tipo |
| GET | `/api/reportes/semanal/exportar` | Autenticado | Descarga el reporte como archivo separado por comas |
| GET | `/api/entidades-gubernamentales` | Autenticado | Listado filtrado y paginado |
| GET | `/api/entidades-gubernamentales/catalogos` | Autenticado | Catálogos de apoyo para los filtros |
| POST/PUT/DELETE | `/api/entidades-gubernamentales` | Administrador | Mantenimiento sobre el archivo plano |
| GET/POST/PUT/DELETE | `/api/usuarios` | Administrador | Gestión de usuarios y roles |

### 6.1 Campos dinámicos por tipo de empleado

Los datos propios de cada tipo viajan en `valoresEspecificos`, cuyas claves publica
`GET /api/tipos-empleado`. Así el contrato no cambia al agregar un tipo nuevo:

```jsonc
POST /api/empleados
{
  "claveTipo": "PorHoras",
  "primerNombre": "Ana",
  "apellidoPaterno": "Reyes",
  "numeroSeguroSocial": "001-0000004",
  "departamento": "Operaciones",
  "estado": "Activo",
  "valoresEspecificos": { "sueldoPorHora": 500, "horasTrabajadas": 46 }
}
```

Respuesta (extracto):

```jsonc
{
  "pagoSemanal": 24500.00,
  "conceptosPago": [
    { "descripcion": "Horas regulares", "formula": "40.00 h x RD$ 500.00",           "monto": 20000.00 },
    { "descripcion": "Horas extra",     "formula": "6.00 h x RD$ 500.00 x 1.50",     "monto": 4500.00  }
  ]
}
```

### 6.2 Errores

Todas las respuestas de error comparten el mismo formato, producido por el middleware
global (`MiddlewareManejoExcepciones`):

```jsonc
{
  "codigoEstado": 400,
  "mensaje": "Los valores especificos del tipo de empleado no son validos.",
  "identificadorCorrelacion": "0HNOD2MDT0AFQ:00000001",
  "errores": { "horasTrabajadas": ["El campo 'Horas trabajadas' es obligatorio para el tipo Por Horas."] }
}
```

| Excepción | HTTP |
|---|---|
| `ExcepcionValidacion`, `ExcepcionReglaDominio` | 400 |
| `ExcepcionAutenticacion` | 401 |
| Rol insuficiente | 403 |
| `ExcepcionRecursoNoEncontrado` | 404 |
| `ExcepcionConflicto` | 409 |
| Cualquier otra | 500 (sin exponer detalles internos) |

El `identificadorCorrelacion` es el mismo valor que viaja en la cabecera
`X-Identificador-Correlacion` y que aparece en cada línea del log, de modo que una
incidencia reportada por un usuario se puede rastrear de punta a punta.

---

## 7. Seguridad

- **JWT firmado** (HMAC-SHA256) con emisor, audiencia, vigencia y `ClockSkew` en cero.
- **Contraseñas derivadas con PBKDF2-SHA256**, 100,000 iteraciones y sal aleatoria por
  usuario. Nunca se almacena ni se registra la contraseña en claro.
- **Comparación en tiempo fijo** (`CryptographicOperations.FixedTimeEquals`).
- **Autorización por rol** con `[Authorize(Roles = ...)]` en las operaciones de escritura.
- **Validación en las dos capas**: anotaciones de datos en los DTOs, invariantes en las
  entidades de dominio y validación en línea en los formularios de React.
- **CORS restringido** a los orígenes declarados en `AppSettings.json`.

> La clave de firma incluida en `AppSettings.json` es de desarrollo. En un entorno real
> debe provenir de un almacén de secretos o de una variable de entorno.

---

## 8. Logging (RF-08)

Serilog escribe a consola y a `src/SB.GestionPagos.Api/Logs/sb-gestion-pagos-<fecha>.log`
con rotación diaria y retención de 30 archivos. Se registran:

- cada solicitud HTTP con su ruta, código de estado y duración (`UseSerilogRequestLogging`);
- las operaciones de negocio (altas, cambios y bajas de empleados, entidades y usuarios);
- los intentos de inicio de sesión, exitosos y fallidos;
- las consultas SQL que emite EF Core;
- las excepciones, con su traza y el identificador de correlación.

Toda la configuración vive en `AppSettings.json`, así que los destinos y los niveles se
cambian sin recompilar.

---

## 9. Interfaz

Construida sobre la maqueta entregada, con la paleta institucional:
azul `rgba(13, 48, 72, .9)`, gris `rgba(237, 240, 247)`, acento naranja del ícono
(`#d9480f`), logo y `home.svg` tomados de `recursos/`.

| Pantalla | Contenido |
|---|---|
| **Inicio** | Resumen de la nómina de la semana, distribución por tipo y fórmulas vigentes |
| **Consulta** | Listado con filtros por nombre, departamento, estado y tipo; desglose expandible; editar y eliminar |
| **Crear registro** | Formulario que cambia sus campos según el tipo, y muestra el pago calculado al guardar |
| **Reporte semanal** | Reporte con desglose por empleado, totales por tipo y exportación |
| **Entidades gubernamentales** | Mantenimiento del catálogo de 181 entidades |
| **Usuarios** | Gestión de usuarios y roles (solo administrador) |

El **CRUD completo se ejecuta desde la capa visual**, como exige `Instrucciones.txt`. El
menú se adapta al rol: quien entra como `usuario` no ve "Crear registro" ni "Usuarios", y
tampoco los botones de editar y eliminar.

---

## 10. Pruebas

`dotnet test` ejecuta **35 pruebas**, todas en verde:

| Archivo | Qué cubre |
|---|---|
| `Dominio/CalculoPagoSemanalTests.cs` | Las cuatro fórmulas, el corte exacto de las 40 horas, el desglose y las invariantes del dominio |
| `Extensibilidad/NuevoTipoEmpleadoTests.cs` | Que un quinto tipo de empleado funcione sin tocar el código existente (RNF-02) |
| `Servicios/ServicioEmpleadosTests.cs` | Alta, actualización con recálculo, unicidad, filtros y paginación |
| `Servicios/ServicioReportesTests.cs` | Semana de lunes a domingo, desglose, totales, exportación y el límite de rendimiento |
| `Seguridad/SeguridadTests.cs` | Derivación y verificación de contraseñas, emisión del token y rechazo de credenciales inválidas |

Las pruebas de servicios corren contra una base de datos relacional efímera en memoria, así
que ejercitan también el mapeo de EF Core y la traducción de los filtros a SQL.

**Rendimiento (RNF-04):** `GenerarReporteSemanalAsync_ProcesaMilEmpleadosEnMenosDeDosSegundos`
siembra 1,000 empleados y falla si el reporte tarda más de dos segundos.

---

## 11. Cumplimiento de la normativa de desarrollo

### 11.1 Nomenclatura

| # | Regla | Cómo se cumple |
|---|---|---|
| 1-4 | Clases, métodos, enums y propiedades en PascalCase | En toda la solución |
| 5-6 | Variables locales y parámetros en camelCase | En toda la solución |
| 7 | Constantes en MAYÚSCULA | `HORAS_SEMANALES_REGULARES`, `ROL_ADMINISTRADOR`, `NOMBRE_TABLA`, … |
| 8 | Interfaces con `I` inicial | `IRepositorioEmpleados`, `IServicioEmpleados`, `IDefinicionTipoEmpleado`, … |
| 9 | Sin abreviaturas | `identificador` en vez de `id`, `cancelacion` en vez de `ct`, `constructorModelo` en vez de `mb` |
| 10 | Sin números mágicos | `ConstantesCalculoPago`, `ConstantesEmpleado`, `ConstantesPaginacion`, `ConstantesSeguridad` |
| 11 | Cadenas de conexión en `AppSettings.json` | No hay ninguna cadena embebida en el código |

### 11.2 Mantenimiento de entidades gubernamentales (RF-07)

- Los **181 registros** del archivo `recursos/ListaEntidadesGubernamentales.xlsx` se
  convirtieron a `src/SB.GestionPagos.Infrastructure/Data/entidades-gubernamentales.json`,
  conservando las cuatro columnas: nombre, categoría, poder del estado y sector.
- Es un **mantenimiento completo**: consulta con filtros y paginación, alta, edición y baja.
- Las escrituras se serializan con un semáforo y se hacen sobre un archivo temporal que
  luego reemplaza al original, para que una interrupción no lo deje a medio escribir.

---

## 12. Decisiones sobre las ambigüedades de los documentos

Los dos documentos fuente tienen fechas distintas (07/2024 y 07/2025) y se contradicen en
varios puntos. Estas son las decisiones tomadas:

| # | Ambigüedad | Decisión |
|---|---|---|
| D-01 | La prueba pide SQL Server; las especificaciones piden archivo de texto plano | **Ambas, por dominio.** La especificación dice "la base de datos utilizada *para este propósito*", refiriéndose al mantenimiento de entidades. Entidades en JSON plano; empleados y usuarios en SQL Server. |
| D-02 | `departamento` y `estado` se exigen como filtros pero no figuran en la captura | Se agregan como **campos comunes** de la clase base `Empleado`. `estado` es un enum `Activo`/`Inactivo`; `departamento` es texto con sugerencias de los valores ya existentes. |
| D-03 | "Empleado por Horas" omite `primerNombre` | Se trata como **errata**. `primerNombre` y `apellidoPaterno` son campos de la clase base, comunes a los cuatro tipos. |
| D-04 | El formato del reporte no está especificado | **Vista en pantalla con desglose + exportación** a archivo separado por comas, que cualquier hoja de cálculo abre. |
| D-05 | Onion nombra cuatro capas, sin mencionar la de presentación | Las **cuatro capas nombradas** más `SB.GestionPagos.Api` como host, respetando la convención `[SB].[NombreProyecto].[Capa]`. |
| D-06 | "Requisitos técnicos" dice .NET 8; "Forma de entrega" dice .NET 7/8 | **.NET 8**, que es lo que exigen ambos documentos en su sección técnica. |
| D-07 | Ubicación del logo | Se usa `recursos/SUPERINTENDENCIA_DE_BANCOS.png`, mostrado en blanco sobre el azul institucional. |
| D-08 | El resumen dice "por comisión y empleado por comisión" | Errata. Los cuatro tipos correctos son Asalariado, Por Horas, Por Comisión y Asalariado por Comisión. |
| D-09 | Los criterios piden "arquitectura limpia"; la normativa pide Onion | No hay conflicto: Onion es una variante de Clean Architecture. Se implementa Onion con la nomenclatura de capas de la SB. |

### Otras decisiones de implementación

- **La tarifa de comisión se guarda como proporción** (0 a 1) porque es lo que consumen las
  fórmulas, pero **se captura como porcentaje** en la interfaz (5.5 en vez de 0.055), que es
  como la piensa un usuario no técnico. La conversión ocurre en el formulario.
- **El tipo de un empleado no se puede cambiar** una vez creado: cambiarlo significaría
  cambiar la naturaleza del contrato y los campos que lo definen. La API responde 400 y la
  interfaz deshabilita el selector al editar.
- **Las fechas del reporte** (inicio y fin de la semana) se envían sin zona horaria porque
  son días del calendario, no instantes; así el navegador no las desplaza un día al
  convertirlas a la hora local.
- **El proyecto declara `RollForward: LatestMajor`** para poder ejecutarse en máquinas que
  tengan un runtime posterior a .NET 8 sin cambiar el framework destino exigido.

---

## 13. Preguntas de conceptualización

Según el documento de la prueba, las ocho preguntas de conceptualización **se responden por
correo electrónico**, no en el repositorio. No se incluyen aquí de forma intencional.
