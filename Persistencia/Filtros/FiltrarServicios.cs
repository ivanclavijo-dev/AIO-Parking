using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Persistencia.Filtros
{
    public class FiltrarServicios
    {
        public List<Servicio> filtrarServicioPorTipoServicio(int tipoEmpleadoLogueado, int tipoServicioBuscado, int numeroPagina)
        {
            string query = @"SELECT * FROM servicio WHERE servicio.tipo_servicio = @tipoServicio AND servicio.tipo_servicio BETWEEN 0 AND 2 LIMIT 5 OFFSET @paginasSaltadas;";
            List<Servicio> listaServicios = new List<Servicio>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(query, conexion))
                {
                    command.Parameters.AddWithValue("@tipoServicio", tipoServicioBuscado);
                    command.Parameters.AddWithValue("@paginasSaltadas", (numeroPagina * 5));
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto servicio
                            int id = reader.GetInt32("id_servicio");
                            string nombre = reader.IsDBNull(reader.GetOrdinal("nombre")) ? null : reader.GetString("nombre");
                            int tipoServicio = reader.GetInt32("tipo_servicio");
                            int tipoVehiculo = reader.IsDBNull(reader.GetOrdinal("tipo_vehiculo")) ? -1 : reader.GetInt32("tipo_vehiculo");
                            int precio = reader.GetInt32("precio");
                            int disponibilidad = reader.GetInt32("disponibilidad");
                            TimeSpan tiempoEstimado = reader.GetTimeSpan("tiempo_estimado");

                            Entidad.Objetos.Servicio servicio = new Entidad.Objetos.Servicio(id, nombre, tipoServicio, tipoVehiculo, precio, disponibilidad, tiempoEstimado);

                            //Se agrega el objeto al arreglo
                            listaServicios.Add(servicio);
                        }
                        return listaServicios;
                    }
                }//cerramos la conexión
            }
        }
        public List<Servicio> filtrarServicioPorTipoVehiculo(int tipoEmpleadoLogueado, int tipoVehiculoBuscado, int numeroPagina)
        {
            string query = @"SELECT * FROM servicio WHERE servicio.tipo_vehiculo = @tipoVehiculo AND servicio.tipo_servicio BETWEEN 0 AND 2 LIMIT 5 OFFSET @paginasSaltadas;";
            List<Servicio> listaServicios = new List<Servicio>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(query, conexion))
                {
                    command.Parameters.AddWithValue("@tipoVehiculo", tipoVehiculoBuscado);
                    command.Parameters.AddWithValue("@paginasSaltadas", (numeroPagina * 5));
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto servicio
                            int id = reader.GetInt32("id_servicio");
                            string nombre = reader.IsDBNull(reader.GetOrdinal("nombre")) ? null : reader.GetString("nombre");
                            int tipoServicio = reader.GetInt32("tipo_servicio");
                            int tipoVehiculo = reader.IsDBNull(reader.GetOrdinal("tipo_vehiculo")) ? -1 : reader.GetInt32("tipo_vehiculo");
                            int precio = reader.GetInt32("precio");
                            int disponibilidad = reader.GetInt32("disponibilidad");
                            TimeSpan tiempoEstimado = reader.GetTimeSpan("tiempo_estimado");

                            Entidad.Objetos.Servicio servicio = new Entidad.Objetos.Servicio(id, nombre, tipoServicio, tipoVehiculo, precio, disponibilidad, tiempoEstimado);

                            //Se agrega el objeto al arreglo
                            listaServicios.Add(servicio);
                        }
                        return listaServicios;
                    }
                }//cerramos la conexión
            }
        }
    }
}
