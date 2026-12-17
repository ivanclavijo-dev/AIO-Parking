using Entidad.Objetos;
using MySql.Data.MySqlClient;

namespace Persistencia.Altas
{
    public class SQLAltaABMCliente
    {
        public int altaABMCliente(RegistroABMClientes registro, int tipoEmpleadoLogueado)
        {
            string querry = "INSERT INTO abm_cliente (cedula_empleado, cedula_cliente, descripcion, tipo_abm) " +
                "VALUES (AES_ENCRYPT(@cedulaEmpleado, @claveAES), AES_ENCRYPT(@cedulaCliente, @claveAES), @descripcion, 0);";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmdCliente = new MySqlCommand(querry, conexionBD))
                {
                    cmdCliente.Parameters.AddWithValue("@cedulaEmpleado", registro.Usuario.Cedula);
                    cmdCliente.Parameters.AddWithValue("@cedulaCliente", registro.Cliente.Cedula);
                    cmdCliente.Parameters.AddWithValue("@descripcion", "El empleado: " + registro.Usuario.Nombre + " " + registro.Usuario.Apellido +
                        " dio de alta al cliente: " + registro.Cliente.Nombre + " " + registro.Cliente.Apellido);
                    cmdCliente.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    return cmdCliente.ExecuteNonQuery();
                }
            }
        }

        public int bajaABMCliente(RegistroABMClientes registro, int tipoEmpleadoLogueado)
        {
            string querry = "INSERT INTO abm_cliente (cedula_empleado, cedula_cliente, descripcion, tipo_abm) " +
                "VALUES (AES_ENCRYPT(@cedulaEmpleado, @claveAES), AES_ENCRYPT(@cedulaCliente, @claveAES), @descripcion, 1);";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmdCliente = new MySqlCommand(querry, conexionBD))
                {
                    cmdCliente.Parameters.AddWithValue("@cedulaEmpleado", registro.Usuario.Cedula);
                    cmdCliente.Parameters.AddWithValue("@cedulaCliente", registro.Cliente.Cedula);
                    cmdCliente.Parameters.AddWithValue("@descripcion", "El empleado: " + registro.Usuario.Nombre + " " + registro.Usuario.Apellido +
                        " dio de baja al cliente: " + registro.Cliente.Nombre + " " + registro.Cliente.Apellido);
                    cmdCliente.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    return cmdCliente.ExecuteNonQuery();
                }
            }
        }

        public int modificacionABMCliente(RegistroABMClientes registro, int tipoEmpleadoLogueado)
        {
            string querry = "INSERT INTO abm_cliente (cedula_empleado, cedula_cliente, descripcion, tipo_abm) " +
                "VALUES (AES_ENCRYPT(@cedulaEmpleado, @claveAES), AES_ENCRYPT(@cedulaCliente, @claveAES), @descripcion, 2);";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmdCliente = new MySqlCommand(querry, conexionBD))
                {
                    cmdCliente.Parameters.AddWithValue("@cedulaEmpleado", registro.Usuario.Cedula);
                    cmdCliente.Parameters.AddWithValue("@cedulaCliente", registro.Cliente.Cedula);
                    cmdCliente.Parameters.AddWithValue("@descripcion", "El empleado: " + registro.Usuario.Nombre + " " + registro.Usuario.Apellido +
                        " modificó al cliente: " + registro.Cliente.Nombre + " " + registro.Cliente.Apellido);
                    cmdCliente.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    return cmdCliente.ExecuteNonQuery();
                }
            }
        }

    }
}
