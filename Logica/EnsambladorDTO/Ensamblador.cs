using DTO.ObjetosDTO;
using Entidad.Objetos;
using System.Collections.Generic;

namespace Logica.EnsambladorDTO
{
    public class Ensamblador
    {
        public UsuarioDTO convertirUsuarioAUsuarioDTO(Entidad.Objetos.Usuario usuario)
        {
            UsuarioDTO usuarioDTO = new UsuarioDTO(usuario.Cedula, usuario.Nombre, usuario.Apellido, usuario.User, usuario.TipoEmpleado, usuario.RutaImagen);
            return usuarioDTO;
        }

        public Usuario convertirUsuarioDTOAUsuario(UsuarioDTO usuarioDTO)
        {
            Usuario usuario = new Usuario(usuarioDTO.Cedula, usuarioDTO.Nombre, usuarioDTO.Apellido, usuarioDTO.Usuario, usuarioDTO.TipoEmpleado, usuarioDTO.RutaImagen);
            return usuario;
        }

        public ClienteDTOCompleto convertirClienteAClienteDTO(Entidad.Objetos.Cliente cliente)
        {
            ClienteDTOCompleto clienteDTO = new ClienteDTOCompleto(cliente.Cedula, cliente.Nombre, cliente.Apellido, cliente.RutaImagen);
            return clienteDTO;
        }

        public ClienteDTOCompleto convertirClienteAClienteDTOCompleto(Entidad.Objetos.Cliente cliente)
        {
            ClienteDTOCompleto clienteDTO = new ClienteDTOCompleto(cliente.Telefono, cliente.Cedula, cliente.Nombre, cliente.Apellido, cliente.RutaImagen);
            return clienteDTO;
        }

        public ServicioDTO convertirServicioAServicioDTONeumatico(Entidad.Objetos.Servicio servicio)
        {
            ServicioDTO servicioDTO = new ServicioDTO(servicio.IdServicio, servicio.PrecioServicio, servicio.Disponibilidad);
            return servicioDTO;
        }
        public ServicioDTO convertirServicioAServicioDTO(Entidad.Objetos.Servicio servicio)
        {
            ServicioDTO servicioDTO = new ServicioDTO(servicio.IdServicio, servicio.Nombre, servicio.TipoServicio, servicio.TipoVehiculo, servicio.PrecioServicio, servicio.Disponibilidad, servicio.TiempoEstimado);
            return servicioDTO;
        }

        public Servicio convertirServicioDTOAServicio(ServicioDTO servicioDTO)
        {
            Servicio servicio = new Servicio(servicioDTO.IdServicio);
            return servicio;
        }

        public VehiculoDTO convertirVehiculoAVehiculoDTO(Entidad.Objetos.Vehiculo vehiculo)
        {
            VehiculoDTO vehiculoDTO = new VehiculoDTO(vehiculo.Matricula, vehiculo.Marca, vehiculo.Modelo, vehiculo.TipoVehiculo, vehiculo.TipoCliente, convertirClienteAClienteDTO(vehiculo.Cliente));
            return vehiculoDTO;
        }
        public NeumaticoDTO convertirNeumaticoANeumaticoDTO(Entidad.Objetos.Neumatico neumatico)
        {
            NeumaticoDTO neumaticoDTO = new NeumaticoDTO(neumatico.IdNeumatico, neumatico.Rodado, neumatico.Perfil, neumatico.Ancho, neumatico.Stock, neumatico.Marca, neumatico.RutaImagen, convertirServicioAServicioDTONeumatico(neumatico.Servicio));
            return neumaticoDTO;
        }
        public Neumatico convertirNeumaticoDTOANeumatico(NeumaticoDTO neumaticoDTO)
        {
            Neumatico neumatico = new Neumatico(neumaticoDTO.IdNeumatico, neumaticoDTO.Rodado, neumaticoDTO.Perfil, neumaticoDTO.Ancho, neumaticoDTO.Stock, neumaticoDTO.Marca, neumaticoDTO.RutaImagen, convertirServicioDTOAServicio(neumaticoDTO.Servicio));
            return neumatico;
        }

        public RegistroABMClienteDTO convertirRegistroABMClienteARegistroABMClienteDTO(Entidad.Objetos.RegistroABMClientes registro)
        {
            RegistroABMClienteDTO registroDTO = new RegistroABMClienteDTO(registro.FechaHoraAccion, null, convertirUsuarioAUsuarioDTO(registro.Usuario), registro.Descripcion, registro.TipoABM);
            return registroDTO;
        }

        public RegistroABMVehiculoDTO convertirRegistroABMVehiculoARegistroABMVehiculoDTO(Entidad.Objetos.RegistroABMVehiculo registro)
        {
            RegistroABMVehiculoDTO registroDTO = new RegistroABMVehiculoDTO(registro.FechaHoraAccion, convertirVehiculoAVehiculoDTO(registro.Vehiculo), convertirUsuarioAUsuarioDTO(registro.Usuario), registro.Descripcion, registro.TipoABM);
            return registroDTO;
        }

        public RegistroABMServicioDTO convertirRegistroABMServicioARegistroABMServicioDTO(Entidad.Objetos.RegistroABMServicio registro)
        {
            RegistroABMServicioDTO registroDTO = new RegistroABMServicioDTO(registro.FechaHoraAccion, convertirServicioAServicioDTO(registro.Servicio), convertirUsuarioAUsuarioDTO(registro.Usuario), registro.Descripcion, registro.TipoABM);
            return registroDTO;
        }

        public PlazaDTO convertirPlazaAPlazaDTO(Entidad.Objetos.Plaza plaza)
        {
            PlazaDTO plazaDTO = new PlazaDTO(plaza.IdPlaza, plaza.IdServicio, plaza.Matricula, plaza.EstadoPlaza, plaza.FechaHoraIngreso, plaza.PrecioServicio, plaza.Descuento);
            return plazaDTO;
        }

        public Plaza convertirPlazaDTOAPlaza(PlazaDTO plazaDTO)
        {
            Plaza plaza = new Plaza(plazaDTO.IdPlaza, plazaDTO.IdServicio, plazaDTO.Matricula, plazaDTO.EstadoPlaza, plazaDTO.FechaHoraIngreso, plazaDTO.PrecioServicio, plazaDTO.Descuento);
            return plaza;
        }

        public List<ElementoFacturaDTO> convertirListElementoFacturaAListElementoFacturaDTO(List<ElementoFactura> listaElementoFactura)
        {
            List<ElementoFacturaDTO> listaElementoFacturaDTO = new List<ElementoFacturaDTO>();
            foreach (ElementoFactura elementoFactura in listaElementoFactura)
            {
                ElementoFacturaDTO elementoFacturaDTO = new ElementoFacturaDTO(elementoFactura.IdServicio, elementoFactura.CantidadComprada, elementoFactura.PrecioServicio, elementoFactura.TipoServicio);
                listaElementoFacturaDTO.Add(elementoFacturaDTO);
            }
            return listaElementoFacturaDTO;
        }

        public FacturaDTO convertirFacturaAFacturaDTO(Factura factura)
        {
            FacturaDTO facturaDTO = new FacturaDTO(factura.Id, factura.NumFactura, factura.EstadoFactura, factura.MetodoDePago, factura.PrecioTotal, factura.FechaHoraIngreso, factura.Matricula, factura.Nombre, factura.Apellido, convertirListElementoFacturaAListElementoFacturaDTO(factura.ElementosFactura));
            return facturaDTO;
        }
    }
}
