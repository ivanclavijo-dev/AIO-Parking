using MySql.Data.MySqlClient;

namespace Persistencia.Modificaciones
{
    public class Neumatico : Servicio
    {
        public int modificacionNeumatico(Entidad.Objetos.Neumatico neumatico, int tipoEmpleadoLogueado)
        {

            int resultadoModServicio = modificacionServicioNeumatico(neumatico.Servicio, tipoEmpleadoLogueado);
            if (resultadoModServicio > 0)
            {

                MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado);

                string queryModificarNeumatico = "UPDATE neumatico SET marca = @Marca, modelo = @Modelo, rodado = @Rodado, ancho = @Ancho, stock = @Stock WHERE id_neumatico = @Id;";


                using (MySqlCommand cmdUpdateNeumatico = new MySqlCommand(queryModificarNeumatico, conexion))
                {
                    cmdUpdateNeumatico.Parameters.AddWithValue("@Marca", neumatico.Marca);
                    cmdUpdateNeumatico.Parameters.AddWithValue("@Modelo", neumatico.Modelo);
                    cmdUpdateNeumatico.Parameters.AddWithValue("@Rodado", neumatico.Rodado);
                    cmdUpdateNeumatico.Parameters.AddWithValue("@Ancho", neumatico.Ancho);
                    cmdUpdateNeumatico.Parameters.AddWithValue("@Stock", neumatico.Stock);
                    cmdUpdateNeumatico.Parameters.AddWithValue("@Id", neumatico.IdNeumatico);

                    return cmdUpdateNeumatico.ExecuteNonQuery();

                }
            }
            return resultadoModServicio;
        }

    }
}
