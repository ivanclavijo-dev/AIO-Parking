using DTO.ObjetosDTO;
using System.Collections.Generic;

namespace Logica.PP
{
    public class LogicaListarABMCliente
    {
        public List<RegistroABMClienteDTO> obtenerListaDeRegistrosABMCliente(int numeroPagina)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            //Insancio
            Persistencia.Listar.SQLListarHistoricoCliente conexionListarHistoricoCliente = new Persistencia.Listar.SQLListarHistoricoCliente();
            //Obtengo el listado de usuarios
            List<Entidad.Objetos.RegistroABMClientes> listaHistoricos = conexionListarHistoricoCliente.listarHistoricos(empleadoLogueado.TipoEmpleado, numeroPagina);

            //Instancio un arreglo de UsuarioDTO pues la presentación no sabe que es un objeto Usuario
            List<RegistroABMClienteDTO> listaHistoricosDTO = new List<RegistroABMClienteDTO>();

            //Instancio la clase ensamblador la cual tiene convertores de DTO a Objeto y viceversa
            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            //Por cada elemento del listadoUsuario se lo paso al convertidor para obtener su versión UsuarioDTO y meterlo dentro del arreglo
            foreach (Entidad.Objetos.RegistroABMClientes historicoListado in listaHistoricos)
            {
                listaHistoricosDTO.Add(convertor.convertirRegistroABMClienteARegistroABMClienteDTO(historicoListado));
            }
            //Una vez termino paso el arreglo
            return listaHistoricosDTO;
        }
    }
}
