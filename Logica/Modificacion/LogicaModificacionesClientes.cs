using DTO.ObjetosDTO;
using System;

namespace Logica.Modificacion
{
    public class LogicaModificacionesClientes
    {
        public int modificarCLiente(string cedula, string nombre, string apellido, string telefono, string rutaImagen)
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
                if (validaciones.validarExistenciaPersona(cedula))
                {
                    //Valido que exista el cliente a modificar
                    if (validaciones.validarExistenciaCliente(cedula))
                    {
                        //Se crea una isntancioa de la clase de modificaciones para clientes de la capa de persistencia
                        Persistencia.Modificaciones.Cliente instanciaModificar = new Persistencia.Modificaciones.Cliente();
                        Entidad.Objetos.Cliente clienteModificado = new Entidad.Objetos.Cliente(telefono, Convert.ToInt32(cedula), nombre, apellido, rutaImagen);

                        //Se modifica el cliente
                        return instanciaModificar.modificarCliente(clienteModificado, usuarioLogueado.TipoEmpleado);
                    }
                    else
                    {
                        return 0;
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
