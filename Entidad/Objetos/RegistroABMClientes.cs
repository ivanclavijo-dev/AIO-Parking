using System;

namespace Entidad.Objetos
{
    public class RegistroABMClientes
    {
        private DateTime fechaHoraAccion;
        private Cliente cliente;
        private Usuario usuario;
        private string descripcion;
        private int tipoABM;

        public RegistroABMClientes(DateTime fechaHoraAccion, Cliente cliente, Usuario usuario, string descripcion, int tipoABM)
        {
            this.FechaHoraAccion = fechaHoraAccion;
            this.Cliente = cliente;
            this.Usuario = usuario;
            this.Descripcion = descripcion;
            this.TipoABM = tipoABM;
        }

        public DateTime FechaHoraAccion
        {
            get { return fechaHoraAccion; }
            set { fechaHoraAccion = value; }
        }
        public Cliente Cliente
        {
            get { return cliente; }
            set { cliente = value; }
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
