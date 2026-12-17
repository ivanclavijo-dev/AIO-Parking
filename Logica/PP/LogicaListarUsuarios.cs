using DTO.ObjetosDTO;
using Entidad.Objetos;
using System.Collections.Generic;

namespace Logica.PP
{
    public class LogicaListarUsuarios
    {
        public List<UsuarioDTO> obtenerListaDeUsuarios(int pagina)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            //Insancio
            Persistencia.Listar.SQLListarUsuarios conexionListarUsuarios = new Persistencia.Listar.SQLListarUsuarios();
            //Obtengo el listado de usuarios
            List<Usuario> listaUsuarios = conexionListarUsuarios.listarUsuarios(empleadoLogueado.TipoEmpleado, pagina);

            //Instancio un arreglo de UsuarioDTO pues la presentación no sabe que es un objeto Usuario
            List<UsuarioDTO> listaUsuariosDTO = new List<UsuarioDTO>();

            //Instancio la clase ensamblador la cual tiene convertores de DTO a Objeto y viceversa
            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            //Por cada elemento del listadoUsuario se lo paso al convertidor para obtener su versión UsuarioDTO y meterlo dentro del arreglo
            foreach (Entidad.Objetos.Usuario usuarioListado in listaUsuarios)
            {
                listaUsuariosDTO.Add(convertor.convertirUsuarioAUsuarioDTO(usuarioListado));
            }
            //Una vez termino paso el arreglo
            return listaUsuariosDTO;
        }

        public List<UsuarioDTO> obtenerFiltroDeUsuario(int tipoEmpleadoFiltrado, int pagina)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            //Insancio
            Persistencia.Filtros.FiltrarEmpleados conexionListarUsuarios = new Persistencia.Filtros.FiltrarEmpleados();
            //Obtengo el listado de usuarios
            List<Usuario> listaUsuarios = conexionListarUsuarios.filtrarEmpleadoPorTipo(tipoEmpleadoFiltrado, empleadoLogueado.TipoEmpleado, pagina);

            //Instancio un arreglo de UsuarioDTO pues la presentación no sabe que es un objeto Usuario
            List<UsuarioDTO> listaUsuariosDTO = new List<UsuarioDTO>();

            //Instancio la clase ensamblador la cual tiene convertores de DTO a Objeto y viceversa
            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            //Por cada elemento del listadoUsuario se lo paso al convertidor para obtener su versión UsuarioDTO y meterlo dentro del arreglo
            foreach (Entidad.Objetos.Usuario usuarioListado in listaUsuarios)
            {
                listaUsuariosDTO.Add(convertor.convertirUsuarioAUsuarioDTO(usuarioListado));
            }

            //Una vez termino paso el arreglo
            return listaUsuariosDTO;
        }
    }
}
