using AIO_Parking.GUI.ControlUsuarios;
using DTO.ObjetosDTO;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class Facturación : Form
    {
        private AIO_Parking_Principal AIO_Parking;
        private int numeroPagina;
        private int cantidadRegistros;


        public Facturación(AIO_Parking_Principal aio)
        {
            AIO_Parking = aio;
            InitializeComponent();
            llamarAlListarFacturas();
        }

        private void timerFechaActual_Tick(object sender, System.EventArgs e)
        {
            lblFechaActual.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
        }

        private void botonRedondeadosSiguiente_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (numeroPagina * 5 < cantidadRegistros)
                {
                    numeroPagina++;
                    llamarAlListarFacturas();
                }
            }
        }

        private void botonRedondeadosPrevio_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (numeroPagina > 0)
                {
                    numeroPagina--;
                    llamarAlListarFacturas();
                }
            }
        }

        #region Método CargarPP
        //Metodo que crea y llena los PP para despues agregarlos, reutilizenlo para cualquier filtro o busqueda
        private void CargarPanelesPersonalizados(FacturaDTO facturaDTO, int id)
        {
            PPFacturacion facturacion = new PPFacturacion(AIO_Parking);
            facturacion.IdFactura = id;
            facturacion.Matricula = facturaDTO.Matricula;
            facturacion.NombreApellido = facturaDTO.Nombre + " " + facturaDTO.Apellido;
            facturacion.PrecioTotal = facturaDTO.PrecioTotal;
            facturacion.EstadoFactura = facturaDTO.EstadoFactura;
            facturacion.Metodo = facturaDTO.MetodoDePago;
            facturacion.Servicio = facturaDTO.ElementosFacturaDTO[0].TipoServicio;
            facturacion.DatosFactura = facturaDTO;

            Logica.Cache.CacheLogin cacheLogin = new Logica.Cache.CacheLogin();
            UsuarioDTO usuario = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            if (usuario.TipoEmpleado == 3)
            {
                facturacion.permitirPagar = true;
            }
            else
            {
                facturacion.permitirPagar = false;
            }

            flowLayoutPanelContenedorPP.Controls.Add(facturacion);
        }
        #endregion

        #region Llamar al listar facturas
        private void llamarAlListarFacturas()
        {
            //Limpio todos los contenedores de PP
            flowLayoutPanelContenedorPP.ControlRemoved -= flowLayoutPanelContenedorPP_ControlRemoved;
            flowLayoutPanelContenedorPP.Controls.Clear();
            flowLayoutPanelContenedorPP.Refresh();
            flowLayoutPanelContenedorPP.ControlRemoved += flowLayoutPanelContenedorPP_ControlRemoved;
            List<FacturaDTO> listaFacturasDTO;

            Logica.PP.LogicaListarFacturas conexionLogicaPP = new Logica.PP.LogicaListarFacturas();

            listaFacturasDTO = conexionLogicaPP.obtenerListaDeFacturas(numeroPagina);
            int i= 0;
            foreach (FacturaDTO facturaDTO in listaFacturasDTO)
            {
                i++;
                CargarPanelesPersonalizados(facturaDTO, i);
            }
        }
        #endregion

        private void timerCantidades_Tick(object sender, EventArgs e)
        {
            Logica.Cantidades.CantidadFacturas cantidadFacturas = new Logica.Cantidades.CantidadFacturas();
            cantidadRegistros = cantidadFacturas.obtenerCantidadDeFacturas();
            cantidadUsuarios.Text = "Cantidad Facturas: " + cantidadRegistros;
        }

        private void flowLayoutPanelContenedorPP_ControlRemoved(object sender, ControlEventArgs e)
        {
            llamarAlListarFacturas();
        }

        private void botonRedondeadosGenerar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Logica.Cache.CacheFacturas cacheFacturas = Logica.Cache.CacheFacturas.Instancia;
                cacheFacturas.EjecutarAccionEnFacturas();
            }
        }
    }
}
