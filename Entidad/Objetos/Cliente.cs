namespace Entidad.Objetos
{
    public class Cliente : Persona
    {
        private string telefono;

        public Cliente(string telefono, int cedula, string nombre, string apellido, string rutaImagen) : base(cedula, nombre, apellido, rutaImagen)
        {
            this.Telefono = telefono;
        }

        public Cliente(string telefono, int cedula, string nombre, string apellido) : base(cedula, nombre, apellido)
        {
            this.Telefono = telefono;
        }

        public Cliente(int cedula, string nombre, string apellido) : base(cedula, nombre, apellido)
        {
        }

        public Cliente(int cedula) : base(cedula)
        {
        }

        public string Telefono
        {
            get { return telefono; }
            set { telefono = value; }
        }
    }
}
