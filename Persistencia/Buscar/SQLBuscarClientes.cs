using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Persistencia.Buscar
{
    public class SQLBuscarClientes
    {
        public List<Cliente> buscarClientesCedula(int tipoEmpleadoLogueado, int cedulaBuscada, int numeroPagina)
        {
            string queryBuscarUsuarioPorCedula = @"SELECT persona.*, cliente.telefono FROM persona JOIN cliente ON cliente.cedula_cliente = persona.cedula WHERE cliente.estado_cliente = 0 AND persona.cedula LIKE AES_ENCRYPT(@Cedula, @claveAES) LIMIT 5 OFFSET @cantiadadSalteada;";

            List<Cliente> listarClientes = new List<Cliente>();

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryBuscarUsuarioPorCedula, conexion))
                {
                    command.Parameters.AddWithValue("@Cedula", cedulaBuscada + "%");
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);
                    command.Parameters.AddWithValue("@cantiadadSalteada", (numeroPagina * 5));
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Usuario
                            int cedulaCliente = reader.GetInt32("cedula");
                            string nombreCliente = reader.GetString("nombre");
                            string apellidoCliente = reader.GetString("apellido");
                            string telefonoCliente = reader.GetString("telefono");
                            string rutaImagen = reader.IsDBNull(reader.GetOrdinal("ruta_imagen")) ? null : reader.GetString("ruta_imagen");

                            Entidad.Objetos.Cliente cliente = new Entidad.Objetos.Cliente(telefonoCliente, cedulaCliente, nombreCliente, apellidoCliente, rutaImagen);

                            listarClientes.Add(cliente);
                        }
                        return listarClientes;
                    }
                }//cerramos la conexión
            }
        }

        public List<Cliente> buscarClientesNombre(int tipoEmpleadoLogueado, string nombreBuscado, int numeroPagina)
        {
            string queryBuscarUsuarioPorNombre = @"SELECT persona.*, cliente.telefono FROM persona JOIN cliente ON cliente.cedula_cliente = persona.cedula WHERE cliente.estado_cliente = 0 AND persona.nombre LIKE AES_ENCRYPT(@Nombre, @claveAES) LIMIT 5 OFFSET @cantidadSalteada;";

            List<Cliente> listarClientes = new List<Cliente>();

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryBuscarUsuarioPorNombre, conexion))
                {
                    command.Parameters.AddWithValue("@Nombre", nombreBuscado + "%");
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);
                    command.Parameters.AddWithValue("@cantidadSalteada", (numeroPagina * 5));
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Usuario
                            int cedulaCliente = reader.GetInt32("cedula");
                            string nombreCliente = reader.GetString("nombre");
                            string apellidoCliente = reader.GetString("apellido");
                            string telefonoCliente = reader.GetString("telefono");
                            string rutaImagen = reader.IsDBNull(reader.GetOrdinal("ruta_imagen")) ? null : reader.GetString("ruta_imagen");

                            Entidad.Objetos.Cliente cliente = new Entidad.Objetos.Cliente(telefonoCliente, cedulaCliente, nombreCliente, apellidoCliente, rutaImagen);

                            listarClientes.Add(cliente);
                        }
                        return listarClientes;
                    }
                }//cerramos la conexión
            }
        }

        public List<Cliente> buscarClientesNombreApellido(int tipoEmpleadoLogueado, string nombreBuscado, string apellidoBuscado, int numeroPagina)
        {
            string queryBuscarUsuarioPorNombreApellido = @"SELECT persona.*, cliente.telefono FROM persona JOIN cliente ON cliente.cedula_cliente = persona.cedula WHERE cliente.estado_cliente = 0 AND persona.nombre LIKE AES_ENCRYPT(@Nombre, @claveAES) AND persona.apellido LIKE AES_ENCRYPT(@Apellido, @claveAES) LIMIT 5 OFFSET @cantidadSalteada;";

            List<Cliente> listarClientes = new List<Cliente>();

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryBuscarUsuarioPorNombreApellido, conexion))
                {
                    command.Parameters.AddWithValue("@Nombre", nombreBuscado + "%");
                    command.Parameters.AddWithValue("@Apellido", apellidoBuscado + "%");
                    command.Parameters.AddWithValue("@cantidadSalteada", (numeroPagina * 5));
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Usuario
                            int cedulaCliente = reader.GetInt32("cedula");
                            string nombreCliente = reader.GetString("nombre");
                            string apellidoCliente = reader.GetString("apellido");
                            string telefonoCliente = reader.GetString("telefono");
                            string rutaImagen = reader.IsDBNull(reader.GetOrdinal("ruta_imagen")) ? null : reader.GetString("ruta_imagen");

                            Entidad.Objetos.Cliente cliente = new Entidad.Objetos.Cliente(telefonoCliente, cedulaCliente, nombreCliente, apellidoCliente, rutaImagen);

                            listarClientes.Add(cliente);
                        }
                        return listarClientes;
                    }
                }//cerramos la conexión
            }
        }
    }
}
