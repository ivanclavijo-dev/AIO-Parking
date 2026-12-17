using DTO.ObjetosDTO;
using Logica.Validacion;
using Persistencia.Obtener;
using System;

namespace Logica.ColocarDatos
{
    public class ColocarNombreCliente
    {
        public string ObtenerNombreApellidoCliente(string cedula)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            SQLObtenerNombreCliente persistenciaSQL = new SQLObtenerNombreCliente();
            ValidacionesGenerales validaciones = new ValidacionesGenerales();

            // Validamos si la persona existe
            if (validaciones.validarExistenciaPersona(cedula))
            {
                // Obtenemos el nombre del cliente si existe
                string nombreCliente = persistenciaSQL.obtenerNombre(Convert.ToInt32(cedula), empleadoLogueado.TipoEmpleado);

                if (!string.IsNullOrEmpty(nombreCliente))
                {
                    return nombreCliente; // Se encontró el apellido
                }
                else
                {
                    // No se encontró el apellido, cliente no activo o no existe
                    return "No se encontro a la persona";
                }
            }
            else
            {
                // Si la persona no existe, devolvemos null o algún otro valor para indicar que no existe
                return "No se encontro a la persona";
            }
        }
    }
}
