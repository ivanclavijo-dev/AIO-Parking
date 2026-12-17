using System;

namespace Entidad.Objetos
{
    public class Plaza
    {
        private int idPlaza;
        private int idServicio;
        private string matricula;
        private int estadoPlaza;
        private DateTime fechaHoraIngreso;
        private DateTime fechaHoraSalida;
        private int precioServicio;
        private int descuento;

        public Plaza(int idPlaza, int idServicio, string matricula, int estadoPlaza, DateTime fechaHoraIngreso, DateTime fechaHoraSalida, int precioServicio, int descuento)
        {
            this.idPlaza = idPlaza;
            this.idServicio = idServicio;
            this.matricula = matricula;
            this.estadoPlaza = estadoPlaza;
            this.fechaHoraIngreso = fechaHoraIngreso;
            this.fechaHoraSalida = fechaHoraSalida;
            this.precioServicio = precioServicio;
            this.descuento = descuento;
        }

        public Plaza(int idPlaza, int idServicio, string matricula, int estadoPlaza, DateTime fechaHoraIngreso, int precioServicio, int descuento)
        {
            this.idPlaza = idPlaza;
            this.idServicio = idServicio;
            this.matricula = matricula;
            this.estadoPlaza = estadoPlaza;
            this.fechaHoraIngreso = fechaHoraIngreso;
            this.precioServicio = precioServicio;
            this.descuento = descuento;
        }

        public int IdPlaza
        {
            get { return idPlaza; }
            set { idPlaza = value; }
        }

        public int IdServicio
        {
            get { return idServicio; }
            set { idServicio = value; }
        }

        public string Matricula
        {
            get { return matricula; }
            set { matricula = value; }
        }

        public int EstadoPlaza
        {
            get { return estadoPlaza; }
            set { estadoPlaza = value; }
        }

        public DateTime FechaHoraIngreso
        {
            get { return fechaHoraIngreso; }
            set { fechaHoraIngreso = value; }
        }

        public DateTime FechaHoraSalida
        {
            get { return fechaHoraSalida; }
            set { fechaHoraSalida = value; }
        }

        public int PrecioServicio
        {
            get { return precioServicio; }
            set { precioServicio = value; }
        }

        public int Descuento
        {
            get { return descuento; }
            set { descuento = value; }
        }
    }
}
