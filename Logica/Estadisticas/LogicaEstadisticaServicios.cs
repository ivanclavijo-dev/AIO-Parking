using DTO.ObjetosDTO;
using Logica.Cache;
using Logica.Validacion;
using Persistencia.Obtener;
using System.Collections.Generic;

namespace Logica.Estadisticas
{
    public class LogicaEstadisticaServicios
    {
        public int ObtenerTipoServiciorecuente()
        {
            CacheLogin cache = new CacheLogin();
            UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();
            SQLObtenerServicio persistenciaSQLServicio = new SQLObtenerServicio();
            ValidacionesGenerales validacionesGenerales = new ValidacionesGenerales();

            int tipoServicio = -1;

            if (validacionesGenerales.validarConexionBD())
            {
                tipoServicio = persistenciaSQLServicio.ObtenerTipoServicioFrecuente(empleadoLogueado.TipoEmpleado);

                if (tipoServicio >= 0)
                {
                    return tipoServicio;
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

        public Dictionary<int, int> ObtenerTipoServicio()
        {
            CacheLogin cache = new CacheLogin();
            UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();
            SQLObtenerServicio persistenciaSQLServicio = new SQLObtenerServicio();

            return persistenciaSQLServicio.ObtenerTipoServicio(empleadoLogueado.TipoEmpleado);
        }
    }
}
