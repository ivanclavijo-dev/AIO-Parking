using System;

namespace DTO.ObjetosDTO
{
    public class RegistroABMVehiculoDTO
    {
        private DateTime fechaHoraAccion;
        private VehiculoDTO vehiculo;
        private UsuarioDTO usuario;
        private string descripcion;
        private int tipoABM;

        public RegistroABMVehiculoDTO(DateTime fechaHoraAccion, VehiculoDTO vehiculo, UsuarioDTO usuario, string descripcion, int tipoABM)
        {
            this.fechaHoraAccion = fechaHoraAccion;
            this.vehiculo = vehiculo;
            this.usuario = usuario;
            this.descripcion = descripcion;
            this.tipoABM = tipoABM;
        }

        public DateTime FechaHoraAccion
        {
            get { return fechaHoraAccion; }
            set { fechaHoraAccion = value; }
        }
        public VehiculoDTO Vehiculo
        {
            get { return vehiculo; }
            set { vehiculo = value; }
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
