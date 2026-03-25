-- ============================================
-- CREACIÓN DE TABLAS PARA SUPERMERCADO (SQLite)
-- ============================================

-- Tabla de categorías de productos
CREATE TABLE Categoria (
    id_categoria   INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre         VARCHAR(50) NOT NULL,
    descripcion    TEXT,
    estado         BOOLEAN DEFAULT 1
);

-- Tabla de proveedores
CREATE TABLE Proveedor (
    id_proveedor   INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre         VARCHAR(100) NOT NULL,
    contacto       VARCHAR(100),
    telefono       VARCHAR(15),
    correo         VARCHAR(100),
    direccion      VARCHAR(150),
    estado         BOOLEAN DEFAULT 1
);

-- Tabla de productos
CREATE TABLE Producto (
    id_producto    INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre         VARCHAR(100) NOT NULL,
    descripcion    TEXT,
    precio         DECIMAL(10,2) NOT NULL,
    stock          INTEGER NOT NULL,
    id_categoria   INTEGER NOT NULL,
    id_proveedor   INTEGER NOT NULL,
    fecha_ingreso  DATE DEFAULT CURRENT_DATE,
    estado         BOOLEAN DEFAULT 1,
    FOREIGN KEY (id_categoria) REFERENCES Categoria(id_categoria),
    FOREIGN KEY (id_proveedor) REFERENCES Proveedor(id_proveedor)
);

-- Tabla de clientes
CREATE TABLE Cliente (
    id_cliente     INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre         VARCHAR(100) NOT NULL,
    documento      VARCHAR(20) UNIQUE NOT NULL,
    telefono       VARCHAR(15),
    direccion      VARCHAR(150),
    correo         VARCHAR(100),
    fecha_registro DATE DEFAULT CURRENT_DATE,
    estado         BOOLEAN DEFAULT 1
);

-- Tabla de empleados
CREATE TABLE Empleado (
    id_empleado      INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre           VARCHAR(100) NOT NULL,
    documento        VARCHAR(20) UNIQUE NOT NULL,
    cargo            VARCHAR(50) NOT NULL,
    telefono         VARCHAR(15),
    correo           VARCHAR(100),
    fecha_contratacion DATE DEFAULT CURRENT_DATE,
    salario          DECIMAL(10,2),
    estado           BOOLEAN DEFAULT 1
);

-- Tabla de ventas
CREATE TABLE Venta (
    id_venta     INTEGER PRIMARY KEY AUTOINCREMENT,
    fecha_venta  DATETIME DEFAULT CURRENT_TIMESTAMP,
    id_cliente   INTEGER NOT NULL,
    id_empleado  INTEGER NOT NULL,
    total        DECIMAL(10,2) NOT NULL,
    metodo_pago  VARCHAR(20) NOT NULL,
    estado       BOOLEAN DEFAULT 1,
    FOREIGN KEY (id_cliente) REFERENCES Cliente(id_cliente),
    FOREIGN KEY (id_empleado) REFERENCES Empleado(id_empleado)
);

-- Tabla de detalle de ventas
CREATE TABLE Detalle_Venta (
    id_detalle      INTEGER PRIMARY KEY AUTOINCREMENT,
    id_venta        INTEGER NOT NULL,
    id_producto     INTEGER NOT NULL,
    cantidad        INTEGER NOT NULL,
    precio_unitario DECIMAL(10,2) NOT NULL,
    subtotal        DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (id_venta) REFERENCES Venta(id_venta),
    FOREIGN KEY (id_producto) REFERENCES Producto(id_producto)
);
