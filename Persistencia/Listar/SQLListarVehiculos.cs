using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Persistencia.Listar
{
    public class SQLListarVehiculos
    {
        public List<Vehiculo> listarVehiculos(int tipoEmpleadoLogueado, int numeroPagina)
        {
            string queryListarVehiculos = @"
                    SELECT 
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
                    WHERE vehiculo.estado_vehiculo = 0 
                    LIMIT 5 OFFSET @cantidadSalteada;";

            List<Vehiculo> listaVehiculos = new List<Vehiculo>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarVehiculos, conexion))
                {
                    command.Parameters.AddWithValue("@cantidadSalteada", (numeroPagina * 5));
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string matricula = reader.GetString("matricula");
                            string marca = reader.GetString("marca");
                            string modelo = reader.GetString("modelo");
                            int tipoVehiculo = reader.GetInt32("tipoVehiculo");
                            int tipoCliente = reader.GetInt32("tipoCliente");
                            int cedulaDueño = reader.GetInt32("cedula_duenio");
                            string nombre = reader.GetString("nombre_duenio");
                            string apellido = reader.GetString("apellido_duenio");

                            Cliente dueñoVehiculo = new Cliente(cedulaDueño, nombre, apellido);
                            Vehiculo vehiculo = new Vehiculo(matricula, marca, modelo, tipoVehiculo, tipoCliente, dueñoVehiculo);

                            listaVehiculos.Add(vehiculo);
                        }
                        return listaVehiculos;
                    }
                }
            }
        }

        public int contarVehiculos(int tipoEmpleadoLogueado)
        {
            string queryContarVehiculos = @"
                    SELECT COUNT(*) AS cantidadVehiculos
                    FROM vehiculo 
                    WHERE vehiculo.estado_vehiculo = 0;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryContarVehiculos, conexion))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader.GetInt32("cantidadVehiculos");
                        }
                        return 0;
                    }
                }
            }
        }
    }
}
