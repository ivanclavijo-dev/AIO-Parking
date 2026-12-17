using DTO.ObjetosDTO;
using Logica.Cache;
using Logica.Validacion;
using Persistencia.Obtener;
using System.Collections.Generic;

namespace Logica.Estadisticas
{
    public class LogicaEstadisticaTiposCliente
    {
        public Dictionary<int, int> ObtenerTiposDeCliente()
        {
            CacheLogin cache = new CacheLogin();
            UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();
            SQLObtenerTiposCliente persistenciaSQLVenta = new SQLObtenerTiposCliente();

            return persistenciaSQLVenta.ObtenerCantidadClientesActivos(empleadoLogueado.TipoEmpleado);
        }
    }


    public class TipoClienteFrecuente
    {
        public int ObtenerTipoClienteFrecuente()
        {
            CacheLogin cache = new CacheLogin();
            UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();
            SQLObtenerTiposCliente persistenciaSQLTipoCliente = new SQLObtenerTiposCliente();
            ValidacionesGenerales validacionesGenerales = new ValidacionesGenerales();

            int tipoCliente = 0;

            if (validacionesGenerales.validarConexionBD())
            {
                tipoCliente = persistenciaSQLTipoCliente.ObtenerTipoClienteFrecuente(empleadoLogueado.TipoEmpleado);

                if (tipoCliente > 0)
                {
                    return tipoCliente;
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return -1;
            }
        }
    }
}
