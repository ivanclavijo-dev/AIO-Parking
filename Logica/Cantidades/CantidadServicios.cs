namespace Logica.Cantidades
{
    public class CantidadServicios
    {
        public int obtenerCantidadServiciosGenerales()
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            //Instancio
            Persistencia.Listar.SQLListarServicios instanciaListarServicios = new Persistencia.Listar.SQLListarServicios();
            //Obtengo el listado de servicios
            int cantidadServicios = instanciaListarServicios.obtenerCantidadServicios(empleadoLogueado.TipoEmpleado);
            return cantidadServicios;
        }

        public int obtenerCantidadServiciosGeneralesFiltrados(bool filtrarTipoServicio, int valorBuscado)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            //Instancio
            Persistencia.Listar.SQLListarServicios instanciaListarServicio = new Persistencia.Listar.SQLListarServicios();
            //Obtengo el listado de servicios
            int cantidadServicios = 0;
            if (filtrarTipoServicio)
            {
                cantidadServicios = instanciaListarServicio.obtenerCantidadServiciosTipo(empleadoLogueado.TipoEmpleado, valorBuscado);
            }
            else
            {
                cantidadServicios = instanciaListarServicio.obtenerCantidadServiciosVehiculo(empleadoLogueado.TipoEmpleado, valorBuscado);
            }
            return cantidadServicios;
        }
    }
}
