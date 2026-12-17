using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia.Modificaciones
{
    public class SQLModificacionFactura
    {
        public int pagarFactura(int tipoEmpleadoLogueado, int idFactura, int metodoPago)
        {
            string querry = "UPDATE factura SET estado_factura = 1, metodo_de_pago = @metodoPago WHERE num_factura = @numFactura;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand comando = new MySqlCommand(querry, conexion))
                {
                    comando.Parameters.AddWithValue("@metodoPago", metodoPago);
                    comando.Parameters.AddWithValue("@numFactura", idFactura);
                    return comando.ExecuteNonQuery();
                }
            }
        }

        public int cancelarFactura(int tipoEmpleadoLogueado, int idFactura)
        {
            string querry = "UPDATE factura SET estado_factura = 2 WHERE num_factura = @numFactura;";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand comando = new MySqlCommand(querry, conexion))
                {
                    comando.Parameters.AddWithValue("@numFactura", idFactura);
                    return comando.ExecuteNonQuery();
                }
            }
        }
    }
}
