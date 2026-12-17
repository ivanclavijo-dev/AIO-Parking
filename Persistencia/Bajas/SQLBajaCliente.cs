using MySql.Data.MySqlClient;

namespace Persistencia.Bajas
{
    public class SQLBajaCliente
    {
        public int bajaCliente(int cedulaCliente, int tipoEmpleadoLogueado)
        {
            {
                using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
                {

                    string queryBajaCliente = "UPDATE cliente SET estado_cliente = 1 WHERE cedula_cliente = AES_ENCRYPT(@Cedula, @claveAES);";

                    using (MySqlCommand cmdDeleteCliente = new MySqlCommand(queryBajaCliente, conexion))
                    {
                        cmdDeleteCliente.Parameters.AddWithValue("@Cedula", cedulaCliente);
                        cmdDeleteCliente.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                        return cmdDeleteCliente.ExecuteNonQuery();
                    }
                }

            }
        }
    }
}
