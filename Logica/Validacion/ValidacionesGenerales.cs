using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Logica.Validacion
{
    public class ValidacionesGenerales
    {
        public bool validarLetras(string textoAValidar)
        {
            return Regex.IsMatch(textoAValidar, @"^[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$") && !string.IsNullOrEmpty(textoAValidar);
        }

        public bool validarNumeros(string textoAValidar)
        {
            return Regex.IsMatch(textoAValidar, @"^[0-9]+$") && textoAValidar != null;
        }

        public bool validarLetrasyNumeros(string textoAValidar)
        {
            if (textoAValidar != null)
            {
                return Regex.IsMatch(textoAValidar, @"^[a-zA-Z0-9\s]+$") && Regex.IsMatch(textoAValidar, @"[a-zA-Z]") && !string.IsNullOrEmpty(textoAValidar);
            }
            return false;
        }

        public bool validarFormatoMatricula(string textoAValidar)
        {
            // Primero verificar si el texto es nulo o vacío
            if (string.IsNullOrEmpty(textoAValidar))
            {
                return false;
            }

            // Luego, aplicar la validación de formato
            return Regex.IsMatch(textoAValidar, "^[A-Z]{3}-[0-9]{4}$");
        }


        public bool validarSeaNombreApellido(string textoAValidar)
        {
            if (textoAValidar != null)
            {
                return Regex.IsMatch(textoAValidar, @"^[a-zA-Z]+ [a-zA-Z]+$");
            }
            else
            {
                return false;
            }
        }

        public int valorComboDisponibilidad(string item)
        {
            item = item.Trim();
            if (item == "Disponible")
            {
                return 0;
            }
            else if (item == "No Disponible")
            {
                return 1;
            }
            else
            {
                return -1;
            }
        }

        public int valorComboMarca(string item)
        {
            item = item.Trim();
            if (item == "Pirelli")
            {
                return 0;
            }
            else if (item == "Michelin")
            {
                return 1;
            }
            else if (item == "Bridgestone")
            {
                return 2;
            }
            else
            {
                return -1;
            }
        }

        public bool validarFechaMayorAOtra(DateTime fechaInicial, DateTime fechaFin)
        {
            return fechaFin > fechaInicial;
        }


        public bool validarFecha(string fechaAValidar)
        {
            return DateTime.TryParseExact(fechaAValidar, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _);
        }

        public bool validarUnicidadUsuario(string usuario)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Buscar.ValidacionesBD validaciones = new Persistencia.Buscar.ValidacionesBD();
            return validaciones.validarUnicidadUsuario(usuario, empleadoLogueado.TipoEmpleado);

        }

        public bool validarExistenciaServicio(int id)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Buscar.ValidacionesBD validaciones = new Persistencia.Buscar.ValidacionesBD();
            return validaciones.validarExistenciaServicio(Convert.ToInt32(id), empleadoLogueado.TipoEmpleado);
        }

        public bool validarExistenciaNeumatico(int id)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Buscar.ValidacionesBD validaciones = new Persistencia.Buscar.ValidacionesBD();
            return validaciones.validarExistenciaNeumatico(Convert.ToInt32(id), empleadoLogueado.TipoEmpleado);
        }

        public bool validarExistenciaPersona(string cedulaPersona)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Buscar.ValidacionesBD validaciones = new Persistencia.Buscar.ValidacionesBD();
            if (cedulaPersona != "")
            {
                return validaciones.validarExistenciaPersona(Convert.ToInt32(cedulaPersona), empleadoLogueado.TipoEmpleado);
            }
            else
            {
                return false;
            }
        }

        public bool validarExistenciaCliente(string cedulaPersona)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Buscar.ValidacionesBD validaciones = new Persistencia.Buscar.ValidacionesBD();
            return validaciones.validarExistenciaCliente(Convert.ToInt32(cedulaPersona), empleadoLogueado.TipoEmpleado);
        }

        public bool validarExistenciaUsuario(string cedulaPersona)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Buscar.ValidacionesBD validaciones = new Persistencia.Buscar.ValidacionesBD();
            return validaciones.validarExistenciaUsuario(Convert.ToInt32(cedulaPersona), empleadoLogueado.TipoEmpleado);
        }

        public bool validarExistenciaUserUsuario(string usuario)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Buscar.ValidacionesBD validaciones = new Persistencia.Buscar.ValidacionesBD();
            return validaciones.validarExistenciaUserUsuario(usuario, empleadoLogueado.TipoEmpleado);
        }

        public bool validarExistenciaVehiculo(string matricula)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Buscar.ValidacionesBD validaciones = new Persistencia.Buscar.ValidacionesBD();
            return validaciones.validarExistenciaVehiculo(matricula, empleadoLogueado.TipoEmpleado);
        }

        public bool validarClienteActivo(string cedulaPersona)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Buscar.ValidacionesBD validaciones = new Persistencia.Buscar.ValidacionesBD();
            return validaciones.validarClienteActivo(Convert.ToInt32(cedulaPersona), empleadoLogueado.TipoEmpleado);
        }

        public bool validarUsuarioActivo(string cedulaPersona)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Buscar.ValidacionesBD validaciones = new Persistencia.Buscar.ValidacionesBD();
            return validaciones.validarUsuarioActivo(Convert.ToInt32(cedulaPersona), empleadoLogueado.TipoEmpleado);
        }

        public bool validarVehiculoActivo(string matricula)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Buscar.ValidacionesBD validaciones = new Persistencia.Buscar.ValidacionesBD();
            return validaciones.validarVehiculoActivo(matricula, empleadoLogueado.TipoEmpleado);
        }

        public bool validarConexionBD()
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            if (Persistencia.HacerConexion.obtenerConexion(empleadoLogueado.TipoEmpleado) == null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}