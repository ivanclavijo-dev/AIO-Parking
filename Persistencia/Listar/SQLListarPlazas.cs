using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Persistencia.Listar
{
    public class SQLListarPlazas
    {
        public List<Plaza> listarPlazas(int numMinimo, int numMaximo, int tipoEmpleadoLogueado)
        {
            List<Plaza> listaPlazas = new List<Plaza>();
            string querry = "SELECT CAST(AES_DECRYPT(recibe.matricula, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS matricula, " +
                "recibe.id_servicio, recibe.fecha_hora_ingreso, recibe.precio_servicio, recibe.descuento, posee.id_plaza, " +
                "plaza.estado_actual " +
                "FROM recibe JOIN posee ON recibe.matricula = posee.matricula AND recibe.id_servicio = posee.id_servicio AND " +
                "recibe.fecha_hora_ingreso = posee.fecha_hora_ingreso JOIN plaza ON posee.id_plaza = plaza.id_plaza " +
                "WHERE recibe.fecha_hora_salida IS NULL AND plaza.id_plaza BETWEEN @minimo AND @maximo;";

            using (MySqlConnection con = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmd = new MySqlCommand(querry, con))
                {
                    cmd.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);
                    cmd.Parameters.AddWithValue("@minimo", numMinimo);
                    cmd.Parameters.AddWithValue("@maximo", numMaximo);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string matricula = reader.GetString("matricula");
                            int idServicio = reader.GetInt32("id_servicio");
                            DateTime fechaHoraIngreso = reader.GetDateTime("fecha_hora_ingreso");
                            int precioServicio = reader.GetInt32("precio_servicio");
                            int descuento = reader.GetInt32("descuento");
                            int idPlaza = reader.GetInt32("id_plaza");
                            int estadoActual = reader.GetInt32("estado_actual");
                            Plaza plaza = new Plaza(idPlaza, idServicio, matricula, estadoActual, fechaHoraIngreso, precioServicio, descuento);
                            listaPlazas.Add(plaza);
                        }
                        return listaPlazas;
                    }
                }
            }
        }
    }
}
