using MySql.Data.MySqlClient;

namespace Persistencia.Obtener
{
    public class SQLObtenerIdServicio
    {
        public int obtenerId(int id, int tipoEmpleadoLogueado)
        {

            MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado);

            string queryObtenerId = "SELECT id_servicio FROM aio.pertenece WHERE id_neumatico = @Id;";

            using (MySqlCommand cmdUpdateCliente = new MySqlCommand(queryObtenerId, conexion))
            {

                cmdUpdateCliente.Parameters.AddWithValue("@Id", id);

                return cmdUpdateCliente.ExecuteNonQuery();
            }


        }
    }
}
