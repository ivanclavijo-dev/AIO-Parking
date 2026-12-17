namespace Logica.Cantidades
{
    public class CantidadNeumaticos
    {
        public int cantidadDeNeumaticos()
        {
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Listar.SQLListarNeumaticos cantidadNeumaticos = new Persistencia.Listar.SQLListarNeumaticos();
            return cantidadNeumaticos.cantidadDeNeumaticos(empleadoLogueado.TipoEmpleado);
        }

        public int cantidadDeNeumaticosMarca(int marcaBuscada)
        {
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Filtros.FiltrarNeumaticos filtrarNeumaticos = new Persistencia.Filtros.FiltrarNeumaticos();
            return filtrarNeumaticos.cantidadDeNeumaticosMarca(empleadoLogueado.TipoEmpleado, marcaBuscada);
        }

        public int cantidadDeNeumaticosDisponibilidad(int disponibilidadBuscada)
        {
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Filtros.FiltrarNeumaticos filtrarNeumaticos = new Persistencia.Filtros.FiltrarNeumaticos();
            return filtrarNeumaticos.cantidadDeNeumaticosDisponibilidad(empleadoLogueado.TipoEmpleado, disponibilidadBuscada);
        }

        public int cantidadDeNeumaticosPrecio(int precioMinimo, int precioMaximo)
        {
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Filtros.FiltrarNeumaticos filtrarNeumaticos = new Persistencia.Filtros.FiltrarNeumaticos();
            return filtrarNeumaticos.cantidadDeNeumaticosPrecio(empleadoLogueado.TipoEmpleado, precioMinimo, precioMaximo);
        }
    }
}
