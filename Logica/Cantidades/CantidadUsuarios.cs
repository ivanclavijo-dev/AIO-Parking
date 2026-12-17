namespace Logica.Cantidades
{
    public class CantidadUsuarios
    {
        public int contarUsuarios()
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();
            //Instancio
            Persistencia.Listar.SQLListarUsuarios conexionListarUsuarios = new Persistencia.Listar.SQLListarUsuarios();
            //Obtengo el listado de usuarios
            return conexionListarUsuarios.contarUsuarios(empleadoLogueado.TipoEmpleado);
        }
        public int contarUsuariosFiltrados(int tipoEmpleadoFiltrado)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();
            //Instancio
            Persistencia.Listar.SQLListarUsuarios conexionListarUsuarios = new Persistencia.Listar.SQLListarUsuarios();
            //Obtengo el listado de usuarios
            return conexionListarUsuarios.contarUsuariosFiltrados(tipoEmpleadoFiltrado, empleadoLogueado.TipoEmpleado);
        }
    }
}
