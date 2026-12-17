using DTO.ObjetosDTO;
using System;

namespace Logica.Modificacion
{
    public class LogicaModificacionesUsuarios
    {
        public int modificarUsuarios(string nombre, string apellido, string usuario, string contrasena, string cedula, string tipoEmpleado)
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
                    if (validaciones.validarExistenciaUsuario(cedula))
                    {
                        //Se crea una isntancioa de la clase de modificaciones para clientes de la capa de persistencia
                        Persistencia.Modificaciones.Empleado instanciaModificar = new Persistencia.Modificaciones.Empleado();
                        Entidad.Objetos.Usuario usuarioModificado = new Entidad.Objetos.Usuario(Convert.ToInt32(cedula), nombre, apellido, usuario, contrasena, Convert.ToInt32(tipoEmpleado));


                        //Se modifica el cliente
                        return instanciaModificar.modificacionUsuario(usuarioModificado, usuarioLogueado.TipoEmpleado);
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
