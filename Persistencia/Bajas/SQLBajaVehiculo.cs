using MySql.Data.MySqlClient;

namespace Persistencia.Bajas
{
    public class SQLBajaVehiculo
    {
        public int bajaVehiuculo(string matricula, int tipoEmpleadoLogueado)
        {
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {

                string queryBajaVehiculo = "UPDATE vehiculo SET estado_vehiculo = 1 WHERE matricula = AES_ENCRYPT(@matricula, @clave);";

                using (MySqlCommand cmdDeleteVehiculo = new MySqlCommand(queryBajaVehiculo, conexion))
                {
                    cmdDeleteVehiculo.Parameters.AddWithValue("@matricula", matricula);
                    cmdDeleteVehiculo.Parameters.AddWithValue("@clave", Properties.Settings.Default.hashAES);

                    return cmdDeleteVehiculo.ExecuteNonQuery();
                }


            }
        }
    }
}
