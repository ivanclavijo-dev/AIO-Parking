using DTO.ObjetosDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica.Modificacion
{
    public class LogicaModificarFactura
    {
        public int pagarFactura(int idFactura, int metodoPago)
        {
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            UsuarioDTO usuario = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Modificaciones.SQLModificacionFactura sqlModificacionFactura = new Persistencia.Modificaciones.SQLModificacionFactura();
            return sqlModificacionFactura.pagarFactura(usuario.TipoEmpleado, idFactura, metodoPago);
        }

        public int cancelarFactura(int idFactura)
        {
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            UsuarioDTO usuario = cacheLogin.ObtenerEmpleadoLogueadoDTO();
            Persistencia.Modificaciones.SQLModificacionFactura sqlModificacionFactura = new Persistencia.Modificaciones.SQLModificacionFactura();
            return sqlModificacionFactura.cancelarFactura(usuario.TipoEmpleado, idFactura);
        }
    }
}
