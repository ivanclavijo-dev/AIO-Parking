using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Persistencia.Obtener
{
    public class SQLObtenerTiposCliente
    {
        public Dictionary<int, int> ObtenerCantidadClientesActivos(int tipoEmpleadoLogueado)
        {
            Dictionary<int, int> cantidadClientesPorTipo = new Dictionary<int, int>();

            string query = @"
                            SELECT 
                                vehiculo.tipo_de_cliente,
                                COUNT(*) AS cantidad
                            FROM 
                                vehiculo
                            INNER JOIN 
                                cliente ON cliente.cedula_cliente = vehiculo.cedula_cliente
                            WHERE 
                                cliente.estado_cliente = 0 
                                AND vehiculo.estado_vehiculo = 0
                            GROUP BY 
                                vehiculo.tipo_de_cliente
                            ORDER BY 
                                vehiculo.tipo_de_cliente;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(query, conexion))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int tipoCliente = reader.GetInt32("tipo_de_cliente");
                            int cantidad = reader.GetInt32("cantidad");

                            cantidadClientesPorTipo[tipoCliente] = cantidad;
                        }
                    }
                }
            }

            return cantidadClientesPorTipo;
        }


        public int ObtenerTipoClienteFrecuente(int tipoEmpleadoLogueado)
        {
            int tipoClienteFrecuente = 0;
            int cantidadClienteFrecuente = 0;

            string obtenerTotalTiposCliente = @"
                                                SELECT 
                                                    vehiculo.tipo_de_cliente,
                                                    COUNT(*) AS cantidad
                                                FROM 
                                                    vehiculo
                                                INNER JOIN 
                                                    cliente ON cliente.cedula_cliente = vehiculo.cedula_cliente
                                                WHERE 
                                                    cliente.estado_cliente = 0 
                                                    AND vehiculo.estado_vehiculo = 0
                                                GROUP BY 
                                                    vehiculo.tipo_de_cliente
                                                ORDER BY 
                                                    cantidad DESC
                                                LIMIT 1;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(obtenerTotalTiposCliente, conexion))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            tipoClienteFrecuente = reader.GetInt32(0);
                            cantidadClienteFrecuente = reader.GetInt32(1);
                        }
                    }
                }
            }

            return tipoClienteFrecuente;
        }

    }
}
