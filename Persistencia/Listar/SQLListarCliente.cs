using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Persistencia.Listar
{
    public class SQLListarCliente
    {
        public List<Cliente> listarClientes(int tipoEmpleadoLogueado, int cantidadSaltada)
        {
            //La consulta a la BD que se encarga de listar los clientes y a la vez el desencriptamiento de los datos
            //El AES devuelve Bytes, por lo que hay que convertirlo al dato correspondiente y para eso es el CAST
            string queryListarClientes = @"SELECT
                    CAST(AES_DECRYPT(persona.cedula, @claveAES) AS INT) as cedula_desencriptada,
                    CAST(AES_DECRYPT(persona.nombre, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS nombre_desencriptado,
                    CAST(AES_DECRYPT(persona.apellido, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS apellido_desencriptado,
                    persona.ruta_imagen,
                    CAST(AES_DECRYPT(cliente.telefono, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS telefono_desencriptado
                    FROM persona JOIN cliente ON cliente.cedula_cliente = persona.cedula WHERE cliente.estado_cliente = 0 LIMIT 5 OFFSET @cantidadSaltada;";
            List<Cliente> listarClientes = new List<Cliente>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarClientes, conexion))
                {
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);
                    command.Parameters.AddWithValue("@cantidadSaltada", (cantidadSaltada * 5));
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Cliente
                            int cedulaCliente = reader.GetInt32("cedula_desencriptada");
                            string nombreCliente = reader.GetString("nombre_desencriptado");
                            string apellidoCliente = reader.GetString("apellido_desencriptado");
                            string telefonoCliente = reader.GetString("telefono_desencriptado");
                            string rutaImagen = reader.IsDBNull(reader.GetOrdinal("ruta_imagen")) ? null : reader.GetString("ruta_imagen");

                            Entidad.Objetos.Cliente cliente = new Entidad.Objetos.Cliente(telefonoCliente, cedulaCliente, nombreCliente, apellidoCliente, rutaImagen);

                            listarClientes.Add(cliente);
                        }
                        return listarClientes;
                    }
                }//cerramos la conexión
            }
        }
        public int contarClientes(int tipoEmpleadoLogueado)
        {
            string queryContarClientes = @"SELECT COUNT(*) FROM cliente WHERE cliente.estado_cliente = 0;";
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryContarClientes, conexion))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }
    }
}