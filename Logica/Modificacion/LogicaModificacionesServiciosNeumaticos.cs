using DTO.ObjetosDTO;
namespace Logica.Modificaciones
{
    public class LogicaModificacionesServiciosNeumaticos
    {

        public int modificarServiciosNeumaticos(int id, int precio, int disponibilidad)
        {
            //Se crea un objeto de la clase CacheLoginpara obtener el usuario logueado
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            UsuarioDTO usuarioLogueado = cacheLogin.ObtenerEmpleadoLogueadoDTO();
            //Se crea un objeto de la clase ValidacionesGenerales para obtener validaciones
            Validacion.ValidacionesGenerales validaciones = new Validacion.ValidacionesGenerales();
            //Valida que haya conexion a la BD
            if (validaciones.validarConexionBD())
            {
                //Valida que exista el vehiculo

                //Se cra un objeto de la clase vehiculo para modificar el mismo
                Persistencia.Modificaciones.Servicio servicioNeumatico = new Persistencia.Modificaciones.Servicio();
                Entidad.Objetos.Servicio serModificado = new Entidad.Objetos.Servicio(precio, disponibilidad);
                return servicioNeumatico.modificacionServicioNeumatico(serModificado, usuarioLogueado.TipoEmpleado);



            }
            else
            {
                return 2;
            }
        }

    }
}