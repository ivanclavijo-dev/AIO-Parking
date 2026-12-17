using MySql.Data.MySqlClient;

namespace Persistencia.Modificaciones
{
    public class SQLModificarPlaza
    {
        public int modificarPlaza(int idPlaza, int estadoPlaza, int tipoEmpleadoLogueado)
        {
            string querry = "UPDATE plaza SET estado_actual = @estadoPlaza WHERE id_plaza = @idPlaza;";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmd = new MySqlCommand(querry, conexionBD))
                {
                    cmd.Parameters.AddWithValue("@idPlaza", idPlaza);
                    cmd.Parameters.AddWithValue("@estadoPlaza", estadoPlaza);

                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
