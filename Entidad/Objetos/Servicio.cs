using System;

namespace Entidad.Objetos
{
    public class Servicio
    {
        private int idServicio;
        private string nombre;
        private int tipoServicio;
        private int tipoVehiculo;
        private int precioServicio;
        private int disponibilidad;
        private TimeSpan tiempoEstimado;


        public Servicio(int idServicio, string nombre, int tipoServicio, int tipoVehiculo, int precioServicio, int disponibilidad, TimeSpan tiempoEstimado)
        {
            this.idServicio = idServicio;
            this.nombre = nombre;
            this.tipoServicio = tipoServicio;
            this.tipoVehiculo = tipoVehiculo;
            this.precioServicio = precioServicio;
            this.disponibilidad = disponibilidad;
            this.tiempoEstimado = tiempoEstimado;
        }
        public Servicio(int idServicio, int tipoServicio, int tipoVehiculo, int disponibilidad)
        {
            this.idServicio = idServicio;
            this.tipoServicio = tipoServicio;
            this.tipoVehiculo = tipoVehiculo;
        }

        public Servicio(int idServicio, int precioServicio, int disponibilidad)
        {
            this.idServicio = idServicio;
            this.precioServicio = precioServicio;
            this.disponibilidad = disponibilidad;
        }

        public Servicio(int precio, int disponibilidad)
        {
            this.precioServicio = precio;
            this.disponibilidad = disponibilidad;
        }

        public Servicio(int idServicio)
        {
            this.idServicio = idServicio;
        }

        public int IdServicio
        {
            get { return idServicio; }
            set { idServicio = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public int TipoServicio
        {
            get { return tipoServicio; }
            set { tipoServicio = value; }
        }
        public int TipoVehiculo
        {
            get { return tipoVehiculo; }
            set { tipoVehiculo = value; }
        }
        public int PrecioServicio
        {
            get { return precioServicio; }
            set { precioServicio = value; }
        }
        public int Disponibilidad
        {
            get { return disponibilidad; }
            set { disponibilidad = value; }
        }
        public TimeSpan TiempoEstimado
        {
            get { return tiempoEstimado; }
            set { tiempoEstimado = value; }
        }
    }
}
