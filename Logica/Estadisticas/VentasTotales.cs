using DTO.ObjetosDTO;
using Logica.Cache;
using Logica.Validacion;
using Persistencia.Obtener;

namespace Logica.Estadisticas
{
    public class VentasTotales
    {
        public decimal ObtenerTotalVentasUltimaSemana()
        {
            CacheLogin cache = new CacheLogin();
            UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();
            SQLObtenerVentaSemana persistenciaSQLVenta = new SQLObtenerVentaSemana();
            ValidacionesGenerales validacionesGenerales = new ValidacionesGenerales();

            decimal totalVentas = 0;

            if (validacionesGenerales.validarConexionBD())
            {
                totalVentas = persistenciaSQLVenta.obtenerVentas(empleadoLogueado.TipoEmpleado);

                if (totalVentas > 0)
                {
                    // Ventas encontradas en la última semana
                    return totalVentas;
                }
                else
                {
                    // No hay ventas en la última semana
                    return 0;
                }
            }
            else
            {
                // En caso de no poder conectar con la BD, devolver un valor especial o lanzar una excepción
                return -1; // Valor indicativo de error de conexión
            }
        }
    }
}
