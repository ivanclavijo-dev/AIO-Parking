namespace Logica.Cantidades
{
    public class CantidadVehiculos
    {
        public int cantidadVehiculo()
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Listar.SQLListarVehiculos instanciaListarVehiculo = new Persistencia.Listar.SQLListarVehiculos();
            int cantidadVehiculos = instanciaListarVehiculo.contarVehiculos(empleadoLogueado.TipoEmpleado);
            return cantidadVehiculos;
        }

        public int cantidadVehiculoFiltrado(int vehiculoBuscado)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Filtros.FiltrarVehiculos instanciaFiltrarVehiculo = new Persistencia.Filtros.FiltrarVehiculos();
            int cantidadVehiculos = instanciaFiltrarVehiculo.contarVehiculosPorTipoVehiculo(empleadoLogueado.TipoEmpleado, vehiculoBuscado);
            return cantidadVehiculos;
        }
    }
}
