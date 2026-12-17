using Entidad.Objetos;
using System.Collections.Generic;

namespace Logica.Bajas
{
    public class LogicaBajaCliente
    {
        public int bajaCliente(int cedula)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Validacion.ValidacionesGenerales validacion = new Validacion.ValidacionesGenerales();
            if (validacion.validarConexionBD())
            {
                if (validacion.validarExistenciaCliente(cedula.ToString()))
                {
                    List<Vehiculo> listaVehiculos = new List<Vehiculo>();
                    Persistencia.Obtener.SQLObtenerMatriculasDeCliente instanciaObtener = new Persistencia.Obtener.SQLObtenerMatriculasDeCliente();
                    listaVehiculos = instanciaObtener.obtenerListaMatriculas(cedula);
                    if (listaVehiculos.Count == 0)
                    {
                        foreach (Vehiculo vehiculo in listaVehiculos)
                        {
                            Persistencia.Bajas.SQLBajaVehiculo instanciaBajaVehiculo = new Persistencia.Bajas.SQLBajaVehiculo();
                            instanciaBajaVehiculo.bajaVehiuculo(vehiculo.Matricula, empleadoLogueado.TipoEmpleado);

                            EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();

                            RegistroABMVehiculo registro = new RegistroABMVehiculo(vehiculo, ensamblador.convertirUsuarioDTOAUsuario(empleadoLogueado));

                            Persistencia.Altas.SQLAltaABMVehiculo instanciaAltaVehiculo = new Persistencia.Altas.SQLAltaABMVehiculo();
                            instanciaAltaVehiculo.bajaABMVehiculoPorUsuario(registro, empleadoLogueado.TipoEmpleado);
                        }
                    }
                    Persistencia.Bajas.SQLBajaCliente conexionPersistencia = new Persistencia.Bajas.SQLBajaCliente();
                    int resultado = conexionPersistencia.bajaCliente(cedula, empleadoLogueado.TipoEmpleado);
                    return resultado;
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
