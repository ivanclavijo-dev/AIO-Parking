using MySql.Data.MySqlClient;

namespace Persistencia.Modificaciones
{
    public class Empleado : PersonaModificar
    {
        public int modificacionUsuario(Entidad.Objetos.Usuario usuario, int tipoEmpleadoLogueado)
        {
            int resultadoModPersona = modificacionPersona(usuario, tipoEmpleadoLogueado);

            if (resultadoModPersona > 0)
            {
                MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado);

                string queryModificarUsuario = "UPDATE empleado SET usuario = AES_ENCRYPT(@Usuario, @ClaveAES), contrasenia = @Contrasenia, tipo_empleado = @Tipo WHERE cedula_empleado =  AES_ENCRYPT(@Cedula, @ClaveAES);";

                using (MySqlCommand cmdUpdateUsuario = new MySqlCommand(queryModificarUsuario, conexion))
                {
                    cmdUpdateUsuario.Parameters.AddWithValue("@Usuario", usuario.User);
                    cmdUpdateUsuario.Parameters.AddWithValue("@Contrasenia", usuario.Contraseña);
                    cmdUpdateUsuario.Parameters.AddWithValue("@Tipo", usuario.TipoEmpleado);
                    cmdUpdateUsuario.Parameters.AddWithValue("@Cedula", usuario.Cedula);
                    cmdUpdateUsuario.Parameters.AddWithValue("@ClaveAES", Properties.Settings.Default.hashAES);

                    return cmdUpdateUsuario.ExecuteNonQuery();
                }
            }
            return resultadoModPersona;
        }
    }
}
