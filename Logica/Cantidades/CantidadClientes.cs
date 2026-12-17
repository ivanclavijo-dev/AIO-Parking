namespace Logica.Cantidades
{
    public class CantidadClientes
    {
        public int contarCliente()
        {
            Cache.CacheLogin cacheLogin = Cache.CacheLogin.ObtenerInstancia();
            int tipoEmpleadoLogueado = cacheLogin.ObtenerEmpleadoLogueadoDTO().TipoEmpleado;

            Persistencia.Listar.SQLListarCliente listarCliente = new Persistencia.Listar.SQLListarCliente();
            return listarCliente.contarClientes(tipoEmpleadoLogueado);
        }
    }
}
