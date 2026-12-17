namespace DTO.ObjetosDTO
{
    public abstract class PersonaDTOCompleto
    {
        private int cedula;
        private string nombre;
        private string apellido;
        private string rutaImagen;

        public PersonaDTOCompleto(int cedula, string nombre, string apellido, string rutaImagen)
        {
            this.cedula = cedula;
            this.nombre = nombre;
            this.apellido = apellido;
            this.rutaImagen = rutaImagen;
        }

        public int Cedula
        {
            get { return cedula; }
        }

        public string Nombre
        {
            get { return nombre; }
        }
        public string Apellido
        {
            get { return apellido; }
        }
        public string RutaImagen
        {
            get { return rutaImagen; }
        }

    }
}
