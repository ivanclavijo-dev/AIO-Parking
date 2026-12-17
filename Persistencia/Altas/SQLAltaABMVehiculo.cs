using Entidad.Objetos;
using MySql.Data.MySqlClient;

namespace Persistencia.Altas
{
    public class SQLAltaABMVehiculo
    {
        public int altaABMVehiculo(RegistroABMVehiculo registro, int tipoEmpleadoLogueado)
        {
            string querry = "INSERT INTO abm_vehiculo (cedula_empleado, matricula, descripcion, tipo_abm) " +
                "VALUES (AES_ENCRYPT(@cedulaEmpleado, @claveAES), AES_ENCRYPT(@matricula, @claveAES), @descripcion, 0);";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmdCliente = new MySqlCommand(querry, conexionBD))
                {
                    cmdCliente.Parameters.AddWithValue("@cedulaEmpleado", registro.Usuario.Cedula);
                    cmdCliente.Parameters.AddWithValue("@matricula", registro.Vehiculo.Matricula);
                    cmdCliente.Parameters.AddWithValue("@descripcion", "El usuario: " + registro.Usuario.Nombre + " " + registro.Usuario.Apellido + " dio de alta al vehiculo: " + registro.Vehiculo.Matricula);
                    cmdCliente.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    return cmdCliente.ExecuteNonQuery();
                }

            }
        }

        public int bajaABMVehiculo(RegistroABMVehiculo registro, int tipoEmpleadoLogueado)
        {
            string querry = "INSERT INTO abm_vehiculo (cedula_empleado, matricula, descripcion, tipo_abm) " +
                "VALUES (AES_ENCRYPT(@cedulaEmpleado, @claveAES), AES_ENCRYPT(@matricula, @claveAES), @descripcion, 1);";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmdCliente = new MySqlCommand(querry, conexionBD))
                {
                    cmdCliente.Parameters.AddWithValue("@cedulaEmpleado", registro.Usuario.Cedula);
                    cmdCliente.Parameters.AddWithValue("@matricula", registro.Vehiculo.Matricula);
                    cmdCliente.Parameters.AddWithValue("@descripcion", "El usuario: " + registro.Usuario.Nombre + " " + registro.Usuario.Apellido + " dio de baja al vehiculo: " + registro.Vehiculo.Matricula);
                    cmdCliente.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    return cmdCliente.ExecuteNonQuery();
                }

            }
        }

        public int bajaABMVehiculoPorUsuario(RegistroABMVehiculo registro, int tipoEmpleadoLogueado)
        {
            string querry = "INSERT INTO abm_vehiculo (cedula_empleado, matricula, descripcion, tipo_abm) " +
                "VALUES (AES_ENCRYPT(@cedulaEmpleado, @claveAES), AES_ENCRYPT(@matricula, @claveAES), @descripcion, 1);";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmdCliente = new MySqlCommand(querry, conexionBD))
                {
                    cmdCliente.Parameters.AddWithValue("@cedulaEmpleado", registro.Usuario.Cedula);
                    cmdCliente.Parameters.AddWithValue("@matricula", registro.Vehiculo.Matricula);
                    cmdCliente.Parameters.AddWithValue("@descripcion", "El usuario: " + registro.Usuario.Nombre + " " + registro.Usuario.Apellido + " dio de baja al vehiculo: " + registro.Vehiculo.Matricula
                        + " por dar de baja al cliente " + registro.Vehiculo.Cliente.Cedula);
                    cmdCliente.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    return cmdCliente.ExecuteNonQuery();
                }

            }
        }

        public int modificacionABMVehiculo(RegistroABMVehiculo registro, int tipoEmpleadoLogueado)
        {
            string querry = "INSERT INTO abm_vehiculo (cedula_empleado, matricula, descripcion, tipo_abm) " +
                "VALUES (AES_ENCRYPT(@cedulaEmpleado, @claveAES), AES_ENCRYPT(@matricula, @claveAES), @descripcion, 2);";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmdCliente = new MySqlCommand(querry, conexionBD))
                {
                    cmdCliente.Parameters.AddWithValue("@cedulaEmpleado", registro.Usuario.Cedula);
                    cmdCliente.Parameters.AddWithValue("@matricula", registro.Vehiculo.Matricula);
                    cmdCliente.Parameters.AddWithValue("@descripcion", "El usuario: " + registro.Usuario.Nombre + " " + registro.Usuario.Apellido + " modifico al vehiculo: " + registro.Vehiculo.Matricula);
                    cmdCliente.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    return cmdCliente.ExecuteNonQuery();
                }

            }
        }
    }
}
