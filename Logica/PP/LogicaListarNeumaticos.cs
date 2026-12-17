using DTO.ObjetosDTO;
using System.Collections.Generic;

namespace Logica.PP
{
    public class LogicaListarNeumaticos
    {
        public List<NeumaticoDTO> obtenerListaDeNeumaticos(int numPagina)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            //Insancio
            Persistencia.Listar.SQLListarNeumaticos conexionListarNeumaticos = new Persistencia.Listar.SQLListarNeumaticos();
            //Obtengo el listado de servicios
            List<Entidad.Objetos.Neumatico> listaNeumaticos = conexionListarNeumaticos.listarNeumaticos(empleadoLogueado.TipoEmpleado, numPagina);

            //Instancio un arreglo de ServicioDTO pues la presentación no sabe que es un objeto Servicio
            List<NeumaticoDTO> listaNeumaticosDTO = new List<NeumaticoDTO>();

            //Instancio la clase ensamblador la cual tiene convertores de DTO a Objeto y viceversa
            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            //Por cada elemento del listadoServicio se lo paso al convertidor para obtener su versión ServicioDTO y meterlo dentro del arreglo
            foreach (Entidad.Objetos.Neumatico neumaticoListado in listaNeumaticos)
            {
                listaNeumaticosDTO.Add(convertor.convertirNeumaticoANeumaticoDTO(neumaticoListado));
            }
            //Una vez termino paso el arreglo
            return listaNeumaticosDTO;
        }

        public List<NeumaticoDTO> filtrarNeumaticoMarca(int numeroPagina, int marcaBuscada)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Filtros.FiltrarNeumaticos conexionFiltrarNeumaticos = new Persistencia.Filtros.FiltrarNeumaticos();
            List<Entidad.Objetos.Neumatico> listaNeumaticos = conexionFiltrarNeumaticos.filtrarNeumaticosMarca(empleadoLogueado.TipoEmpleado, numeroPagina, marcaBuscada);

            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            List<NeumaticoDTO> listaNeumaticosDTO = new List<NeumaticoDTO>();

            foreach (Entidad.Objetos.Neumatico neumaticoListado in listaNeumaticos)
            {
                listaNeumaticosDTO.Add(convertor.convertirNeumaticoANeumaticoDTO(neumaticoListado));
            }
            return listaNeumaticosDTO;
        }

        public List<NeumaticoDTO> filtrarNeumaticoDisponibilidad(int numeroPagina, int disponibilidadBuscada)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Filtros.FiltrarNeumaticos conexionFiltrarNeumaticos = new Persistencia.Filtros.FiltrarNeumaticos();
            List<Entidad.Objetos.Neumatico> listaNeumaticos = conexionFiltrarNeumaticos.filtrarNeumaticosDisponibilidad(empleadoLogueado.TipoEmpleado, numeroPagina, disponibilidadBuscada);

            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            List<NeumaticoDTO> listaNeumaticosDTO = new List<NeumaticoDTO>();

            foreach (Entidad.Objetos.Neumatico neumaticoListado in listaNeumaticos)
            {
                listaNeumaticosDTO.Add(convertor.convertirNeumaticoANeumaticoDTO(neumaticoListado));
            }
            return listaNeumaticosDTO;
        }

        public List<NeumaticoDTO> filtrarNeumaticoRangoPrecio(int numeroPagina, int precioMin, int precioMax)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Filtros.FiltrarNeumaticos conexionFiltrarNeumaticos = new Persistencia.Filtros.FiltrarNeumaticos();
            List<Entidad.Objetos.Neumatico> listaNeumaticos = conexionFiltrarNeumaticos.filtrarNeumaticosRangoPrecio(empleadoLogueado.TipoEmpleado, numeroPagina, precioMin, precioMax);

            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            List<NeumaticoDTO> listaNeumaticosDTO = new List<NeumaticoDTO>();

            foreach (Entidad.Objetos.Neumatico neumaticoListado in listaNeumaticos)
            {
                listaNeumaticosDTO.Add(convertor.convertirNeumaticoANeumaticoDTO(neumaticoListado));
            }
            return listaNeumaticosDTO;
        }
    }
}
