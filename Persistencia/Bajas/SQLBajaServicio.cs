using MySql.Data.MySqlClient;

namespace Persistencia.Bajas
{
    public class SQLBajaServicio
    {
        public int bajaServicio(int id, int tipoEmpleadoLogueado)
        {
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {

                string queryBajaServicio = "UPDATE servicio SET disponibilidad = 1 WHERE id_servicio = @id_servicio;";

                using (MySqlCommand cmdDeleteServicio = new MySqlCommand(queryBajaServicio, conexion))
                {
                    cmdDeleteServicio.Parameters.AddWithValue("@id_servicio", id);

                    return cmdDeleteServicio.ExecuteNonQuery();
                }

            }
        }
    }
}
