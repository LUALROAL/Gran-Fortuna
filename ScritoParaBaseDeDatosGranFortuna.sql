-- =============================================
-- TABLA: Usuarios (Personal del restaurante)
-- =============================================
CREATE TABLE Usuarios (
    UsuarioId INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Rol NVARCHAR(50) NOT NULL DEFAULT 'Administrador',
    FechaCreacion DATETIME2 DEFAULT GETDATE(),
    Activo BIT DEFAULT 1
);

SELECT * FROM Usuarios

-- =============================================
-- TABLA: CategoriasMenu (Categorías de platos)
-- =============================================
CREATE TABLE CategoriasMenu (
    CategoriaId INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(255),
    TipoCliente NVARCHAR(50) NOT NULL,
    Activo BIT DEFAULT 1
);

-- =============================================
-- TABLA: Menus (Platos disponibles)
-- =============================================
CREATE TABLE Menus (
    MenuId INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(150) NOT NULL,
    Descripcion NVARCHAR(500),
    Precio DECIMAL(10,2) NOT NULL,
    CategoriaId INT NOT NULL,
    ImagenUrl NVARCHAR(500),
    Disponible BIT DEFAULT 1,
    FechaCreacion DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY (CategoriaId) REFERENCES CategoriasMenu(CategoriaId)
);

-- =============================================
-- TABLA: Mesas (Mesas del restaurante)
-- =============================================
CREATE TABLE Mesas (
    MesaId INT PRIMARY KEY IDENTITY(1,1),
    NumeroMesa NVARCHAR(20) NOT NULL UNIQUE,
    Capacidad INT NOT NULL,
    Estado NVARCHAR(50) DEFAULT 'Disponible',
    Ubicacion NVARCHAR(100)
);

-- =============================================
-- TABLA: Ordenes (Órdenes de comida)
-- =============================================
CREATE TABLE Ordenes (
    OrdenId INT PRIMARY KEY IDENTITY(1,1),
    MesaId INT NOT NULL,
    Estado NVARCHAR(50) DEFAULT 'Pendiente',
    Total DECIMAL(10,2) DEFAULT 0,
    FechaCreacion DATETIME2 DEFAULT GETDATE(),
    FechaCierre DATETIME2,
    FOREIGN KEY (MesaId) REFERENCES Mesas(MesaId)
);

-- =============================================
-- TABLA: DetalleOrden (Detalle de platos en cada orden)
-- =============================================
CREATE TABLE DetalleOrden (
    DetalleOrdenId INT PRIMARY KEY IDENTITY(1,1),
    OrdenId INT NOT NULL,
    MenuId INT NOT NULL,
    Cantidad INT NOT NULL DEFAULT 1,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL,
    Comentarios NVARCHAR(500),
    FOREIGN KEY (OrdenId) REFERENCES Ordenes(OrdenId),
    FOREIGN KEY (MenuId) REFERENCES Menus(MenuId)
);

-- =============================================
-- TABLA: Facturas (Comprobantes de venta)
-- =============================================
CREATE TABLE Facturas (
    FacturaId INT PRIMARY KEY IDENTITY(1,1),
    OrdenId INT NOT NULL UNIQUE,
    NumeroFactura NVARCHAR(50) UNIQUE NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL,
    Impuesto DECIMAL(10,2) NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    MetodoPago NVARCHAR(50) NOT NULL,
    FechaEmision DATETIME2 DEFAULT GETDATE(),
    UsuarioId INT NOT NULL,
    FOREIGN KEY (OrdenId) REFERENCES Ordenes(OrdenId),
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(UsuarioId)
);

-- =============================================
-- TABLA: Reportes (Reportes del restaurante)
-- =============================================
CREATE TABLE Reportes (
    ReporteId INT PRIMARY KEY IDENTITY(1,1),
    TipoReporte NVARCHAR(100) NOT NULL,
    FechaInicio DATETIME2 NOT NULL,
    FechaFin DATETIME2 NOT NULL,
    UsuarioId INT NOT NULL,
    FechaGeneracion DATETIME2 DEFAULT GETDATE(),
    RutaArchivo NVARCHAR(500)
);