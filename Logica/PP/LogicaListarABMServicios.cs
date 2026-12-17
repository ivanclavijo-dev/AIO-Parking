using DTO.ObjetosDTO;
using Entidad.Objetos;
using System.Collections.Generic;

namespace Logica.PP
{
    public class LogicaListarABMServicios
    {
        public List<RegistroABMServicioDTO> listarABMServicios(int numeroPagina)
        {
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO usuarioLogueado = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            List<RegistroABMServicioDTO> listaABMServiciosDTO = new List<RegistroABMServicioDTO>();
            List<RegistroABMServicio> listaABMServicios = new List<RegistroABMServicio>();

            Persistencia.Listar.SQLListarHistoricoServicios conexionListarABMServicios = new Persistencia.Listar.SQLListarHistoricoServicios();
            listaABMServicios = conexionListarABMServicios.listarHistoricos(usuarioLogueado.TipoEmpleado, numeroPagina);

            EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();

            foreach (RegistroABMServicio registroABMServicio in listaABMServicios)
            {
                listaABMServiciosDTO.Add(ensamblador.convertirRegistroABMServicioARegistroABMServicioDTO(registroABMServicio));
            }
            return listaABMServiciosDTO;
        }
    }
}
