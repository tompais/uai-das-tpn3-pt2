-- =============================================================================
-- Script de Configuración de Base de Datos - UaiDas TP3 Parte 2
-- Sistema de Gestión con Login/Logout y ABM de Productos/Categorías
-- Este script es idempotente y puede ejecutarse múltiples veces
-- =============================================================================

-- PASO 1: Crear la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'UaiDasTpn3Pt2')
BEGIN
    CREATE DATABASE UaiDasTpn3Pt2;
    PRINT 'Base de datos UaiDasTpn3Pt2 creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La base de datos UaiDasTpn3Pt2 ya existe.';
END
GO

-- PASO 2: Cambiar al contexto de la base de datos
USE UaiDasTpn3Pt2;
GO

-- =============================================================================
-- CREACIÓN DE TABLAS
-- =============================================================================

-- Tabla de Usuarios
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Users](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Username] [nvarchar](50) NOT NULL,
        [PasswordHash] [nvarchar](255) NOT NULL,
        [IsBlocked] [bit] NOT NULL DEFAULT 0,
        [FailedLoginAttempts] [int] NOT NULL DEFAULT 0,
        [IsAdmin] [bit] NOT NULL DEFAULT 0,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT GETDATE(),
        [LastLoginAt] [datetime2](7) NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UK_Users_Username] UNIQUE NONCLUSTERED ([Username] ASC)
    );
    PRINT 'Tabla Users creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla Users ya existe.';
END
GO

-- Tabla de Categorías
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Categories]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Categories](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Name] [nvarchar](100) NOT NULL,
        [Description] [nvarchar](500) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_Categories] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UK_Categories_Name] UNIQUE NONCLUSTERED ([Name] ASC)
    );
    PRINT 'Tabla Categories creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla Categories ya existe.';
END
GO

-- Tabla de Productos
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Products](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Name] [nvarchar](200) NOT NULL,
        [Description] [nvarchar](1000) NULL,
        [Price] [decimal](18, 2) NOT NULL,
        [Stock] [int] NOT NULL DEFAULT 0,
        [CategoryId] [int] NOT NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT GETDATE(),
        [UpdatedAt] [datetime2](7) NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_Products_Categories] FOREIGN KEY([CategoryId])
            REFERENCES [dbo].[Categories] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [CK_Products_Price] CHECK ([Price] >= 0),
        CONSTRAINT [CK_Products_Stock] CHECK ([Stock] >= 0)
    );
    PRINT 'Tabla Products creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla Products ya existe.';
END
GO

-- Tabla de Log de Actividades
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ActivityLog]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ActivityLog](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Date] [datetime2](7) NOT NULL DEFAULT GETDATE(),
        [Operation] [nvarchar](100) NOT NULL,
        [Username] [nvarchar](50) NOT NULL,
        [Details] [nvarchar](500) NULL,
        CONSTRAINT [PK_ActivityLog] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    PRINT 'Tabla ActivityLog creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla ActivityLog ya existe.';
END
GO

-- =============================================================================
-- ÍNDICES PARA MEJORAR PERFORMANCE
-- =============================================================================

-- Índice en ActivityLog por fecha para consultas de reportes
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ActivityLog_Date')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_ActivityLog_Date] ON [dbo].[ActivityLog] ([Date] DESC);
    PRINT 'Índice IX_ActivityLog_Date creado exitosamente.';
END
GO

-- Índice en ActivityLog por usuario para consultas de reportes
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ActivityLog_Username')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_ActivityLog_Username] ON [dbo].[ActivityLog] ([Username]);
    PRINT 'Índice IX_ActivityLog_Username creado exitosamente.';
END
GO

-- Índice en Products por categoría
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_CategoryId')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Products_CategoryId] ON [dbo].[Products] ([CategoryId]);
    PRINT 'Índice IX_Products_CategoryId creado exitosamente.';
END
GO

-- =============================================================================
-- DATOS INICIALES
-- =============================================================================

-- Insertar usuarios por defecto si no existen
IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Username, PasswordHash, IsAdmin, IsBlocked, FailedLoginAttempts, CreatedAt)
    VALUES ('admin', 'JAvlGPq9JyTdtvBO6x2llnRI1+gxwIyPqCKAn3THIKk=', 1, 0, 0, GETDATE());
    -- Contraseña: admin123 (SHA256)
    PRINT 'Usuario administrador creado (admin/admin123).';
END
ELSE
BEGIN
    -- Actualizar el hash del usuario admin existente para asegurar compatibilidad
    UPDATE Users
    SET PasswordHash = 'JAvlGPq9JyTdtvBO6x2llnRI1+gxwIyPqCKAn3THIKk='
    WHERE Username = 'admin';
    PRINT 'Usuario administrador ya existe - hash actualizado para compatibilidad.';
END
GO

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'user')
BEGIN
    INSERT INTO Users (Username, PasswordHash, IsAdmin, IsBlocked, FailedLoginAttempts, CreatedAt)
    VALUES ('user', '5gbjiw2MGbJM8O44CBgxYup81j/3kS27IrXoAyhrREY=', 0, 0, 0, GETDATE());
    -- Contraseña: user123 (SHA256)
    PRINT 'Usuario regular creado (user/user123).';
END
ELSE
BEGIN
    -- Actualizar el hash del usuario user existente para asegurar compatibilidad
    UPDATE Users
    SET PasswordHash = '5gbjiw2MGbJM8O44CBgxYup81j/3kS27IrXoAyhrREY='
    WHERE Username = 'user';
    PRINT 'Usuario regular ya existe - hash actualizado para compatibilidad.';
END
GO

-- Insertar categorías por defecto si no existen
IF NOT EXISTS (SELECT 1 FROM Categories WHERE Name = 'Categoría General')
BEGIN
    INSERT INTO Categories (Name, Description, CreatedAt) VALUES
    ('Categoría General', 'Descripción de la categoría general', GETDATE()),
    ('Electrónicos', 'Dispositivos y gadgets electrónicos', GETDATE()),
    ('Ropa', 'Prendas de vestir y accesorios', GETDATE()),
    ('Hogar', 'Artículos para el hogar y jardín', GETDATE()),
    ('Deportes', 'Equipamiento y ropa deportiva', GETDATE()),
    ('Libros', 'Libros y material de lectura', GETDATE());
    PRINT 'Categorías por defecto creadas.';
END
ELSE
BEGIN
    PRINT 'Las categorías por defecto ya existen.';
END
GO

-- Insertar productos de ejemplo si no existen
IF NOT EXISTS (SELECT 1 FROM Products WHERE Name = 'Smartphone Samsung Galaxy')
BEGIN
    DECLARE @electronicosId INT = (SELECT Id FROM Categories WHERE Name = 'Electrónicos');
    DECLARE @ropaId INT = (SELECT Id FROM Categories WHERE Name = 'Ropa');
    DECLARE @hogarId INT = (SELECT Id FROM Categories WHERE Name = 'Hogar');
    DECLARE @deportesId INT = (SELECT Id FROM Categories WHERE Name = 'Deportes');
    DECLARE @librosId INT = (SELECT Id FROM Categories WHERE Name = 'Libros');

    INSERT INTO Products (Name, Description, Price, Stock, CategoryId, CreatedAt, UpdatedAt) VALUES
    -- Electrónicos
    ('Smartphone Samsung Galaxy', 'Teléfono inteligente con cámara de alta resolución', 299999.99, 15, @electronicosId, GETDATE(), GETDATE()),
    ('Laptop HP Pavilion', 'Computadora portátil para uso profesional y personal', 899999.99, 8, @electronicosId, GETDATE(), GETDATE()),
    ('Auriculares Bluetooth Sony', 'Auriculares inalámbricos con cancelación de ruido', 89999.99, 25, @electronicosId, GETDATE(), GETDATE()),
    ('Smart TV 55" LG', 'Televisor inteligente 4K con HDR', 549999.99, 5, @electronicosId, GETDATE(), GETDATE()),

    -- Ropa
    ('Camisa de Algodón', 'Camisa clásica de algodón 100%', 4999.99, 30, @ropaId, GETDATE(), GETDATE()),
    ('Jeans Levi''s 501', 'Pantalón vaquero clásico', 8999.99, 20, @ropaId, GETDATE(), GETDATE()),
    ('Zapatillas Nike Air Max', 'Calzado deportivo premium', 12999.99, 12, @ropaId, GETDATE(), GETDATE()),
    ('Chaqueta de Cuero', 'Chaqueta de cuero genuino', 25999.99, 6, @ropaId, GETDATE(), GETDATE()),

    -- Hogar
    ('Sofá 3 Cuerpos', 'Sofá cómodo para sala de estar', 89999.99, 4, @hogarId, GETDATE(), GETDATE()),
    ('Mesa de Comedor', 'Mesa de madera para 6 personas', 45999.99, 3, @hogarId, GETDATE(), GETDATE()),
    ('Lámpara LED de Mesa', 'Lámpara de escritorio con regulador', 3999.99, 18, @hogarId, GETDATE(), GETDATE()),
    ('Aspiradora Robot', 'Aspiradora automática inteligente', 34999.99, 7, @hogarId, GETDATE(), GETDATE()),

    -- Deportes
    ('Bicicleta Mountain Bike', 'Bicicleta todo terreno 21 velocidades', 89999.99, 6, @deportesId, GETDATE(), GETDATE()),
    ('Pelota de Fútbol Adidas', 'Balón oficial de fútbol', 2999.99, 35, @deportesId, GETDATE(), GETDATE()),
    ('Set de Pesas', 'Juego completo de pesas para gimnasio en casa', 15999.99, 10, @deportesId, GETDATE(), GETDATE()),
    ('Cinta de Correr', 'Equipo de ejercicio cardiovascular', 199999.99, 2, @deportesId, GETDATE(), GETDATE()),

    -- Libros
    ('El Quijote de la Mancha', 'Clásico de la literatura española', 1999.99, 50, @librosId, GETDATE(), GETDATE()),
    ('Cien Años de Soledad', 'Obra maestra de Gabriel García Márquez', 2499.99, 25, @librosId, GETDATE(), GETDATE()),
    ('Manual de Programación C#', 'Guía completa para desarrolladores', 4999.99, 15, @librosId, GETDATE(), GETDATE()),
    ('Cookbook de Cocina Argentina', 'Recetas tradicionales argentinas', 3499.99, 20, @librosId, GETDATE(), GETDATE());

    PRINT 'Productos de ejemplo creados.';
END
ELSE
BEGIN
    PRINT 'Los productos de ejemplo ya existen.';
END
GO

-- Registrar la inicialización en el log
IF NOT EXISTS (SELECT 1 FROM ActivityLog WHERE Operation = 'Database Initialization' AND Username = 'SYSTEM')
BEGIN
    INSERT INTO ActivityLog (Date, Operation, Username, Details)
    VALUES (GETDATE(), 'Database Initialization', 'SYSTEM', 'Base de datos inicializada con datos por defecto');
    PRINT 'Log de inicialización registrado.';
END
GO

-- =============================================================================
-- TRIGGERS PARA AUDITORÍA
-- =============================================================================

-- Trigger para actualizar UpdatedAt en Products automáticamente
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'TR_Products_UpdatedAt')
BEGIN
    EXEC('
    CREATE TRIGGER TR_Products_UpdatedAt
    ON Products
    AFTER UPDATE
    AS
    BEGIN
        SET NOCOUNT ON;
        UPDATE Products
        SET UpdatedAt = GETDATE()
        FROM Products p
        INNER JOIN inserted i ON p.Id = i.Id;
    END
    ');
    PRINT 'Trigger TR_Products_UpdatedAt creado.';
END
GO

-- =============================================================================
-- VERIFICACIÓN FINAL
-- =============================================================================

-- Mostrar estadísticas de la base de datos
PRINT '=============================================================================';
PRINT 'ESTADÍSTICAS DE LA BASE DE DATOS';
PRINT '=============================================================================';

SELECT 'Usuarios' as Tabla, COUNT(*) as Registros FROM Users
UNION ALL
SELECT 'Categorías', COUNT(*) FROM Categories
UNION ALL
SELECT 'Productos', COUNT(*) FROM Products
UNION ALL
SELECT 'Logs de Actividad', COUNT(*) FROM ActivityLog;

PRINT '=============================================================================';
PRINT 'CONFIGURACIÓN COMPLETADA EXITOSAMENTE';
PRINT '=============================================================================';
PRINT 'La base de datos está lista para usar.';
PRINT 'Usuarios disponibles:';
PRINT '  - admin (admin123) - Administrador';
PRINT '  - user (user123) - Usuario regular';
PRINT '=============================================================================';
