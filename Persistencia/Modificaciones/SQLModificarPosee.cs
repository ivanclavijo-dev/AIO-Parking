using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System;

namespace Persistencia.Modificaciones
{
    public class SQLModificarPosee
    {
        public int modificarPosee(Plaza datosPlaza, int tipoEmpleadoLogueado)
        {
            string querry = "UPDATE posee SET hora_salida = @horaSalida WHERE id_plaza = @idPlaza AND id_servicio = @idServicio " +
                "AND matricula = AES_ENCRYPT(@matricula, @ClaveAES) AND fecha_hora_ingreso = @fechaHoraIngreso;";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand con = new MySqlCommand(querry, conexionBD))
                {
                    con.Parameters.AddWithValue("@idPlaza", datosPlaza.IdPlaza);
                    con.Parameters.AddWithValue("@idServicio", datosPlaza.IdServicio);
                    con.Parameters.AddWithValue("@matricula", datosPlaza.Matricula);
                    con.Parameters.AddWithValue("@fechaHoraIngreso", datosPlaza.FechaHoraIngreso);
                    con.Parameters.AddWithValue("@horaSalida", DateTime.Now.TimeOfDay);
                    con.Parameters.AddWithValue("@ClaveAES", Properties.Settings.Default.hashAES);

                    return con.ExecuteNonQuery();
                }
            }
        }
    }
}
