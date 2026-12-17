using AIO_Parking.GUI.ControlUsuarios;
using DTO.ObjetosDTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{

    public partial class InterfazVehiculo : Form
    {
        private AIO_Parking_Principal AIOprincipal;
        private bool esFiltro = false;
        private bool esBusqueda = false;
        private int numeroPagina = 0;
        private int tipoVehiculo = 0;
        private int cantidadTotalVehiculos = 0;
        private int cantidadTotalFiltrada = 0;

        public InterfazVehiculo(AIO_Parking_Principal AIOprincipal)
        {
            InitializeComponent();
            this.AIOprincipal = AIOprincipal;

            //Hacemos invisible el panel
            ppFiltroVehiculo.Visible = false;
            // Inicia la carga de clientes después de que el formulario se haya mostrado
            this.Shown += async (s, e) => await CargarVehiculosAsync();

        }

        private async Task CargarVehiculosAsync()
        {
            await ListarVehiculosAsync();
        }

        private async Task ListarVehiculosAsync()
        {
            Logica.PP.LogicaListarVehiculos conexionLogicaPP = new Logica.PP.LogicaListarVehiculos();
            List<VehiculoDTO> listaVehiculosDTO = await Task.Run(() => conexionLogicaPP.obtenerListaDeVehiculos(numeroPagina));

            foreach (VehiculoDTO vehiculoDTO in listaVehiculosDTO)
            {
                CargarPanelPersonalizado(vehiculoDTO);
                // Permite que la UI se actualice después de cada adición
                await Task.Delay(001);
                this.Refresh();
            }
        }

        // Método que crea y llena los PP para después agregarlos
        private void CargarPanelPersonalizado(VehiculoDTO vehiculoDTO)
        {
            PPVehiculos ppVehiculos = new PPVehiculos(AIOprincipal);
            ppVehiculos.Vehiculo = vehiculoDTO;
            ppVehiculos.Matricula = vehiculoDTO.Matricula;
            ppVehiculos.CedulaDueño = vehiculoDTO.Cliente.Cedula;
            ppVehiculos.NombreCompleto = vehiculoDTO.Cliente.Nombre + " " + vehiculoDTO.Cliente.Apellido;
            ppVehiculos.Tipo = vehiculoDTO.TipoCliente;
            ppVehiculos.Marca = vehiculoDTO.Marca;
            ppVehiculos.Modelo = vehiculoDTO.Modelo;
            flowLayoutPanelContenedorPP.Controls.Add(ppVehiculos);
        }


        private void botonRedondeadosAñadir_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                AltaVehiculo altaVehiculo = new AltaVehiculo(this.AIOprincipal);
                AIOprincipal.abrirForm(altaVehiculo);
            }
        }


        private void timerFechaActual_Tick(object sender, EventArgs e)
        {
            lblFechaActual.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
        }

        private void InterfazVehiculo_Load(object sender, EventArgs e)
        {

        }

        private void ppFiltroVehiculo_Load(object sender, EventArgs e)
        {
            ppFiltroVehiculo.botonRedondeadosAplicarFiltro.MouseClick += BotonRedondeadosAplicarFiltro_MouseClick;
            ppFiltroVehiculo.botonRedondeadosCancelarFiltro.MouseClick += BotonRedondeadosCancelarFiltro_MouseClick;
        }

        private void BotonRedondeadosCancelarFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            esFiltro = false;
            llamarAlListarVehiuclos();
        }

        private void BotonRedondeadosAplicarFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            if (ppFiltroVehiculo.IsCheckedAuto)
            {
                tipoVehiculo = 0;
                esFiltro = true;
            }
            else if (ppFiltroVehiculo.IsCheckedMoto)
            {
                tipoVehiculo = 1;
                esFiltro = true;
            }
            else if (ppFiltroVehiculo.IsCheckedCamioneta)
            {
                tipoVehiculo = 2;
                esFiltro = true;
            }
            else if (ppFiltroVehiculo.IsCheckedCamionP)
            {
                tipoVehiculo = 3;
                esFiltro = true;
            }
            else if (ppFiltroVehiculo.IsCheckedCamionU)
            {
                tipoVehiculo = 4;
                esFiltro = true;
            }
            llamarAlListarVehiuclos();
        }

        private void botonRedondeadosFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Alternar la visibilidad usando directamente la propiedad Visible
                if (ppFiltroVehiculo.Visible)
                {
                    ppFiltroVehiculo.Visible = false;
                }
                else
                {
                    ppFiltroVehiculo.Visible = true;

                    // Configura la posición del panel justo debajo del botón
                    Point posicionBoton = botonRedondeadosFiltro.PointToScreen(Point.Empty);
                    Point posicionForm = this.PointToClient(posicionBoton);
                    ppFiltroVehiculo.Location = new Point(posicionForm.X - 90, posicionForm.Y + botonRedondeadosFiltro.Height + 5);
                }
            }
        }
        private void llamarAlListarVehiuclos()
        {
            //Limpio todos los contenedores de PP
            flowLayoutPanelContenedorPP.ControlRemoved -= flowLayoutPanelContenedorPP_ControlRemoved;
            flowLayoutPanelContenedorPP.Controls.Clear();
            flowLayoutPanelContenedorPP.Refresh();
            flowLayoutPanelContenedorPP.ControlRemoved += flowLayoutPanelContenedorPP_ControlRemoved;
            List<VehiculoDTO> listaVehiculoDTO = new List<VehiculoDTO>();

            Logica.PP.LogicaListarVehiculos instanciaListarVehiculo = new Logica.PP.LogicaListarVehiculos();
            if (esFiltro)
            {
                listaVehiculoDTO = instanciaListarVehiculo.filtrarVehiculos(tipoVehiculo, numeroPagina);
            }
            else if (esBusqueda)
            {
                //listaVehiculoDTO = instanciaListarVehiculo.buscarVehiculos(tipoVehiculo, numeroPagina);
            }
            else
            {
                listaVehiculoDTO = instanciaListarVehiculo.obtenerListaDeVehiculos(numeroPagina);
            }

            foreach (VehiculoDTO vehiculoDTO in listaVehiculoDTO)
            {
                CargarPanelPersonalizado(vehiculoDTO);
            }
        }

        private void botonRedondeadosSiguiente_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (esFiltro)
                {
                    if (cantidadTotalFiltrada > ((numeroPagina + 1) * 5))
                    {
                        numeroPagina++;
                        llamarAlListarVehiuclos();
                    }
                }
                else
                {
                    if (cantidadTotalVehiculos > 5 && cantidadTotalVehiculos > (numeroPagina + 1) * 5)
                    {
                        numeroPagina++;
                        llamarAlListarVehiuclos();
                    }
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
                    llamarAlListarVehiuclos();
                }
            }
        }

        private void timerContarCantidadVehiculos_Tick(object sender, EventArgs e)
        {
            Logica.Cantidades.CantidadVehiculos instanciaContador = new Logica.Cantidades.CantidadVehiculos();
            cantidadTotalVehiculos = instanciaContador.cantidadVehiculo();
            cantidadTotalFiltrada = instanciaContador.cantidadVehiculoFiltrado(tipoVehiculo);
            cantidadVehiculos.Text = "Cantidad Vehiculos: " + cantidadTotalVehiculos.ToString();
        }

        private void flowLayoutPanelContenedorPP_ControlRemoved(object sender, ControlEventArgs e)
        {
            llamarAlListarVehiuclos();
        }
    }
}
