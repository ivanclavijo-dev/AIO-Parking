using System;

namespace DTO.ObjetosDTO
{
    public class RegistroABMServicioDTO
    {
        private DateTime fechaHoraAccion;
        private ServicioDTO servicio;
        private UsuarioDTO usuario;
        private string descripcion;
        private int tipoABM;

        public RegistroABMServicioDTO(DateTime fechaHoraAccion, ServicioDTO servicio, UsuarioDTO usuario, string descripcion, int tipoABM)
        {
            FechaHoraAccion = fechaHoraAccion;
            Servicio = servicio;
            Usuario = usuario;
            Descripcion = descripcion;
            TipoABM = tipoABM;
        }
        public DateTime FechaHoraAccion
        {
            get { return fechaHoraAccion; }
            set { fechaHoraAccion = value; }
        }
        public ServicioDTO Servicio
        {
            get { return servicio; }
            set { servicio = value; }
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
