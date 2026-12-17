using DTO.ObjetosDTO;
using System.Collections.Generic;

namespace Logica.PP
{
    public class LogicaListarServicios
    {
        public List<ServicioDTO> obtenerListaDeServicios(int numeroPagina)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            //Insancio
            Persistencia.Listar.SQLListarServicios conexionListarServicios = new Persistencia.Listar.SQLListarServicios();
            //Obtengo el listado de servicios
            List<Entidad.Objetos.Servicio> listaServicios = conexionListarServicios.listarServicios(empleadoLogueado.TipoEmpleado, numeroPagina);

            //Instancio un arreglo de ServicioDTO pues la presentación no sabe que es un objeto Servicio
            List<ServicioDTO> listaServiciosDTO = new List<ServicioDTO>();

            //Instancio la clase ensamblador la cual tiene convertores de DTO a Objeto y viceversa
            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            //Por cada elemento del listadoServicio se lo paso al convertidor para obtener su versión ServicioDTO y meterlo dentro del arreglo
            foreach (Entidad.Objetos.Servicio servicioListado in listaServicios)
            {
                listaServiciosDTO.Add(convertor.convertirServicioAServicioDTO(servicioListado));
            }
            //Una vez termino paso el arreglo
            return listaServiciosDTO;
        }

        public List<ServicioDTO> filtrarTipoServicio(int tipoServicio, int numeroPagina)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            //Insancio
            Persistencia.Filtros.FiltrarServicios conexionFiltrarServicio = new Persistencia.Filtros.FiltrarServicios();
            //Obtengo el listado de servicios
            List<Entidad.Objetos.Servicio> listaServicios = conexionFiltrarServicio.filtrarServicioPorTipoServicio(empleadoLogueado.TipoEmpleado, tipoServicio, numeroPagina);

            //Instancio un arreglo de ServicioDTO pues la presentación no sabe que es un objeto Servicio
            List<ServicioDTO> listaServiciosDTO = new List<ServicioDTO>();

            //Instancio la clase ensamblador la cual tiene convertores de DTO a Objeto y viceversa
            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            //Por cada elemento del listadoServicio se lo paso al convertidor para obtener su versión ServicioDTO y meterlo dentro del arreglo
            foreach (Entidad.Objetos.Servicio servicioListado in listaServicios)
            {
                listaServiciosDTO.Add(convertor.convertirServicioAServicioDTO(servicioListado));
            }
            //Una vez termino paso el arreglo
            return listaServiciosDTO;
        }

        public List<ServicioDTO> filtrarTipoVehiculo(int tipoVehiculo, int numeroPagina)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            //Insancio
            Persistencia.Filtros.FiltrarServicios conexionFiltrarServicio = new Persistencia.Filtros.FiltrarServicios();
            //Obtengo el listado de servicios
            List<Entidad.Objetos.Servicio> listaServicios = conexionFiltrarServicio.filtrarServicioPorTipoVehiculo(empleadoLogueado.TipoEmpleado, tipoVehiculo, numeroPagina);

            //Instancio un arreglo de ServicioDTO pues la presentación no sabe que es un objeto Servicio
            List<ServicioDTO> listaServiciosDTO = new List<ServicioDTO>();

            //Instancio la clase ensamblador la cual tiene convertores de DTO a Objeto y viceversa
            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            //Por cada elemento del listadoServicio se lo paso al convertidor para obtener su versión ServicioDTO y meterlo dentro del arreglo
            foreach (Entidad.Objetos.Servicio servicioListado in listaServicios)
            {
                listaServiciosDTO.Add(convertor.convertirServicioAServicioDTO(servicioListado));
            }
            //Una vez termino paso el arreglo
            return listaServiciosDTO;
        }
    }
}
