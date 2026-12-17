using DTO.ObjetosDTO;
using Entidad.Objetos;
using System.Collections.Generic;

namespace Logica.PP
{
    public class LogicaListarVehiculos
    {
        public List<VehiculoDTO> obtenerListaDeVehiculos(int numeroPagina)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            //Insancio
            Persistencia.Listar.SQLListarVehiculos conexionListarVehiculos = new Persistencia.Listar.SQLListarVehiculos();
            //Obtengo el listado de usuarios
            List<Vehiculo> listaVehiculos = conexionListarVehiculos.listarVehiculos(empleadoLogueado.TipoEmpleado, numeroPagina);

            //Instancio un arreglo de UsuarioDTO pues la presentación no sabe que es un objeto Usuario
            List<VehiculoDTO> listaVehiculosDTO = new List<VehiculoDTO>();

            //Instancio la clase ensamblador la cual tiene convertores de DTO a Objeto y viceversa
            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            //Por cada elemento del listadoUsuario se lo paso al convertidor para obtener su versión UsuarioDTO y meterlo dentro del arreglo
            foreach (Entidad.Objetos.Vehiculo vehiculoListado in listaVehiculos)
            {
                listaVehiculosDTO.Add(convertor.convertirVehiculoAVehiculoDTO(vehiculoListado));
            }
            //Una vez termino paso el arreglo
            return listaVehiculosDTO;
        }

        public List<VehiculoDTO> filtrarVehiculos(int vehiculoBuscado, int numeroPagina)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            //Insancio
            Persistencia.Filtros.FiltrarVehiculos conexionListarVehiculos = new Persistencia.Filtros.FiltrarVehiculos();
            //Obtengo el listado de usuarios
            List<Vehiculo> listaVehiculos = conexionListarVehiculos.filtrarVehiculoPorTipoVehiculo(empleadoLogueado.TipoEmpleado, vehiculoBuscado, numeroPagina);

            //Instancio un arreglo de VehiculoDTO pues la presentación no sabe que es un objeto Usuario
            List<VehiculoDTO> listaVehiculosDTO = new List<VehiculoDTO>();

            //Instancio la clase ensamblador la cual tiene convertores de DTO a Objeto y viceversa
            EnsambladorDTO.Ensamblador convertor = new EnsambladorDTO.Ensamblador();

            foreach (Entidad.Objetos.Vehiculo vehiculoListado in listaVehiculos)
            {
                listaVehiculosDTO.Add(convertor.convertirVehiculoAVehiculoDTO(vehiculoListado));
            }

            return listaVehiculosDTO;
        }
    }
}
