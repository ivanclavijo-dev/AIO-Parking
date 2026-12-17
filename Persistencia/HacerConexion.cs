using MySql.Data.MySqlClient;
using System;

namespace Persistencia
{
    public class HacerConexion
    {
        public static MySqlConnection obtenerConexion(int tipoDeConexion)
        {
            bool modoDesarrollo = true;
            string cadenaConexion;

            if (tipoDeConexion == 0)
            {
                cadenaConexion = Properties.Settings.Default.conexionGerente;
            }
            else if (tipoDeConexion == 1)
            {
                cadenaConexion = Properties.Settings.Default.conexionJefe;
            }
            else if (tipoDeConexion == 2)
            {
                cadenaConexion = Properties.Settings.Default.conexionEjecutivo;
            }
            else if (tipoDeConexion == 3)
            {
                cadenaConexion = Properties.Settings.Default.conexionCajero;
            }
            else
            {
                cadenaConexion = Properties.Settings.Default.conexionLogin;
            }

            if (modoDesarrollo)
            {
                cadenaConexion = Properties.Settings.Default.conexionDesarrolador;
            }

            try
            {
                MySqlConnection conexion = new MySqlConnection(cadenaConexion);
                conexion.Open();
                return conexion;
            }
            catch (Exception error)
            {
                Console.WriteLine("Detalle de error: " + error.ToString());
                return null;
            }
        }
    }
}