using DTO.ObjetosDTO;

namespace Logica.Cache
{
    public class CacheLogin
    {
        //Instancia de la cache que devolvere cuando se me pida
        private static CacheLogin instanciaCacheLogin;

        private UsuarioDTO empleadoLogueadoDTO = new UsuarioDTO(12345678, "Nombre", "Apellido", "usuarioNA", "1234", -1, 0, null);

        // Método estático para obtener la instancia única
        public static CacheLogin ObtenerInstancia()
        {
            if (instanciaCacheLogin == null)
            {
                instanciaCacheLogin = new CacheLogin();
            }
            return instanciaCacheLogin;
        }

        // Método público para setear el empleado logueado
        public void CargarEmpleadoLogueadoDTO(UsuarioDTO empleadoLoginDTO)
        {
            this.empleadoLogueadoDTO = empleadoLoginDTO;
        }

        // Método público para obtener el empleado logueado
        public UsuarioDTO ObtenerEmpleadoLogueadoDTO()
        {
            return ObtenerInstancia().empleadoLogueadoDTO;
        }
    }
}
