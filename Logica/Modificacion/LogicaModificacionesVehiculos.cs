using DTO.ObjetosDTO;
using System;

namespace Logica.Modificacion
{
    public class LogicaModificacionesVehiculos
    {
        public int modificarVehiculo(string marca, string modelo, string tipoVehiculo, string tipoCliente, string matricula)
        {
            //Se crea un objeto de la clase CacheLogin para obtener el tipo de empleado logueado
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            UsuarioDTO usuarioLogueado = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            //Se crea un objeto de la calase Validaciones para obtener todas las validaciones posibles
            Validacion.ValidacionesGenerales validaciones = new Validacion.ValidacionesGenerales();

            //Valido que la conexion a la base de datos sea correcta
            if (validaciones.validarConexionBD())
            {
                //Valido que exista la persona a modificar

                //Valido que exista el cliente a modificar
                if (validaciones.validarExistenciaVehiculo(matricula))
                {
                    //Se crea una isntancioa de la clase de modificaciones para clientes de la capa de persistencia
                    Persistencia.Modificaciones.Vehiculo instanciaModificar = new Persistencia.Modificaciones.Vehiculo();
                    Entidad.Objetos.Vehiculo vehiculoModificado = new Entidad.Objetos.Vehiculo(matricula, marca, modelo, Convert.ToInt32(tipoVehiculo), Convert.ToInt32(tipoCliente));

                    //Se modifica el cliente
                    return instanciaModificar.modificacionVehiculo(vehiculoModificado, usuarioLogueado.TipoEmpleado);
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 2;
            }

        }


    }
}

