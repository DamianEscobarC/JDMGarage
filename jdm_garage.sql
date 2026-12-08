-- =============================================
-- JDM GARAGE
-- Sistema de Gestion de Taller Mecanico
-- Motor de base de datos: MySQL
-- =============================================

DROP DATABASE IF EXISTS jdm_garage;

CREATE DATABASE jdm_garage
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE jdm_garage;

-- =============================================
-- 1. TABLA CLIENTES
-- =============================================

CREATE TABLE Clientes (
    IdCliente INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(60) NOT NULL,
    Apellido VARCHAR(60) NOT NULL,
    Telefono VARCHAR(20) NOT NULL,
    Correo VARCHAR(120)
) ENGINE=InnoDB;

-- =============================================
-- 2. TABLA SERVICIOS
-- =============================================

CREATE TABLE Servicios (
    IdServicio INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(255),
    PrecioBase INT NOT NULL,
    CHECK (PrecioBase >= 0)
) ENGINE=InnoDB;

-- =============================================
-- 3. TABLA VEHICULOS
-- =============================================

CREATE TABLE Vehiculos (
    IdVehiculo INT AUTO_INCREMENT PRIMARY KEY,
    IdCliente INT NOT NULL,
    Marca VARCHAR(50) NOT NULL,
    Modelo VARCHAR(80) NOT NULL,
    Anio INT NOT NULL,
    Patente VARCHAR(10) NOT NULL UNIQUE,
    Motor VARCHAR(50) NOT NULL,
    Kilometraje INT NOT NULL DEFAULT 0,
    Color VARCHAR(50),

    CHECK (Anio >= 1900),
    CHECK (Kilometraje >= 0),

    CONSTRAINT FK_Vehiculo_Cliente
        FOREIGN KEY (IdCliente)
        REFERENCES Clientes(IdCliente)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
) ENGINE=InnoDB;

-- =============================================
-- 4. TABLA ORDENES DE TRABAJO
-- =============================================

CREATE TABLE OrdenesTrabajo (
    IdOrden INT AUTO_INCREMENT PRIMARY KEY,
    IdVehiculo INT NOT NULL,
    IdServicio INT NOT NULL,
    FechaIngreso DATE NOT NULL,
    Estado ENUM(
        'Pendiente',
        'En proceso',
        'Completado',
        'Cancelado'
    ) NOT NULL DEFAULT 'Pendiente',
    CostoTotal INT NOT NULL,
    Observaciones TEXT,

    CHECK (CostoTotal >= 0),

    CONSTRAINT FK_Orden_Vehiculo
        FOREIGN KEY (IdVehiculo)
        REFERENCES Vehiculos(IdVehiculo)
        ON UPDATE CASCADE
        ON DELETE RESTRICT,

    CONSTRAINT FK_Orden_Servicio
        FOREIGN KEY (IdServicio)
        REFERENCES Servicios(IdServicio)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
) ENGINE=InnoDB;

-- =============================================
-- 5. REGISTROS INICIALES: CLIENTES
-- =============================================

INSERT INTO Clientes
(Nombre, Apellido, Telefono, Correo)
VALUES
('Matias', 'Rojas', '+56900000001', 'matias@example.com'),
('Sebastian', 'Vargas', '+56900000002', 'sebastian@example.com'),
('Diego', 'Morales', '+56900000003', 'diego@example.com'),
('Nicolas', 'Fuentes', '+56900000004', 'nicolas@example.com'),
('Felipe', 'Castillo', '+56900000005', 'felipe@example.com'),
('Camila', 'Torres', '+56900000006', 'camila@example.com'),
('Benjamin', 'Silva', '+56900000007', 'benjamin@example.com'),
('Javier', 'Herrera', '+56900000008', 'javier@example.com'),
('Valentina', 'Reyes', '+56900000009', 'valentina@example.com'),
('Cristobal', 'Munoz', '+56900000010', 'cristobal@example.com');

-- =============================================
-- 6. REGISTROS INICIALES: SERVICIOS
-- Precios expresados en pesos chilenos (CLP)
-- =============================================

INSERT INTO Servicios
(Nombre, Descripcion, PrecioBase)
VALUES
(
    'Cambio de aceite y filtros',
    'Mantenimiento preventivo del motor.',
    65000
),
(
    'Diagnostico de motor',
    'Revision y deteccion de fallas mecanicas.',
    45000
),
(
    'Instalacion de turbo',
    'Montaje y revision del sistema de sobrealimentacion.',
    450000
),
(
    'Reprogramacion ECU Stage 1',
    'Optimizacion de parametros de la ECU.',
    250000
),
(
    'Instalacion de coilovers',
    'Montaje y ajuste de suspension deportiva.',
    180000
),
(
    'Alineacion y balanceo',
    'Ajuste de geometria y balanceo de ruedas.',
    40000
),
(
    'Cambio de embrague',
    'Reemplazo del conjunto de embrague.',
    220000
),
(
    'Instalacion de escape deportivo',
    'Montaje de sistema de escape deportivo.',
    150000
),
(
    'Mantenimiento de motor rotativo',
    'Revision especializada de motores Wankel.',
    280000
),
(
    'Cambio de frenos',
    'Reemplazo y revision del sistema de frenado.',
    120000
);

-- =============================================
-- 7. REGISTROS INICIALES: VEHICULOS JDM
-- =============================================

INSERT INTO Vehiculos
(IdCliente, Marca, Modelo, Anio, Patente,
 Motor, Kilometraje, Color)
VALUES
(
    1, 'Nissan', 'Skyline GT-R R34',
    1999, 'JDM001', 'RB26DETT', 98000, 'Bayside Blue'
),
(
    2, 'Mazda', 'MX-5 Miata NA',
    1994, 'JDM002', 'BP-ZE', 145000, 'Rojo'
),
(
    3, 'Toyota', 'Supra MK4 A80',
    1998, 'JDM003', '2JZ-GTE', 112000, 'Blanco'
),
(
    4, 'Toyota', 'Sprinter Trueno AE86',
    1985, 'JDM004', '4A-GE', 210000, 'Blanco y negro'
),
(
    5, 'Mazda', 'RX-7 FD',
    1995, 'JDM005', '13B-REW', 87000, 'Amarillo'
),
(
    6, 'Honda', 'Civic Type R EK9',
    1998, 'JDM006', 'B16B', 156000, 'Championship White'
),
(
    7, 'Nissan', 'Silvia S15 Spec-R',
    2000, 'JDM007', 'SR20DET', 124000, 'Gris'
),
(
    8, 'Mitsubishi', 'Lancer Evolution IX',
    2006, 'JDM008', '4G63T', 103000, 'Rojo'
),
(
    9, 'Subaru', 'Impreza WRX STI',
    2004, 'JDM009', 'EJ207', 135000, 'World Rally Blue'
),
(
    10, 'Honda', 'NSX NA1',
    1992, 'JDM010', 'C30A', 76000, 'Rojo'
);

-- =============================================
-- 8. REGISTROS INICIALES: ORDENES DE TRABAJO
-- =============================================

INSERT INTO OrdenesTrabajo
(IdVehiculo, IdServicio, FechaIngreso,
 Estado, CostoTotal, Observaciones)
VALUES
(
    1, 3, '2026-12-01', 'En proceso', 450000,
    'Instalacion y revision del sistema twin turbo.'
),
(
    2, 1, '2026-12-01', 'Completado', 65000,
    'Cambio de aceite sintetico y filtro.'
),
(
    3, 4, '2026-12-02', 'Completado', 250000,
    'Ajuste de ECU para motor 2JZ-GTE.'
),
(
    4, 5, '2026-12-02', 'Pendiente', 180000,
    'Instalacion de suspension deportiva.'
),
(
    5, 9, '2026-12-03', 'En proceso', 280000,
    'Revision de compresion del motor rotativo.'
),
(
    6, 10, '2026-12-03', 'Completado', 120000,
    'Cambio de pastillas y revision de discos.'
),
(
    7, 8, '2026-12-04', 'Pendiente', 150000,
    'Instalacion de escape deportivo.'
),
(
    8, 7, '2026-12-04', 'Completado', 220000,
    'Reemplazo del conjunto de embrague.'
),
(
    9, 6, '2026-12-05', 'Completado', 40000,
    'Alineacion y balanceo de las cuatro ruedas.'
),
(
    10, 2, '2026-12-05', 'Pendiente', 45000,
    'Diagnostico general del motor V6.'
);

-- =============================================
-- 9. VERIFICACION DE LAS TABLAS
-- =============================================

SELECT * FROM Clientes;
SELECT * FROM Servicios;
SELECT * FROM Vehiculos;
SELECT * FROM OrdenesTrabajo;

-- =============================================
-- 10. CONSULTA DE ORDENES CON DATOS RELACIONADOS
-- =============================================

SELECT
    o.IdOrden,
    CONCAT(c.Nombre, ' ', c.Apellido) AS Cliente,
    CONCAT(v.Marca, ' ', v.Modelo) AS Vehiculo,
    v.Patente,
    v.Motor,
    s.Nombre AS Servicio,
    o.FechaIngreso,
    o.Estado,
    o.CostoTotal,
    o.Observaciones
FROM OrdenesTrabajo o
INNER JOIN Vehiculos v
    ON o.IdVehiculo = v.IdVehiculo
INNER JOIN Clientes c
    ON v.IdCliente = c.IdCliente
INNER JOIN Servicios s
    ON o.IdServicio = s.IdServicio
ORDER BY o.IdOrden;

-- =============================================
-- FIN DEL SCRIPT
-- =============================================