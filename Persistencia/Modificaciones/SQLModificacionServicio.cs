using MySql.Data.MySqlClient;

namespace Persistencia.Modificaciones
{
    public class Servicio
    {
        public int modificacionServicioNeumatico(Entidad.Objetos.Servicio servicio, int tipoEmpleadoLogueado)
        {


            MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado);

            string queryModificarServicio = "UPDATE servicio s SET s.precio = @Precio, s.disponibilidad = @Disponibilidad WHERE s.id_servicio = @Id; ";

            using (MySqlCommand cmdUpdateServicio = new MySqlCommand(queryModificarServicio, conexion))
            {
                cmdUpdateServicio.Parameters.AddWithValue("@Precio", servicio.PrecioServicio);
                cmdUpdateServicio.Parameters.AddWithValue("@Disponibilidad", servicio.Disponibilidad);
                cmdUpdateServicio.Parameters.AddWithValue("@Id", servicio.IdServicio);

                return cmdUpdateServicio.ExecuteNonQuery();
            }

        }

    }
}
