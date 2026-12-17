using System;

namespace DTO.ObjetosDTO
{
    public class RegistroABMClienteDTO
    {
        private DateTime fechaHoraAccion;
        private ClienteDTOCompleto cliente;
        private UsuarioDTO usuario;
        private string descripcion;
        private int tipoABM;

        public RegistroABMClienteDTO(DateTime fechaHoraAccion, ClienteDTOCompleto cliente, UsuarioDTO usuario, string descripcion, int tipoABM)
        {
            this.fechaHoraAccion = fechaHoraAccion;
            this.cliente = cliente;
            this.usuario = usuario;
            this.descripcion = descripcion;
            this.tipoABM = tipoABM;
        }

        public DateTime FechaHoraAccion
        {
            get { return fechaHoraAccion; }
            set { fechaHoraAccion = value; }
        }
        public ClienteDTOCompleto Cliente
        {
            get { return cliente; }
            set { cliente = value; }
        }
        public UsuarioDTO Usuario
        {
            get { return usuario; }
            set { usuario = value; }
        }
        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }
        public int TipoABM
        {
            get { return tipoABM; }
            set { tipoABM = value; }
        }
    }
}
