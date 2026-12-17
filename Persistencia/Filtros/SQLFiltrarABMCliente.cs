using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Persistencia.Filtros
{
    public class SQLFiltrarABMCliente
    {
        public List<RegistroABMClientes> filtrarRegistrosPorTipo(int tipoEmpleadoLogueado, int numeroPagina, int tipoABMBuscado)
        {
            string queryListarHistoricos = @"SELECT
                                             abm_cliente.fecha_hora_abm_cliente,
                                             abm_cliente.descripcion,
                                             abm_cliente.tipo_abm,
                                             CAST(AES_DECRYPT(abm_cliente.cedula_empleado, @ClaveAES) AS INT) AS cedula_empleado,
                                             CAST(AES_DECRYPT(persona_empleado.nombre, @ClaveAES) AS CHAR CHARACTER SET utf8mb4) AS nombre_empleado,
                                             CAST(AES_DECRYPT(persona_empleado.apellido, @ClaveAES) AS CHAR CHARACTER SET utf8mb4) AS apellido_empleado
                                             FROM abm_cliente
                                             JOIN empleado ON abm_cliente.cedula_empleado = empleado.cedula_empleado
                                             JOIN persona AS persona_empleado ON empleado.cedula_empleado = persona_empleado.cedula 
                                             WHERE abm_cliente.tipo_abm = @TipoABM LIMIT 3 OFFSET @cantidadSalteada;";
            List<RegistroABMClientes> listaHistoricos = new List<RegistroABMClientes>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarHistoricos, conexion))
                {
                    command.Parameters.AddWithValue("@TipoABM", tipoABMBuscado);
                    command.Parameters.AddWithValue("@cantidadSalteada", (numeroPagina * 3));
                    command.Parameters.AddWithValue("@ClaveAES", Properties.Settings.Default.hashAES);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Historico
                            DateTime fechaHoraABM = reader.GetDateTime("fecha_hora_abm_cliente");
                            string descripcion = reader.GetString("descripcion");
                            int tipoABM = reader.GetInt32("tipo_abm");
                            int cedulaUsuario = reader.GetInt32("cedula_empleado");
                            string nombreUsuario = reader.GetString("nombre_empleado");
                            string apellidoUsuario = reader.GetString("apellido_empleado");

                            Entidad.Objetos.Usuario usuarioHistorico = new Entidad.Objetos.Usuario();
                            usuarioHistorico.Cedula = cedulaUsuario;
                            usuarioHistorico.Nombre = nombreUsuario;
                            usuarioHistorico.Apellido = apellidoUsuario;
                            RegistroABMClientes registro = new RegistroABMClientes(fechaHoraABM, null, usuarioHistorico, descripcion, tipoABM);

                            listaHistoricos.Add(registro);
                        }
                        return listaHistoricos;
                    }
                }//cerramos la conexión
            }
        }
        public int cantidadFiltrada(int tipoEmpleadoLogueado, int tipoABMBuscado)
        {
            string queryCantidadListada = @"SELECT COUNT(*) AS cantidad FROM abm_cliente WHERE tipo_abm = @TipoABM;";
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryCantidadListada, conexion))
                {
                    command.Parameters.AddWithValue("@TipoABM", tipoABMBuscado);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader.GetInt32("cantidad");
                        }
                        return 0;
                    }
                }
            }
        }
    }
}
