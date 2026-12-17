-- =====================================================================
-- AIO Parking - Datos de prueba (DEMO)
-- Ejecutar DESPUÉS de schema.sql.
--
-- La clave AES de demo tiene que coincidir con el valor de "hashAES"
-- en AIO_Parking/App.config (por defecto: DEMO-PRUEBA).
--
-- Usuarios para entrar a la aplicación (contraseña de todos: Demo1234):
--   gerente   (Gerente)    cédula 10000001
--   jefe      (Jefe)       cédula 10000002
--   ejecutivo (Ejecutivo)  cédula 10000003
--   cajero    (Cajero)     cédula 10000004
-- =====================================================================

USE aio;
SET @k = 'DEMO-PRUEBA';
SET @hash = UPPER(SHA2('Demo1234', 256));   -- SHA-256 en hexadecimal y mayúsculas, igual que la app

-- ---------------------------------------------------------------------
-- EMPLEADOS (uno por rol)
-- ---------------------------------------------------------------------
INSERT INTO persona (cedula, nombre, apellido, ruta_imagen) VALUES
 (AES_ENCRYPT('10000001', @k), AES_ENCRYPT('Gabriela', @k), AES_ENCRYPT('Suárez', @k),   NULL),
 (AES_ENCRYPT('10000002', @k), AES_ENCRYPT('Jorge',    @k), AES_ENCRYPT('Méndez', @k),   NULL),
 (AES_ENCRYPT('10000003', @k), AES_ENCRYPT('Elena',    @k), AES_ENCRYPT('Rodríguez', @k), NULL),
 (AES_ENCRYPT('10000004', @k), AES_ENCRYPT('Carlos',   @k), AES_ENCRYPT('Pereira', @k),  NULL);

INSERT INTO empleado (cedula_empleado, usuario, contrasenia, tipo_empleado, estado_empleado) VALUES
 (AES_ENCRYPT('10000001', @k), AES_ENCRYPT('gerente',   @k), @hash, 0, 0),
 (AES_ENCRYPT('10000002', @k), AES_ENCRYPT('jefe',      @k), @hash, 1, 0),
 (AES_ENCRYPT('10000003', @k), AES_ENCRYPT('ejecutivo', @k), @hash, 2, 0),
 (AES_ENCRYPT('10000004', @k), AES_ENCRYPT('cajero',    @k), @hash, 3, 0);

-- ---------------------------------------------------------------------
-- CLIENTES Y VEHÍCULOS
-- ---------------------------------------------------------------------
INSERT INTO persona (cedula, nombre, apellido, ruta_imagen) VALUES
 (AES_ENCRYPT('20000001', @k), AES_ENCRYPT('Lucía',  @k), AES_ENCRYPT('Fernández', @k), NULL),
 (AES_ENCRYPT('20000002', @k), AES_ENCRYPT('Martín', @k), AES_ENCRYPT('Gómez', @k),     NULL),
 (AES_ENCRYPT('20000003', @k), AES_ENCRYPT('Sofía',  @k), AES_ENCRYPT('Techera', @k),   NULL);

INSERT INTO cliente (cedula_cliente, telefono, estado_cliente) VALUES
 (AES_ENCRYPT('20000001', @k), AES_ENCRYPT('099111222', @k), 0),
 (AES_ENCRYPT('20000002', @k), AES_ENCRYPT('098333444', @k), 0),
 (AES_ENCRYPT('20000003', @k), AES_ENCRYPT('091555666', @k), 0);

-- tipo_vehiculo: 0 Auto, 1 Moto, 2 Camioneta, 3 Camión pequeño, 4 Camión utilitario | tipo_de_cliente: 0 Eventual, 2 Mensual
INSERT INTO vehiculo (matricula, marca, modelo, tipo_vehiculo, tipo_de_cliente, cedula_cliente, estado_vehiculo) VALUES
 (AES_ENCRYPT('SAB-1234', @k), 'Fiat',    'Uno',     0, 0, AES_ENCRYPT('20000001', @k), 0),
 (AES_ENCRYPT('SBC-5678', @k), 'Honda',   'Wave',    1, 0, AES_ENCRYPT('20000002', @k), 0),
 (AES_ENCRYPT('SCD-9012', @k), 'Ford',    'Ranger',  2, 0, AES_ENCRYPT('20000003', @k), 0);

INSERT INTO vehiculo (matricula, marca, modelo, tipo_vehiculo, tipo_de_cliente, cedula_cliente, estado_vehiculo,
                      entrada_estimada, salida_estimada, plaza) VALUES
 (AES_ENCRYPT('SDE-3456', @k), 'Chevrolet', 'Onix', 0, 2, AES_ENCRYPT('20000001', @k), 0, '08:00:00', '18:00:00', 1);

-- ---------------------------------------------------------------------
-- SERVICIOS GENERALES: 4 tipos x 5 tipos de vehículo (nombre NULL: la app
-- muestra el tipo de servicio y el tipo de vehículo)
-- tipo_servicio: 0 Parking, 1 Lavado, 2 Alineación, 3 Balanceo
-- tipo_vehiculo: 0 Auto, 1 Moto, 2 Camioneta, 3 Camión pequeño, 4 Camión utilitario
-- ---------------------------------------------------------------------
INSERT INTO servicio (nombre, tipo_servicio, tipo_vehiculo, precio, disponibilidad, tiempo_estimado) VALUES
 (NULL, 0, 0, 100, 0, '01:00:00'),
 (NULL, 0, 1, 60, 0, '01:00:00'),
 (NULL, 0, 2, 140, 0, '01:00:00'),
 (NULL, 0, 3, 200, 0, '01:00:00'),
 (NULL, 0, 4, 260, 0, '01:00:00'),
 (NULL, 1, 0, 450, 0, '00:45:00'),
 (NULL, 1, 1, 250, 0, '00:45:00'),
 (NULL, 1, 2, 650, 0, '00:45:00'),
 (NULL, 1, 3, 950, 0, '00:45:00'),
 (NULL, 1, 4, 1200, 0, '00:45:00'),
 (NULL, 2, 0, 700, 0, '00:45:00'),
 (NULL, 2, 1, 400, 0, '00:45:00'),
 (NULL, 2, 2, 900, 0, '00:45:00'),
 (NULL, 2, 3, 1300, 0, '00:45:00'),
 (NULL, 2, 4, 1600, 0, '00:45:00'),
 (NULL, 3, 0, 600, 0, '00:45:00'),
 (NULL, 3, 1, 350, 0, '00:45:00'),
 (NULL, 3, 2, 800, 0, '00:45:00'),
 (NULL, 3, 3, 1100, 0, '00:45:00'),
 (NULL, 3, 4, 1400, 0, '00:45:00');

-- ---------------------------------------------------------------------
-- NEUMÁTICOS (cada uno tiene su servicio tipo 5 = venta de neumático)
-- marca: 0 Pirelli, 1 Michelin, 2 Bridgestone
-- ---------------------------------------------------------------------
INSERT INTO servicio (nombre, tipo_servicio, tipo_vehiculo, precio, disponibilidad, tiempo_estimado)
VALUES (NULL, 5, NULL, 3200, 0, NULL);
SET @s1 = LAST_INSERT_ID();
INSERT INTO neumatico (modelo, rodado, perfil, ancho, stock, marca, ruta_imagen)
VALUES ('Primacy 4', 16, 60, 205, 12, 1, NULL);
INSERT INTO pertenece (id_servicio, id_neumatico) VALUES (@s1, LAST_INSERT_ID());

INSERT INTO servicio (nombre, tipo_servicio, tipo_vehiculo, precio, disponibilidad, tiempo_estimado)
VALUES (NULL, 5, NULL, 2800, 0, NULL);
SET @s2 = LAST_INSERT_ID();
INSERT INTO neumatico (modelo, rodado, perfil, ancho, stock, marca, ruta_imagen)
VALUES ('P1 Cinturato', 15, 65, 195, 8, 0, NULL);
INSERT INTO pertenece (id_servicio, id_neumatico) VALUES (@s2, LAST_INSERT_ID());

INSERT INTO servicio (nombre, tipo_servicio, tipo_vehiculo, precio, disponibilidad, tiempo_estimado)
VALUES (NULL, 5, NULL, 4100, 0, NULL);
SET @s3 = LAST_INSERT_ID();
INSERT INTO neumatico (modelo, rodado, perfil, ancho, stock, marca, ruta_imagen)
VALUES ('Turanza', 17, 55, 225, 5, 2, NULL);
INSERT INTO pertenece (id_servicio, id_neumatico) VALUES (@s3, LAST_INSERT_ID());
