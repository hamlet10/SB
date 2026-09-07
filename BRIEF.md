# Brief de Requerimientos
## Sistema de Gestión de Pagos de Empleados — Superintendencia de Bancos (SB), República Dominicana

**Posición:** Desarrollador Full-Stack
**Fuentes:** `Prueba tecnica-1.pdf` (v2, Julio 2025) · `API - ESPECIFICACIONES TECNICAS.pdf` (v1, 07/2024) · `Instrucciones.txt` · `Maqueta.jpeg` · `recursos/`

---

## 1. Contexto y objetivo

Desarrollar una **aplicación web full-stack** que permita a una compañía calcular los pagos semanales de sus empleados, capturar y almacenar sus datos, generar reportes y administrar permisos básicos (admin/usuario).

La evaluación mide dos cosas en paralelo:
1. **El producto**: que la solución funcione end-to-end.
2. **La forma**: que respete la normativa interna de desarrollo de la SB (`API - ESPECIFICACIONES TECNICAS.pdf`), que es explícitamente parte de la prueba.

> **Nota clave:** las especificaciones técnicas de la API **no son un anexo opcional**. `Instrucciones.txt` lo dice literalmente: *"debe seguir las normativas de desarrollo en el archivo [ESPECIFICACIONES TECNICAS.PDF], debe tomar en cuenta que también es parte de la prueba"*. Onion Architecture, nomenclatura y el mantenimiento de entidades gubernamentales son obligatorios.

---

## 2. Alcance de la evaluación (Sección 2 del documento)

La prueba valida competencias en:

| # | Competencia | Cómo se evidencia en la solución |
|---|---|---|
| A1 | Desarrollo de APIs RESTful con .NET Core | API .NET 8, verbos HTTP correctos, códigos de estado, Swagger |
| A2 | Interfaces dinámicas con React | SPA React + TypeScript, CRUD completo desde la visual |
| A3 | Consultas SQL y modelado relacional | Modelo de datos normalizado, scripts `.sql`, queries eficientes |
| A4 | Buenas prácticas (estructura limpia, control de versiones, patrones) | Repo Git con historia limpia, patrones documentados |
| A5 | Arquitecturas modernas (separación de capas, integración de servicios, escalabilidad) | Onion/Clean Architecture, DI, servicios desacoplados |
| A6 | Seguridad básica con JWT | Login, emisión/validación de token, `[Authorize]` por rol |

**Sello del alcance:** *"medir tanto el nivel técnico como la capacidad de estructurar soluciones eficientes y mantenibles"*. La calidad estructural pesa tanto como la funcionalidad.

---

## 3. Requerimientos funcionales

### RF-01 · Gestión de empleados (CRUD)
- Captura, consulta, actualización y baja de empleados **desde la interfaz visual** (no solo por API — `Instrucciones.txt` lo exige explícitamente).
- Los datos capturados varían según el **tipo de empleado** (ver RF-02).
- Debe permitir **actualizar la información para recalcular el pago** cuando sea necesario.

### RF-02 · Tipos de empleado y campos de captura

| Tipo de empleado | Campos requeridos |
|---|---|
| **Asalariado** | `primerNombre`, `apellidoPaterno`, `numeroSeguroSocial`, `salarioSemanal` |
| **Por Horas** | `apellidoPaterno`, `numeroSeguroSocial`, `sueldoPorHora`, `horasTrabajadas` <sup>(1)</sup> |
| **Por Comisión** | `primerNombre`, `apellidoPaterno`, `numeroSeguroSocial`, `ventasBrutas`, `tarifaComision` |
| **Asalariado por Comisión** | `primerNombre`, `apellidoPaterno`, `numeroSeguroSocial`, `ventasBrutas`, `tarifaComision`, `salarioBase` |

<sup>(1)</sup> El documento omite `primerNombre` en "Por Horas". Ver §8 (Ambigüedad D-03).

**Campos comunes derivados de RF-04:** además de lo anterior se requieren `departamento` y `estado` para soportar los filtros — no aparecen en las listas de captura del documento. Ver §8 (Ambigüedad D-02).

### RF-03 · Cálculo de pago semanal
El sistema debe calcular **automáticamente** el pago semanal según el tipo:

| Tipo | Fórmula |
|---|---|
| Asalariado | `pago = salarioSemanal` |
| Por Horas (≤ 40 h) | `pago = sueldoPorHora × horasTrabajadas` |
| Por Horas (> 40 h) | `pago = (sueldoPorHora × 40) + (sueldoPorHora × 1.5 × (horasTrabajadas − 40))` |
| Por Comisión | `pago = ventasBrutas × tarifaComision` |
| Asalariado por Comisión | `pago = (ventasBrutas × tarifaComision) + salarioBase + (salarioBase × 0.10)` |

> **Implicación de diseño:** el RNF de escalabilidad exige *"incluir nuevos tipos de empleados y cálculos adicionales **sin modificar el código existente**"* → esto pide explícitamente **Open/Closed Principle**: polimorfismo sobre una jerarquía `Empleado` (o Strategy + Factory), no un `switch` sobre el tipo. Es probablemente el punto de mayor peso en la calificación arquitectónica.

### RF-04 · Filtros y consulta
- Filtros por **nombre**, **departamento** y **estado**.
- Aplicables sobre el listado de empleados (pantalla "Consulta" de la maqueta).

### RF-05 · Gestión de usuarios, roles y autenticación
- Gestión de usuarios con **roles** (mínimo: `admin` y `usuario`).
- **Autenticación JWT** (`Authorization: Bearer`).
- Permisos básicos diferenciados admin/usuario (p. ej. admin gestiona y edita; usuario consulta y ve reportes).

### RF-06 · Generación de reportes
- Reporte **semanal** con el pago de cada empleado.
- Debe **detallar los cálculos según el tipo de contrato** (no solo el monto final: mostrar el desglose — horas regulares vs. extras, comisión vs. salario base, etc.).
- Formato de salida no especificado. Ver §8 (Ambigüedad D-04).

### RF-07 · Mantenimiento de entidades gubernamentales *(de las especificaciones de la API)*
- La API **debe incluir un mantenimiento** con el listado de entidades gubernamentales de la República Dominicana.
- Fuente de datos: `recursos/ListaEntidadesGubernamentales.xlsx` — **181 registros**, columnas: `Nombre`, `Categoría`, `Poder del Estado`, `Sector`.
- **La base de datos de este módulo debe ser un archivo de texto plano ubicado en un directorio dentro del mismo proyecto** (p. ej. `Data/entidades-gubernamentales.json`).
- Al ser un "mantenimiento", implica CRUD sobre ese archivo, no solo lectura.

### RF-08 · Logging
- *"La aplicación debe **loggear todo lo que pase**"* (criterio de evaluación).
- Librería: **Serilog, log4net o similar**.
- Cubrir: requests/responses, operaciones de negocio, autenticación y excepciones.

### RF-09 · Manejo de excepciones
- Manejo de excepciones **básico** pero presente: middleware global de excepciones en la API, respuestas de error consistentes.

### RF-10 · Documentación de la API
- **Swagger** (o similar), con soporte para autorización Bearer en la UI de Swagger.

---

## 4. Requerimientos no funcionales

| ID | Categoría | Requerimiento | Criterio de aceptación sugerido |
|---|---|---|---|
| RNF-01 | **Usabilidad** | Interfaz intuitiva y fácil de navegar para usuarios **no técnicos** | Flujo de alta de empleado sin instrucciones; mensajes de error en lenguaje claro; validación en línea |
| RNF-02 | **Escalabilidad** | Arquitectura que permita agregar nuevos tipos de empleado y cálculos **sin modificar el código existente** | Agregar un 5.º tipo = crear una clase nueva + registro en DI; cero cambios en clases existentes |
| RNF-03 | **Mantenibilidad** | Diseño modular; agregar o modificar funcionalidad sin afectar otros módulos | Separación estricta de capas; sin dependencias del dominio hacia infraestructura |
| RNF-04 | **Rendimiento** | Procesar cálculos de pago de **hasta 1,000 empleados en menos de 2 segundos** | Benchmark reproducible con 1,000 registros; evitar N+1 queries |
| RNF-05 | **Testeabilidad** | La aplicación debe poder probarse de forma **controlada y reproducible** | Lógica de negocio sin dependencias estáticas; interfaces inyectadas; datos de prueba semilla |
| RNF-06 | **Seguridad** | Seguridad mínima: autenticación + validaciones | JWT firmado, expiración, endpoints protegidos, validación de entrada en API y UI |
| RNF-07 | **Trazabilidad** | Logging exhaustivo (RF-08) | Log estructurado con correlación de request |

---

## 5. Requerimientos técnicos y normativos

### 5.1 Stack obligatorio

| Componente | Especificación |
|---|---|
| **Lenguaje** | C# |
| **Backend** | .NET 8 · ASP.NET Core Web API · Entity Framework Core |
| **Frontend** | React + **TypeScript** |
| **Base de datos** | SQL Server u Oracle (a elección) |
| **BD del mantenimiento de entidades** | Archivo de texto plano dentro del proyecto |
| **Autenticación** | `Authorization: Bearer` (JWT) |
| **Logs** | Serilog / log4net o similar |
| **Documentación** | Swagger o similar |
| **Control de versiones** | Git (repositorio público) |

### 5.2 Arquitectura

- **Onion Architecture** con las capas nombradas por la SB: **Infraestructura, Aplicación, Servicios, Dominio**.
- "Uso de arquitectura limpia" también aparece como criterio de evaluación → Onion satisface ambos.
- **Convención de nombres de proyecto:** `[SB].[NombreProyecto].[Capa]`

  Ejemplo de solución propuesta:

  ```
  SB.GestionPagos.Domain           → entidades, jerarquía de empleados, reglas de cálculo
  SB.GestionPagos.Application      → casos de uso, DTOs, interfaces (puertos)
  SB.GestionPagos.Services         → servicios de aplicación / orquestación
  SB.GestionPagos.Infrastructure   → EF Core, DbContext, repositorios, acceso al archivo de texto
  SB.GestionPagos.Api              → controladores, middleware, Swagger, JWT
  SB.GestionPagos.Tests            → pruebas unitarias
  sb-gestion-pagos-web/            → frontend React + TypeScript
  ```

  Ver §8 (Ambigüedad D-05) sobre el nombre de la capa de presentación.

### 5.3 Nomenclatura obligatoria (11 reglas)

1. Clases en **PascalCase**
2. Métodos en **PascalCase**
3. Enums en **PascalCase**
4. Propiedades en **PascalCase**
5. Variables locales en **camelCase**
6. Parámetros en **camelCase**
7. Constantes en **MAYÚSCULA**
8. Interfaces con **`I`** al inicio del nombre
9. **No usar abreviaturas**
10. **No usar números mágicos** → `40` (horas regulares), `1.5` (factor de horas extra) y `0.10` (bono sobre salario base) **deben ser constantes nombradas**
11. **Cadenas de conexión en `AppSettings.json`**

> La regla 10 es directamente verificable contra las fórmulas de RF-03: constantes como `HORAS_SEMANALES_REGULARES`, `FACTOR_HORAS_EXTRA` y `PORCENTAJE_BONO_SALARIO_BASE`.

### 5.4 Principios de diseño exigidos
- **OOD y SOLID** (criterio de evaluación explícito).
- Separación de capas, inyección de dependencias, integración de servicios.
- Patrones esperados: Repository, Strategy/Factory (cálculo de pago), DTO/Mapper, Unit of Work.

---

## 6. Requerimientos de interfaz (UI/UX)

### 6.1 Paleta y recursos

| Elemento | Valor |
|---|---|
| Azul institucional | `rgba(13, 48, 72, .9)` |
| Gris de fondo | `rgba(237, 240, 247)` |
| Icono | `recursos/home.svg` |
| Logo | `recursos/SUPERINTENDENCIA_DE_BANCOS.png` (o desde el portal web de la SB) |

### 6.2 Layout según `Maqueta.jpeg`

```
┌────────────────────┬──────────────────────────────────────────┐
│  [Logo SB]         │  Nombre de la página                     │  ← header sobre azul
│                    ├──────────────────────────────────────────┤
│  🏠 Inicio (activo)│  ┌────────────────────────────────────┐  │
│     Consulta       │  │                                    │  │  ← card blanca,
│     Crear registro │  │      contenido / tabla / form      │  │    esquinas redondeadas
│                    │  │                                    │  │
│  sidebar azul      │  └────────────────────────────────────┘  │
│  rgba(13,48,72,.9) │       fondo gris rgba(237,240,247)       │
└────────────────────┴──────────────────────────────────────────┘
```

- **Sidebar** azul institucional de ancho fijo, con logo SB en blanco arriba.
- **Navegación:** `Inicio` · `Consulta` · `Crear registro`. El ítem activo lleva fondo más claro, esquinas redondeadas e icono destacado (naranja en la maqueta).
- **Área de contenido:** fondo gris, título de página en blanco sobre el azul, y una **card blanca con esquinas redondeadas** que contiene el contenido real.
- El CRUD completo debe ejecutarse desde esta capa visual.

---

## 7. Entregables y forma de entrega

### 7.1 Aplicación
- [ ] Código en **repositorio Git público** (GitHub, GitLab o Azure DevOps). Alternativa: `.zip` con la misma estructura y documentación.
- [ ] **README** con instrucciones claras de ejecución (backend y frontend).
- [ ] Backend ejecutable localmente con .NET 8; frontend con React.
- [ ] **Pruebas unitarias: mínimo 2–3** (candidatos naturales: las 4 fórmulas de cálculo y el corte de 40 horas).
- [ ] **Validaciones de datos** en API y UI.

### 7.2 Base de datos
- [ ] Script **`.sql`** que cree las tablas **y las pueble con datos de ejemplo**, **o** archivo `.bak` (SQL Server).
- [ ] Si se usa EF Core: incluir **migraciones** o el `DbContext` con instrucciones para `dotnet ef database update`.
- [ ] Archivo de texto plano con las 181 entidades gubernamentales, dentro del proyecto.

### 7.3 Preguntas de conceptualización — **se responden por correo electrónico**, no en el repositorio

1. ¿Cómo aplicarías **Clean Architecture** en un proyecto .NET?
2. ¿Cómo garantizarías la **seguridad en una API REST** que maneja datos sensibles?
3. ¿Cuándo usarías **microservicios** y cuándo **monolito**?
4. ¿Qué diferencia hay entre **Entity Framework y Dapper** y cuándo usarías cada uno?
5. ¿Cómo has trabajado en proyectos con **equipos ágiles** y qué herramientas has usado?
6. ¿Cómo garantizas que el código de la aplicación **puede ser probado**?
7. ¿Cómo evitarías la **saturación de una API**? *(rate limiting, throttling, caching, paginación, circuit breaker)*
8. ¿Cómo deben **comunicarse los componentes** en una arquitectura basada en componentes?

**Criterios de evaluación de las respuestas:** claridad técnica y profundidad · conexión y diseño del flujo frontend-backend · nivel de reflexión arquitectónica y madurez técnica.

---

## 8. Ambigüedades detectadas y decisiones recomendadas

Los dos documentos tienen fechas distintas (07/2024 y 07/2025) y se contradicen en varios puntos. Conviene **documentar estas decisiones en el README** — resolverlas con criterio es parte de lo que se evalúa.

| ID | Conflicto | Recomendación |
|---|---|---|
| **D-01** | **Base de datos.** La prueba pide SQL Server/Oracle + EF Core; las especificaciones de la API piden "archivo de texto plano" en un directorio del proyecto. | **Ambas, por dominio.** La especificación dice *"la base de datos utilizada **para este propósito**"*, refiriéndose al mantenimiento de entidades gubernamentales → entidades en JSON plano dentro del proyecto; empleados, usuarios y nómina en SQL Server con EF Core. Satisface los dos documentos. |
| **D-02** | **`departamento` y `estado`** se exigen como filtros (RF-04) pero no figuran en ninguna lista de captura (RF-02). | Agregarlos como **campos comunes** de la entidad base `Empleado`. `departamento` como catálogo/enum; `estado` como `Activo`/`Inactivo`. Documentar la suposición. |
| **D-03** | **"Empleado por Horas"** omite `primerNombre` en su lista de captura, a diferencia de los otros tres tipos. | Tratarlo como **omisión tipográfica**: `primerNombre` y `apellidoPaterno` son campos de la clase base. Incluirlo y notarlo en el README. |
| **D-04** | **Formato del reporte** no especificado. | Vista en pantalla con desglose + **exportación** (Excel o PDF). El mínimo es la vista; la exportación suma en "generación de reportes". |
| **D-05** | **Capas de Onion.** La especificación nombra 4 (Infraestructura, Aplicación, Servicios, Dominio) sin mencionar la capa de presentación/API. | Usar las 4 nombradas + un proyecto `SB.GestionPagos.Api` como host. Respeta la convención `[SB].[NombreProyecto].[Capa]`. |
| **D-06** | **Versión de .NET.** "Requisitos técnicos" dice .NET 8; "Forma de entrega" dice ".NET 7/8". | **.NET 8** — es lo que exigen ambos documentos en su sección técnica. |
| **D-07** | **Ubicación del logo.** El PDF dice "footer del portal"; `Instrucciones.txt` dice "header o desde el archivo de recursos". | Usar `recursos/SUPERINTENDENCIA_DE_BANCOS.png`. Irrelevante para la calificación. |
| **D-08** | **Nombres de tipos de empleado.** El resumen de la §3 dice *"por comisión y empleado por comisión"*. | Errata. Los cuatro tipos correctos están en los requisitos funcionales: Asalariado, Por Horas, Por Comisión, **Asalariado por Comisión**. |
| **D-09** | **Clean Architecture vs. Onion.** Los criterios de evaluación piden "arquitectura limpia"; la normativa pide Onion. | No hay conflicto real: Onion es una variante de Clean Architecture. Implementar Onion con la nomenclatura de capas de la SB y explicarlo en el README. |

---

## 9. Criterios de evaluación (lista de verificación final)

De la sección 3 del documento de prueba:

- [ ] Estructura del código y buenas prácticas (**OOD y SOLID**)
- [ ] Claridad de código y lógica implementada
- [ ] Uso de **arquitectura limpia**
- [ ] Conexión frontend-backend **limpia y funcional**
- [ ] Buen diseño **UI/UX básico**
- [ ] **Seguridad mínima** (auth, validaciones)
- [ ] Uso eficiente de base de datos (**queries, relaciones**)
- [ ] La aplicación **loggea todo lo que pasa**
- [ ] Claridad en el **README** y pruebas incluidas
- [ ] Buenas prácticas en **React y .NET**

---

## 10. Resumen ejecutivo: qué determina la nota

Cuatro decisiones cargan la mayor parte del peso evaluativo:

1. **Polimorfismo en el cálculo de pago.** RNF-02 pide agregar tipos de empleado *sin modificar código existente*. Una jerarquía `Empleado` abstracta con `CalcularPagoSemanal()` sobrescrito, o Strategy + Factory. Un `switch` sobre el tipo incumple ese requisito de forma explícita.
2. **Onion Architecture con la nomenclatura exacta de la SB.** Nombres de proyecto `[SB].[Proyecto].[Capa]`, dependencias apuntando hacia el dominio, cero referencias del dominio a infraestructura.
3. **Las 11 reglas de nomenclatura**, en particular la ausencia de números mágicos en las fórmulas de pago.
4. **El mantenimiento de entidades gubernamentales sobre archivo plano** — el requisito más fácil de pasar por alto, porque vive solo en el segundo PDF y en `Instrucciones.txt`, y su omisión es inmediatamente visible.

Todo lo demás (CRUD, filtros, JWT, reportes, logging, Swagger, README, pruebas) es trabajo de ejecución con criterios claros.
