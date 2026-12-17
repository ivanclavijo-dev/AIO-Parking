using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Persistencia.Obtener
{
    public class SQLObtenerServicio
    {
        public int ObtenerTipoServicioFrecuente(int tipoEmpleadoLogueado)
        {
            int tipoServicioFrecuente = 0;
            int cantidadServicioFrecuente = 0;

            string obtenerTotalTiposServicio = @"
                                                SELECT 
                                                s.tipo_servicio,
                                                COUNT(*) AS Cantidad
                                                FROM abm_factura abm
                                                INNER JOIN
                                                servicio s
                                                ON abm.id_servicio = s.id_servicio
                                                WHERE s.disponibilidad = 0
                                                GROUP BY s.tipo_servicio
                                                ORDER BY Cantidad DESC
                                                LIMIT 1
                                                ;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(obtenerTotalTiposServicio, conexion))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            tipoServicioFrecuente = reader.GetInt32(0);
                            cantidadServicioFrecuente = reader.GetInt32(1);
                        }
                    }
                }
            }

            return tipoServicioFrecuente;
        }

        public Dictionary<int, int> ObtenerTipoServicio(int tipoEmpleadoLogueado)
        {
            Dictionary<int, int> tiposServicio = new Dictionary<int, int>();

            string query = @"
                            SELECT 
                            s.tipo_servicio,
                            COUNT(*) AS Cantidad
                            FROM abm_factura abm
                            INNER JOIN
                            servicio s
                            ON abm.id_servicio = s.id_servicio
                            WHERE s.disponibilidad = 0
                            GROUP BY s.tipo_servicio;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(query, conexion))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int tipoServicio = reader.GetInt32("tipo_servicio");
                            int cantidad = reader.GetInt32("Cantidad");

                            tiposServicio[tipoServicio] = cantidad;
                        }
                    }
                }
            }

            return tiposServicio;
        }

        public Entidad.Objetos.Servicio obtenerDatosServicio(int tipoServicioBuscado, int tipoVehiculoBuscado, int tipoEmpleadoLogueado)
        {
            string querry = "SELECT * FROM servicio WHERE servicio.tipo_servicio = @TipoServicio AND servicio.tipo_vehiculo = @TipoVehiculo;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand comando = new MySqlCommand(querry, conexion))
                {
                    comando.Parameters.AddWithValue("@TipoServicio", tipoServicioBuscado);
                    comando.Parameters.AddWithValue("@TipoVehiculo", tipoVehiculoBuscado);

                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int idServicio = reader.GetInt32("id_servicio");
                            string nombre = reader.IsDBNull(reader.GetOrdinal("nombre")) ? null : reader.GetString("nombre");
                            int tipoServicio = reader.GetInt32("tipo_servicio");
                            int tipoVehiculo = reader.IsDBNull(reader.GetOrdinal("tipo_vehiculo")) ? -1 : reader.GetInt32("tipo_vehiculo");
                            int precioServicio = reader.GetInt32("precio");
                            TimeSpan tiempoEstimado = reader.GetTimeSpan("tiempo_estimado");
                            int disponibilidad = reader.GetInt32("disponibilidad");

                            Entidad.Objetos.Servicio servicios = new Entidad.Objetos.Servicio(idServicio, nombre, tipoServicio, tipoVehiculo, precioServicio, disponibilidad, tiempoEstimado);
                            // Añadir el servicio a la lista
                            return servicios;
                        }
                        return null;
                        // Aquí puedes usar la lista de servicios o procesarlos de otra manera
                    }
                }
            }
        }
    }
}
