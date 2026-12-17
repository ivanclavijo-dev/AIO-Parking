using MySql.Data.MySqlClient;

namespace Persistencia.Obtener
{
    public class SQLObtenerNombreCliente
    {
        public string obtenerNombre(int cedulaBuscada, int tipoEmpleadoLogueado)
        {
            string obtenerNombreCliente = @"SELECT CAST(AES_DECRYPT(persona.nombre, @claveAES) AS CHAR) AS nombre_desencriptado,
                                            CAST(AES_DECRYPT(persona.apellido, @claveAES) AS CHAR) AS apellido_desencriptado FROM persona 
                                            JOIN cliente ON cliente.cedula_cliente = persona.cedula 
                                            WHERE cliente.estado_cliente = 0 AND cliente.cedula_cliente LIKE AES_ENCRYPT(@Cedula, @claveAES);";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(obtenerNombreCliente, conexion))
                {
                    command.Parameters.AddWithValue("@Cedula", cedulaBuscada);
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read()) // Si encuentra un resultado
                        {
                            string nombreCliente = reader.GetString("nombre_desencriptado"); // Obtener el nombre del cliente
                            string apellidoCliente = reader.GetString("apellido_desencriptado"); // Obtener el apellido del cliente
                            return nombreCliente + " " + apellidoCliente;
                        }
                    }
                }
            }
            return "No encontrado";
        }
    }
}
