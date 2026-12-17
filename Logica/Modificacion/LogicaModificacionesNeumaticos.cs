using DTO.ObjetosDTO;

namespace Logica.Modificacion
{
    public class LogicaModificacionesNeumaticos
    {
        public int modificarNeumatico(int id, int marca, string modelo, int rodado, int perfil, int ancho, int stock, string rutaImagen)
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

                //Valido que exista el cliente a modificar
                if (validaciones.validarExistenciaNeumatico(id))
                {
                    //Se crea una isntancioa de la clase de modificaciones para clientes de la capa de persistencia
                    Persistencia.Modificaciones.Neumatico instanciaModificar = new Persistencia.Modificaciones.Neumatico();
                    Entidad.Objetos.Neumatico neuModificado = new Entidad.Objetos.Neumatico(id, modelo, rodado, perfil, ancho, stock, marca, rutaImagen);

                    //Se modifica el cliente
                    return instanciaModificar.modificacionNeumatico(neuModificado, usuarioLogueado.TipoEmpleado);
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
