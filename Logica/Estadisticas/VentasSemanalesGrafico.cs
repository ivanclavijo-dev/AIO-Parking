using DTO.ObjetosDTO;
using Logica.Cache;
using Persistencia.Obtener;
using System;
using System.Collections.Generic;

namespace Logica.Estadisticas
{
    public class VentasSemanalesGrafico
    {
        public Dictionary<DateTime, decimal> ObtenerVentasPorDiaUltimaSemana()
        {
            CacheLogin cache = new CacheLogin();
            UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();
            SQLObtenerVentaSemana persistenciaSQLVenta = new SQLObtenerVentaSemana();

            // Llamar a la capa de persistencia para obtener ventas por día
            return persistenciaSQLVenta.ObtenerVentasPorDia(empleadoLogueado.TipoEmpleado);
        }
    }
}
