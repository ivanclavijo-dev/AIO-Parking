using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Persistencia.Listar
{
    //Clase que contendra todos los listados y filtros de los usuarios
    public class SQLListarUsuarios
    {
        //Metodo que devuelve un arreglo de usuarios
        public List<Usuario> listarUsuarios(int tipoEmpleadoLogueado, int pagina)
        {
            //Consulta a la BD
            string queryListarUsuarios = @"SELECT 
                            CAST(AES_DECRYPT(persona.cedula, @claveAES) AS INT) AS cedula_desencriptada,
                            CAST(AES_DECRYPT(persona.nombre, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS nombre_desencriptado,
                            CAST(AES_DECRYPT(persona.apellido, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS apellido_desencriptado,
                            persona.ruta_imagen,
                            CAST(AES_DECRYPT(empleado.usuario, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS usuario_desencriptado,
                            empleado.tipo_empleado
                            FROM persona
                            JOIN empleado ON persona.cedula =empleado.cedula_empleado
                            WHERE empleado.estado_empleado = 0
                            LIMIT 5 OFFSET @cantidadSaltada;";
            List<Usuario> listarClientes = new List<Usuario>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarUsuarios, conexion))
                {
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);
                    command.Parameters.AddWithValue("@cantidadSaltada", (pagina * 5));
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Usuario
                            int cedulaUsuario = reader.GetInt32("cedula_desencriptada");
                            string nombreUsuario = reader.GetString("nombre_desencriptado");
                            string apellidoUsuario = reader.GetString("apellido_desencriptado");
                            string usuarioLogueo = reader.GetString("usuario_desencriptado");
                            int tipoEmpleado = reader.GetInt32("tipo_empleado");
                            string rutaImagen = reader.IsDBNull(reader.GetOrdinal("ruta_imagen")) ? null : reader.GetString("ruta_imagen");

                            Entidad.Objetos.Usuario usuario = new Entidad.Objetos.Usuario(cedulaUsuario, nombreUsuario, apellidoUsuario, usuarioLogueo, tipoEmpleado, rutaImagen);

                            //Se agrega el objeto al arreglo
                            listarClientes.Add(usuario);
                        }
                        return listarClientes;
                    }
                }//cerramos la conexión
            }
        }

        public int contarUsuarios(int tipoEmpleadoLogueado)
        {
            string queryContarUsuarios = @"SELECT COUNT(*) AS cantidadUsuarios
                                            FROM persona
                                            JOIN empleado ON persona.cedula = empleado.cedula_empleado
                                            WHERE empleado.estado_empleado = 0;";
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryContarUsuarios, conexion))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader.GetInt32("cantidadUsuarios");
                        }
                        return 0;
                    }
                }
            }
        }

        public int contarUsuariosFiltrados(int tipoEmpleadoFiltrado, int tipoEmpleadoLogueado)
        {
            string queryContarUsuarios = @"SELECT COUNT(*) AS cantidadUsuarios
                                            FROM persona
                                            JOIN empleado ON persona.cedula = empleado.cedula_empleado
                                            WHERE empleado.estado_empleado = 0 AND empleado.tipo_empleado = @tipoEmpleado;";
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryContarUsuarios, conexion))
                {
                    command.Parameters.AddWithValue("@tipoEmpleado", tipoEmpleadoFiltrado);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader.GetInt32("cantidadUsuarios");
                        }
                        return 0;
                    }
                }
            }
        }
    }
}