using DTO.ObjetosDTO;

namespace Logica.Modificacion
{
    public class LogicaModificacionesServicio
    {
        public int modificarServicio(int id, int precio, int disponibilad)
        {
            //Se crea un objeto de la clase CacheLogin para obtener el tipo de empleado logueado
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            UsuarioDTO usuarioLogueado = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            //Se crea un objeto de la calase Validaciones para obtener todas las validaciones posibles
            Validacion.ValidacionesGenerales validaciones = new Validacion.ValidacionesGenerales();

            //Valido que la conexion a la base de datos sea correcta
            if (validaciones.validarConexionBD())
            {
                //Valido que exista la persona a modificar
                Persistencia.Obtener.SQLObtenerIdServicio obtenerId = new Persistencia.Obtener.SQLObtenerIdServicio();
                //Valido que exista el cliente a modificar
                if (validaciones.validarExistenciaServicio(obtenerId.obtenerId(id, usuarioLogueado.TipoEmpleado)))
                {
                    //Se crea una isntancioa de la clase de modificaciones para clientes de la capa de persistencia
                    Persistencia.Modificaciones.Servicio instanciaModificar = new Persistencia.Modificaciones.Servicio();
                    Entidad.Objetos.Servicio serModificado = new Entidad.Objetos.Servicio(obtenerId.obtenerId(id, usuarioLogueado.TipoEmpleado), disponibilad);

                    //Se modifica el cliente
                    return instanciaModificar.modificacionServicioNeumatico(serModificado, usuarioLogueado.TipoEmpleado);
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
