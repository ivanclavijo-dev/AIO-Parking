using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Persistencia.Listar
{
    public class SQLListarServicios
    {
        //Metodo que devuelve un arreglo de Servicios
        public List<Entidad.Objetos.Servicio> listarServicios(int tipoEmpleadoLogueado, int numeroPagina)
        {
            //Consulta a la BD
            string queryListarServicios = @"SELECT servicio.* FROM servicio WHERE servicio.tipo_servicio BETWEEN 0 AND 3 LIMIT 5 OFFSET @cantidadPagina;";
            List<Entidad.Objetos.Servicio> listaServicios = new List<Entidad.Objetos.Servicio>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarServicios, conexion))
                {
                    command.Parameters.AddWithValue("@cantidadPagina", (numeroPagina * 5));
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Servicio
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

        //Metodo que devuelve la cantidad de servicios
        public int obtenerCantidadServicios(int tipoEmpleadoLogueado)
        {
            //Consulta a la BD
            string queryCantidadServicios = @"SELECT COUNT(*) FROM servicio WHERE servicio.tipo_servicio BETWEEN 0 AND 3;";
            int cantidadServicios = 0;
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryCantidadServicios, conexion))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cantidadServicios = reader.GetInt32(0);
                        }
                        return cantidadServicios;
                    }
                }//cerramos la conexión
            }
        }

        //Metodo que devuelve un arreglo de Servicios filtrados por tipo de servicio
        public int obtenerCantidadServiciosTipo(int tipoEmpleadoLogueado, int tipoServicioBuscado)
        {
            //Consulta a la BD
            string queryCantidadServicios = @"SELECT COUNT(*) FROM servicio WHERE servicio.tipo_servicio = @tipoServicio";
            int cantidadServicios = 0;
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryCantidadServicios, conexion))
                {
                    command.Parameters.AddWithValue("@tipoServicio", tipoServicioBuscado);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cantidadServicios = reader.GetInt32(0);
                        }
                        return cantidadServicios;
                    }
                }//cerramos la conexión
            }
        }

        //Metodo que devuelve un arreglo de Servicios filtrados por tipo de vehiculo
        public int obtenerCantidadServiciosVehiculo(int tipoEmpleadoLogueado, int tipoVehiculoBuscado)
        {
            //Consulta a la BD
            string queryCantidadServicios = @"SELECT COUNT(*) FROM servicio WHERE servicio.tipo_vehiculo = @tipoVehiculo";
            int cantidadServicios = 0;
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryCantidadServicios, conexion))
                {
                    command.Parameters.AddWithValue("@tipoVehiculo", tipoVehiculoBuscado);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cantidadServicios = reader.GetInt32(0);
                        }
                        return cantidadServicios;
                    }
                }//cerramos la conexión
            }
        }
    }
}
