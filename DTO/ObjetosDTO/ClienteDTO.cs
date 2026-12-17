namespace DTO.ObjetosDTO
{
    public class ClienteDTOCompleto : PersonaDTOCompleto
    {
        private string telefono;

        public ClienteDTOCompleto(string telefono, int cedula, string nombre, string apellido, string rutaImagen) : base(cedula, nombre, apellido, rutaImagen)
        {
            this.telefono = telefono;
        }

        public ClienteDTOCompleto(int cedula, string nombre, string apellido, string rutaImagen) : base(cedula, nombre, apellido, rutaImagen)
        {
        }

        public string Telefono
        {
            get { return this.telefono; }
        }


        private string rutaImagen;
        public string RutaImagen
        {
            get
            {
                return rutaImagen;
            }
            set
            {
                rutaImagen = value;
            }
        }


    }
}
