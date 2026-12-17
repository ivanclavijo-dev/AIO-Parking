namespace Logica.Cantidades
{
    public class CantidadABMClientes
    {
        public int cantidadListada()
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Listar.SQLListarHistoricoCliente conexionListarHistoricoCliente = new Persistencia.Listar.SQLListarHistoricoCliente();
            return conexionListarHistoricoCliente.cantidadListada(empleadoLogueado.TipoEmpleado);
        }

        public int cantidadFiltrada(int tipoABMBuscado)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Filtros.SQLFiltrarABMCliente conexionListarHistoricoCliente = new Persistencia.Filtros.SQLFiltrarABMCliente();
            return conexionListarHistoricoCliente.cantidadFiltrada(empleadoLogueado.TipoEmpleado, tipoABMBuscado);
        }
    }
}
