using DTO.ObjetosDTO;
using Entidad.Objetos;
using System.Collections.Generic;

namespace Logica.PP
{
    public class LogicaListarPlazas
    {
        public List<PlazaDTO> listarPlazas(int idPlazaMinimo, int idPlazaMaximo)
        {
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO usuario = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Listar.SQLListarPlazas instanciaObtenerPlaza = new Persistencia.Listar.SQLListarPlazas();

            List<PlazaDTO> listaPlazasDTO = new List<PlazaDTO>();
            List<Plaza> listaPlaza = new List<Plaza>();

            listaPlaza = instanciaObtenerPlaza.listarPlazas(idPlazaMinimo, idPlazaMaximo, usuario.TipoEmpleado);

            EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();

            foreach (Plaza plaza in listaPlaza)
            {
                PlazaDTO plazaDTO = ensamblador.convertirPlazaAPlazaDTO(plaza);
                listaPlazasDTO.Add(plazaDTO);
            }
            return listaPlazasDTO;
        }
    }
}
