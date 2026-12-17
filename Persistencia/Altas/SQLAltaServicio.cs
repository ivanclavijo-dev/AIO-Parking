using MySql.Data.MySqlClient;
using System;

namespace Persistencia.Altas
{
    public class SQLAltaServicio
    {
        public int bdAltaServicioNeumatico(Entidad.Objetos.Servicio servicios, int tipoEmpleadoLogueado)
        {
            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                // Consulta para insertar y obtener el id generado
                string consultaAltaServicio = @"INSERT INTO servicio (tipo_servicio, precio, disponibilidad)
                                        VALUES (5, @PrecioServicio, @Disponibilidad);
                                        SELECT LAST_INSERT_ID();";  // Obtiene el último ID insertado

                // Crear el comando SQL
                using (MySqlCommand cmdServicio = new MySqlCommand(consultaAltaServicio, conexionBD))
                {
                    // Agregar parámetros al comando
                    cmdServicio.Parameters.AddWithValue("@PrecioServicio", servicios.PrecioServicio);
                    cmdServicio.Parameters.AddWithValue("@Disponibilidad", servicios.Disponibilidad);

                    // Ejecutar el comando y obtener el id generado
                    int idGenerado = Convert.ToInt32(cmdServicio.ExecuteScalar());

                    return idGenerado;
                }
            } // La conexión se cierra automáticamente debido al using
        }

    }

}
