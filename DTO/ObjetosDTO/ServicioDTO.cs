using System;

namespace DTO.ObjetosDTO
{
    public class ServicioDTO
    {
        private int idServicio;
        private string nombre;
        private int tipoServicio;
        private int tipoVehiculo;
        private int precioServicio;
        private int disponibilidad;
        private TimeSpan tiempoEstimado;

        public ServicioDTO(int idServicio, string nombre, int tipoServicio, int tipoVehiculo, int precioServicio, int disponibilidad, TimeSpan tiempoEstimado)
        {
            this.idServicio = idServicio;
            this.nombre = nombre;
            this.tipoServicio = tipoServicio;
            this.tipoVehiculo = tipoVehiculo;
            this.precioServicio = precioServicio;
            this.disponibilidad = disponibilidad;
            this.tiempoEstimado = tiempoEstimado;
        }

        public ServicioDTO(int idServicio, int precioServicio, int disponibilidad)
        {
            this.idServicio = idServicio;
            this.precioServicio = precioServicio;
            this.disponibilidad = disponibilidad;
        }

        public int IdServicio
        {
            get { return idServicio; }
        }
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public int TipoServicio
        {
            get { return tipoServicio; }
        }
        public int TipoVehiculo
        {
            get { return tipoVehiculo; }
        }
        public int PrecioServicio
        {
            get { return precioServicio; }
        }
        public int Disponibilidad
        {
            get { return disponibilidad; }
        }
        public TimeSpan TiempoEstimado
        {
            get { return tiempoEstimado; }
        }
    }
}
