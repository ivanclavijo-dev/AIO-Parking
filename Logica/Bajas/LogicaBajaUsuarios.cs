namespace Logica.Bajas
{
    public class LogicaBajaUsuarios
    {
        public int bajaUsuarios(int cedula)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Validacion.ValidacionesGenerales validacion = new Validacion.ValidacionesGenerales();

            if (cedula != empleadoLogueado.Cedula)
            {
                if (validacion.validarConexionBD())
                {
                    if (validacion.validarExistenciaUsuario(cedula.ToString()))
                    {
                        Persistencia.Bajas.SQLBajaUsuario conexionPersistencia = new Persistencia.Bajas.SQLBajaUsuario();
                        int resultado = conexionPersistencia.bajaUsuario(cedula, empleadoLogueado.TipoEmpleado);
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
            else
            {
                return 3;
            }
        }
    }
}
