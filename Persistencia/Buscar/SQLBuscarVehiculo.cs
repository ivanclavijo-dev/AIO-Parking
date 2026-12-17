using Entidad.Objetos;
using MySql.Data.MySqlClient;

namespace Persistencia.Buscar
{
    public class SQLBuscarVehiculo
    {
        public Vehiculo buscarVehiculoPorMatricula(string matriculaBuscada, int tipoEmpleadoLogueado)
        {
            string querry = "SELECT" +
                " CAST(AES_DECRYPT(vehiculo.matricula, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS matricula, " +
                " vehiculo.marca, vehiculo.modelo, vehiculo.tipo_vehiculo AS tipoVehiculo, " +
                " vehiculo.tipo_de_cliente AS tipoCliente, " +
                " CAST(AES_DECRYPT(vehiculo.cedula_cliente, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS cedula_duenio, " +
                " CAST(AES_DECRYPT(persona.nombre, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS nombre_duenio, " +
                " CAST(AES_DECRYPT(persona.apellido, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS apellido_duenio " +
                " FROM vehiculo JOIN cliente ON vehiculo.cedula_cliente = cliente.cedula_cliente " +
                " JOIN persona ON cliente.cedula_cliente = persona.cedula " +
                " WHERE vehiculo.estado_vehiculo = 0 AND vehiculo.matricula = AES_ENCRYPT(@Matricula, @claveAES)";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand comando = new MySqlCommand(querry, conexion))
                {
                    comando.Parameters.AddWithValue("@Matricula", matriculaBuscada);
                    comando.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = comando.ExecuteReader())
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
                            return vehiculo;
                        }
                        return null;
                    }
                }
            }
        }

        public int buscarVehiculoEnParking(string matricula, int tipoEmpleadoLogueado)
        {
            string querry = "SELECT COUNT(*) AS total_registros FROM recibe JOIN posee ON recibe.matricula = posee.matricula " +
                "AND recibe.id_servicio = posee.id_servicio AND recibe.fecha_hora_ingreso = posee.fecha_hora_ingreso " +
                "JOIN plaza ON posee.id_plaza = plaza.id_plaza WHERE recibe.fecha_hora_salida IS NULL " +
                "AND CAST(AES_DECRYPT(recibe.matricula, @claveAES) AS CHAR CHARACTER SET utf8mb4) = @matricula;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand comando = new MySqlCommand(querry, conexion))
                {
                    comando.Parameters.AddWithValue("@matricula", matricula);
                    comando.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            return reader.GetInt32("total_registros");
                        }
                        return 0;
                    }
                }
            }
        }
    }
}
