using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Persistencia.Listar
{
    public class SQLListarNeumaticos
    {
        public List<Neumatico> listarNeumaticos(int tipoEmpleadoLogueado, int numPagina)
        {
            string queryListarNeumaticos = @"SELECT servicio.id_servicio, servicio.precio, servicio.disponibilidad, neumatico.id_neumatico, neumatico.rodado, neumatico.perfil, neumatico.ancho, neumatico.marca, neumatico.ruta_imagen, neumatico.stock FROM servicio
                                         JOIN pertenece ON servicio.id_servicio = pertenece.id_servicio
                                         JOIN neumatico ON pertenece.id_neumatico = neumatico.id_neumatico LIMIT 4 OFFSET @numPagina;";

            List<Neumatico> listaNeumaticos = new List<Neumatico>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarNeumaticos, conexion))
                {
                    command.Parameters.AddWithValue("@numPagina", (numPagina * 4));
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

        public int cantidadDeNeumaticos(int tipoEmpleadoLogueado)
        {
            string queryCantidadDeNeumaticos = @"SELECT COUNT(*) FROM neumatico";
            int cantidadDeNeumaticos = 0;
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryCantidadDeNeumaticos, conexion))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cantidadDeNeumaticos = reader.GetInt32(0);
                        }
                        return cantidadDeNeumaticos;
                    }
                }//cerramos la conexión
            }
        }
    }
}
