namespace DTO.ObjetosDTO
{
    public class UsuarioDTO : PersonaDTOCompleto
    {
        private string usuario;
        private string contraseña;
        private int tipoEmpleado;
        private int estadoEmpleado;

        public UsuarioDTO(int cedula, string nombre, string apellido, string user, string contraseña, int tipoEmpleado, int estadoEmpleado, string rutaImagen)
            : base(cedula, nombre, apellido, rutaImagen)
        {

            this.usuario = user;
            this.contraseña = contraseña;
            this.tipoEmpleado = tipoEmpleado;

        }

        public UsuarioDTO(int cedula, string nombre, string apellido, string usuario, int tipoEmpleado, string rutaImagen) : base(cedula, nombre, apellido, rutaImagen)
        {
            this.usuario = usuario;
            this.tipoEmpleado = tipoEmpleado;
        }

        public string Usuario
        {
            get { return usuario; }
        }
        public string Contraseña
        {
            get { return contraseña; }
        }
        public int TipoEmpleado
        {
            get { return tipoEmpleado; }
        }
        public int EstadoEmpleado
        {
            get { return EstadoEmpleado; }
        }
    }
}
