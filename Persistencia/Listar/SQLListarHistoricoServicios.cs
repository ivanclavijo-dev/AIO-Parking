using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Persistencia.Listar
{
    public class SQLListarHistoricoServicios
    {
        public List<RegistroABMServicio> listarHistoricos(int tipoEmpleadoLogueado, int numeroPagina)
        {
            string queryListarHistoricos = @"SELECT 
                                            abm_servicio.fecha_hora_abm_servicio,
                                            abm_servicio.descripcion,
                                            abm_servicio.tipo_abm,
                                            CAST(AES_DECRYPT(abm_servicio.cedula_empleado, @ClaveAES) AS INT) AS cedula_empleado,
                                            CAST(AES_DECRYPT(persona.nombre, @ClaveAES) AS CHAR) AS nombre_empleado,
                                            CAST(AES_DECRYPT(persona.apellido, @ClaveAES) AS CHAR) AS apellido_empleado,
                                            servicio.id_servicio,
                                            servicio.tipo_servicio,
                                            servicio.tipo_vehiculo,
                                            servicio.nombre -- Campo añadido
                                            FROM abm_servicio
                                            JOIN servicio ON abm_servicio.id_servicio = servicio.id_servicio
                                            JOIN empleado ON CAST(AES_DECRYPT(abm_servicio.cedula_empleado, @ClaveAES) AS INT) = empleado.cedula_empleado
                                            JOIN persona ON empleado.cedula_empleado = persona.cedula
                                            LIMIT 3 OFFSET @PaginasSalteadas;";

            List<RegistroABMServicio> listaHistoricos = new List<RegistroABMServicio>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarHistoricos, conexion))
                {
                    command.Parameters.AddWithValue("@PaginasSalteadas", (numeroPagina * 3));
                    command.Parameters.AddWithValue("@ClaveAES", Properties.Settings.Default.hashAES);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Historico
                            DateTime fechaHoraABM = reader.GetDateTime("fecha_hora_abm_servicio");
                            string descripcion = reader.GetString("descripcion");
                            int tipoABM = reader.GetInt32("tipo_abm");
                            int cedulaUsuario = reader.GetInt32("cedula_empleado");
                            string nombreUsuario = reader.GetString("nombre");
                            string apellidoUsuario = reader.GetString("apellido");
                            int idServicio = reader.GetInt32("id_servicio");
                            int tipoServicio = reader.GetInt32("tipo_servicio");
                            int tipoVehiculo = reader.GetInt32("tipo_vehiculo");

                            Servicio servicio = new Servicio(idServicio, tipoServicio, tipoVehiculo, 0);
                            Entidad.Objetos.Usuario usuarioHistorico = new Entidad.Objetos.Usuario();
                            usuarioHistorico.Cedula = cedulaUsuario;
                            usuarioHistorico.Nombre = nombreUsuario;
                            usuarioHistorico.Apellido = apellidoUsuario;
                            RegistroABMServicio registro = new RegistroABMServicio(fechaHoraABM, servicio, usuarioHistorico, descripcion, tipoABM);

                            listaHistoricos.Add(registro);
                        }
                        return listaHistoricos;
                    }
                }//cerramos la conexión
            }
        }
    }
}