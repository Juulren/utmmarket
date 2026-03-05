/*
  Script: 01_create_structure_utm_market.sql
  Propósito: Creación de la estructura de base de datos para UTM Market.
  Motor: Microsoft SQL Server 2022 Express (Optimizado para límite de 10GB)
  Base de Datos: SomeeJV
  Autor: Gemini CLI (Senior Database Architect)
  Fecha: 2026-02-19
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Asegurar el uso de la base de datos correcta
USE [SomeeJV];
GO

-- =============================================
-- 1. Tabla: [Producto]
-- Descripción: Almacena el catálogo de productos con control de stock y SKU único.
-- =============================================
IF OBJECT_ID('[dbo].[Producto]', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Producto] (
        [ProductoID] INT IDENTITY(1,1) NOT NULL,
        [Nombre]     NVARCHAR(100) NOT NULL,
        [SKU]        VARCHAR(20)   NOT NULL,
        [Marca]      NVARCHAR(50)  NULL,
        [Precio]     DECIMAL(19,4) NOT NULL DEFAULT 0,
        [Stock]      INT           NOT NULL DEFAULT 0,
        
        -- Clave Primaria para eficiencia en búsquedas
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID]),
        
        -- Garantiza que no se repitan códigos de producto
        CONSTRAINT [UQ_Producto_SKU] UNIQUE ([SKU]),
        
        -- Reglas de Integridad: No permitir valores negativos
        CONSTRAINT [CK_Producto_Precio] CHECK ([Precio] >= 0),
        CONSTRAINT [CK_Producto_Stock] CHECK ([Stock] >= 0)
    );
    PRINT 'Tabla [Producto] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Producto] ya existe.';
END
GO

-- =============================================
-- 2. Tabla: [Venta]
-- Descripción: Cabecera de transacciones comerciales.
-- =============================================
IF OBJECT_ID('[dbo].[Venta]', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Venta] (
        [VentaID]        INT IDENTITY(1,1) NOT NULL,
        [Folio]          VARCHAR(20)       NOT NULL,
        [FechaVenta]     DATETIME          NOT NULL DEFAULT GETDATE(),
        [TotalArticulos] INT               NOT NULL DEFAULT 0,
        [TotalVenta]     DECIMAL(19,4)     NOT NULL DEFAULT 0,
        [Estatus]        TINYINT           NOT NULL, 
        /* 
           Estatus:
           1 - Pendiente: Venta iniciada pero no pagada.
           2 - Completada: Venta finalizada exitosamente.
           3 - Cancelada: Transacción revertida.
        */
        
        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID]),
        
        -- Folio único por transacción
        CONSTRAINT [UQ_Venta_Folio] UNIQUE ([Folio]),
        
        -- Validación de enumeración para el Estatus
        CONSTRAINT [CK_Venta_Estatus] CHECK ([Estatus] IN (1, 2, 3)),
        
        -- Reglas de Integridad
        CONSTRAINT [CK_Venta_TotalVenta] CHECK ([TotalVenta] >= 0),
        CONSTRAINT [CK_Venta_TotalArticulos] CHECK ([TotalArticulos] >= 0)
    );
    PRINT 'Tabla [Venta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Venta] ya existe.';
END
GO

-- =============================================
-- 3. Tabla: [DetalleVenta]
-- Descripción: Desglose de artículos por cada venta (Relación 1:N).
-- =============================================
IF OBJECT_ID('[dbo].[DetalleVenta]', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DetalleVenta] (
        [DetalleID]      INT IDENTITY(1,1) NOT NULL,
        [VentaID]        INT               NOT NULL,
        [ProductoID]     INT               NOT NULL,
        [PrecioUnitario] DECIMAL(19,4)     NOT NULL,
        [Cantidad]       INT               NOT NULL,
        [TotalDetalle]   DECIMAL(19,4)     NOT NULL,
        
        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleID]),
        
        -- Integridad Referencial: 1 Venta -> N Detalles
        CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY ([VentaID]) 
            REFERENCES [dbo].[Venta] ([VentaID]),
            
        -- Integridad Referencial: 1 Producto -> N Detalles
        CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY ([ProductoID]) 
            REFERENCES [dbo].[Producto] ([ProductoID]),
            
        -- Reglas de Negocio
        CONSTRAINT [CK_DetalleVenta_PrecioUnitario] CHECK ([PrecioUnitario] >= 0),
        CONSTRAINT [CK_DetalleVenta_Cantidad] CHECK ([Cantidad] > 0), -- No se permiten ventas de 0 artículos
        CONSTRAINT [CK_DetalleVenta_TotalDetalle] CHECK ([TotalDetalle] >= 0)
    );
    PRINT 'Tabla [DetalleVenta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [DetalleVenta] ya existe.';
END
GO
