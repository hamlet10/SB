/*
    Sistema de Gestion de Pagos de Empleados - Superintendencia de Bancos
    Script 2 de 2: datos de ejemplo.

    Ejecutar despues de 01-crear-esquema.sql sobre la base de datos SB_GestionPagos.
    El script es idempotente: puede ejecutarse varias veces sin duplicar registros.

    Contrasenas de los usuarios sembrados (derivadas con PBKDF2-SHA256, 100,000
    iteraciones, sal de 16 bytes; el sistema nunca almacena la contrasena en claro):
        administrador / Admin*2025
        usuario       / Usuario*2025
*/

USE SB_GestionPagos;
GO

SET NOCOUNT ON;
GO

/* ------------------------------------------------------------------ */
/* Usuarios y roles (Rol: 0 = Usuario, 1 = Administrador)              */
/* ------------------------------------------------------------------ */

MERGE INTO [Usuarios] AS destino
USING (VALUES
    (N'administrador', N'Administrador del Sistema', N'administrador@sb.gob.do',
     N'AFHQ+wPXK0UH21VkVCUjMOlbo1hQAjjAw7dNaekA1MU=', N'YRIkZX8uGJjGIp4EHvJuDA==', 1, 1),
    (N'usuario', N'Usuario de Consulta', N'usuario@sb.gob.do',
     N'pAh5Q/eHNsRkLijq3eSQt6qqYQxRPOyTWpJMfpQHuL4=', N'VwPDUFCzzohKc4yh6XtEog==', 0, 1)
) AS origen ([NombreUsuario], [NombreCompleto], [CorreoElectronico], [HashContrasena], [SalContrasena], [Rol], [EstaActivo])
    ON destino.[NombreUsuario] = origen.[NombreUsuario]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([NombreUsuario], [NombreCompleto], [CorreoElectronico], [HashContrasena],
            [SalContrasena], [Rol], [EstaActivo], [FechaCreacion], [FechaUltimoAcceso])
    VALUES (origen.[NombreUsuario], origen.[NombreCompleto], origen.[CorreoElectronico],
            origen.[HashContrasena], origen.[SalContrasena], origen.[Rol], origen.[EstaActivo],
            SYSUTCDATETIME(), NULL);
GO

/* ------------------------------------------------------------------ */
/* Empleados (Estado: 0 = Inactivo, 1 = Activo)                        */
/*                                                                     */
/* La jerarquia se persiste con una tabla por jerarquia: la columna     */
/* TipoEmpleado es el discriminador y cada tipo usa solo las columnas   */
/* que le corresponden; el resto queda en NULL.                        */
/* ------------------------------------------------------------------ */

MERGE INTO [Empleados] AS destino
USING (VALUES
    /* Asalariados: pago = SalarioSemanal */
    (N'Asalariado',            N'Carlos', N'Guzman',      N'001-0000001', N'Tecnologia',       1, 35000.0000, NULL,      NULL,   NULL,       NULL,      NULL),
    (N'Asalariado',            N'Rosa',   N'Peralta',     N'001-0000002', N'Recursos Humanos', 1, 28000.0000, NULL,      NULL,   NULL,       NULL,      NULL),
    (N'Asalariado',            N'Pedro',  N'Encarnacion', N'001-0000007', N'Finanzas',         0, 31000.0000, NULL,      NULL,   NULL,       NULL,      NULL),

    /* Por horas: hasta 40 h a tarifa simple; el excedente al factor 1.5 */
    (N'PorHoras',              N'Luis',   N'Mercedes',    N'001-0000003', N'Operaciones',      1, NULL,       450.0000,  38.0000, NULL,      NULL,      NULL),
    (N'PorHoras',              N'Ana',    N'Reyes',       N'001-0000004', N'Operaciones',      1, NULL,       500.0000,  46.0000, NULL,      NULL,      NULL),

    /* Por comision: pago = VentasBrutas * TarifaComision */
    (N'PorComision',           N'Jose',   N'Fernandez',   N'001-0000005', N'Ventas',           1, NULL,       NULL,      NULL,    480000.0000, 0.0550,  NULL),

    /* Asalariado por comision: comision + salario base + bono del 10 % */
    (N'AsalariadoPorComision', N'Maria',  N'Santana',     N'001-0000006', N'Ventas',           1, NULL,       NULL,      NULL,    610000.0000, 0.0400,  22000.0000)
) AS origen ([TipoEmpleado], [PrimerNombre], [ApellidoPaterno], [NumeroSeguroSocial], [Departamento],
             [Estado], [SalarioSemanal], [SueldoPorHora], [HorasTrabajadas],
             [VentasBrutas], [TarifaComision], [SalarioBase])
    ON destino.[NumeroSeguroSocial] = origen.[NumeroSeguroSocial]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([TipoEmpleado], [PrimerNombre], [ApellidoPaterno], [NumeroSeguroSocial], [Departamento],
            [Estado], [FechaCreacion], [FechaActualizacion],
            [SalarioSemanal], [SueldoPorHora], [HorasTrabajadas],
            [VentasBrutas], [TarifaComision], [SalarioBase])
    VALUES (origen.[TipoEmpleado], origen.[PrimerNombre], origen.[ApellidoPaterno],
            origen.[NumeroSeguroSocial], origen.[Departamento], origen.[Estado],
            SYSUTCDATETIME(), SYSUTCDATETIME(),
            origen.[SalarioSemanal], origen.[SueldoPorHora], origen.[HorasTrabajadas],
            origen.[VentasBrutas], origen.[TarifaComision], origen.[SalarioBase]);
GO

/* ------------------------------------------------------------------ */
/* Verificacion: pago semanal calculado en SQL, para contrastarlo con  */
/* el resultado que devuelve la API.                                   */
/* ------------------------------------------------------------------ */

DECLARE @HORAS_SEMANALES_REGULARES  DECIMAL(18, 4) = 40.0;
DECLARE @FACTOR_HORAS_EXTRA         DECIMAL(18, 4) = 1.5;
DECLARE @PORCENTAJE_BONO_SALARIO    DECIMAL(18, 4) = 0.10;

SELECT
    [Id],
    [PrimerNombre] + N' ' + [ApellidoPaterno]   AS [Empleado],
    [TipoEmpleado],
    [Departamento],
    CASE [Estado] WHEN 1 THEN N'Activo' ELSE N'Inactivo' END AS [Estado],
    CAST(
        CASE [TipoEmpleado]
            WHEN N'Asalariado' THEN
                [SalarioSemanal]
            WHEN N'PorHoras' THEN
                ([SueldoPorHora] *
                    CASE WHEN [HorasTrabajadas] > @HORAS_SEMANALES_REGULARES
                         THEN @HORAS_SEMANALES_REGULARES
                         ELSE [HorasTrabajadas] END)
                + ([SueldoPorHora] * @FACTOR_HORAS_EXTRA *
                    CASE WHEN [HorasTrabajadas] > @HORAS_SEMANALES_REGULARES
                         THEN [HorasTrabajadas] - @HORAS_SEMANALES_REGULARES
                         ELSE 0 END)
            WHEN N'PorComision' THEN
                [VentasBrutas] * [TarifaComision]
            WHEN N'AsalariadoPorComision' THEN
                ([VentasBrutas] * [TarifaComision]) + [SalarioBase]
                + ([SalarioBase] * @PORCENTAJE_BONO_SALARIO)
        END AS DECIMAL(18, 2)) AS [PagoSemanal]
FROM [Empleados]
ORDER BY [Departamento], [ApellidoPaterno], [PrimerNombre];
GO

PRINT N'Datos de ejemplo cargados correctamente.';
GO
