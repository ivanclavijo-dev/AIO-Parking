using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Persistencia.Obtener
{
    public class SQLObtenerTiposVehiculos
    {
        public Dictionary<int, int> ObtenerTiposVehiculo(int tipoEmpleadoLogueado)
        {
            Dictionary<int, int> tiposVehiculo = new Dictionary<int, int>();

            string query = @"
                            SELECT 
                                vehiculo.tipo_vehiculo,
                                COUNT(*) AS cantidad
                            FROM 
                                vehiculo
                            WHERE 
                            vehiculo.estado_vehiculo = 0
                            GROUP BY 
                                vehiculo.tipo_vehiculo
                            ORDER BY 
                                vehiculo.tipo_vehiculo;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(query, conexion))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int tipoCliente = reader.GetInt32("tipo_vehiculo");
                            int cantidad = reader.GetInt32("cantidad");

                            tiposVehiculo[tipoCliente] = cantidad;
                        }
                    }
                }
            }

            return tiposVehiculo;
        }


        public int ObtenerTipoVehiculoFrecuente(int tipoEmpleadoLogueado)
        {
            int tipoVehiculoFrecuente = 0;
            int cantidadVehiculoFrecuente = 0;

            string obtenerTotalTiposVehiculos = @"
                                                SELECT 
                                                    tipo_vehiculo,
                                                    COUNT(*) AS cantidad
                                                FROM 
                                                    vehiculo
                                                WHERE 
                                                    estado_vehiculo = 0
                                                GROUP BY 
                                                    tipo_vehiculo
                                                ORDER BY 
                                                    cantidad DESC
                                                LIMIT 1;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(obtenerTotalTiposVehiculos, conexion))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            tipoVehiculoFrecuente = reader.GetInt32(0);
                            cantidadVehiculoFrecuente = reader.GetInt32(1);
                        }
                    }
                }
            }

            return tipoVehiculoFrecuente;
        }
    }
}
