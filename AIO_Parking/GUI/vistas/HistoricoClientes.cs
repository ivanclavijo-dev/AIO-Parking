using AIO_Parking.GUI.ControlUsuarios;
using DTO.ObjetosDTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class HistoricoClientes : Form
    {
        private AIO_Parking_Principal AIOPrincipal;
        private bool filtramos = false;
        private int paginaActual = 0;
        private int cantidadTotal = 0;
        private int cantidadFiltrada = 0;
        private int tipoABM = 0;

        public HistoricoClientes(AIO_Parking_Principal AIOPrincipal)
        {
            InitializeComponent();
            this.AIOPrincipal = AIOPrincipal;
            ppFiltroHistoricos.Visible = false;
            llamarAlListarUsuarios();
            this.Load += new EventHandler(HistoricoClientes_Load);
        }

        private void timerFechaActual_Tick(object sender, System.EventArgs e)
        {
            lblFechaActual.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
        }

        private void botonRedondeadosAtrás_MouseClick_1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Historicos historico = new Historicos(this.AIOPrincipal);
                AIOPrincipal.abrirForm(historico);
            }
        }

        private void CargarPanelesPersonalizados(RegistroABMClienteDTO registroABM)
        {
            PPHistoricoClientes ppRegistro = new PPHistoricoClientes();
            ppRegistro.Fecha = registroABM.FechaHoraAccion.ToString("dd/MM/yyyy");
            ppRegistro.Hora = registroABM.FechaHoraAccion.ToString("HH:mm:ss");
            ppRegistro.Empleado = registroABM.Usuario.Nombre + " " + registroABM.Usuario.Apellido;
            ppRegistro.TipoEmpleado = registroABM.Usuario.TipoEmpleado;
            //ppRegistro = registroABM.Descripcion;
            flowLayoutPanelContenedorPP.Controls.Add(ppRegistro);
        }

        private void llamarAlListarUsuarios()
        {
            //Limpio todos los contenedores de PP
            flowLayoutPanelContenedorPP.Controls.Clear();
            flowLayoutPanelContenedorPP.Refresh();
            List<RegistroABMClienteDTO> listaRegistroDTO = null;

            Logica.PP.LogicaListarABMCliente conexionLogicaPP = new Logica.PP.LogicaListarABMCliente();
            if (filtramos)
            {
                //listaRegistroDTO = conexionLogicaPP.obtenerFiltroDeUsuario(tipoEmpleado, paginaActual);
            }
            else
            {
                listaRegistroDTO = conexionLogicaPP.obtenerListaDeRegistrosABMCliente(paginaActual);
            }

            foreach (RegistroABMClienteDTO registroABM in listaRegistroDTO)
            {
                CargarPanelesPersonalizados(registroABM);
            }
        }

        private void botonRedondeadosSiguiente_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (filtramos)
                {
                    if (cantidadFiltrada > 5 && cantidadFiltrada > (paginaActual + 1) * 3)
                    {
                        paginaActual++;
                        llamarAlListarUsuarios();
                    }
                }
                else
                {
                    if (cantidadTotal > 5 && cantidadTotal > (paginaActual + 1) * 3)
                    {
                        paginaActual++;
                        llamarAlListarUsuarios();
                    }
                }
            }
        }

        private void botonRedondeadosPrevio_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (paginaActual > 0)
                {
                    paginaActual--;
                    llamarAlListarUsuarios();
                }
            }
        }

        private void timerCantidadHistoricos_Tick(object sender, EventArgs e)
        {
            Logica.Cantidades.CantidadABMClientes conexionCantidad = new Logica.Cantidades.CantidadABMClientes();
            cantidadTotal = conexionCantidad.cantidadListada();
            cantidadFiltrada = conexionCantidad.cantidadFiltrada(tipoABM);
            cantidadHistoricos.Text = "Cantidad Historicos: " + cantidadTotal.ToString();
        }

        private void botonRedondeadosFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Alternar la visibilidad usando directamente la propiedad Visible
                if (ppFiltroHistoricos.Visible)
                {
                    ppFiltroHistoricos.Visible = false;
                }
                else
                {
                    ppFiltroHistoricos.Visible = true;

                    // Configura la posición del panel justo debajo del botón
                    Point posicionBoton = botonRedondeadosFiltro.PointToScreen(Point.Empty);
                    Point posicionForm = this.PointToClient(posicionBoton);
                    ppFiltroHistoricos.Location = new Point(posicionForm.X - 110, posicionForm.Y + botonRedondeadosFiltro.Height + 5);
                }

            }
        }

        private void HistoricoClientes_Load(object sender, EventArgs e)
        {
            ppFiltroHistoricos.botonRedondeadosAplicarFiltro.MouseClick += BotonRedondeadosAplicarFiltro_MouseClick;
            ppFiltroHistoricos.botonRedondeadosCancelarFiltro.MouseClick += BotonRedondeadosCancelarFiltro_MouseClick;
        }

        private void BotonRedondeadosCancelarFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void BotonRedondeadosAplicarFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void ppFiltroHistoricos_Load(object sender, EventArgs e)
        {

        }
    }
}
