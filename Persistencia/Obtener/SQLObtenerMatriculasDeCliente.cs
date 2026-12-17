using Entidad.Objetos;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Persistencia.Obtener
{
    public class SQLObtenerMatriculasDeCliente
    {
        public List<Vehiculo> obtenerListaMatriculas(int cedula)
        {
            List<Vehiculo> listaMatriculas = new List<Vehiculo>();

            string consulta = "SELECT CAST(AES_DECRYPT(vehiculo.matricula, @claveAES) AS CHAR CHARACTER SET utf8mb4) AS matricula," +
                "CAST(AES_DECRYPT(vehiculo.cedula_cliente, @claveAES) AS INT) AS cedula_duenio FROM vehiculo WHERE cedula_cliente = AES_ENCRYPT(@cedula , @claveAES);";

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(1))
            {
                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@cedula", cedula);
                    cmd.Parameters.AddWithValue("@claveAES", Properties.Settings.Default.hashAES);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string matricula = reader.GetString("matricula");
                            int cedulaDuenio = reader.GetInt32("cedula_duenio");
                            Cliente cliente = new Cliente(cedulaDuenio);
                            Vehiculo vehiculo = new Vehiculo(matricula, cliente);
                            listaMatriculas.Add(vehiculo);
                        }
                    }
                    return listaMatriculas;
                }
            }
        }
    }
}
