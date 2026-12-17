using MySql.Data.MySqlClient;

namespace Persistencia.Modificaciones
{
    public class Vehiculo
    {
        public int modificacionVehiculo(Entidad.Objetos.Vehiculo vehiculo, int tipoEmpleadoLogueado)
        {

            MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado);

            string queryModificarVehiculo = "UPDATE vehiculo SET marca = @Marca, modelo = @Modelo, tipo_de_cliente = @TipoCliente,tipo_vehiculo = @Tipo WHERE matricula = AES_ENCRYPT(@Matricula, @ClaveAES);";

            using (MySqlCommand cmdUpdateVehiculo = new MySqlCommand(queryModificarVehiculo, conexion))
            {
                cmdUpdateVehiculo.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                cmdUpdateVehiculo.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                cmdUpdateVehiculo.Parameters.AddWithValue("@Tipo", vehiculo.TipoVehiculo);
                cmdUpdateVehiculo.Parameters.AddWithValue("@TipoCliente", vehiculo.TipoCliente);
                cmdUpdateVehiculo.Parameters.AddWithValue("@Matricula", vehiculo.Matricula);
                cmdUpdateVehiculo.Parameters.AddWithValue("@ClaveAES", Properties.Settings.Default.hashAES);

                return cmdUpdateVehiculo.ExecuteNonQuery();
            }

        }
    }
}
