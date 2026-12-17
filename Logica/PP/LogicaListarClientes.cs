using DTO.ObjetosDTO;
using Entidad.Objetos;
using System.Collections.Generic;

namespace Logica.PP
{
    public class LogicaListarClientes
    {
        public List<ClienteDTOCompleto> obtenerListaDeClientes(int numeroPagina)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            //Insancio
            Persistencia.Listar.SQLListarCliente conexionListarUsuarios = new Persistencia.Listar.SQLListarCliente();
            //Obtengo el listado de usuarios
            List<Cliente> listaClientes = conexionListarUsuarios.listarClientes(empleadoLogueado.TipoEmpleado, numeroPagina);

            //Instancio un arreglo de UsuarioDTO pues la presentación no sabe que es un objeto Usuario
            List<ClienteDTOCompleto> listaClientesDTO = new List<ClienteDTOCompleto>();

            //Instancio la clase ensamblador la cual tiene convertores de DTO a Objeto y viceversa
            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            //Por cada elemento del listadoUsuario se lo paso al convertidor para obtener su versión UsuarioDTO y meterlo dentro del arreglo
            foreach (Entidad.Objetos.Cliente clienteListado in listaClientes)
            {
                listaClientesDTO.Add(convertor.convertirClienteAClienteDTOCompleto(clienteListado));
            }
            //Una vez termino paso el arreglo
            return listaClientesDTO;
        }
    }
}
