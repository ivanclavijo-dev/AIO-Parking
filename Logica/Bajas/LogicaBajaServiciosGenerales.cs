using DTO.ObjetosDTO;
using Entidad.Objetos;

namespace Logica.Bajas
{
    public class LogicaBajaServiciosGenerales
    {
        public int bajaServiciosGenerales(ServicioDTO servicio)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Validacion.ValidacionesGenerales validacion = new Validacion.ValidacionesGenerales();
            if (validacion.validarConexionBD())
            {
                if (validacion.validarExistenciaServicio(servicio.IdServicio))
                {
                    Persistencia.Bajas.SQLBajaServicio conexionPersistencia = new Persistencia.Bajas.SQLBajaServicio();
                    EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();
                    int resultado = conexionPersistencia.bajaServicio(servicio.IdServicio, empleadoLogueado.TipoEmpleado);
                    if (resultado == 0)
                    {
                        return 0;
                    }
                    else
                    {
                        RegistroABMServicio registro = new RegistroABMServicio(ensamblador.convertirServicioDTOAServicio(servicio), ensamblador.convertirUsuarioDTOAUsuario(empleadoLogueado));
                        Persistencia.Altas.SQLAltaABMServicio conexionPersistenciaABM = new Persistencia.Altas.SQLAltaABMServicio();
                        if (conexionPersistenciaABM.bajaABMServicioServicio(registro, empleadoLogueado.TipoEmpleado) == 1)
                        {
                            return 1;
                        }
                        else
                        {
                            return 0;
                        }
                    }
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 2;
            }
        }
    }
}
