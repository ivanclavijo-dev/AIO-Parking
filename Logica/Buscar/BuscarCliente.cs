using DTO.ObjetosDTO;
using System;
using System.Collections.Generic;

namespace Logica.Buscar
{
    public class BuscarCLiente
    {
        public List<ClienteDTOCompleto> buscarClientes(string datoABuscar, int numeroPagina)
        {
            if (datoABuscar != null)
            {
                Validacion.ValidacionesGenerales validaciones = new Validacion.ValidacionesGenerales();
                Cache.CacheLogin cacheLogin = Cache.CacheLogin.ObtenerInstancia();
                int tipoEmpleadoLogueado = cacheLogin.ObtenerEmpleadoLogueadoDTO().TipoEmpleado;

                if (validaciones.validarLetras(datoABuscar))
                {
                    Persistencia.Buscar.SQLBuscarClientes buscarClientes = new Persistencia.Buscar.SQLBuscarClientes();
                    List<Entidad.Objetos.Cliente> listaClientes = buscarClientes.buscarClientesNombre(tipoEmpleadoLogueado, datoABuscar, numeroPagina);
                    List<ClienteDTOCompleto> listaClientesDTO = new List<ClienteDTOCompleto>();
                    EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();
                    foreach (Entidad.Objetos.Cliente cliente in listaClientes)
                    {
                        listaClientesDTO.Add(ensamblador.convertirClienteAClienteDTO(cliente));
                    }
                    return listaClientesDTO;
                }
                else if (validaciones.validarSeaNombreApellido(datoABuscar))
                {
                    string nombre = datoABuscar.Split(' ')[0];
                    string apellido = datoABuscar.Split(' ')[1];
                    Persistencia.Buscar.SQLBuscarClientes buscarClientes = new Persistencia.Buscar.SQLBuscarClientes();
                    List<Entidad.Objetos.Cliente> listaClientes = buscarClientes.buscarClientesNombreApellido(tipoEmpleadoLogueado, nombre, apellido, numeroPagina);
                    List<ClienteDTOCompleto> listaClientesDTO = new List<ClienteDTOCompleto>();
                    EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();
                    foreach (Entidad.Objetos.Cliente cliente in listaClientes)
                    {
                        listaClientesDTO.Add(ensamblador.convertirClienteAClienteDTO(cliente));
                    }
                    return listaClientesDTO;
                }
                else
                {
                    Persistencia.Buscar.SQLBuscarClientes buscarClientes = new Persistencia.Buscar.SQLBuscarClientes();
                    List<Entidad.Objetos.Cliente> listaClientes = buscarClientes.buscarClientesCedula(tipoEmpleadoLogueado, Convert.ToInt32(datoABuscar), numeroPagina);
                    List<ClienteDTOCompleto> listaClientesDTO = new List<ClienteDTOCompleto>();
                    EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();
                    foreach (Entidad.Objetos.Cliente cliente in listaClientes)
                    {
                        listaClientesDTO.Add(ensamblador.convertirClienteAClienteDTO(cliente));
                    }
                    return listaClientesDTO;
                }
            }
            else
            {
                return null;
            }
        }
    }
}
