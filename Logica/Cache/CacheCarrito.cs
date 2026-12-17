using DTO.ObjetosDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica.Cache
{
    public class CacheCarrito
    {
        private static CacheCarrito _instance;
        private static readonly object _lock = new object();

        private List<NeumaticoDTO> _neumaticos;

        // Constructor privado para evitar la creación de instancias fuera de la clase.
        private CacheCarrito()
        {
            _neumaticos = new List<NeumaticoDTO>();
        }

        // Propiedad para obtener la única instancia del Singleton.
        public static CacheCarrito Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new CacheCarrito();
                    }
                    return _instance;
                }
            }
        }

        // Métodos para interactuar con la lista.
        public void AgregarNeumatico(NeumaticoDTO neumatico)
        {
            _neumaticos.Add(neumatico);
        }

        public bool EliminarNeumatico(int id)
        {
            var neumatico = _neumaticos.Find(n => n.IdNeumatico == id);
            if (neumatico != null)
            {
                _neumaticos.Remove(neumatico);
                return true;
            }
            return false;
        }

        public List<NeumaticoDTO> ObtenerNeumaticos()
        {
            return new List<NeumaticoDTO>(_neumaticos); // Retorna una copia para evitar modificaciones externas.
        }
    }
}
