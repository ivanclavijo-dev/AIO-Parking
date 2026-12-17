using Logica.Validacion;
using System;

namespace Logica.Altas
{
    public class LogicaCliente
    {
        public int validacionDatosCliente(string cedula, string nombre, string apellido, string telefono, string rutaIamgen)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Entidad.Objetos.Cliente cliente = new Entidad.Objetos.Cliente(telefono, Convert.ToInt32(cedula), nombre, apellido, rutaIamgen);
            Persistencia.Altas.SQLAltaCliente persistenciaSQLCliente = new Persistencia.Altas.SQLAltaCliente();
            ValidacionesGenerales validacionesGenerales = new ValidacionesGenerales();


            if (validacionesGenerales.validarConexionBD())
            {

                if (validacionesGenerales.validarExistenciaPersona(cedula))
                {
                    if (validacionesGenerales.validarExistenciaCliente(cedula))
                    {
                        if (validacionesGenerales.validarClienteActivo(cedula))
                        {
                            //Aquí es el caso que la BD tiene el registro como persona y cliente activo por lo cual no hay que hacer nada
                            //pues como tal esta persona ya esta dada de alta en el sistema



                            //FALTA AGREGAR
                            return 3;
                        }
                        else
                        {
                            //Aquí se coloca la logica para volver a activar a la persona
                            return 1;
                        }
                    }
                    else
                    {
                        if (persistenciaSQLCliente.bdAltaCliente(cliente, empleadoLogueado.TipoEmpleado) == 1)
                        {
                            //Se creo correctamente el cliente
                            return 1;
                        }
                        else
                        {
                            //No se creo correctamente el cliente
                            return 0;
                        }
                    }
                }
                else
                {
                    if (persistenciaSQLCliente.bdAltaPersona(cliente, empleadoLogueado.TipoEmpleado) == 1)
                    {
                        if (persistenciaSQLCliente.bdAltaCliente(cliente, empleadoLogueado.TipoEmpleado) == 1)
                        {
                            //Se creo correctamente el cliente
                            return 1;
                        }
                        else
                        {
                            //No se creo correctamente el cliente
                            return 0;
                        }
                    }
                    else
                    {
                        return 0;
                    }
                }
            }
            else
            {
                return 2;
            }

        }
    }
}
