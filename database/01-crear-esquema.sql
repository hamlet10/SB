IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260907191319_EsquemaInicial'
)
BEGIN
    CREATE TABLE [Empleados] (
        [Id] int NOT NULL IDENTITY,
        [PrimerNombre] nvarchar(100) NOT NULL,
        [ApellidoPaterno] nvarchar(100) NOT NULL,
        [NumeroSeguroSocial] nvarchar(20) NOT NULL,
        [Departamento] nvarchar(100) NOT NULL,
        [Estado] int NOT NULL,
        [FechaCreacion] datetime2 NOT NULL,
        [FechaActualizacion] datetime2 NOT NULL,
        [TipoEmpleado] nvarchar(50) NOT NULL,
        [SalarioSemanal] decimal(18,4) NULL,
        [VentasBrutas] decimal(18,4) NULL,
        [TarifaComision] decimal(18,4) NULL,
        [SalarioBase] decimal(18,4) NULL,
        [SueldoPorHora] decimal(18,4) NULL,
        [HorasTrabajadas] decimal(18,4) NULL,
        CONSTRAINT [PK_Empleados] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260907191319_EsquemaInicial'
)
BEGIN
    CREATE TABLE [Usuarios] (
        [Id] int NOT NULL IDENTITY,
        [NombreUsuario] nvarchar(50) NOT NULL,
        [NombreCompleto] nvarchar(150) NOT NULL,
        [CorreoElectronico] nvarchar(150) NOT NULL,
        [HashContrasena] nvarchar(200) NOT NULL,
        [SalContrasena] nvarchar(100) NOT NULL,
        [Rol] int NOT NULL,
        [EstaActivo] bit NOT NULL,
        [FechaCreacion] datetime2 NOT NULL,
        [FechaUltimoAcceso] datetime2 NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260907191319_EsquemaInicial'
)
BEGIN
    CREATE INDEX [IX_Empleados_Departamento] ON [Empleados] ([Departamento]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260907191319_EsquemaInicial'
)
BEGIN
    CREATE INDEX [IX_Empleados_Estado] ON [Empleados] ([Estado]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260907191319_EsquemaInicial'
)
BEGIN
    CREATE INDEX [IX_Empleados_Nombre] ON [Empleados] ([ApellidoPaterno], [PrimerNombre]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260907191319_EsquemaInicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Empleados_NumeroSeguroSocial] ON [Empleados] ([NumeroSeguroSocial]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260907191319_EsquemaInicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_NombreUsuario] ON [Usuarios] ([NombreUsuario]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260907191319_EsquemaInicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260907191319_EsquemaInicial', N'8.0.10');
END;
GO

COMMIT;
GO

