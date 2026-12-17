using MySql.Data.MySqlClient;

namespace Persistencia.Modificaciones
{
    public abstract class PersonaModificar
    {
        protected int modificacionPersona(Entidad.Objetos.Persona persona, int tipoEmpleadoLogueado)
        {
            MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado);

            string queryModificarPersona = "UPDATE persona SET Nombre = AES_ENCRYPT(@Nombre, @ClaveAES), Apellido = AES_ENCRYPT(@Apellido, @ClaveAES) WHERE Cedula = AES_ENCRYPT(@Cedula, @ClaveAES);";

            using (MySqlCommand cmdUpdatePersona = new MySqlCommand(queryModificarPersona, conexion))
            {
                cmdUpdatePersona.Parameters.AddWithValue("@Nombre", persona.Nombre);
                cmdUpdatePersona.Parameters.AddWithValue("@Apellido", persona.Apellido);
                cmdUpdatePersona.Parameters.AddWithValue("@Cedula", persona.Cedula);
                cmdUpdatePersona.Parameters.AddWithValue("@ClaveAES", Properties.Settings.Default.hashAES);

                return cmdUpdatePersona.ExecuteNonQuery();
            }
        }
    }
}
