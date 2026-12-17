using Entidad.Objetos;
using MySql.Data.MySqlClient;
using Persistencia.Modificaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia.Listar
{
    public class SQLListarFacturas
    {
        public List<Factura> listarFacturas(int tipoEmpleadoLogueado, int numeroPagina)
        {
            string query = "SELECT factura.num_factura, factura.estado_factura, factura.metodo_de_pago, factura.precio_total, " +
                "recibe.fecha_hora_ingreso, CAST(AES_DECRYPT(recibe.matricula, @ClaveAES) AS CHAR) AS matricula, recibe.id_servicio, " +
                "recibe.cantidad_comprada, recibe.precio_servicio, CAST(AES_DECRYPT(persona.nombre, @ClaveAES) AS CHAR CHARACTER SET utf8mb4) " +
                "AS nombre, CAST(AES_DECRYPT(persona.apellido, @ClaveAES) AS CHAR CHARACTER SET utf8mb4) AS apellido, servicio.tipo_servicio " +
                "FROM factura " +
                "JOIN recibe ON recibe.num_factura = factura.num_factura " +
                "JOIN vehiculo ON recibe.matricula = vehiculo.matricula " +
                "JOIN cliente ON vehiculo.cedula_cliente = cliente.cedula_cliente " +
                "JOIN persona ON cliente.cedula_cliente = persona.cedula " +
                "JOIN servicio ON recibe.id_servicio = servicio.id_servicio " +
                "ORDER BY recibe.fecha_hora_ingreso DESC LIMIT 10 OFFSET @cantidadSaltada;";

            List<Factura> listaFacturas = new List<Factura>();

            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(query, conexion))
                {
                    // Asignación de parámetros
                    command.Parameters.AddWithValue("@ClaveAES", Properties.Settings.Default.hashAES);
                    command.Parameters.AddWithValue("@cantidadSaltada", numeroPagina * 5);
                    int i = 0;
                    // Ejecutar el comando y leer los resultados
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (listaFacturas.Count == 5)
                            {
                                break;
                            }
                            i++;
                            int numFactura = !reader.IsDBNull(0) ? reader.GetInt32(0) : 0;
                            int estadoFactura = !reader.IsDBNull(1) ? reader.GetInt32(1) : 0;
                            int metodoDePago = !reader.IsDBNull(2) ? reader.GetInt32(2) : 0;
                            int precioTotal = !reader.IsDBNull(3) ? reader.GetInt32(3) : 0;
                            DateTime horaIngreso = !reader.IsDBNull(4) ? reader.GetDateTime(4) : DateTime.MinValue;
                            string matricula = !reader.IsDBNull(5) ? reader.GetString(5) : string.Empty;
                            int idServicio = !reader.IsDBNull(6) ? reader.GetInt32(6) : 0;
                            int cantidadComprada = !reader.IsDBNull(7) ? reader.GetInt32(7) : 0;
                            int precioServicio = !reader.IsDBNull(8) ? reader.GetInt32(8) : 0;
                            string nombre = !reader.IsDBNull(9) ? reader.GetString(9) : string.Empty;
                            string apellido = !reader.IsDBNull(10) ? reader.GetString(10) : string.Empty;
                            int tipoServicio = !reader.IsDBNull(11) ? reader.GetInt32(11) : 0;


                            // Buscar si la factura ya está en la lista
                            Factura facturaExistente = listaFacturas.FirstOrDefault(f => f.NumFactura == numFactura);

                            if (facturaExistente != null)
                            {
                                // Si ya existe, agregar un nuevo elemento a su lista de elementos
                                facturaExistente.ElementosFactura.Add(
                                    new ElementoFactura(idServicio, cantidadComprada, precioServicio, tipoServicio)
                                );
                            }
                            else
                            {
                                // Si no existe, crear una nueva factura y agregarla a la lista
                                Factura nuevaFactura = new Factura(
                                    i,
                                    numFactura,
                                    estadoFactura,
                                    metodoDePago,
                                    precioTotal,
                                    horaIngreso,
                                    matricula,
                                    nombre,
                                    apellido,
                                    new List<ElementoFactura> { new ElementoFactura(idServicio, cantidadComprada, precioServicio, tipoServicio) }
                                );

                                listaFacturas.Add(nuevaFactura);
                            }
                        }
                    }
                }
            }

            return listaFacturas;
        }

        public int obtenerCantidadDeFacturas(int tipoEmpleadoLogueado)
        {
            string query = "SELECT COUNT(*) FROM factura;";
            int cantidadFacturas = 0;
            using (MySqlConnection conexion = HacerConexion.obtenerConexion(tipoEmpleadoLogueado))
            {
                using (MySqlCommand command = new MySqlCommand(query, conexion))
                {
                    // Ejecutar el comando y leer los resultados
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            cantidadFacturas = reader.GetInt32(0);
                        }
                    }
                }
            }
            return cantidadFacturas;
        }
    }
}
