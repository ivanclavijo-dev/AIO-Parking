using AIO_Parking.GUI.ControlUsuarios;
using DTO.ObjetosDTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class Servicios : Form
    {
        private AIO_Parking_Principal AIOprincipal;
        private bool esFiltrar = false;
        private bool filtrarTipoServicio = false;
        private int paginaActual = 0;
        private int totalServicios = 0;
        private int totalServiciosFiltrados = 0;
        private int tipoServicio = -1;
        private int tipoVehiculo = -1;

        public Servicios(AIO_Parking_Principal AIOprincipal)
        {
            InitializeComponent();

            //Hacemos invisible el panel
            ppFiltroServicio.Visible = false;

            this.AIOprincipal = AIOprincipal;
            this.Shown += async (s, e) => await CargarServiciosAsync();
        }

        // Método asincrónico para cargar los servicios
        private async Task CargarServiciosAsync()
        {
            await listarServiciosAsync();
        }

        //Metodo que pide todos los servicios sin filtros especificos
        private async Task listarServiciosAsync()
        {
            Logica.PP.LogicaListarServicios conexionLogicaPP = new Logica.PP.LogicaListarServicios();
            List<ServicioDTO> listaServiciosDTO = await Task.Run(() => conexionLogicaPP.obtenerListaDeServicios(paginaActual));
            foreach (ServicioDTO servicioDTO in listaServiciosDTO)
            {
                CargarPanelesPersonalizados(servicioDTO);
                // Permite que la UI se actualice después de cada adición
                await Task.Delay(001);
            }
        }

        //Metodo que crea y llena los PP para despues agregarlos, reutilizenlo para cualquier filtro o busqueda
        private void CargarPanelesPersonalizados(ServicioDTO servicioDTO)
        {
            PPServicios ppServicios = new PPServicios(AIOprincipal);
            ppServicios.Servicio = servicioDTO;
            ppServicios.Id = servicioDTO.IdServicio;
            if (servicioDTO.Nombre != null)
            {
                ppServicios.NombreServicio = servicioDTO.Nombre;
                ppServicios.TipoVehiculo = -1;
            }
            else
            {
                ppServicios.TipoServicio = servicioDTO.TipoServicio;
                ppServicios.TipoVehiculo = servicioDTO.TipoVehiculo;
            }
            ppServicios.Precio = servicioDTO.PrecioServicio;
            ppServicios.Disponibilidad = servicioDTO.Disponibilidad;
            ppServicios.TiempoEstimado = servicioDTO.TiempoEstimado;
            flowLayoutPanelContenedorPP.Controls.Add(ppServicios);
        }

        private void botonRedondeadosAñadir_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                AltaServicios servicios = new AltaServicios(this.AIOprincipal);
                AIOprincipal.abrirForm(servicios);

            }
        }

        private void timerFechaActual_Tick(object sender, System.EventArgs e)
        {
            lblFechaActual.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
        }

        private void botonRedondeadosFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Alternar la visibilidad usando directamente la propiedad Visible
                if (ppFiltroServicio.Visible)
                {
                    ppFiltroServicio.Visible = false;
                }
                else
                {
                    ppFiltroServicio.Visible = true;

                    // Configura la posición del panel justo debajo del botón
                    Point posicionBoton = botonRedondeadosFiltro.PointToScreen(Point.Empty);
                    Point posicionForm = this.PointToClient(posicionBoton);
                    ppFiltroServicio.Location = new Point(posicionForm.X - 90, posicionForm.Y + botonRedondeadosFiltro.Height + 5);
                }

            }

        }

        #region Eventos de filtros
        private void BotonRedondeadosCancelarFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            esFiltrar = false;
            ppFiltroServicio.IsCheckedParking = false;
            ppFiltroServicio.IsCheckedLavado = false;
            ppFiltroServicio.IsCheckedAlineacion = false;
            ppFiltroServicio.IsCheckedBalanceo = false;
            ppFiltroServicio.IsCheckedAuto = false;
            ppFiltroServicio.IsCheckedMoto = false;
            ppFiltroServicio.IsCheckedCamioneta = false;
            ppFiltroServicio.IsCheckedCamionP = false;
            ppFiltroServicio.IsCheckedCamionU = false;
            llamarAlListarServicios();
        }

        private void BotonRedondeadosAplicarFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Logica.PP.LogicaListarServicios instanciaLogicaServicio = new Logica.PP.LogicaListarServicios();
                List<ServicioDTO> listaServicios = new List<ServicioDTO>();

                if (ppFiltroServicio.IsCheckedParking)
                {
                    tipoServicio = 0;
                    paginaActual = 0;
                    esFiltrar = true;
                    filtrarTipoServicio = true;

                }
                else if (ppFiltroServicio.IsCheckedLavado)
                {
                    tipoServicio = 1;
                    paginaActual = 0;
                    esFiltrar = true;
                    filtrarTipoServicio = true;
                }
                else if (ppFiltroServicio.IsCheckedAlineacion)
                {
                    tipoServicio = 2;
                    paginaActual = 0;
                    esFiltrar = true;
                    filtrarTipoServicio = true;
                }
                else if (ppFiltroServicio.IsCheckedBalanceo)
                {
                    tipoServicio = 3;
                    paginaActual = 0;
                    esFiltrar = true;
                    filtrarTipoServicio = true;
                }
                else if (ppFiltroServicio.IsCheckedAuto)
                {
                    tipoVehiculo = 0;
                    paginaActual = 0;
                    esFiltrar = true;
                    filtrarTipoServicio = false;
                }
                else if (ppFiltroServicio.IsCheckedMoto)
                {
                    tipoVehiculo = 1;
                    paginaActual = 0;
                    esFiltrar = true;
                    filtrarTipoServicio = false;
                }
                else if (ppFiltroServicio.IsCheckedCamioneta)
                {
                    tipoVehiculo = 2;
                    paginaActual = 0;
                    esFiltrar = true;
                    filtrarTipoServicio = false;
                }
                else if (ppFiltroServicio.IsCheckedCamionP)
                {
                    tipoVehiculo = 3;
                    paginaActual = 0;
                    esFiltrar = true;
                    filtrarTipoServicio = false;
                }
                else
                {
                    tipoVehiculo = 4;
                    paginaActual = 0;
                    esFiltrar = true;
                    filtrarTipoServicio = false;
                }
                llamarAlListarServicios();
            }
        }
        #endregion

        #region Metodo que gestiona todo el tema de paginas, listado y filtrado
        private void llamarAlListarServicios()
        {
            flowLayoutPanelContenedorPP.ControlRemoved -= flowLayoutPanelContenedorPP_ControlRemoved;
            flowLayoutPanelContenedorPP.Controls.Clear();
            flowLayoutPanelContenedorPP.Refresh();
            List<ServicioDTO> listaServicios = new List<ServicioDTO>();
            Logica.PP.LogicaListarServicios conexionLogicaPP = new Logica.PP.LogicaListarServicios();
            if (esFiltrar)
            {
                if (filtrarTipoServicio)
                {
                    listaServicios = conexionLogicaPP.filtrarTipoServicio(tipoServicio, paginaActual);
                }
                else
                {
                    listaServicios = conexionLogicaPP.filtrarTipoVehiculo(tipoVehiculo, paginaActual);
                }
            }
            else
            {
                listaServicios = conexionLogicaPP.obtenerListaDeServicios(paginaActual);
            }

            foreach (ServicioDTO servicioDTO in listaServicios)
            {
                CargarPanelesPersonalizados(servicioDTO);
            }
            flowLayoutPanelContenedorPP.ControlRemoved -= flowLayoutPanelContenedorPP_ControlRemoved;
        }
        #endregion

        #region Cambiar de pagina
        private void botonRedondeadosSiguiente_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (esFiltrar)
                {
                    if (totalServiciosFiltrados > 5 && totalServiciosFiltrados > (paginaActual + 1) * 5)
                    {
                        paginaActual++;
                        llamarAlListarServicios();
                    }
                }
                else
                {
                    if (totalServicios > 5 && totalServicios > (paginaActual + 1) * 5)
                    {
                        paginaActual++;
                        llamarAlListarServicios();
                    }
                }
            }
        }

        private void botonRedondeadosPrevio_MouseClick(object sender, MouseEventArgs e)
        {
            if (paginaActual > 0)
            {
                paginaActual--;
                llamarAlListarServicios();
            }
        }
        #endregion

        #region Timmer para contar la cantidad de servicios
        private void timerContarServicioGeneral_Tick(object sender, EventArgs e)
        {
            totalServicios = new Logica.Cantidades.CantidadServicios().obtenerCantidadServiciosGenerales();

            totalServiciosFiltrados = new Logica.Cantidades.CantidadServicios().obtenerCantidadServiciosGeneralesFiltrados(filtrarTipoServicio, tipoServicio);
            cantidadServicios.Text = "Cantidad Servicios: " + totalServicios.ToString();
        }
        #endregion

        #region La carga de los eventos del filtro
        private void Servicios_Load(object sender, EventArgs e)
        {
            ppFiltroServicio.botonRedondeadosAplicarFiltro.MouseClick += BotonRedondeadosAplicarFiltro_MouseClick;
            ppFiltroServicio.botonRedondeadosCancelarFiltro.MouseClick += BotonRedondeadosCancelarFiltro_MouseClick;
        }
        #endregion

        private void flowLayoutPanelContenedorPP_ControlRemoved(object sender, ControlEventArgs e)
        {
            flowLayoutPanelContenedorPP.ControlRemoved -= flowLayoutPanelContenedorPP_ControlRemoved;

            llamarAlListarServicios();

            flowLayoutPanelContenedorPP.ControlRemoved += flowLayoutPanelContenedorPP_ControlRemoved;
        }
    }
}