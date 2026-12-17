using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Persistencia.Filtros
{
    public class FiltrarVehiculos
    {
        public List<Vehiculo> filtrarVehiculoPorTipoVehiculo(int tipoEmpleadoLogueado, int tipoVehiculo, int numeroPagina)
        {
            string query = @"SELECT 
                        CAST(AES_DECRYPT(vehiculo.matricula, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS matricula,
                        vehiculo.marca,
                        vehiculo.modelo,
                        vehiculo.tipo_vehiculo AS tipoVehiculo,
                        vehiculo.tipo_de_cliente AS tipoCliente,
                        CAST(AES_DECRYPT(vehiculo.cedula_cliente, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS cedula_duenio,
                        CAST(AES_DECRYPT(persona.nombre, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS nombre_duenio,
                        CAST(AES_DECRYPT(persona.apellido, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS apellido_duenio
                        FROM vehiculo
                        JOIN cliente ON vehiculo.cedula_cliente = cliente.cedula_cliente 
                        JOIN persona ON cliente.cedula_cliente = persona.cedula 
                        WHERE vehiculo.estado_vehiculo = 0 AND
                        vehiculo.tipo_vehiculo = @TipoUsuario
                        LIMIT 5 OFFSET @cantidadSalteada;";
            List<Vehiculo> listaVehiculos = new List<Vehiculo>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(query, conexion))
                {
                    command.Parameters.AddWithValue("@TipoUsuario", tipoVehiculo);
                    command.Parameters.AddWithValue("@cantidadSalteada", (numeroPagina * 5));
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string matricula = reader.GetString("matricula");
                            string modelo = reader.GetString("modelo");
                            string marca = reader.GetString("marca");
                            int tipoVehiculoLeido = reader.GetInt32("tipoVehiculo");
                            int tipoCliente = reader.GetInt32("tipoCliente");
                            int cedulaDuenio = reader.GetInt32("cedula_duenio");
                            string nombreDuenio = reader.GetString("nombre_duenio");
                            string apellidoDuenio = reader.GetString("apellido_duenio");

                            // Crear el objeto Cliente
                            Cliente cliente = new Cliente(cedulaDuenio, nombreDuenio, apellidoDuenio);

                            // Crear el objeto Vehiculo
                            Vehiculo vehiculo = new Vehiculo(matricula, marca, modelo, tipoVehiculoLeido, tipoCliente, cliente);

                            // Agregar el objeto Vehiculo a la lista
                            listaVehiculos.Add(vehiculo);
                        }
                        return listaVehiculos;
                    }
                }//cerramos la conexión
            }
        }

        public int contarVehiculosPorTipoVehiculo(int tipoEmpleadoLogueado, int tipoVehiculo)
        {
            string query = @"SELECT COUNT(*) FROM vehiculo WHERE tipo_vehiculo = @TipoUsuario AND estado_vehiculo = 0;";
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(query, conexion))
                {
                    command.Parameters.AddWithValue("@TipoUsuario", tipoVehiculo);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader.GetInt32(0);
                        }
                        return 0;
                    }
                }
            }
        }
    }
}
