-- =====================================================================
-- Mini-CRM · Script de base de datos (SQL Server)
-- Ejecutar conectado a la base MiniCRM_DB. Se puede ejecutar varias veces:
-- solo crea lo que no existe. Sigue el Diagrama Entidad-Relación del informe.
-- NOTA: se añade la columna Cedula a Usuarios y Clientes (validación de dato sensible).
-- =====================================================================

IF OBJECT_ID('dbo.Roles','U') IS NULL
CREATE TABLE dbo.Roles(
    IdRol        INT IDENTITY(1,1) PRIMARY KEY,
    Nombre       NVARCHAR(30)  NOT NULL UNIQUE,
    Descripcion  NVARCHAR(200) NULL);

IF OBJECT_ID('dbo.Usuarios','U') IS NULL
CREATE TABLE dbo.Usuarios(
    IdUsuario       INT IDENTITY(1,1) PRIMARY KEY,
    IdRol           INT NOT NULL REFERENCES dbo.Roles(IdRol),
    Cedula          CHAR(10)      NOT NULL UNIQUE,
    Nombres         NVARCHAR(80)  NOT NULL,
    Apellidos       NVARCHAR(80)  NOT NULL,
    Correo          NVARCHAR(120) NOT NULL UNIQUE,
    ContrasenaHash  NVARCHAR(200) NOT NULL,
    Activo          BIT NOT NULL DEFAULT 1);

IF OBJECT_ID('dbo.Segmentos_Cliente','U') IS NULL
CREATE TABLE dbo.Segmentos_Cliente(
    IdSegmento   INT IDENTITY(1,1) PRIMARY KEY,
    Nombre       NVARCHAR(50)  NOT NULL UNIQUE,
    Descripcion  NVARCHAR(200) NULL);

IF OBJECT_ID('dbo.Clientes','U') IS NULL
CREATE TABLE dbo.Clientes(
    IdCliente   INT IDENTITY(1,1) PRIMARY KEY,
    IdSegmento  INT NOT NULL REFERENCES dbo.Segmentos_Cliente(IdSegmento),
    Cedula      CHAR(10)      NOT NULL UNIQUE,
    Nombres     NVARCHAR(80)  NOT NULL,
    Apellidos   NVARCHAR(80)  NOT NULL,
    Empresa     NVARCHAR(100) NULL,
    Correo      NVARCHAR(120) NOT NULL UNIQUE,
    Telefono    NVARCHAR(15)  NOT NULL);

IF OBJECT_ID('dbo.Productos','U') IS NULL
CREATE TABLE dbo.Productos(
    IdProducto   INT IDENTITY(1,1) PRIMARY KEY,
    Nombre       NVARCHAR(100) NOT NULL UNIQUE,
    Descripcion  NVARCHAR(300) NULL,
    Precio       DECIMAL(10,2) NOT NULL CONSTRAINT CK_Productos_Precio CHECK (Precio > 0),
    Activo       BIT NOT NULL DEFAULT 1);

IF OBJECT_ID('dbo.Campanas','U') IS NULL
CREATE TABLE dbo.Campanas(
    IdCampana    INT IDENTITY(1,1) PRIMARY KEY,
    Nombre       NVARCHAR(100) NOT NULL UNIQUE,
    Objetivo     NVARCHAR(300) NOT NULL,
    FechaInicio  DATE NOT NULL,
    FechaFin     DATE NOT NULL,
    Presupuesto  DECIMAL(12,2) NOT NULL CONSTRAINT CK_Campanas_Presupuesto CHECK (Presupuesto > 0),
    CONSTRAINT CK_Campanas_Fechas CHECK (FechaFin >= FechaInicio));

IF OBJECT_ID('dbo.Campana_Producto','U') IS NULL
CREATE TABLE dbo.Campana_Producto(
    IdCampanaProducto INT IDENTITY(1,1) PRIMARY KEY,
    IdCampana  INT NOT NULL REFERENCES dbo.Campanas(IdCampana) ON DELETE CASCADE,
    IdProducto INT NOT NULL REFERENCES dbo.Productos(IdProducto),
    CONSTRAINT UQ_Campana_Producto UNIQUE (IdCampana, IdProducto));

IF OBJECT_ID('dbo.Situaciones_Comerciales','U') IS NULL
CREATE TABLE dbo.Situaciones_Comerciales(
    IdSituacion  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre       NVARCHAR(50)  NOT NULL UNIQUE,
    Descripcion  NVARCHAR(200) NULL);

-- ---------- Tablas del Core (las usarán Vendedor y Supervisor en la siguiente fase) ----------
IF OBJECT_ID('dbo.Oportunidades','U') IS NULL
CREATE TABLE dbo.Oportunidades(
    IdOportunidad     INT IDENTITY(1,1) PRIMARY KEY,
    IdCliente         INT NOT NULL REFERENCES dbo.Clientes(IdCliente),
    IdAsesor          INT NOT NULL REFERENCES dbo.Usuarios(IdUsuario),
    IdCampanaProducto INT NOT NULL REFERENCES dbo.Campana_Producto(IdCampanaProducto),
    Estado            NVARCHAR(20) NOT NULL DEFAULT 'Abierta' CHECK (Estado IN ('Abierta','Ganada','Perdida')),
    ValorEstimado     DECIMAL(12,2) NOT NULL CHECK (ValorEstimado > 0),
    ValorCierre       DECIMAL(12,2) NULL,
    FechaApertura     DATETIME NOT NULL DEFAULT GETDATE(),
    FechaCierre       DATETIME NULL);

IF OBJECT_ID('dbo.Interacciones','U') IS NULL
CREATE TABLE dbo.Interacciones(
    IdInteraccion      INT IDENTITY(1,1) PRIMARY KEY,
    IdOportunidad      INT NOT NULL REFERENCES dbo.Oportunidades(IdOportunidad),
    IdUsuario          INT NOT NULL REFERENCES dbo.Usuarios(IdUsuario),
    IdSituacion        INT NOT NULL REFERENCES dbo.Situaciones_Comerciales(IdSituacion),
    Tipo               NVARCHAR(30)  NOT NULL,
    AccionAplicada     NVARCHAR(500) NOT NULL,
    ResultadoObservado NVARCHAR(500) NOT NULL,
    FechaInteraccion   DATETIME NOT NULL DEFAULT GETDATE(),
    TiempoMinutos      INT NOT NULL CHECK (TiempoMinutos >= 0));

IF OBJECT_ID('dbo.Mejores_Practicas','U') IS NULL
CREATE TABLE dbo.Mejores_Practicas(
    IdPractica           INT IDENTITY(1,1) PRIMARY KEY,
    IdSituacion          INT NOT NULL REFERENCES dbo.Situaciones_Comerciales(IdSituacion),
    IdSegmento           INT NULL REFERENCES dbo.Segmentos_Cliente(IdSegmento),
    IdProducto           INT NULL REFERENCES dbo.Productos(IdProducto),
    IdInteraccionOrigen  INT NULL REFERENCES dbo.Interacciones(IdInteraccion),
    IdUsuarioValidador   INT NULL REFERENCES dbo.Usuarios(IdUsuario),
    Titulo               NVARCHAR(120) NOT NULL,
    Recomendacion        NVARCHAR(1000) NOT NULL,
    EstadoValidacion     NVARCHAR(20) NOT NULL DEFAULT 'Propuesta' CHECK (EstadoValidacion IN ('Propuesta','Validada','Rechazada')),
    FechaValidacion      DATETIME NULL);

IF OBJECT_ID('dbo.Aplicacion_Practicas','U') IS NULL
CREATE TABLE dbo.Aplicacion_Practicas(
    IdAplicacion        INT IDENTITY(1,1) PRIMARY KEY,
    IdPractica          INT NOT NULL REFERENCES dbo.Mejores_Practicas(IdPractica),
    IdInteraccion       INT NOT NULL REFERENCES dbo.Interacciones(IdInteraccion),
    ResultadoAplicacion NVARCHAR(500) NULL);

-- ---------- Datos iniciales ----------
IF NOT EXISTS (SELECT 1 FROM dbo.Roles)
INSERT INTO dbo.Roles(Nombre, Descripcion) VALUES
 ('Administrador','Gestiona usuarios y la información general del sistema'),
 ('Supervisor','Consulta resultados del equipo, compara vendedores y valida mejores prácticas'),
 ('Vendedor','Gestiona oportunidades, registra situaciones y acciones, consulta prácticas');

IF NOT EXISTS (SELECT 1 FROM dbo.Segmentos_Cliente)
INSERT INTO dbo.Segmentos_Cliente(Nombre, Descripcion) VALUES
 ('Estándar','Clientes regulares'),
 ('VIP','Clientes de atención prioritaria'),
 ('Corporativo','Empresas y clientes institucionales');

IF NOT EXISTS (SELECT 1 FROM dbo.Situaciones_Comerciales)
INSERT INTO dbo.Situaciones_Comerciales(Nombre, Descripcion) VALUES
 ('Objeción de precio','El cliente considera que el precio es alto'),
 ('Comparación con competidores','El cliente compara la oferta con otras empresas'),
 ('Dudas sobre el producto','El cliente necesita aclarar características o beneficios'),
 ('Atención a cliente VIP','Situación de atención a un cliente del segmento VIP');

-- Administrador inicial:  admin@minicrm.com  /  Admin123*   (cámbiela después del primer ingreso)
IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Correo = 'admin@minicrm.com')
INSERT INTO dbo.Usuarios(IdRol, Cedula, Nombres, Apellidos, Correo, ContrasenaHash, Activo)
SELECT IdRol, '1710034065', 'Administrador', 'Sistema', 'admin@minicrm.com',
       '10000.j+WGFoHZJpvFhRoHuLUC9Q==.WQdJJUGXKE0hzeeNSKsCbVGn1yquaKh1KgJAdJCBlmo=', 1
FROM dbo.Roles WHERE Nombre = 'Administrador';
