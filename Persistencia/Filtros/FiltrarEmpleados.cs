using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Persistencia.Filtros
{
    public class FiltrarEmpleados
    {
        public List<Usuario> filtrarEmpleadoPorTipo(int tipoDeEmpleado, int tipoEmpleadoLogueado, int pagina)
        {
            string query = @"SELECT
                            CAST(AES_DECRYPT(persona.cedula, @claveAES) AS INT) AS cedula_desencriptada,
                            CAST(AES_DECRYPT(persona.nombre, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS nombre_desencriptado,
                            CAST(AES_DECRYPT(persona.apellido, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS apellido_desencriptado,
                            persona.ruta_imagen,
                            CAST(AES_DECRYPT(empleado.usuario, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS usuario_desencriptado,
                            empleado.tipo_empleado
                            FROM persona
                            JOIN empleado ON persona.cedula = empleado.cedula_empleado
                            WHERE empleado.estado_empleado = 0 AND empleado.tipo_empleado = @tipoEmpleado
                            LIMIT 5 OFFSET @cantidadSaltada;";
            List<Usuario> listaEmpleados = new List<Usuario>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(query, conexion))
                {
                    command.Parameters.AddWithValue("@tipoEmpleado", tipoDeEmpleado);
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);
                    command.Parameters.AddWithValue("@cantidadSaltada", pagina * 5);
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
                            listaEmpleados.Add(usuario);
                        }
                        return listaEmpleados;
                    }
                }//cerramos la conexión
            }
        }
    }
}
