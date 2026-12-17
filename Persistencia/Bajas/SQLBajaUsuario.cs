using MySql.Data.MySqlClient;

namespace Persistencia.Bajas
{
    public class SQLBajaUsuario
    {
        public int bajaUsuario(int cedulaUsuario, int tipoEmpleadoLogueado)
        {
            {
                using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
                {

                    string queryBajaUsuario = "UPDATE empleado SET estado_empleado = 1 WHERE cedula_empleado = AES_ENCRYPT(@Cedula, @claveAES);";

                    using (MySqlCommand cmdDeleteUsuario = new MySqlCommand(queryBajaUsuario, conexion))
                    {
                        cmdDeleteUsuario.Parameters.AddWithValue("@Cedula", cedulaUsuario);
                        cmdDeleteUsuario.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                        return cmdDeleteUsuario.ExecuteNonQuery();
                    }
                }

            }
        }
    }
}
