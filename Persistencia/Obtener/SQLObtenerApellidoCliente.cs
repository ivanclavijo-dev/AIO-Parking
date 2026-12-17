using MySql.Data.MySqlClient;

namespace Persistencia.Obtener
{
    public class SQLObtenerApellidoCliente
    {
        public string obtenerApellido(int cedulaBuscada, int tipoEmpleadoLogueado)
        {
            string obtenerNombreCliente = @"SELECT persona.apellido FROM persona 
                                            JOIN cliente ON cliente.cedula_cliente = persona.cedula 
                                            WHERE cliente.estado_cliente = 0 AND cliente.cedula_cliente LIKE @Cedula;";

            string apellidoCliente = null;

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(obtenerNombreCliente, conexion))
                {
                    command.Parameters.AddWithValue("@Cedula", cedulaBuscada + "%");

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read()) // Si encuentra un resultado
                        {
                            apellidoCliente = reader.GetString("apellido"); // Obtener el nombre del cliente
                        }
                    }
                }
            }
            return apellidoCliente; // Devolver el nombre del cliente o null si no encontró nada
        }
    }
}
