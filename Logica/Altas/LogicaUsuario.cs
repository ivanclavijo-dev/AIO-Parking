using Logica.Validacion;
using System;

namespace Logica.Altas
{
    public class LogicaUsuario
    {
        public int validacionDatosUsuario(string cedula, string nombre, string apellido, int tipoUsuario, string user, string contrasenia)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Seguridad.Hasheo hasheo = new Seguridad.Hasheo();

            Entidad.Objetos.Usuario usuario = new Entidad.Objetos.Usuario(Convert.ToInt32(cedula), nombre, apellido, user, hasheo.hashearContrasenia(contrasenia), tipoUsuario, 0, null);
            Persistencia.Altas.SQLAltaUsuario persistenciaSQLUsuario = new Persistencia.Altas.SQLAltaUsuario();
            ValidacionesGenerales validacionesGenerales = new ValidacionesGenerales();

            if (validacionesGenerales.validarConexionBD())
            {
                if (validacionesGenerales.validarUnicidadUsuario(user))
                {
                    if (validacionesGenerales.validarExistenciaPersona(cedula))
                    {
                        if (validacionesGenerales.validarExistenciaUsuario(cedula))
                        {
                            if (validacionesGenerales.validarUsuarioActivo(cedula))
                            {
                                //Aquí es el caso que la BD tiene el registro como persona y usuario activo por lo cual no hay que hacer nada
                                //pues como tal esta persona ya esta dada de alta en el sistema

                                //FALTA AGREGAR
                                return 0;
                            }
                            else
                            {
                                //Aquí se coloca la logica para volver a activar a la persona
                                return 1;
                            }
                        }
                        else
                        {
                            if (persistenciaSQLUsuario.bdAltaUsuario(usuario, empleadoLogueado.TipoEmpleado) == 1)
                            {
                                //Se creo correctamente el usuario
                                return 1;
                            }
                            else
                            {
                                //No se creo correctamente el usuario
                                return 0;
                            }
                        }
                    }
                    else
                    {
                        if (persistenciaSQLUsuario.bdAltaPersona(usuario, empleadoLogueado.TipoEmpleado) == 1)
                        {
                            if (persistenciaSQLUsuario.bdAltaUsuario(usuario, empleadoLogueado.TipoEmpleado) == 1)
                            {
                                //Se creo correctamente el usuario
                                return 1;
                            }
                            else
                            {
                                //No se creo correctamente el usuario
                                return 0;
                            }
                        }
                        else
                        {
                            return 0;
                        }
                    }
                }
                else
                {
                    return 3;
                }
            }
            else
            {
                return 0;
            }
        }
    }
}