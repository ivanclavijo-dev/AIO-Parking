namespace Logica.Login
{
    public class Loguearse
    {
        public int validarDatosLogueo(string usuario, string contrasenia)
        {
            // Se crea una instancia de la clase Hasheo para encriptar la contraseña
            Seguridad.Hasheo instanciaHasheo = new Seguridad.Hasheo();

            // Se crea una instancia de la clase Usuario con los datos ingresados por el usuario para el logueo
            Entidad.Objetos.Usuario empleado = new Entidad.Objetos.Usuario(usuario, instanciaHasheo.hashearContrasenia(contrasenia));

            // Se crea una instancia de la clase SQLBuscarEmpleado para buscar al empleado en la base de datos
            Persistencia.Buscar.SQLBuscarEmpleado instanciaBuscarEmpleado = new Persistencia.Buscar.SQLBuscarEmpleado();

            Validacion.ValidacionesGenerales instanciaValidaciones = new Validacion.ValidacionesGenerales();
            if (instanciaValidaciones.validarConexionBD())
            {
                if (instanciaValidaciones.validarExistenciaUserUsuario(usuario))
                {
                    Entidad.Objetos.Usuario empleadoEncontrado = instanciaBuscarEmpleado.buscarEmpleadoPorUsuarioYContraseña(empleado);
                    if (empleadoEncontrado != null)
                    {
                        Cache.CacheLogin cache = Cache.CacheLogin.ObtenerInstancia();
                        DTO.ObjetosDTO.UsuarioDTO empleadoEncontradoDTO = new DTO.ObjetosDTO.UsuarioDTO(empleadoEncontrado.Cedula, empleadoEncontrado.Nombre,
                            empleadoEncontrado.Apellido, empleadoEncontrado.User, empleadoEncontrado.Contraseña,
                            empleadoEncontrado.TipoEmpleado, empleadoEncontrado.EstadoEmpleado, null);
                        cache.CargarEmpleadoLogueadoDTO(empleadoEncontradoDTO);

                        return 0;
                    }
                    else
                    {
                        return 1;
                    }
                }
                else
                {
                    return 2;
                }
            }
            else
            {
                return 3;
            }
        }
    }
}
