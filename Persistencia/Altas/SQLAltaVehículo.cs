using MySql.Data.MySqlClient;

namespace Persistencia.Altas
{
    public class SQLAltaVehiculo
    {
        public int bdAltaVehiculoEventual(Entidad.Objetos.Vehiculo vehiculos, int tipoEmpleadoLogueado)
        {
            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                //Consulta SQL para insertar datos en la tabla 'vehiculo'
                string consultaAltaVehiculo = "INSERT INTO vehiculo (Matricula, Marca, Modelo, tipo_vehiculo, tipo_de_cliente, cedula_cliente, estado_vehiculo) " +
                    "VALUES (AES_ENCRYPT(@Matricula, @clave), @Marca, @Modelo, @tipo_vehiculo, @tipo_de_cliente, AES_ENCRYPT(@Cedula, @clave), 0);";

                // Crear el comando SQL
                using (MySqlCommand cmdVehiculo = new MySqlCommand(consultaAltaVehiculo, conexionBD))
                {
                    // Agregar parámetros al comando
                    cmdVehiculo.Parameters.AddWithValue("@Matricula", vehiculos.Matricula);
                    cmdVehiculo.Parameters.AddWithValue("@Marca", vehiculos.Marca);
                    cmdVehiculo.Parameters.AddWithValue("@Modelo", vehiculos.Modelo);
                    cmdVehiculo.Parameters.AddWithValue("@tipo_vehiculo", vehiculos.TipoVehiculo);
                    cmdVehiculo.Parameters.AddWithValue("@tipo_de_cliente", vehiculos.TipoCliente);
                    cmdVehiculo.Parameters.AddWithValue("@Cedula", vehiculos.Cliente.Cedula);
                    cmdVehiculo.Parameters.AddWithValue("@clave", Properties.Settings.Default.hashAES);

                    // Ejecutar el comando y retornar el número de filas afectadas
                    return cmdVehiculo.ExecuteNonQuery();
                }
            }//La conexión se cierra automáticamente debido al using
        }

        public int bdAltaVehiculoOtros(Entidad.Objetos.Vehiculo vehiculos, int tipoEmpleadoLogueado)
        {
            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                //Consulta SQL para insertar datos en la tabla 'vehiculo'
                string consultaAltaVehiculo = "INSERT INTO vehiculo (Matricula, Marca, Modelo, tipo_vehiculo, tipo_de_cliente, cedula_cliente, estado_vehiculo, entrada_estimada, salida_estimada, plaza) " +
                    "VALUES (AES_ENCRYPT(@Matricula, @clave), @Marca, @Modelo, @tipo_vehiculo, @tipo_de_cliente, AES_ENCRYPT(@Cedula, @clave), 0, @EntradaEstimada, @SalidaEstimada, @Plaza);";

                // Crear el comando SQL
                using (MySqlCommand cmdVehiculo = new MySqlCommand(consultaAltaVehiculo, conexionBD))
                {
                    // Agregar parámetros al comando
                    cmdVehiculo.Parameters.AddWithValue("@Matricula", vehiculos.Matricula);
                    cmdVehiculo.Parameters.AddWithValue("@Marca", vehiculos.Marca);
                    cmdVehiculo.Parameters.AddWithValue("@Modelo", vehiculos.Modelo);
                    cmdVehiculo.Parameters.AddWithValue("@tipo_vehiculo", vehiculos.TipoVehiculo);
                    cmdVehiculo.Parameters.AddWithValue("@tipo_de_cliente", vehiculos.TipoCliente);
                    cmdVehiculo.Parameters.AddWithValue("@Cedula", vehiculos.Cliente.Cedula);
                    cmdVehiculo.Parameters.AddWithValue("@EntradaEstimada", vehiculos.EntradaEstimada);
                    cmdVehiculo.Parameters.AddWithValue("@SalidaEstimada", vehiculos.SalidaEstimada);
                    cmdVehiculo.Parameters.AddWithValue("@Plaza", vehiculos.PlazaAsignada);
                    cmdVehiculo.Parameters.AddWithValue("@clave", Properties.Settings.Default.hashAES);

                    // Ejecutar el comando y retornar el número de filas afectadas
                    return cmdVehiculo.ExecuteNonQuery();
                }
            }//La conexión se cierra automáticamente debido al using
        }
    }
}