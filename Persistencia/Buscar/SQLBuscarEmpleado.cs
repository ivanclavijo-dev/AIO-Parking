using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Persistencia.Buscar
{
    public class SQLBuscarEmpleado
    {
        //Esta es una variable privada que contiene la llave de desencriptacion
        //El guardarla de esta forma no es una buena practica pero por ahora es lo que vamos a hacer
        public Entidad.Objetos.Usuario buscarEmpleadoPorUsuarioYContraseña(Entidad.Objetos.Usuario usuario)
        {
            //@ permite concatenar de forma segura los valores en la consulta.
            //Los parámetros permiten que los valores sean procesados de manera más eficiente
            //por el motor de la base de datos. Por ejemplo, los valores numéricos o las fechas no
            //necesitan ser convertidos a texto, y las cadenas de texto no necesitan ser escapadas.

            //Las consultas parametrizadas pueden ser compiladas una sola vez
            //y reutilizadas con diferentes valores de parámetros, lo que puede
            //mejorar el rendimiento.

            //Esta consulta extrae los datos y en los desencripta usando la funcion AES_DECRYPT de MariaBD
            Console.WriteLine(usuario.User);
            Console.WriteLine(usuario.Contraseña);
            string queryBuscarUsuarioPorUsuarioYContraseña = @"SELECT 
                CAST(AES_DECRYPT(persona.cedula, @claveAES) AS INT) AS cedula_desencriptada,
                CAST(AES_DECRYPT(persona.nombre, @claveAES) AS CHAR) AS nombre_desencriptado,
                CAST(AES_DECRYPT(persona.apellido, @claveAES) AS CHAR) AS apellido_desencriptado,
                empleado.tipo_empleado,
                empleado.estado_empleado
                FROM persona
                JOIN empleado ON persona.cedula = empleado.cedula_empleado
                WHERE CAST(AES_DECRYPT(empleado.usuario, @claveAES) AS CHAR) = @User
                AND empleado.contrasenia = @Contraseña AND empleado.estado_empleado = 0;";

            //Hago la conexión con el usuario especifico para el logueo por temas de seguridad
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(-1))
            {
                using (MySqlCommand command = new MySqlCommand(queryBuscarUsuarioPorUsuarioYContraseña, conexion))
                {
                    //Le coloco los datos de forma parammetrizada para evitar ataques 
                    command.Parameters.AddWithValue("@User", usuario.User);
                    command.Parameters.AddWithValue("@Contraseña", usuario.Contraseña);
                    //Llave de desencriptacion
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Usuario
                            int cedulaUsuario = reader.GetInt32("cedula_desencriptada");
                            string nombreUsuario = reader.GetString("nombre_desencriptado");
                            string apellidoUsuario = reader.GetString("apellido_desencriptado");
                            int tipoEmpleado = reader.GetInt32("tipo_empleado");

                            Usuario empleadoEncontrado = new Usuario(cedulaUsuario, nombreUsuario, apellidoUsuario, "", "", tipoEmpleado, 0, null);

                            return empleadoEncontrado;
                        }
                        else
                        {
                            Console.WriteLine("No se encontró el empleado");
                            return null; // No se encontró el empleado
                        }
                    }
                }//cerramos la conexión
            }
        }


        //Metodo que devuelve un arreglo de usuarios
        public List<Usuario> buscarUsuariosPorCedula(int tipoEmpleadoLogueado, int cedulaBuscada)
        {
            //Esta consulta extrae los datos y en los desencripta usando la funcion AES_DECRYPT de MariaBD
            string queryListarUsuarios = @"SELECT 
                    CAST(AES_DECRYPT(persona.cedula, @claveAES) AS INT) AS cedula_desencriptada,
                    CAST(AES_DECRYPT(persona.nombre, @claveAES) AS CHAR) AS nombre_desencriptado,
                    CAST(AES_DECRYPT(persona.apellido, @claveAES) AS CHAR) AS apellido_desencriptado,
                    persona.ruta_imagen,
                    CAST(AES_DECRYPT(empleado.usuario, @claveAES) AS CHAR) AS usuario_desencriptado,
                    empleado.tipo_empleado
                    FROM persona
                    JOIN empleado ON persona.cedula =empleado.cedula_empleado
                    WHERE empleado.estado_empleado = 0 
                    AND CAST(AES_DECRYPT(persona.cedula, @claveAES) AS INT) LIKE @Cedula
                    LIMIT 24;";
            List<Usuario> listarClientes = new List<Usuario>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarUsuarios, conexion))
                {
                    command.Parameters.AddWithValue("@Cedula", cedulaBuscada + "%");
                    //Llave de desencriptacion
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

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

        //Esta consulta extrae los datos y en los desencripta usando la funcion AES_DECRYPT de MariaBD
        public List<Usuario> buscarUsuariosPorNombre(int tipoEmpleadoLogueado, string nombreBuscado)
        {
            //Consulta a la BD
            string queryListarUsuarios = @"SELECT 
                        CAST(AES_DECRYPT(persona.cedula, @claveAES) AS INT) AS cedula_desencriptada,
                        CAST(AES_DECRYPT(persona.nombre, @claveAES) AS CHAR) AS nombre_desencriptado,
                        CAST(AES_DECRYPT(persona.apellido, @claveAES) AS CHAR) AS apellido_desencriptado,
                        persona.ruta_imagen,
                        CAST(AES_DECRYPT(empleado.usuario, @claveAES) AS CHAR) AS usuario_desencriptado,
                        empleado.tipo_empleado
                        FROM persona
                        JOIN empleado ON persona.cedula = empleado.cedula_empleado
                        WHERE empleado.estado_empleado = 0
                        AND CAST(AES_DECRYPT(persona.nombre, @claveAES) AS CHAR) LIKE @Nombre
                        LIMIT 24";
            List<Usuario> listarClientes = new List<Usuario>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarUsuarios, conexion))
                {
                    command.Parameters.AddWithValue("@Nombre", nombreBuscado + "%");
                    //Llave de desencriptacion
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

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

        //Metodo que devuelve un arreglo de usuarios
        public List<Usuario> buscarUsuariosPorNombreApellido(int tipoEmpleadoLogueado, string nombreBuscado, string apellidoBuscado)
        {
            //Consulta a la BD
            string queryListarUsuarios = @"SELECT 
                            CAST(AES_DECRYPT(persona.cedula, @claveAES) AS INT) AS cedula_desencriptada,
                            CAST(AES_DECRYPT(persona.nombre, @claveAES) AS CHAR) AS nombre_desencriptado,
                            CAST(AES_DECRYPT(persona.apellido, @claveAES) AS CHAR) AS apellido_desencriptado,
                            persona.ruta_imagen,
                            CAST(AES_DECRYPT(empleado.usuario, @claveAES) AS CHAR) AS usuario_desencriptado,
                            empleado.tipo_empleado
                            FROM persona
                            JOIN empleado ON persona.cedula = empleado.cedula_empleado
                            WHERE empleado.estado_empleado = 0 
                            AND CAST(AES_DECRYPT(persona.nombre, @claveAES) AS CHAR) LIKE @Nombre
                            AND CAST(AES_DECRYPT(persona.apellido, @claveAES) AS CHAR) LIKE @Apellido
                            LIMIT 24;
";
            List<Usuario> listarClientes = new List<Usuario>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarUsuarios, conexion))
                {
                    command.Parameters.AddWithValue("@Nombre", nombreBuscado + "%");
                    command.Parameters.AddWithValue("@Apellido", apellidoBuscado + "%");
                    //Llave de desencriptacion
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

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
    }
}