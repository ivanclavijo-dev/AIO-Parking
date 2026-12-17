using DTO.ObjetosDTO;
using System.Collections.Generic;

namespace Logica.PP
{
    public class LogicaListarABMVehiculos
    {
        public List<RegistroABMVehiculoDTO> listarRegistrosABMVehiculos(int numeroPagina)
        {
            //Extraigo los datos del empleado logueado
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            //Instancio un listado de registros ABMDto donde guardare la información
            List<RegistroABMVehiculoDTO> listaRegistrosABMVehiculos = new List<RegistroABMVehiculoDTO>();

            //Instancio el listado de historicos para obtener la información
            Persistencia.Listar.SQLListarHistoricoVehiculo conexionListarHistoricoVehiculo = new Persistencia.Listar.SQLListarHistoricoVehiculo();
            List<Entidad.Objetos.RegistroABMVehiculo> listaHistoricos = conexionListarHistoricoVehiculo.listarHistoricos(empleadoLogueado.TipoEmpleado, numeroPagina);

            //Instancio el transformador de objetos para convertir los objetos a DTO
            EnsambladorDTO.Ensamblador convertidor = new EnsambladorDTO.Ensamblador();

            //Por cada objeto en la lista de historicos, lo convierto a DTO y lo agrego a la lista de registros ABM
            foreach (Entidad.Objetos.RegistroABMVehiculo historicoListado in listaHistoricos)
            {
                listaRegistrosABMVehiculos.Add(convertidor.convertirRegistroABMVehiculoARegistroABMVehiculoDTO(historicoListado));
            }

            //Devuelvo la lista
            return listaRegistrosABMVehiculos;
        }
    }
}
