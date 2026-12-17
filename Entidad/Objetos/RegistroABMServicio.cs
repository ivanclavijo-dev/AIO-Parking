using System;

namespace Entidad.Objetos
{
    public class RegistroABMServicio
    {
        private DateTime fechaHoraAccion;
        private Servicio servicio;
        private Usuario usuario;
        private string descripcion;
        private int tipoABM;

        public RegistroABMServicio(DateTime fechaHoraAccion, Servicio servicio, Usuario usuario, string descripcion, int tipoABM)
        {
            FechaHoraAccion = fechaHoraAccion;
            Servicio = servicio;
            Usuario = usuario;
            Descripcion = descripcion;
            TipoABM = tipoABM;
        }
        public RegistroABMServicio(Servicio servicio, Usuario usuario)
        {
            Servicio = servicio;
            Usuario = usuario;
        }

        public DateTime FechaHoraAccion
        {
            get { return fechaHoraAccion; }
            set { fechaHoraAccion = value; }
        }
        public Servicio Servicio
        {
            get { return servicio; }
            set { servicio = value; }
        }
        public Usuario Usuario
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
