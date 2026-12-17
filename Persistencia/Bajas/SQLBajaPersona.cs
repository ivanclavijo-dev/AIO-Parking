using MySql.Data.MySqlClient;

namespace Persistencia.Bajas
{
    public class SQLBajaPersona
    {
        public void bajaPersona(Entidad.Objetos.Cliente cliente)
        {
            using (MySqlConnection conexion = HacerConexion.obtenerConexion())
            {

                string queryBajaPersona = "DELETE FROM persona WHERE Cedula = @Cedula;";

                using (MySqlCommand cmdDeletePersona = new MySqlCommand(queryBajaPersona, conexion))
                {
                    cmdDeletePersona.Parameters.AddWithValue("@Cedula", cliente.Cedula);

                    cmdDeletePersona.ExecuteNonQuery();
                }


            }
        }
    }
}
