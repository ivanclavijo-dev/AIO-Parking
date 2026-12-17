using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Persistencia.Obtener
{
    public class SQLObtenerVentaSemana
    {
        decimal totalVentas = 0;
        public decimal obtenerVentas(int tipoEmpleadoLogueado)
        {

            DateTime fecha_fin = DateTime.Today;
            DateTime fecha_inicio = fecha_fin.AddDays(-7);

            string obtenerTotalVentas = @"
                                        SELECT precio_total, DATE(fecha_hora_pago) 
                                        FROM factura 
                                        WHERE DATE(fecha_hora_pago) BETWEEN @fechaInicio AND @fechaFin
                                        AND estado_factura = 1
                                        ORDER BY DATE(fecha_hora_pago);";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(obtenerTotalVentas, conexion))
                {

                    command.Parameters.AddWithValue("@fechaInicio", fecha_inicio.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@fechaFin", fecha_fin.ToString("yyyy-MM-dd"));

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            decimal precioTotal = reader.GetDecimal(0);
                            DateTime fechaPago = reader.GetDateTime(1);

                            totalVentas += precioTotal;
                        }
                    }
                }
            }
            return totalVentas;
        }

        public Dictionary<DateTime, decimal> ObtenerVentasPorDia(int tipoEmpleadoLogueado)
        {
            DateTime fechaFin = DateTime.Today;
            DateTime fechaInicio = fechaFin.AddDays(-7);

            string consultaVentasPorDia = @"
                                            SELECT DATE(fecha_hora_pago) AS fecha, SUM(precio_total) AS total_ventas
                                            FROM factura
                                            WHERE DATE(fecha_hora_pago) BETWEEN @fechaInicio AND @fechaFin
                                            AND estado_factura = 1
                                            GROUP BY DATE(fecha_hora_pago)
                                            ORDER BY DATE(fecha_hora_pago);";

            Dictionary<DateTime, decimal> ventasPorDia = new Dictionary<DateTime, decimal>();

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(consultaVentasPorDia, conexion))
                {
                    command.Parameters.AddWithValue("@fechaInicio", fechaInicio.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@fechaFin", fechaFin.ToString("yyyy-MM-dd"));

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime fecha = reader.GetDateTime("fecha");
                            decimal totalVentas = reader.GetDecimal("total_ventas");

                            ventasPorDia[fecha] = totalVentas;
                        }
                    }
                }
            }
            return ventasPorDia;
        }
    }
}
