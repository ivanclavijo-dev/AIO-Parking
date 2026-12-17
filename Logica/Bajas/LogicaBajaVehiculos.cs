using Entidad.Objetos;

namespace Logica.Bajas
{
    public class LogicaBajaVehiculos
    {

        public int bajaVehiculos(string matricula, int cedulaDuenio)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Validacion.ValidacionesGenerales validacion = new Validacion.ValidacionesGenerales();

            if (validacion.validarConexionBD())
            {
                if (validacion.validarExistenciaVehiculo(matricula.ToString()))
                {
                    Persistencia.Bajas.SQLBajaVehiculo conexionPersistencia = new Persistencia.Bajas.SQLBajaVehiculo();
                    int resultado = conexionPersistencia.bajaVehiuculo(matricula, empleadoLogueado.TipoEmpleado);
                    if (resultado == 0)
                    {
                        return 0;
                    }
                    else
                    {
                        Persistencia.Altas.SQLAltaABMVehiculo persistenciaSQLABM = new Persistencia.Altas.SQLAltaABMVehiculo();
                        Cliente cliente = new Cliente(cedulaDuenio);
                        Vehiculo vehiculo = new Vehiculo(matricula, cliente);

                        EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();
                        RegistroABMVehiculo registro = new RegistroABMVehiculo(vehiculo, ensamblador.convertirUsuarioDTOAUsuario(empleadoLogueado));

                        if (persistenciaSQLABM.altaABMVehiculo(registro, empleadoLogueado.TipoEmpleado) == 1)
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
