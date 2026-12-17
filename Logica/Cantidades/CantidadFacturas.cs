using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica.Cantidades
{
    public class CantidadFacturas
    {
        public int obtenerCantidadDeFacturas()
        {
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO usuarioDTO = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Listar.SQLListarFacturas instanciaListar = new Persistencia.Listar.SQLListarFacturas();
            return instanciaListar.obtenerCantidadDeFacturas(usuarioDTO.TipoEmpleado);
        }
    }
}
