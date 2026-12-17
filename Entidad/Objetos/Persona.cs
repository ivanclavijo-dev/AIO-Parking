namespace Entidad.Objetos
{
    public abstract class Persona
    {
        private int cedula;
        private string nombre;
        private string apellido;
        private string rutaImagen;

        protected Persona(int cedula, string nombre, string apellido, string rutaImagen)
        {
            this.cedula = cedula;
            this.nombre = nombre;
            this.apellido = apellido;
            this.rutaImagen = rutaImagen;
        }

        protected Persona(int cedula, string nombre, string apellido)
        {
            this.Cedula = cedula;
            this.Nombre = nombre;
            this.Apellido = apellido;
        }

        protected Persona(int cedula)
        {
            this.cedula = cedula;
        }

        public int Cedula
        {
            get { return cedula; }
            set { cedula = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public string Apellido
        {
            get { return apellido; }
            set { apellido = value; }
        }
        public string RutaImagen
        {
            get { return rutaImagen; }
            set { rutaImagen = value; }
        }
    }
}
