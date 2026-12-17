using MySql.Data.MySqlClient;

namespace Persistencia.Buscar
{
    public class ValidacionesBD
    {
        public bool validarUnicidadUsuario(string usuario, int tipoEmpleadoLogueado)
        {
            string queryValidarUnicidadUsuario = @"SELECT COUNT(*) as 'Cantidad' FROM empleado WHERE empleado.usuario = AES_ENCRYPT(@User, @claveAES);";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryValidarUnicidadUsuario, conexion))
                {
                    command.Parameters.AddWithValue("@User", usuario);
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen la cantidad de registros con ese usuario en la BD, como el usuario es unico estes pueden ser 1 en caso que hubieran
                            // o 0 si no habia ningun registro siendo este ultimo que no esta registrado.
                            int cantidadRegistrosEncontrados = reader.GetInt32("Cantidad");

                            if (cantidadRegistrosEncontrados == 0)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }//cerramos la conexión
            }
        }

        public bool validarExistenciaPersona(int cedulaPersona, int tipoEmpleadoLogueado)
        {
            string queryValidarExistenciaPersona = @"SELECT COUNT(*) as 'Cantidad' FROM persona WHERE persona.cedula = AES_ENCRYPT(@Cedula, @claveAES);";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryValidarExistenciaPersona, conexion))
                {
                    command.Parameters.AddWithValue("@Cedula", cedulaPersona);
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen la cantidad de registros con esa cedula en la BD, como la cedula es unica estes pueden ser 1 en caso que hubieran
                            // o 0 si no habia ningun registro siendo este ultimo que no esta registrado.
                            int cantidadRegistrosEncontrados = reader.GetInt32("Cantidad");

                            if (cantidadRegistrosEncontrados == 1)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }//cerramos la conexión
            }
        }

        public bool validarExistenciaNeumatico(int id, int tipoEmpleadoLogueado)
        {
            string queryValidarExistenciaPersona = @"SELECT COUNT(*) as 'Cantidad' FROM neumatico WHERE neumatico.id_neumatico = @Id;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryValidarExistenciaPersona, conexion))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen la cantidad de registros con esa cedula en la BD, como la cedula es unica estes pueden ser 1 en caso que hubieran
                            // o 0 si no habia ningun registro siendo este ultimo que no esta registrado.
                            int cantidadRegistrosEncontrados = reader.GetInt32("Cantidad");

                            if (cantidadRegistrosEncontrados == 1)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }//cerramos la conexión
            }
        }

        public bool validarExistenciaCliente(int CedulaCliente, int tipoEmpleadoLogueado)
        {
            string queryValidarExistenciaCliente = @"SELECT COUNT(*) as 'Cantidad' FROM cliente WHERE cliente.cedula_cliente = AES_ENCRYPT(@Cedula, @claveAES);";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryValidarExistenciaCliente, conexion))
                {
                    command.Parameters.AddWithValue("@Cedula", CedulaCliente);
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen la cantidad de registros con esa cedula en la BD, como la cedula es unica estes pueden ser 1 en caso que hubieran
                            // o 0 si no habia ningun registro siendo este ultimo que no esta registrado.
                            int cantidadRegistrosEncontrados = reader.GetInt32("Cantidad");

                            if (cantidadRegistrosEncontrados == 1)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }//cerramos la conexión
            }
        }

        public bool validarClienteActivo(int CedulaCliente, int tipoEmpleadoLogueado)
        {
            string queryValidarExistenciaClienteActivo = @"SELECT COUNT(*) as 'Cantidad' from cliente WHERE cliente.cedula_cliente = AES_ENCRYPT(@Cedula, @claveAES) AND cliente.estado_cliente = 0;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryValidarExistenciaClienteActivo, conexion))
                {
                    command.Parameters.AddWithValue("@Cedula", CedulaCliente);
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen la cantidad de registros con esa cedula en la BD, como la cedula es unica estes pueden ser 1 en caso que hubieran
                            // o 0 si no habia ningun registro siendo este ultimo que no esta registrado.
                            int cantidadRegistrosEncontrados = reader.GetInt32("Cantidad");

                            if (cantidadRegistrosEncontrados == 1)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }//cerramos la conexión
            }
        }

        public bool validarExistenciaUsuario(int CedulaUsuario, int tipoEmpleadoLogueado)
        {
            string queryValidarExistenciaUsuario = @"SELECT COUNT(*) as 'Cantidad' from empleado WHERE empleado.cedula_empleado = AES_ENCRYPT(@Cedula, @claveAES);";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryValidarExistenciaUsuario, conexion))
                {
                    command.Parameters.AddWithValue("@Cedula", CedulaUsuario);
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen la cantidad de registros con esa cedula en la BD, como la cedula es unica estes pueden ser 1 en caso que hubieran
                            // o 0 si no habia ningun registro siendo este ultimo que no esta registrado.
                            int cantidadRegistrosEncontrados = reader.GetInt32("Cantidad");

                            if (cantidadRegistrosEncontrados == 1)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }//cerramos la conexión
            }
        }

        public bool validarExistenciaUserUsuario(string usuario, int tipoEmpleadoLogueado)
        {
            string queryValidarExistenciaUsuario = @"SELECT COUNT(*) as 'Cantidad' from empleado WHERE empleado.usuario = AES_ENCRYPT(@User, @claveAES);";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryValidarExistenciaUsuario, conexion))
                {
                    command.Parameters.AddWithValue("@User", usuario);
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen la cantidad de registros con esa cedula en la BD, como la cedula es unica estes pueden ser 1 en caso que hubieran
                            // o 0 si no habia ningun registro siendo este ultimo que no esta registrado.
                            int cantidadRegistrosEncontrados = reader.GetInt32("Cantidad");

                            if (cantidadRegistrosEncontrados == 1)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }//cerramos la conexión
            }
        }

        public bool validarUsuarioActivo(int CedulaUsuario, int tipoEmpleadoLogueado)
        {
            string queryValidarExistenciaUsuarioActivo = @"SELECT COUNT(*) as 'Cantidad' from empleado WHERE empleado.cedula_empleado = AES_ENCRYPT(@Cedula, @claveAES) AND empleado.estado_empleado = 0;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryValidarExistenciaUsuarioActivo, conexion))
                {
                    command.Parameters.AddWithValue("@Cedula", CedulaUsuario);
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen la cantidad de registros con esa cedula en la BD, como la cedula es unica estes pueden ser 1 en caso que hubieran
                            // o 0 si no habia ningun registro siendo este ultimo que no esta registrado.
                            int cantidadRegistrosEncontrados = reader.GetInt32("Cantidad");

                            if (cantidadRegistrosEncontrados == 1)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }//cerramos la conexión
            }
        }

        public bool validarExistenciaVehiculo(string matricula, int tipoEmpleadoLogueado)
        {
            string queryValidarExistenciaVehiculo = @"SELECT COUNT(*) as 'Cantidad' FROM vehiculo WHERE vehiculo.matricula = AES_ENCRYPT(@Matricula, @claveAES);";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryValidarExistenciaVehiculo, conexion))
                {
                    command.Parameters.AddWithValue("@Matricula", matricula);
                    command.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen la cantidad de registros con esa cedula en la BD, como la cedula es unica estes pueden ser 1 en caso que hubieran
                            // o 0 si no habia ningun registro siendo este ultimo que no esta registrado.
                            int cantidadRegistrosEncontrados = reader.GetInt32("Cantidad");

                            if (cantidadRegistrosEncontrados == 1)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }//cerramos la conexión
            }
        }

        public bool validarVehiculoActivo(string matricula, int tipoEmpleadoLogueado)
        {
            string queryValidarExistenciaVehiculoActivo = @"SELECT COUNT(*) as 'Cantidad' from vehiculo WHERE vehiculo.matricula = AES_ENCRYPT(@Matricula, @claveAES) AND vehiculo.estado_vehiculo = 0;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryValidarExistenciaVehiculoActivo, conexion))
                {
                    command.Parameters.AddWithValue("@Matricula", matricula);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen la cantidad de registros con esa cedula en la BD, como la cedula es unica estes pueden ser 1 en caso que hubieran
                            // o 0 si no habia ningun registro siendo este ultimo que no esta registrado.
                            int cantidadRegistrosEncontrados = reader.GetInt32("Cantidad");

                            if (cantidadRegistrosEncontrados == 1)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }//cerramos la conexión
            }
        }
        public bool validarExistenciaServicio(int id, int tipoEmpleadoLogueado)
        {
            string queryValidarExistenciaServicio = @"SELECT COUNT(*) as 'Cantidad' from servicio WHERE servicio.id_servicio = @Id AND servicio.disponibilidad = 0;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryValidarExistenciaServicio, conexion))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen la cantidad de registros con esa cedula en la BD, como la cedula es unica estes pueden ser 1 en caso que hubieran
                            // o 0 si no habia ningun registro siendo este ultimo que no esta registrado.
                            int cantidadRegistrosEncontrados = reader.GetInt32("Cantidad");

                            if (cantidadRegistrosEncontrados == 1)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }//cerramos la conexión
            }
        }

        public bool validarExistenciaNeumaticoo(int id, int tipoEmpleadoLogueado)
        {
            string queryValidarExistenciaNeumatico = @"SELECT COUNT(*) as 'Cantidad' from neumatico WHERE neumatico.id_neumatico = @Id;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(queryValidarExistenciaNeumatico, conexion))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Se obtienen la cantidad de registros con esa cedula en la BD, como la cedula es unica estes pueden ser 1 en caso que hubieran
                            // o 0 si no habia ningun registro siendo este ultimo que no esta registrado.
                            int cantidadRegistrosEncontrados = reader.GetInt32("Cantidad");

                            if (cantidadRegistrosEncontrados == 1)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }//cerramos la conexión
            }
        }
    }
}