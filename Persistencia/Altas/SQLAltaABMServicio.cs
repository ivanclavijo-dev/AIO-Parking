using Entidad.Objetos;
using MySql.Data.MySqlClient;

namespace Persistencia.Altas
{
    public class SQLAltaABMServicio
    {
        public int bajaABMServicioNeumatico(RegistroABMServicio registro, int tipoEmpleadoLogueado)
        {
            string querry = "INSERT INTO abm_servicio (cedula_empleado, id_servicio, descripcion, tipo_abm) " +
                "VALUES (AES_ENCRYPT(@cedulaEmpleado, @claveAES), @idServicio, @descripcion, 0);";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmdCliente = new MySqlCommand(querry, conexionBD))
                {
                    cmdCliente.Parameters.AddWithValue("@cedulaEmpleado", registro.Usuario.Cedula);
                    cmdCliente.Parameters.AddWithValue("@idServicio", registro.Servicio.IdServicio);
                    cmdCliente.Parameters.AddWithValue("@descripcion", "El usuario: " + registro.Usuario.Nombre + " " + registro.Usuario.Apellido + " dio de baja al neumatico: " + registro.Servicio.IdServicio);
                    cmdCliente.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    return cmdCliente.ExecuteNonQuery();
                }

            }
        }

        public int bajaABMServicioServicio(RegistroABMServicio registro, int tipoEmpleadoLogueado)
        {
            string querry = "INSERT INTO abm_servicio (cedula_empleado, id_servicio, descripcion, tipo_abm) " +
                "VALUES (AES_ENCRYPT(@cedulaEmpleado, @claveAES), @idServicio, @descripcion, 0);";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmdCliente = new MySqlCommand(querry, conexionBD))
                {
                    cmdCliente.Parameters.AddWithValue("@cedulaEmpleado", registro.Usuario.Cedula);
                    cmdCliente.Parameters.AddWithValue("@idServicio", registro.Servicio.IdServicio);
                    cmdCliente.Parameters.AddWithValue("@descripcion", "El usuario: " + registro.Usuario.Nombre + " " + registro.Usuario.Apellido + " dio de baja al servicio: " + registro.Servicio.IdServicio);
                    cmdCliente.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    return cmdCliente.ExecuteNonQuery();
                }

            }
        }
    }
}
