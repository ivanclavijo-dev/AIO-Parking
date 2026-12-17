# AIO Parking

Sistema de gestión de estacionamientos de escritorio, desarrollado como **proyecto de egreso** de la orientación Desarrollo y Soporte (UTU, 2024).

> **Estado:** proyecto académico. Se publica como parte de mi portfolio. El script de la base de datos todavía no está incluido (ver [Roadmap](#roadmap)).

## Capturas

<!-- Reemplazá estas rutas con tus capturas (carpeta /docs) -->
![Login](docs/login.png)
![Plazas](docs/plazas.png)
![Facturación](docs/facturacion.png)

## Funcionalidades

- **Login por roles:** Gerente, Jefe, Ejecutivo y Cajero, cada uno con su usuario de base de datos.
- **Gestión de clientes, vehículos y usuarios** (alta, baja, modificación, búsqueda y filtros).
- **Plazas:** vista por planta (Planta Baja, Piso 1 y Piso 2) con el estado de cada lugar.
- **Servicios y neumáticos:** catálogo, carrito de artículos y asignación a vehículos.
- **Facturación** con generación de facturas en PDF.
- **Históricos** de clientes, vehículos, servicios y facturación.
- **Estadísticas:** ventas semanales y totales, tipos de vehículos, tipos de cliente y servicios.

## Tecnologías

| Área | Herramientas |
| --- | --- |
| Lenguaje | C# |
| Interfaz | Windows Forms, .NET Framework 4.8 (MetroFramework y MaterialSkin) |
| Base de datos | MariaDB / MySQL, con ADO.NET (`MySql.Data`) |
| PDF | iTextSharp, PdfSharpCore |
| Entorno | Virtualización con Proxmox |

## Arquitectura

El proyecto está organizado en capas, cada una en su propio proyecto de la solución:

```
AIO_Parking   → Presentación (formularios y controles de usuario)
Logica        → Reglas de negocio, validaciones, caché de sesión, PDF y estadísticas
Persistencia  → Acceso a datos (consultas SQL parametrizadas)
Entidad       → Objetos del dominio
DTO           → Objetos de transferencia entre capas
```

Algunas decisiones de diseño:

- Consultas parametrizadas para evitar inyección SQL.
- Datos personales cifrados en la base de datos con `AES_ENCRYPT` / `AES_DECRYPT`.
- Contraseñas almacenadas como hash.
- Usuarios de base de datos con permisos distintos según el rol.
- Baja lógica mediante estados en vez de borrar registros.

## Cómo ejecutarlo

### Requisitos

- Windows
- Visual Studio 2019 o superior, con la carga de trabajo de escritorio .NET
- MariaDB o MySQL

### Pasos

1. Cloná el repositorio:
   ```bash
   git clone https://github.com/ivanclavijo-dev/AIO-Parking.git
   ```
2. Abrí `AIO_Parking.sln` en Visual Studio. Los paquetes NuGet se restauran al compilar.
3. Creá una base de datos llamada `aio` en tu servidor local.
4. Ejecutá los scripts de esquema y datos de prueba *(pendiente, ver Roadmap)*.
5. Configurá las conexiones en `Persistencia/app.config`. Los valores `CAMBIAR` hay que reemplazarlos por tus usuarios, contraseñas y clave de cifrado:
   ```xml
   <add name="Persistencia.Properties.Settings.conexionLogin"
        connectionString="server=localhost;user=usuarioLogin;pwd=CAMBIAR;database=aio;SslMode=none" />
   ```
   La clave de cifrado se define en el setting `hashAES`.
6. Compilá y ejecutá el proyecto `AIO_Parking`.

## Roadmap

Cosas que sé que faltan o se pueden mejorar:

- [ ] Agregar `schema.sql` y `seed.sql` con usuarios de prueba por rol.
- [ ] Mover credenciales y clave de cifrado fuera del código (variables de entorno o archivo de configuración local).
- [ ] Reemplazar SHA-256 por un algoritmo con salt (bcrypt, Argon2 o PBKDF2).
- [ ] Quitar el modo desarrollo fijo en `HacerConexion` y respetar los permisos por rol.
- [ ] Reducir código repetido en las clases de persistencia.
- [ ] Generar el diseño de plazas dinámicamente a partir de la base de datos.
- [ ] Pruebas automatizadas.

## Licencias de terceros

El proyecto usa **iTextSharp 5.5**, licenciado bajo AGPL. Tenelo en cuenta si pensás reutilizar o distribuir el código.

## Autor

**Iván Clavijo**
Estudiante de Ingeniería en Informática (UDE)
[LinkedIn](https://www.linkedin.com/in/iv%C3%A1nclavijoperfil/) · [GitHub](https://github.com/ivanclavijo-dev)
