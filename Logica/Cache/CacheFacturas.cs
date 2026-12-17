using DTO.ObjetosDTO;
using System.Collections.Generic;

namespace Logica.Cache
{
    public class CacheFacturas
    {
        private static CacheFacturas _instancia;

        private static readonly object _bloqueo = new object();

        private List<FacturaDTO> _facturas;

        // Constructor privado
        private CacheFacturas()
        {
            _facturas = new List<FacturaDTO>();
        }

        public static CacheFacturas Instancia
        {
            get
            {
                if (_instancia == null)
                {
                    lock (_bloqueo)
                    {
                        if (_instancia == null)
                        {
                            _instancia = new CacheFacturas();
                        }
                    }
                }

                return _instancia;
            }
        }

        public void AgregarFactura(FacturaDTO factura)
        {
            if (factura != null)
            {
                _facturas.Add(factura);
            }
        }

        public void EliminarFactura(FacturaDTO factura)
        {
            if (factura != null && _facturas.Contains(factura))
            {
                _facturas.Remove(factura);
            }
        }

        public void EjecutarAccionEnFacturas()
        {
            foreach (var factura in _facturas)
            {
                Logica.PDF.GenerarPDFFactrura generarPDF = new PDF.GenerarPDFFactrura();
                generarPDF.GenerarFacturaPDF(factura);
            }
        }
    }
}
