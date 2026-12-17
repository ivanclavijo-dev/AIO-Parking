using MySql.Data.MySqlClient;
using System;

namespace Persistencia.Altas
{
    public class SQLAltaPersona
    {
        public int bdAltaPersona(Entidad.Objetos.Persona persona, int tipoEmpleadoLogueado)
        {
            // Crear la conexión a la base de datos, no necesito cerrar la conexión con otro método porque esto ya lo hace incluso 
            // si ocurre una excepción.
            // Esto garantiza que los recursos se liberen correctamente, evitando fugas de memoria y conexiones no cerradas.
            // Básicamente contribuye a un código más seguro y mantenible.
            Console.WriteLine(persona);
            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                // Consulta SQL para insertar datos en la tabla 'persona'
                string consultaAltaPersona = "INSERT INTO persona (cedula, nombre, apellido, ruta_imagen) " +
                    "VALUES (AES_ENCRYPT(@Cedula, @clave), AES_ENCRYPT(@Nombre, @clave), AES_ENCRYPT(@Apellido, @clave), @rutaImagen);";

                // Crear el comando SQL
                using (MySqlCommand cmdPersona = new MySqlCommand(consultaAltaPersona, conexionBD))
                {
                    // Agregar parámetros al comando
                    cmdPersona.Parameters.AddWithValue("@Cedula", persona.Cedula);
                    cmdPersona.Parameters.AddWithValue("@Nombre", persona.Nombre);
                    cmdPersona.Parameters.AddWithValue("@Apellido", persona.Apellido);
                    cmdPersona.Parameters.AddWithValue("@rutaImagen", persona.RutaImagen ?? (object)DBNull.Value);
                    cmdPersona.Parameters.AddWithValue("@clave", Properties.Settings.Default.hashAES);

                    // Ejecutar el comando y retornar el número de filas afectadas
                    return cmdPersona.ExecuteNonQuery();
                }
            }//La conexión se cierra automáticamente debido al using
        }
    }
}