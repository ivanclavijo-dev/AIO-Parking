using MySql.Data.MySqlClient;

namespace Persistencia.Altas
{
    public class SQLAltaFacturaGeneral
    {
        public int altaFacturaGeneral(int numeroFactura, int precioTotal, int tipoEmpleadoLogueado)
        {
            string query = @"INSERT INTO factura (num_factura, precio_total, estado_factura)
                    VALUES (@num_factura, @precio_total, @estado_factura);";

            using (MySqlConnection connection = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@num_factura", numeroFactura);
                    cmd.Parameters.AddWithValue("@precio_total", precioTotal);
                    cmd.Parameters.AddWithValue("@estado_factura", 0);

                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
