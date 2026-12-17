using MySql.Data.MySqlClient;
using System;

namespace Persistencia.Altas
{
    public class SQLAltaNeumatico
    {
        public int bdAltaNeumatico(Entidad.Objetos.Neumatico neumatico, int tipoEmpleadoLogueado)
        {
            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                // Consulta para insertar y obtener el id generado
                string consultaAltaNeumatico = @"INSERT INTO neumatico (modelo, rodado, perfil, ancho, stock, marca, ruta_imagen) 
                                         VALUES (@Modelo, @Rodado, @Perfil, @Ancho, @Stock, @Marca, @Ruta);
                                         SELECT LAST_INSERT_ID();";  // Obtiene el último ID insertado

                // Crear el comando SQL
                using (MySqlCommand cmdNeumatico = new MySqlCommand(consultaAltaNeumatico, conexionBD))
                {
                    // Agregar parámetros al comando
                    cmdNeumatico.Parameters.AddWithValue("@Modelo", neumatico.Modelo);
                    cmdNeumatico.Parameters.AddWithValue("@Rodado", neumatico.Rodado);
                    cmdNeumatico.Parameters.AddWithValue("@Perfil", neumatico.Perfil);
                    cmdNeumatico.Parameters.AddWithValue("@Ancho", neumatico.Ancho);
                    cmdNeumatico.Parameters.AddWithValue("@Stock", neumatico.Stock);
                    cmdNeumatico.Parameters.AddWithValue("@Marca", neumatico.Marca);
                    cmdNeumatico.Parameters.AddWithValue("@Ruta", neumatico.RutaImagen);

                    // Ejecutar el comando y obtener el id generado
                    int idGenerado = Convert.ToInt32(cmdNeumatico.ExecuteScalar());

                    return idGenerado;
                }
            } // La conexión se cierra automáticamente debido al using
        }

        public int bdAltaPertenece(int id_servicio, int id_neumatico, int tipoEmpleadoLogueado)
        {
            string querry = "INSERT INTO pertenece (id_servicio, id_neumatico) VALUES (@id_servicio, @id_neumatico)";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmd = new MySqlCommand(querry, conexionBD))
                {
                    cmd.Parameters.AddWithValue("@id_servicio", id_servicio);
                    cmd.Parameters.AddWithValue("@id_neumatico", id_neumatico);

                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}