using MySql.Data.MySqlClient;

namespace Persistencia.Modificaciones
{
    public class Cliente : PersonaModificar
    {
        public int modificarCliente(Entidad.Objetos.Cliente cliente, int tipoEmpleadoLogueado)
        {
            int resultadoModPersona = modificacionPersona(cliente, tipoEmpleadoLogueado);

            if (resultadoModPersona > 0)
            {
                MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado);

                string queryModificarCliente = "UPDATE cliente SET Telefono = AES_ENCRYPT(@Telefono, @ClaveAES) WHERE Cedula_cliente = AES_ENCRYPT(@Cedula, @ClaveAES);";

                using (MySqlCommand cmdUpdateCliente = new MySqlCommand(queryModificarCliente, conexion))
                {
                    cmdUpdateCliente.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                    cmdUpdateCliente.Parameters.AddWithValue("@Cedula", cliente.Cedula);
                    cmdUpdateCliente.Parameters.AddWithValue("@ClaveAES", Properties.Settings.Default.hashAES);

                    return cmdUpdateCliente.ExecuteNonQuery();
                }
            }
            return resultadoModPersona;
        }
    }
}
