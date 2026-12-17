-- =====================================================================
-- AIO Parking - Esquema de base de datos (MariaDB 10.4+ / MySQL 8)
-- Reconstruido a partir de las consultas SQL del proyecto.
--
-- Notas:
--  * Los datos personales se guardan cifrados con AES_ENCRYPT, por eso
--    esas columnas son VARBINARY (cedula, nombre, apellido, telefono,
--    usuario, matricula).
--  * Los códigos numéricos (tipo_*, estado_*) se documentan en los
--    comentarios de cada columna.
-- =====================================================================

CREATE DATABASE IF NOT EXISTS aio CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE aio;

SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS abm_factura, abm_servicio, abm_vehiculo, abm_cliente,
    posee, recibe, pertenece, factura, neumatico, servicio, plaza,
    vehiculo, empleado, cliente, persona;
SET FOREIGN_KEY_CHECKS = 1;

-- ---------------------------------------------------------------------
-- PERSONAS
-- ---------------------------------------------------------------------
CREATE TABLE persona (
    cedula       VARBINARY(64)  NOT NULL,           -- cifrada (AES)
    nombre       VARBINARY(255) NOT NULL,           -- cifrado (AES)
    apellido     VARBINARY(255) NOT NULL,           -- cifrado (AES)
    ruta_imagen  VARCHAR(255)   NULL,
    PRIMARY KEY (cedula)
) ENGINE=InnoDB;

CREATE TABLE cliente (
    cedula_cliente  VARBINARY(64) NOT NULL,         -- cifrada (AES)
    telefono        VARBINARY(64) NOT NULL,         -- cifrado (AES)
    estado_cliente  TINYINT       NOT NULL DEFAULT 0, -- 0 = activo, 1 = baja
    PRIMARY KEY (cedula_cliente),
    CONSTRAINT fk_cliente_persona FOREIGN KEY (cedula_cliente)
        REFERENCES persona (cedula)
) ENGINE=InnoDB;

CREATE TABLE empleado (
    cedula_empleado  VARBINARY(64)  NOT NULL,       -- cifrada (AES)
    usuario          VARBINARY(255) NOT NULL,       -- cifrado (AES)
    contrasenia      VARCHAR(255)   NOT NULL,       -- hash de la contraseña
    tipo_empleado    TINYINT        NOT NULL,       -- 0 Gerente, 1 Jefe, 2 Ejecutivo, 3 Cajero
    estado_empleado  TINYINT        NOT NULL DEFAULT 0, -- 0 = activo, 1 = baja
    PRIMARY KEY (cedula_empleado),
    UNIQUE KEY uq_empleado_usuario (usuario),
    CONSTRAINT fk_empleado_persona FOREIGN KEY (cedula_empleado)
        REFERENCES persona (cedula)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- VEHÍCULOS Y PLAZAS
-- ---------------------------------------------------------------------
CREATE TABLE vehiculo (
    matricula        VARBINARY(64) NOT NULL,        -- cifrada (AES)
    marca            VARCHAR(50)   NOT NULL,
    modelo           VARCHAR(50)   NOT NULL,
    tipo_vehiculo    TINYINT       NOT NULL,        -- 0 Auto, 1 Moto, 2 Camioneta, 3 Camión pequeño, 4 Camión utilitario
    tipo_de_cliente  TINYINT       NOT NULL,        -- 0 Eventual, 2 Mensual
    cedula_cliente   VARBINARY(64) NOT NULL,        -- cifrada (AES)
    estado_vehiculo  TINYINT       NOT NULL DEFAULT 0, -- 0 = activo, 1 = baja
    entrada_estimada TIME          NULL,
    salida_estimada  TIME          NULL,
    plaza            INT           NULL,            -- plaza asignada (clientes mensuales)
    PRIMARY KEY (matricula),
    KEY idx_vehiculo_cliente (cedula_cliente),
    CONSTRAINT fk_vehiculo_cliente FOREIGN KEY (cedula_cliente)
        REFERENCES cliente (cedula_cliente)
) ENGINE=InnoDB;

CREATE TABLE plaza (
    id_plaza       INT     NOT NULL,                -- 1-30 Planta Baja, 31-60 Piso 1, 61-90 Piso 2
    estado_actual  TINYINT NOT NULL DEFAULT 0,      -- ver enum EstadoPlaza en la GUI
    PRIMARY KEY (id_plaza)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- SERVICIOS Y NEUMÁTICOS
-- ---------------------------------------------------------------------
CREATE TABLE servicio (
    id_servicio      INT          NOT NULL AUTO_INCREMENT,
    nombre           VARCHAR(100) NULL,
    tipo_servicio    TINYINT      NOT NULL,         -- 0 Parking, 1 Lavado, 2 Alineación, 3 Balanceo, 5 Venta de neumático
    tipo_vehiculo    TINYINT      NULL,             -- 0 Auto, 1 Moto, 2 Camioneta, 3 Camión pequeño, 4 Camión utilitario (NULL en neumáticos)
    precio           INT          NOT NULL,
    disponibilidad   TINYINT      NOT NULL DEFAULT 0, -- 0 = disponible, 1 = baja
    tiempo_estimado  TIME         NULL,
    PRIMARY KEY (id_servicio)
) ENGINE=InnoDB;

CREATE TABLE neumatico (
    id_neumatico  INT          NOT NULL AUTO_INCREMENT,
    modelo        VARCHAR(100) NOT NULL,
    rodado        INT          NOT NULL,
    perfil        INT          NOT NULL,
    ancho         INT          NOT NULL,
    stock         INT          NOT NULL DEFAULT 0,
    marca         INT          NOT NULL,            -- 0 Pirelli, 1 Michelin, 2 Bridgestone
    ruta_imagen   VARCHAR(255) NULL,
    PRIMARY KEY (id_neumatico)
) ENGINE=InnoDB;

CREATE TABLE pertenece (
    id_servicio   INT NOT NULL,
    id_neumatico  INT NOT NULL,
    PRIMARY KEY (id_servicio, id_neumatico),
    CONSTRAINT fk_pertenece_servicio  FOREIGN KEY (id_servicio)  REFERENCES servicio (id_servicio),
    CONSTRAINT fk_pertenece_neumatico FOREIGN KEY (id_neumatico) REFERENCES neumatico (id_neumatico)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- FACTURACIÓN
-- ---------------------------------------------------------------------
CREATE TABLE factura (
    num_factura        INT      NOT NULL,           -- lo genera la aplicación
    precio_total       INT      NOT NULL,
    estado_factura     TINYINT  NOT NULL DEFAULT 0, -- 0 creada, 1 pagada, 2 cancelada (según los UPDATE)
    metodo_de_pago     TINYINT  NULL,               -- 1 Efectivo, 2 Tarjeta, 3 Transferencia
    fecha_hora_pago    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (num_factura)
) ENGINE=InnoDB;

-- Un vehículo "recibe" un servicio; al salir se le asigna la factura.
CREATE TABLE recibe (
    matricula           VARBINARY(64) NOT NULL,     -- cifrada (AES)
    id_servicio         INT           NOT NULL,
    fecha_hora_ingreso  DATETIME      NOT NULL,
    fecha_hora_salida   DATETIME      NULL,
    precio_servicio     INT           NOT NULL,
    cantidad_comprada   INT           NOT NULL DEFAULT 1,
    descuento           INT           NOT NULL DEFAULT 0,
    num_factura         INT           NULL,
    PRIMARY KEY (matricula, id_servicio, fecha_hora_ingreso),
    KEY idx_recibe_factura (num_factura),
    CONSTRAINT fk_recibe_vehiculo  FOREIGN KEY (matricula)   REFERENCES vehiculo (matricula),
    CONSTRAINT fk_recibe_servicio  FOREIGN KEY (id_servicio) REFERENCES servicio (id_servicio),
    CONSTRAINT fk_recibe_factura   FOREIGN KEY (num_factura) REFERENCES factura (num_factura)
) ENGINE=InnoDB;

-- Ocupación de una plaza por un vehículo.
CREATE TABLE posee (
    id_plaza            INT           NOT NULL,
    id_servicio         INT           NOT NULL,
    matricula           VARBINARY(64) NOT NULL,     -- cifrada (AES)
    fecha_hora_ingreso  DATETIME      NOT NULL,
    hora_ingreso        TIME          NULL,
    hora_salida         TIME          NULL,
    PRIMARY KEY (id_plaza, id_servicio, matricula, fecha_hora_ingreso),
    CONSTRAINT fk_posee_plaza    FOREIGN KEY (id_plaza)    REFERENCES plaza (id_plaza),
    CONSTRAINT fk_posee_servicio FOREIGN KEY (id_servicio) REFERENCES servicio (id_servicio)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- HISTÓRICOS (ABM = alta / baja / modificación)
-- tipo_abm: 0 alta, 1 baja, 2 modificación
-- ---------------------------------------------------------------------
CREATE TABLE abm_cliente (
    id_abm_cliente         INT           NOT NULL AUTO_INCREMENT,
    fecha_hora_abm_cliente DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    cedula_empleado        VARBINARY(64) NOT NULL,
    cedula_cliente         VARBINARY(64) NOT NULL,
    descripcion            VARCHAR(500)  NOT NULL,
    tipo_abm               TINYINT       NOT NULL,
    PRIMARY KEY (id_abm_cliente)
) ENGINE=InnoDB;

CREATE TABLE abm_vehiculo (
    id_abm_vehiculo          INT           NOT NULL AUTO_INCREMENT,
    fecha_hora_abm_vehiculo  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    cedula_empleado          VARBINARY(64) NOT NULL,
    matricula                VARBINARY(64) NOT NULL,
    descripcion              VARCHAR(500)  NOT NULL,
    tipo_abm                 TINYINT       NOT NULL,
    PRIMARY KEY (id_abm_vehiculo)
) ENGINE=InnoDB;

CREATE TABLE abm_servicio (
    id_abm_servicio          INT           NOT NULL AUTO_INCREMENT,
    fecha_hora_abm_servicio  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    cedula_empleado          VARBINARY(64) NOT NULL,
    id_servicio              INT           NOT NULL,
    descripcion              VARCHAR(500)  NOT NULL,
    tipo_abm                 TINYINT       NOT NULL,
    PRIMARY KEY (id_abm_servicio),
    CONSTRAINT fk_abm_servicio FOREIGN KEY (id_servicio) REFERENCES servicio (id_servicio)
) ENGINE=InnoDB;

-- Esta tabla solo se LEE desde la aplicación (estadísticas de servicios).
-- Se completa con el trigger de más abajo cuando una factura se paga.
CREATE TABLE abm_factura (
    id_abm_factura  INT      NOT NULL AUTO_INCREMENT,
    num_factura     INT      NOT NULL,
    id_servicio     INT      NOT NULL,
    fecha_hora      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id_abm_factura),
    CONSTRAINT fk_abm_factura_servicio FOREIGN KEY (id_servicio) REFERENCES servicio (id_servicio)
) ENGINE=InnoDB;

DELIMITER $$
CREATE TRIGGER trg_factura_pagada
AFTER UPDATE ON factura
FOR EACH ROW
BEGIN
    IF NEW.estado_factura = 1 AND OLD.estado_factura <> 1 THEN
        INSERT INTO abm_factura (num_factura, id_servicio)
        SELECT NEW.num_factura, r.id_servicio
        FROM recibe r
        WHERE r.num_factura = NEW.num_factura;
    END IF;
END$$
DELIMITER ;

-- ---------------------------------------------------------------------
-- DATOS BASE: las 90 plazas del estacionamiento
-- ---------------------------------------------------------------------
INSERT INTO plaza (id_plaza, estado_actual)
WITH RECURSIVE n (i) AS (
    SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < 90
)
SELECT i, 0 FROM n;

-- ---------------------------------------------------------------------
-- USUARIO DE BASE DE DATOS PARA PROBAR (ejecutar como root, una sola vez)
-- La app usa por ahora "usuarioDBA" en localhost (modo desarrollo).
-- Cambiá CAMBIAR por la contraseña que pongas en app.config.
-- ---------------------------------------------------------------------
-- CREATE USER 'usuarioDBA'@'localhost' IDENTIFIED BY 'CAMBIAR';
-- GRANT ALL PRIVILEGES ON aio.* TO 'usuarioDBA'@'localhost';
-- FLUSH PRIVILEGES;
