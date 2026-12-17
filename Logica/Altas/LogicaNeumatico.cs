using Logica.Validacion;

namespace Logica.Altas
{
    public class LogicaNeumatico
    {
        public int altaNeumatico(int marca, string modelo, int rodado, int perfil, int disponibilidad, int ancho, int precio, int stock, string rutaImagen)
        {
            Cache.CacheLogin cache = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = cache.ObtenerEmpleadoLogueadoDTO();

            Entidad.Objetos.Servicio servicio = new Entidad.Objetos.Servicio(precio, disponibilidad);
            Entidad.Objetos.Neumatico neumatico = new Entidad.Objetos.Neumatico(modelo, rodado, perfil, ancho, stock, marca, rutaImagen, servicio);

            Persistencia.Altas.SQLAltaNeumatico persistenciaSQLNeumatico = new Persistencia.Altas.SQLAltaNeumatico();
            Persistencia.Altas.SQLAltaServicio insanciaAltaServicio = new Persistencia.Altas.SQLAltaServicio();

            ValidacionesGenerales validacionesGenerales = new ValidacionesGenerales();

            if (validacionesGenerales.validarConexionBD())
            {
                int id_servicio = insanciaAltaServicio.bdAltaServicioNeumatico(servicio, empleadoLogueado.TipoEmpleado);
                if (id_servicio > 1)
                {
                    int id_neumatico = persistenciaSQLNeumatico.bdAltaNeumatico(neumatico, empleadoLogueado.TipoEmpleado);
                    if (id_neumatico > 1)
                    {
                        if (persistenciaSQLNeumatico.bdAltaPertenece(id_servicio, id_neumatico, empleadoLogueado.TipoEmpleado) == 0)
                        {
                            return 1;
                        }
                        else
                        {
                            return 0;
                        }
                    }
                    else
                    {
                        return 0;
                    }
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 2;
            }
        }
    }
}
