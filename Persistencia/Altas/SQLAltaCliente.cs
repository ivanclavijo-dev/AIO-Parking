using MySql.Data.MySqlClient;

namespace Persistencia.Altas
{
    public class SQLAltaCliente : SQLAltaPersona
    {
        public int bdAltaCliente(Entidad.Objetos.Cliente cliente, int tipoEmpleadoLogueado)
        {
            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                string queryAltaCliente = "INSERT INTO cliente (cedula_cliente, telefono, estado_cliente) " +
    "VALUES (AES_ENCRYPT(@Cedula, @clave), AES_ENCRYPT(@Telefono, @clave), 0);";

                using (MySqlCommand cmdCliente = new MySqlCommand(queryAltaCliente, conexionBD))
                {
                    cmdCliente.Parameters.AddWithValue("@Cedula", cliente.Cedula);
                    cmdCliente.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                    cmdCliente.Parameters.AddWithValue("@clave", Properties.Settings.Default.hashAES);

                    return cmdCliente.ExecuteNonQuery();


                }
            }
        }

    }
}