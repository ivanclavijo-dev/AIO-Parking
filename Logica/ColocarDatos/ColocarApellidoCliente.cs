using DTO.ObjetosDTO;
using Logica.Validacion;
using Persistencia.Obtener;
using System;

namespace Logica.ColocarDatos
{
    public class ColocarApellidoCliente
    {
        public string ObtenerApellidoCliente(string cedula)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            SQLObtenerApellidoCliente persistenciaSQL = new SQLObtenerApellidoCliente();
            ValidacionesGenerales validaciones = new ValidacionesGenerales();

            // Validamos si la persona existe
            if (validaciones.validarExistenciaPersona(cedula))
            {
                // Obtenemos el nombre del cliente si existe
                string apellidoCliente = persistenciaSQL.obtenerApellido(Convert.ToInt32(cedula), empleadoLogueado.TipoEmpleado);

                if (!string.IsNullOrEmpty(apellidoCliente))
                {
                    return apellidoCliente; // Se encontró el apellido
                }
                else
                {
                    // No se encontró el apellido, cliente no activo o no existe
                    return null;
                }
            }
            else
            {
                // Si la persona no existe, devolvemos null o algún otro valor para indicar que no existe
                return null;
            }
        }
    }
}
