-- ============================================================
-- Script de inicialización para la base de datos taxiSMG v5.0
-- Compatible con PostgreSQL 14/15 y superior
-- Soporte completo: viajes colectivos, turnos, ubicaciones,
-- reservaciones, paqueteria
-- ============================================================

-- Eliminar tablas si existen (por orden de dependencia)
DROP TABLE IF EXISTS ubicaciones CASCADE;
DROP TABLE IF EXISTS paquetes CASCADE;
DROP TABLE IF EXISTS pasajeros_viaje CASCADE;
DROP TABLE IF EXISTS registro_unidades_turno CASCADE;
DROP TABLE IF EXISTS turnos CASCADE;
DROP TABLE IF EXISTS viajes CASCADE;
DROP TABLE IF EXISTS rutas_precios CASCADE;
DROP TABLE IF EXISTS taxistas CASCADE;
DROP TABLE IF EXISTS vehiculos CASCADE;
DROP TABLE IF EXISTS pasajeros CASCADE;
DROP TABLE IF EXISTS usuarios CASCADE;

-- 1. Usuarios del Sistema
CREATE TABLE usuarios (
    id SERIAL PRIMARY KEY,
    usuario VARCHAR(50) UNIQUE NOT NULL,
    contrasena_hash VARCHAR(64) NOT NULL,
    nombre_completo VARCHAR(100) NOT NULL,
    rol VARCHAR(50) NOT NULL CHECK (rol IN ('Administrador', 'Operador')),
    estado VARCHAR(20) DEFAULT 'Activo' CHECK (estado IN ('Activo', 'Bloqueado'))
);

-- Usuario admin y operador (contraseña: admin)
INSERT INTO usuarios (usuario, contrasena_hash, nombre_completo, rol, estado) VALUES
('admin',    '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'Administrador del Sistema', 'Administrador', 'Activo'),
('operador', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'Operador de Turno',         'Operador', 'Activo');

-- ============================================================
-- 2. Vehiculos (con datos extendidos)
CREATE TABLE vehiculos (
    id SERIAL PRIMARY KEY,
    numero_economico VARCHAR(30) NOT NULL DEFAULT '',
    placa VARCHAR(20) UNIQUE NOT NULL,
    marca VARCHAR(50) NOT NULL,
    modelo VARCHAR(50) NOT NULL,
    anio INT NOT NULL,
    color VARCHAR(30),
    numero_serie VARCHAR(50),
    capacidad_pasajeros INT NOT NULL DEFAULT 4 CHECK (capacidad_pasajeros >= 1),
    tipo_combustible VARCHAR(30) DEFAULT 'Gasolina',
    tarjeta_circulacion VARCHAR(100),
    estado VARCHAR(30) NOT NULL DEFAULT 'Disponible',
    propietario VARCHAR(150),
    conductor_asignado VARCHAR(150)
);

-- 3. Pasajeros (Directorio)
CREATE TABLE pasajeros (
    id SERIAL PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    apellidos VARCHAR(150) NOT NULL DEFAULT '',
    telefono VARCHAR(20) NOT NULL,
    edad INT NOT NULL CHECK (edad >= 0),
    genero VARCHAR(20) NOT NULL,
    destino VARCHAR(200),
    tiempo_llegada TIME,
    tipo VARCHAR(20) CHECK (tipo IN ('Presencial', 'Reservada')),
    direccion_origen VARCHAR(200),
    hora_solicitud TIME,
    punto_recogida VARCHAR(200),
    hora_reservada TIME,
    lugares_reservados INTEGER DEFAULT 1,
    fecha_registro TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL
);

-- 4. Taxistas (con datos personales extendidos)
CREATE TABLE taxistas (
    id SERIAL PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    apellidos VARCHAR(150) NOT NULL DEFAULT '',
    licencia VARCHAR(50) UNIQUE NOT NULL,
    telefono VARCHAR(20) NOT NULL,
    direccion VARCHAR(200),
    fecha_nacimiento DATE,
    numero_emergencia VARCHAR(20),
    fecha_vencimiento_licencia DATE,
    rfc VARCHAR(100),
    foto TEXT,
    activo BOOLEAN DEFAULT TRUE NOT NULL
);

-- 5. Rutas y Precios
CREATE TABLE rutas_precios (
    id SERIAL PRIMARY KEY,
    origen VARCHAR(150) NOT NULL DEFAULT '',
    destino VARCHAR(150) NOT NULL DEFAULT '',
    nombre_ruta VARCHAR(100) UNIQUE NOT NULL,
    precio NUMERIC(10, 2) NOT NULL CHECK (precio >= 0),
    estado VARCHAR(20) NOT NULL DEFAULT 'Activo'
);

-- 6. Viajes
CREATE TABLE viajes (
    id SERIAL PRIMARY KEY,
    folio VARCHAR(20) UNIQUE NOT NULL,
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
    fecha_programada DATE NOT NULL,
    hora_programada TIME NOT NULL,
    taxista_id INT NOT NULL REFERENCES taxistas(id) ON DELETE RESTRICT,
    vehiculo_id INT NOT NULL REFERENCES vehiculos(id) ON DELETE RESTRICT,
    ruta_destino_final VARCHAR(150) NOT NULL,
    tarifa NUMERIC(10, 2) NOT NULL DEFAULT 0 CHECK (tarifa >= 0),
    observaciones_generales TEXT,
    estado VARCHAR(20) DEFAULT 'Programado' NOT NULL
        CHECK (estado IN ('Programado', 'En Curso', 'Completado', 'Cancelado')),
    operador_id INT REFERENCES usuarios(id),
    hora_salida TIME,
    hora_llegada TIME
);

CREATE INDEX IF NOT EXISTS idx_viajes_fecha ON viajes(fecha_programada);
CREATE INDEX IF NOT EXISTS idx_viajes_estado ON viajes(estado);

-- 7. Pasajeros por Viaje
CREATE TABLE pasajeros_viaje (
    id SERIAL PRIMARY KEY,
    viaje_id INT NOT NULL REFERENCES viajes(id) ON DELETE CASCADE,
    nombre_pasajero VARCHAR(100) NOT NULL,
    es_menor BOOLEAN DEFAULT FALSE NOT NULL,
    ruta_destino VARCHAR(150) NOT NULL,
    precio NUMERIC(10, 2) NOT NULL DEFAULT 0 CHECK (precio >= 0),
    observacion TEXT
);

-- 8. Turnos
CREATE TABLE turnos (
    id SERIAL PRIMARY KEY,
    operador_id INT NOT NULL REFERENCES usuarios(id) ON DELETE RESTRICT,
    fecha_inicio TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fecha_fin TIMESTAMP,
    activo BOOLEAN NOT NULL DEFAULT TRUE
);

-- 9. Registro de Unidades por Turno
CREATE TABLE registro_unidades_turno (
    id SERIAL PRIMARY KEY,
    turno_id INT NOT NULL REFERENCES turnos(id) ON DELETE CASCADE,
    vehiculo_id INT NOT NULL REFERENCES vehiculos(id) ON DELETE RESTRICT,
    hora_entrada TIME NOT NULL,
    hora_salida TIME,
    observaciones TEXT
);

-- 10. Ubicaciones en Tiempo Real
CREATE TABLE ubicaciones (
    id SERIAL PRIMARY KEY,
    viaje_id INT REFERENCES viajes(id) ON DELETE CASCADE,
    vehiculo_id INT NOT NULL REFERENCES vehiculos(id) ON DELETE RESTRICT,
    taxista_id INT REFERENCES taxistas(id) ON DELETE RESTRICT,
    telefono VARCHAR(20),
    fuente VARCHAR(20) NOT NULL DEFAULT 'Telefono' CHECK (fuente IN ('GPS', 'Telefono', 'Manual')),
    latitud DECIMAL(10, 7) NOT NULL,
    longitud DECIMAL(10, 7) NOT NULL,
    timestamp TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    velocidad DECIMAL(6, 2) DEFAULT 0,
    CONSTRAINT chk_latitud CHECK (latitud >= -90 AND latitud <= 90),
    CONSTRAINT chk_longitud CHECK (longitud >= -180 AND longitud <= 180)
);

CREATE INDEX IF NOT EXISTS idx_ubicaciones_viaje ON ubicaciones(viaje_id);
CREATE INDEX IF NOT EXISTS idx_ubicaciones_vehiculo ON ubicaciones(vehiculo_id);
CREATE INDEX IF NOT EXISTS idx_ubicaciones_timestamp ON ubicaciones(timestamp DESC);

-- 11. Paquetes
CREATE TABLE paquetes (
    id              SERIAL PRIMARY KEY,
    remitente       VARCHAR(150) NOT NULL,
    destinatario    VARCHAR(150) NOT NULL,
    telefono_destinatario VARCHAR(20),
    direccion_origen    VARCHAR(200),
    direccion_destino   VARCHAR(200),
    descripcion     TEXT,
    peso            NUMERIC(10,2) DEFAULT 0,
    precio          NUMERIC(10,2) NOT NULL DEFAULT 0,
    fecha_envio     DATE NOT NULL DEFAULT CURRENT_DATE,
    estado          VARCHAR(30) NOT NULL DEFAULT 'Pendiente',
    taxista_id      INT REFERENCES taxistas(id),
    vehiculo_id     INT REFERENCES vehiculos(id)
);
