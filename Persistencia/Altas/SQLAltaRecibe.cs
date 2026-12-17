using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System;

namespace Persistencia.Altas
{
    public class SQLAltaRecibe
    {
        public int altaRecibeIngreso(Entidad.Objetos.Servicio servicio, Entidad.Objetos.Vehiculo vehiculo, DateTime fechaHoraIngreso, int tipoEmpleadoLoguado)
        {
            string querry = "INSERT INTO recibe (matricula, id_servicio, precio_servicio," +
                "cantidad_comprada, descuento, fecha_hora_ingreso) VALUES (AES_ENCRYPT(@matricula, @ClaveAES), @id_servicio, " +
                "@precio_servicio, @cantidad_comprada, @descuento, @momentoIngreso);";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLoguado))
            {
                using (MySqlCommand cmd = new MySqlCommand(querry, conexionBD))
                {
                    cmd.Parameters.AddWithValue("@matricula", vehiculo.Matricula);
                    cmd.Parameters.AddWithValue("@id_servicio", servicio.IdServicio);
                    cmd.Parameters.AddWithValue("@precio_servicio", servicio.PrecioServicio);
                    cmd.Parameters.AddWithValue("@cantidad_comprada", 1);
                    cmd.Parameters.AddWithValue("@descuento", 0);
                    cmd.Parameters.AddWithValue("@momentoIngreso", fechaHoraIngreso);
                    cmd.Parameters.AddWithValue("@ClaveAES", Properties.Settings.Default.hashAES);

                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int altaRecibeSalida(Plaza plaza, int numeroFactura, DateTime fechaHoraSalida, int tipoEmpleadoLoguado)
        {
            string querry = "UPDATE recibe SET fecha_hora_salida = @momentoSalida, num_factura = @numeroFactura  WHERE matricula = AES_ENCRYPT(@matricula, @ClaveAES) AND id_servicio = @id_servicio AND fecha_hora_ingreso = @momentoIngreso;";

            using (MySqlConnection conexionBD = HacerConexion.obtenerConexion(tipoEmpleadoLoguado))
            {
                using (MySqlCommand cmd = new MySqlCommand(querry, conexionBD))
                {
                    cmd.Parameters.AddWithValue("@matricula", plaza.Matricula);
                    cmd.Parameters.AddWithValue("@id_servicio", plaza.IdServicio);
                    cmd.Parameters.AddWithValue("@momentoIngreso", plaza.FechaHoraIngreso);
                    cmd.Parameters.AddWithValue("@momentoSalida", fechaHoraSalida);
                    cmd.Parameters.AddWithValue("@numeroFactura", numeroFactura);
                    cmd.Parameters.AddWithValue("@ClaveAES", Properties.Settings.Default.hashAES);

                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
