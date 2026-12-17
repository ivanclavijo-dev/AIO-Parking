using DTO.ObjetosDTO;
using Entidad.Objetos;
using Logica.Validacion;

namespace Logica.Bajas
{
    public class LogicaBajaNeumatico
    {
        public int bajaNeumatico(NeumaticoDTO neumatico)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();
            Servicio servicio = new Servicio(neumatico.Servicio.IdServicio);

            RegistroABMServicio registroABMServicio = new RegistroABMServicio(servicio, ensamblador.convertirUsuarioDTOAUsuario(empleadoLogueado));

            Persistencia.Bajas.SQLBajaServicio conexionPersistencia = new Persistencia.Bajas.SQLBajaServicio();
            int resultado = conexionPersistencia.bajaServicio(neumatico.Servicio.IdServicio, empleadoLogueado.TipoEmpleado);

            ValidacionesGenerales validacion = new ValidacionesGenerales();

            if (validacion.validarConexionBD())
            {
                if (resultado == 0)
                {
                    return 0;
                }
                else
                {
                    Persistencia.Altas.SQLAltaABMServicio conexionPersistenciaABM = new Persistencia.Altas.SQLAltaABMServicio();
                    if (conexionPersistenciaABM.bajaABMServicioNeumatico(registroABMServicio, empleadoLogueado.TipoEmpleado) == 1)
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
                return 2;
            }
        }
    }
}
