using DTO.ObjetosDTO;
using Entidad.Objetos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica.PP
{
    public class LogicaListarFacturas
    {
        public List<FacturaDTO> obtenerListaDeFacturas(int pagina)
        {
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO usuarioDTO = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            List<FacturaDTO> listaFacturasDTO = new List<FacturaDTO>();

            Persistencia.Listar.SQLListarFacturas listarFacturas = new Persistencia.Listar.SQLListarFacturas();

            List<Factura> facturas = listarFacturas.listarFacturas(usuarioDTO.TipoEmpleado, pagina);

            EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();

            foreach (Factura factura in facturas)
            {
                FacturaDTO facturaDTO = ensamblador.convertirFacturaAFacturaDTO(factura);
                listaFacturasDTO.Add(facturaDTO);
            }

            return listaFacturasDTO;
        }
    }
}
