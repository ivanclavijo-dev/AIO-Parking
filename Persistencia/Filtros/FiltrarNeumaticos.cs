using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Persistencia.Filtros
{
    public class FiltrarNeumaticos
    {
        public List<Neumatico> filtrarNeumaticosMarca(int tipoEmpleadoLogueado, int numPagina, int marcaBuscada)
        {
            string queryListarNeumaticos = @"SELECT servicio.id_servicio, servicio.precio, servicio.disponibilidad, neumatico.id_neumatico, neumatico.rodado, neumatico.perfil, neumatico.ancho, neumatico.marca, neumatico.ruta_imagen, neumatico.stock FROM servicio
                                         JOIN pertenece ON servicio.id_servicio = pertenece.id_servicio
                                         JOIN neumatico ON pertenece.id_neumatico = neumatico.id_neumatico WHERE neumatico.marca = @marcaBuscada LIMIT 4 OFFSET @numPagina;";

            List<Neumatico> listaNeumaticos = new List<Neumatico>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarNeumaticos, conexion))
                {
                    command.Parameters.AddWithValue("@numPagina", (numPagina * 4));
                    command.Parameters.AddWithValue("@marcaBuscada", marcaBuscada);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Neumaticos
                            int idServicio = reader.GetInt32("id_servicio");
                            int precio = reader.GetInt32("precio");
                            int disponibilidad = reader.GetInt32("disponibilidad");
                            int idNeumatico = reader.GetInt32("id_neumatico");
                            int rodado = reader.GetInt32("rodado");
                            int perfil = reader.GetInt32("perfil");
                            int ancho = reader.GetInt32("ancho");
                            int marca = reader.GetInt32("marca");
                            string rutaImagen = reader.IsDBNull(reader.GetOrdinal("ruta_imagen")) ? null : reader.GetString("ruta_imagen");
                            int stock = reader.GetInt32("stock");

                            Entidad.Objetos.Servicio servicioNeumatico = new Entidad.Objetos.Servicio(idServicio, precio, disponibilidad);
                            Entidad.Objetos.Neumatico neumatico = new Entidad.Objetos.Neumatico(idNeumatico, rodado, perfil, ancho, stock, marca, rutaImagen, servicioNeumatico);

                            listaNeumaticos.Add(neumatico);
                        }
                        return listaNeumaticos;
                    }
                }//cerramos la conexión
            }
        }

        public int cantidadDeNeumaticosMarca(int tipoEmpleadoLogueado, int marcaBuscada)
        {
            string queryCantidadNeumaticos = @"SELECT COUNT(*) FROM servicio
                                         JOIN pertenece ON servicio.id_servicio = pertenece.id_servicio
                                         JOIN neumatico ON pertenece.id_neumatico = neumatico.id_neumatico WHERE neumatico.marca = @marcaBuscada;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryCantidadNeumaticos, conexion))
                {
                    command.Parameters.AddWithValue("@marcaBuscada", marcaBuscada);
                    return Convert.ToInt32(command.ExecuteScalar());
                }//cerramos la conexión
            }
        }

        public List<Neumatico> filtrarNeumaticosDisponibilidad(int tipoEmpleadoLogueado, int numPagina, int disponibilidadBuscada)
        {
            string queryListarNeumaticos = @"SELECT servicio.id_servicio, servicio.precio, servicio.disponibilidad, neumatico.id_neumatico, neumatico.rodado, neumatico.perfil, neumatico.ancho, neumatico.marca, neumatico.ruta_imagen, neumatico.stock FROM servicio
                                         JOIN pertenece ON servicio.id_servicio = pertenece.id_servicio
                                         JOIN neumatico ON pertenece.id_neumatico = neumatico.id_neumatico WHERE servicio.disponibilidad = @disponibilidad LIMIT 4 OFFSET @numPagina;";

            List<Neumatico> listaNeumaticos = new List<Neumatico>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarNeumaticos, conexion))
                {
                    command.Parameters.AddWithValue("@numPagina", (numPagina * 4));
                    command.Parameters.AddWithValue("@disponibilidad", disponibilidadBuscada);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Neumaticos
                            int idServicio = reader.GetInt32("id_servicio");
                            int precio = reader.GetInt32("precio");
                            int disponibilidad = reader.GetInt32("disponibilidad");
                            int idNeumatico = reader.GetInt32("id_neumatico");
                            int rodado = reader.GetInt32("rodado");
                            int perfil = reader.GetInt32("perfil");
                            int ancho = reader.GetInt32("ancho");
                            int marca = reader.GetInt32("marca");
                            string rutaImagen = reader.IsDBNull(reader.GetOrdinal("ruta_imagen")) ? null : reader.GetString("ruta_imagen");
                            int stock = reader.GetInt32("stock");

                            Entidad.Objetos.Servicio servicioNeumatico = new Entidad.Objetos.Servicio(idServicio, precio, disponibilidad);
                            Entidad.Objetos.Neumatico neumatico = new Entidad.Objetos.Neumatico(idNeumatico, rodado, perfil, ancho, stock, marca, rutaImagen, servicioNeumatico);

                            listaNeumaticos.Add(neumatico);
                        }
                        return listaNeumaticos;
                    }
                }//cerramos la conexión
            }
        }

        public int cantidadDeNeumaticosDisponibilidad(int tipoEmpleadoLogueado, int disponibilidadBuscada)
        {
            string queryCantidadNeumaticos = @"SELECT COUNT(*) FROM servicio
                                         JOIN pertenece ON servicio.id_servicio = pertenece.id_servicio
                                         JOIN neumatico ON pertenece.id_neumatico = neumatico.id_neumatico WHERE servicio.disponibilidad = @disponibilidad;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryCantidadNeumaticos, conexion))
                {
                    command.Parameters.AddWithValue("@disponibilidad", disponibilidadBuscada);
                    return Convert.ToInt32(command.ExecuteScalar());
                }//cerramos la conexión
            }
        }

        public List<Neumatico> filtrarNeumaticosRangoPrecio(int tipoEmpleadoLogueado, int numPagina, int precioMin, int precioMax)
        {
            string queryListarNeumaticos = @"SELECT servicio.id_servicio, servicio.precio, servicio.disponibilidad, neumatico.id_neumatico, neumatico.rodado, neumatico.perfil, neumatico.ancho, neumatico.marca, neumatico.ruta_imagen, neumatico.stock FROM servicio
                                         JOIN pertenece ON servicio.id_servicio = pertenece.id_servicio
                                         JOIN neumatico ON pertenece.id_neumatico = neumatico.id_neumatico WHERE servicio.precio BETWEEN @precioMin AND @precioMax LIMIT 4 OFFSET @numPagina;";

            List<Neumatico> listaNeumaticos = new List<Neumatico>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarNeumaticos, conexion))
                {
                    command.Parameters.AddWithValue("@numPagina", (numPagina * 4));
                    command.Parameters.AddWithValue("@precioMin", precioMin);
                    command.Parameters.AddWithValue("@precioMax", precioMax);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Neumaticos
                            int idServicio = reader.GetInt32("id_servicio");
                            int precio = reader.GetInt32("precio");
                            int disponibilidad = reader.GetInt32("disponibilidad");
                            int idNeumatico = reader.GetInt32("id_neumatico");
                            int rodado = reader.GetInt32("rodado");
                            int perfil = reader.GetInt32("perfil");
                            int ancho = reader.GetInt32("ancho");
                            int marca = reader.GetInt32("marca");
                            string rutaImagen = reader.IsDBNull(reader.GetOrdinal("ruta_imagen")) ? null : reader.GetString("ruta_imagen");
                            int stock = reader.GetInt32("stock");

                            Entidad.Objetos.Servicio servicioNeumatico = new Entidad.Objetos.Servicio(idServicio, precio, disponibilidad);
                            Entidad.Objetos.Neumatico neumatico = new Entidad.Objetos.Neumatico(idNeumatico, rodado, perfil, ancho, stock, marca, rutaImagen, servicioNeumatico);

                            listaNeumaticos.Add(neumatico);
                        }
                        return listaNeumaticos;
                    }
                }//cerramos la conexión
            }
        }

        public int cantidadDeNeumaticosPrecio(int tipoEmpleadoLogueado, int precioMin, int precioMax)
        {
            string queryCantidadNeumaticos = @"SELECT COUNT(*) FROM servicio
                                         JOIN pertenece ON servicio.id_servicio = pertenece.id_servicio
                                         JOIN neumatico ON pertenece.id_neumatico = neumatico.id_neumatico WHERE servicio.precio BETWEEN @precioMin AND @precioMax;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryCantidadNeumaticos, conexion))
                {
                    command.Parameters.AddWithValue("@precioMin", precioMin);
                    command.Parameters.AddWithValue("@precioMax", precioMax);
                    return Convert.ToInt32(command.ExecuteScalar());
                }//cerramos la conexión
            }
        }
    }
}
