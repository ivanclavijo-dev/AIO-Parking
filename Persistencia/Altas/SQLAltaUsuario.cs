using MySql.Data.MySqlClient;

namespace Persistencia.Altas
{
    public class SQLAltaUsuario : SQLAltaPersona
    {
        public int bdAltaUsuario(Entidad.Objetos.Usuario usuario, int tipoEmpleadoLogueado)
        {
            // Crear la conexión a la base de datos, no necesito cerrar la conexión con otro método porque esto ya lo hace incluso 
            //si ocurre una excepción
            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                // Consulta SQL para insertar datos en la tabla 'empleado'
                string consultaAltaUsuario = "INSERT INTO empleado (cedula_empleado, usuario, contrasenia, tipo_empleado, estado_empleado) VALUES (AES_ENCRYPT(@Cedula, @clave), AES_ENCRYPT(@User, @clave), @Contraseña, @TipoUsuario, 0);";

                // Crear el comando SQL
                using (MySqlCommand cmdUsuario = new MySqlCommand(consultaAltaUsuario, conexionBD))
                {
                    // Agregar parámetros al comando
                    cmdUsuario.Parameters.AddWithValue("@Cedula", usuario.Cedula);
                    cmdUsuario.Parameters.AddWithValue("@User", usuario.User);
                    cmdUsuario.Parameters.AddWithValue("@Contraseña", usuario.Contraseña);
                    cmdUsuario.Parameters.AddWithValue("@TipoUsuario", usuario.TipoEmpleado);
                    cmdUsuario.Parameters.AddWithValue("@clave", Properties.Settings.Default.hashAES);

                    // Ejecutar el comando y retornar el número de filas afectadas
                    return cmdUsuario.ExecuteNonQuery();
                }
            }//La conexión se cierra automáticamente debido al using
        }
    }

}
