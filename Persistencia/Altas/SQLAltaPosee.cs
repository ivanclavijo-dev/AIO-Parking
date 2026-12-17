using MySql.Data.MySqlClient;
using System;

namespace Persistencia.Altas
{
    public class SQLAltaPosee
    {
        public int altaPosee(int idPlaza, string matricula, int idServicio, DateTime fechaIngreso, int tipoEmpleadoLogueado)
        {
            Modificaciones.SQLModificarPlaza instanciaModificar = new Modificaciones.SQLModificarPlaza();
            instanciaModificar.modificarPlaza(idPlaza, 0, tipoEmpleadoLogueado);

            string querry = "INSERT INTO posee (id_plaza, id_servicio, matricula, fecha_hora_ingreso, hora_ingreso) " +
                "VALUES (@idPlaza, @servicio, AES_ENCRYPT(@Matricula, @ClaveAES), @fechaHoraIngreso, @horaIngreso);";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmd = new MySqlCommand(querry, conexionBD))
                {
                    cmd.Parameters.AddWithValue("@idPlaza", idPlaza);
                    cmd.Parameters.AddWithValue("@servicio", idServicio);
                    cmd.Parameters.AddWithValue("@matricula", matricula);
                    cmd.Parameters.AddWithValue("@fechaHoraIngreso", fechaIngreso);
                    cmd.Parameters.AddWithValue("@horaIngreso", fechaIngreso.TimeOfDay);
                    cmd.Parameters.AddWithValue("@ClaveAES", Properties.Settings.Default.hashAES);

                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
