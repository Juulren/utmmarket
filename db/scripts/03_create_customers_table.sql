/*
  Script: 03_create_customers_table.sql
  Propósito: Creación de la tabla Customers y datos iniciales para el módulo de lealtad.
  Motor: Microsoft SQL Server
*/

SET NOCOUNT ON;
GO

-- 1. Crear la tabla Customers si no existe
IF OBJECT_ID('[dbo].[Customers]', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Customers] (
        [CustomerId]  INT IDENTITY(1,1) PRIMARY KEY,
        [FullName]    NVARCHAR(200) NOT NULL,
        [Email]       NVARCHAR(254) NOT NULL UNIQUE,
        [IsActive]    BIT NOT NULL DEFAULT 1,
        [CreatedAt]   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        
        -- Constraint CHECK básica de formato de email
        CONSTRAINT [CK_Customers_Email] CHECK ([Email] LIKE '%_@_%._%')
    );
    PRINT 'Tabla [Customers] creada.';
END
GO

-- 2. Índice no agrupado IX_Customers_Email
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Customers_Email' AND object_id = OBJECT_ID('[dbo].[Customers]'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Customers_Email] ON [dbo].[Customers] ([Email])
    INCLUDE ([FullName], [IsActive]);
    PRINT 'Índice [IX_Customers_Email] creado.';
END
GO

-- 3. Insertar datos iniciales
IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [Email] = 'ana.garcia@ejemplo.com')
    INSERT INTO [dbo].[Customers] ([FullName], [Email], [IsActive]) VALUES ('Ana García', 'ana.garcia@ejemplo.com', 1);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [Email] = 'luis.torres@ejemplo.com')
    INSERT INTO [dbo].[Customers] ([FullName], [Email], [IsActive]) VALUES ('Luis Torres', 'luis.torres@ejemplo.com', 1);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [Email] = 'carlos.m@ejemplo.com')
    INSERT INTO [dbo].[Customers] ([FullName], [Email], [IsActive]) VALUES ('Carlos Mendoza', 'carlos.m@ejemplo.com', 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE [Email] = 'elena.rojas@ejemplo.com')
    INSERT INTO [dbo].[Customers] ([FullName], [Email], [IsActive]) VALUES ('Elena Rojas', 'elena.rojas@ejemplo.com', 1);

GO

-- 4. Verificación final
SELECT [CustomerId], [FullName], [Email], [IsActive], [CreatedAt]
FROM [dbo].[Customers]
ORDER BY [FullName];
GO
