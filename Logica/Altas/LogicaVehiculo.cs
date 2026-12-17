using Entidad.Objetos;
using Logica.Validacion;
using System;
using System.Collections.Generic;

namespace Logica.Altas
{
    public class LogicaVehiculo
    {
        public int altaVehiculoEventual(string matricula, string marca, string modelo, int tipoVehiculo, int tipoCliente, string cedula)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Altas.SQLAltaVehiculo persistenciaSQLVehiculo = new Persistencia.Altas.SQLAltaVehiculo();
            ValidacionesGenerales validacionesGenerales = new ValidacionesGenerales();
            if (validacionesGenerales.validarConexionBD())
            {
                if (validacionesGenerales.validarClienteActivo(cedula))
                {
                    Entidad.Objetos.Cliente cliente = new Entidad.Objetos.Cliente(Convert.ToInt32(cedula));
                    Entidad.Objetos.Vehiculo vehiculo = new Entidad.Objetos.Vehiculo(matricula, marca, modelo, tipoVehiculo, tipoCliente, cliente);

                    if (!validacionesGenerales.validarExistenciaVehiculo(matricula))
                    {
                        if (persistenciaSQLVehiculo.bdAltaVehiculoEventual(vehiculo, empleadoLogueado.TipoEmpleado) == 1)
                        {
                            //Se creo correctamente el cliente
                            Persistencia.Altas.SQLAltaABMVehiculo persistenciaSQLABM = new Persistencia.Altas.SQLAltaABMVehiculo();

                            EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();
                            RegistroABMVehiculo registro = new RegistroABMVehiculo(vehiculo, ensamblador.convertirUsuarioDTOAUsuario(empleadoLogueado));

                            if (persistenciaSQLABM.altaABMVehiculo(registro, empleadoLogueado.TipoEmpleado) == 1)
                            {
                                return 1;
                            }
                            else
                            {
                                return 0;
                            }
                        }
                        else
                        {
                            //No se creo correctamente el cliente
                            return 0;
                        }
                    }
                    else
                    {
                        //No existe el vehiculo
                        return 0;
                    }
                }
                else
                {
                    //El cliente no existe o no esta activo
                    return 0;
                }
            }
            else
            {
                return 2;
            }
        }

        public int altaVehiculoOtros(string matricula, string marca, string modelo,
            int tipoVehiculo, int tipoCliente, string cedula, TimeSpan entradaEstimada, TimeSpan salidaEstimada, List<int> listaDias, int plaza)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Altas.SQLAltaVehiculo persistenciaSQLVehiculo = new Persistencia.Altas.SQLAltaVehiculo();
            ValidacionesGenerales validacionesGenerales = new ValidacionesGenerales();
            if (validacionesGenerales.validarConexionBD())
            {
                if (validacionesGenerales.validarClienteActivo(cedula))
                {
                    Entidad.Objetos.Cliente cliente = new Entidad.Objetos.Cliente(Convert.ToInt32(cedula));
                    Entidad.Objetos.Vehiculo vehiculo = new Entidad.Objetos.Vehiculo(matricula, marca, modelo, tipoVehiculo, tipoCliente, 0, entradaEstimada, salidaEstimada, listaDias, plaza, cliente);

                    if (!validacionesGenerales.validarExistenciaVehiculo(matricula))
                    {
                        if (persistenciaSQLVehiculo.bdAltaVehiculoOtros(vehiculo, empleadoLogueado.TipoEmpleado) == 1)
                        {
                            Persistencia.Altas.SQLAltaABMVehiculo persistenciaSQLABM = new Persistencia.Altas.SQLAltaABMVehiculo();

                            EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();
                            RegistroABMVehiculo registro = new RegistroABMVehiculo(vehiculo, ensamblador.convertirUsuarioDTOAUsuario(empleadoLogueado));

                            if (persistenciaSQLABM.altaABMVehiculo(registro, empleadoLogueado.TipoEmpleado) == 1)
                            {
                                return 1;
                            }
                            else
                            {
                                return 0;
                            }
                        }
                        else
                        {
                            //No se creo correctamente el cliente
                            return 0;
                        }
                    }
                    else
                    {
                        //Existe el vehiculo
                        return 0;
                    }
                }
                else
                {
                    //El cliente no existe o no esta activo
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