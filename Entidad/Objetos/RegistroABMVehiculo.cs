using System;

namespace Entidad.Objetos
{
    public class RegistroABMVehiculo
    {
        private DateTime fechaHoraAccion;
        private Vehiculo vehiculo;
        private Usuario usuario;
        private string descripcion;
        private int tipoABM;


        public RegistroABMVehiculo(DateTime fechaHoraAccion, Vehiculo vehiculo, Usuario usuario, string descripcion, int tipoABM)
        {
            this.FechaHoraAccion = fechaHoraAccion;
            this.Vehiculo = vehiculo;
            this.Usuario = usuario;
            this.Descripcion = descripcion;
            this.TipoABM = tipoABM;
        }

        public RegistroABMVehiculo(Vehiculo vehiculo, Usuario usuario)
        {
            this.Vehiculo = vehiculo;
            this.Usuario = usuario;
        }

        public DateTime FechaHoraAccion
        {
            get { return fechaHoraAccion; }
            set { fechaHoraAccion = value; }
        }
        public Vehiculo Vehiculo
        {
            get { return vehiculo; }
            set { vehiculo = value; }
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
