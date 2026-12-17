namespace Entidad.Objetos
{
    public class Usuario : Persona
    {
        private string user;
        private string contraseña;
        private int tipoEmpleado;
        private int estadoEmpleado;

        public Usuario(int cedulaUsuario, string nombreUsuario, string apellidoUsuario, string user, string contraseña, int tipoUsuario, int estadoEmpleado, string rutaImagen)
                : base(cedulaUsuario, nombreUsuario, apellidoUsuario, rutaImagen)
        {
            this.User = user;
            this.Contraseña = contraseña;
            this.TipoEmpleado = tipoUsuario;
            this.EstadoEmpleado = estadoEmpleado;
        }

        public Usuario(int cedulaUsuario, string nombreUsuario, string apellidoUsuario, string user, string contraseña, int tipoUsuario) : base(cedulaUsuario, nombreUsuario, apellidoUsuario)
        {
            this.user = user;
            this.TipoEmpleado = tipoUsuario;

        }
        public Usuario(int cedulaUsuario, string nombreUsuario, string apellidoUsuario, string user, int tipoUsuario, string rutaImagen)
                : base(cedulaUsuario, nombreUsuario, apellidoUsuario, rutaImagen)
        {
            this.User = user;
            this.TipoEmpleado = tipoUsuario;
        }

        // Constructor con solo nombre de usuario y contraseña
        public Usuario(int cedulaUsuario, string user, string contraseña)
            : base(-1, string.Empty, string.Empty)
        {

            this.User = user;
            this.Contraseña = contraseña;
            this.TipoEmpleado = -1; // Asigna un valor por defecto a TipoEmpleado
        }

        // Constructor adicional que inicializa todas las propiedades
        public Usuario(int cedulaUsuario, string nombreUsuario, string apellidoUsuario, string user, int tipoEmpleado, int estadoEmpleado)
            : base(cedulaUsuario, nombreUsuario, apellidoUsuario)
        {

            this.User = user;
            this.Contraseña = string.Empty; // O asigna un valor predeterminado
            this.TipoEmpleado = tipoEmpleado;
            this.EstadoEmpleado = estadoEmpleado;
            //this.ImagenPerfil = imagenPerfil;

        }

        public Usuario(string user, string contraseña)
            : base(0, string.Empty, string.Empty) // Aquí proporcionas valores por defecto para los parámetros requeridos por Persona
        {
            User = user;
            Contraseña = contraseña;
        }

        public Usuario() : base(0, string.Empty, string.Empty)
        {
        }

        // Propiedades

        public string User
        {
            get { return user; }
            set { user = value; }
        }
        public string Contraseña
        {
            get { return contraseña; }
            set { contraseña = value; }
        }
        public int TipoEmpleado
        {
            get { return tipoEmpleado; }
            set { tipoEmpleado = value; }
        }
        public int EstadoEmpleado
        {
            get { return estadoEmpleado; }
            set { estadoEmpleado = value; }
        }
    }
}