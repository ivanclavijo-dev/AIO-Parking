using DTO.ObjetosDTO;
using Logica.Cache;
using Logica.Validacion;
using Persistencia.Obtener;
using System.Collections.Generic;

namespace Logica.Estadisticas
{
    public class LogicaEstadisticaTiposVehiculos
    {
        public Dictionary<int, int> ObtenerTiposVehiculos()
        {
            CacheLogin cache = new CacheLogin();
            UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();
            SQLObtenerTiposVehiculos persistenciaSQLVehiculos = new SQLObtenerTiposVehiculos();

            return persistenciaSQLVehiculos.ObtenerTiposVehiculo(empleadoLogueado.TipoEmpleado);
        }
    }

    public class TipoVehiculoFrecuente
    {
        public int ObtenerTipoVehiculoFrecuente()
        {
            CacheLogin cache = new CacheLogin();
            UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();
            SQLObtenerTiposVehiculos persistenciaSQLTipoVehiculo = new SQLObtenerTiposVehiculos();
            ValidacionesGenerales validacionesGenerales = new ValidacionesGenerales();

            int tipoVehiculo = 0;

            if (validacionesGenerales.validarConexionBD())
            {
                tipoVehiculo = persistenciaSQLTipoVehiculo.ObtenerTipoVehiculoFrecuente(empleadoLogueado.TipoEmpleado);

                if (tipoVehiculo > 0)
                {
                    return tipoVehiculo;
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
