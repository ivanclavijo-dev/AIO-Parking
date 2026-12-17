using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Persistencia.Listar
{
    public class SQLListarHistoricoVehiculo
    {
        public List<RegistroABMVehiculo> listarHistoricos(int tipoEmpleadoLogueado, int numeroPagina)
        {
            string queryListarHistoricos = @"SELECT 
                                            abm_vehiculo.fecha_hora_abm_vehiculo,
                                            abm_vehiculo.descripcion,
                                            abm_vehiculo.tipo_abm,
                                            CAST(AES_DECRYPT(abm_vehiculo.cedula_empleado, @ClaveAES) AS INT) AS cedula_empleado,
                                            CAST(AES_DECRYPT(persona_empleado.nombre, @ClaveAES) AS CHAR) AS nombre_empleado,
                                            CAST(AES_DECRYPT(persona_empleado.apellido, @ClaveAES) AS CHAR) AS apellido_empleado,
                                            CAST(AES_DECRYPT(abm_vehiculo.matricula, @ClaveAES) AS CHAR) AS matricula,
                                            CAST(AES_DECRYPT(vehiculo.cedula_cliente, @ClaveAES) AS INT) AS cedula_cliente,
                                            CAST(AES_DECRYPT(persona_cliente.nombre, @ClaveAES) AS CHAR) AS nombre_cliente,
                                            CAST(AES_DECRYPT(persona_cliente.apellido, @ClaveAES) AS CHAR) AS apellido_cliente
                                            FROM abm_vehiculo
                                            JOIN empleado ON abm_vehiculo.cedula_empleado = empleado.cedula_empleado
                                            JOIN persona AS persona_empleado ON empleado.cedula_empleado = persona_empleado.cedula
                                            JOIN vehiculo ON abm_vehiculo.matricula = vehiculo.matricula
                                            JOIN cliente ON vehiculo.cedula_cliente = cliente.cedula_cliente
                                            JOIN persona AS persona_cliente ON cliente.cedula_cliente = persona_cliente.cedula
                                            LIMIT 3 OFFSET @cantidadSalteada;";
            List<RegistroABMVehiculo> listaHistoricos = new List<RegistroABMVehiculo>();
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryListarHistoricos, conexion))
                {
                    command.Parameters.AddWithValue("@cantidadSalteada", numeroPagina * 3);
                    command.Parameters.AddWithValue("@ClaveAES", Properties.Settings.Default.hashAES);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Se obtienen los valores de la base de datos para construir el objeto Historico
                            DateTime fechaHoraABM = reader.GetDateTime("fecha_hora_abm_vehiculo");
                            string descripcion = reader.GetString("descripcion");
                            int tipoABM = reader.GetInt32("tipo_abm");
                            int cedulaUsuario = reader.GetInt32("cedula_empleado");
                            string nombreUsuario = reader.GetString("nombre_empleado");
                            string apellidoUsuario = reader.GetString("apellido_empleado");
                            string matricula = reader.GetString("matricula");
                            int cedulaCliente = reader.GetInt32("cedula_cliente");
                            string nombreClienteAfectado = reader.GetString("nombre_cliente");
                            string apellidoClienteAfectado = reader.GetString("apellido_cliente");


                            Entidad.Objetos.Cliente clienteHistorico = new Entidad.Objetos.Cliente(cedulaCliente, nombreClienteAfectado, apellidoClienteAfectado);
                            Entidad.Objetos.Vehiculo vehiculoHistorico = new Entidad.Objetos.Vehiculo(matricula, clienteHistorico);
                            Entidad.Objetos.Usuario usuarioHistorico = new Entidad.Objetos.Usuario();
                            usuarioHistorico.Cedula = cedulaUsuario;
                            usuarioHistorico.Nombre = nombreUsuario;
                            usuarioHistorico.Apellido = apellidoUsuario;
                            RegistroABMVehiculo registro = new RegistroABMVehiculo(fechaHoraABM, vehiculoHistorico, usuarioHistorico, descripcion, tipoABM);

                            listaHistoricos.Add(registro);
                        }
                        return listaHistoricos;
                    }
                }//cerramos la conexión
            }
        }

        public int contarCantidadHistoricos(int tipoEmpleadoLogueado)
        {
            string queryContarHistoricos = @"SELECT COUNT(*) AS cantidad FROM abm_vehiculo;";
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryContarHistoricos, conexion))
                {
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
