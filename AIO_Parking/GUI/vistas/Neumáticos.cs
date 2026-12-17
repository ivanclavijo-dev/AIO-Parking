using AIO_Parking.GUI.ControlUsuarios;
using DTO.ObjetosDTO;
using Logica.Validacion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class Neumáticos : Form
    {
        private AIO_Parking_Principal AIOprincipal;
        private int numeroPagina = 0;
        private int cantidadDeNeumaticos = 0;
        private int cantidadDeNeumaticosFiltro = 0;
        private int tipoFiltrado = 0; //0 es no filtro, 1 es filtro por marca, 2 es filtro por disponibilidad y 3 es filtro por rango de precio
        private int disponibilidadBuscada;
        private int marcaBuscada;
        private int precioMinimo;
        private int precioMaximo;

        public Neumáticos(AIO_Parking_Principal AIOprincipal)
        {
            InitializeComponent();
            this.AIOprincipal = AIOprincipal;
            ppFiltroNeumatico.Visible = false;
            this.Shown += async (s, e) => await CargarNeumaticosAsync();
        }

        // Método asincrónico para cargar los neumaticos
        private async Task CargarNeumaticosAsync()
        {
            await listarNeumaticosAsync();
        }

        //Metodo que pide todos los neumaticos sin filtros especificos
        private async Task listarNeumaticosAsync()
        {
            Logica.PP.LogicaListarNeumaticos conexionLogicaPP = new Logica.PP.LogicaListarNeumaticos();
            List<NeumaticoDTO> listaNeumaticosDTO = await Task.Run(() => conexionLogicaPP.obtenerListaDeNeumaticos(numeroPagina));
            foreach (NeumaticoDTO neumaticoDTO in listaNeumaticosDTO)
            {
                CargarPanelesPersonalizados(neumaticoDTO);
                // Permite que la UI se actualice después de cada adición
                await Task.Delay(1);
            }
        }

        //Metodo que crea y llena los PP para despues agregarlos, reutilizenlo para cualquier filtro o busqueda
        private void CargarPanelesPersonalizados(NeumaticoDTO neumaticoDTO)
        {
            PPNeumaticos ppNeumaticos = new PPNeumaticos(AIOprincipal);
            ppNeumaticos.NeumaticoDTO = neumaticoDTO;
            ppNeumaticos.MarcaNeumatico = neumaticoDTO.Marca;
            ppNeumaticos.Rodado = neumaticoDTO.Rodado;
            ppNeumaticos.Perfil = neumaticoDTO.Perfil;
            ppNeumaticos.Ancho = neumaticoDTO.Ancho;
            ppNeumaticos.PrecioDolares = neumaticoDTO.Servicio.PrecioServicio;
            ppNeumaticos.StockNeumaticos = neumaticoDTO.Stock;
            ppNeumaticos.Disponibilidad = neumaticoDTO.Servicio.Disponibilidad;
            flowLayoutPanelContenedorPP.Controls.Add(ppNeumaticos);
        }

        private void botonRedondeadosAñadir_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (e.Button == MouseButtons.Left)
                {

                    AltaNeumatico altaNeumatico = new AltaNeumatico(this.AIOprincipal);
                    AIOprincipal.abrirForm(altaNeumatico);

                }
            }
        }

        private void timerFechaActual_Tick(object sender, EventArgs e)
        {
            lblFechaActual.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
        }

        private void cantidadNeumaticos_Click(object sender, EventArgs e)
        {

        }

        private void Neumáticos_Load(object sender, EventArgs e)
        {

            ppFiltroNeumatico.botonRedondeadosAplicarFiltro.MouseClick += BotonRedondeadosAplicarFiltro_MouseClick;
            ppFiltroNeumatico.botonRedondeadosCancelarFiltro.MouseClick += BotonRedondeadosCancelarFiltro_MouseClick;
        }

        private void BotonRedondeadosCancelarFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            tipoFiltrado = 0;
            llamarAlListarNeumatico();
        }

        private void BotonRedondeadosAplicarFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ValidacionesGenerales validaciones = new ValidacionesGenerales();
                if (validaciones.validarNumeros(ppFiltroNeumatico.PrecioMinimo) && validaciones.validarNumeros(ppFiltroNeumatico.PrecioMaximo))
                {
                    ppFiltroNeumatico.DesclickearOtrosChecksBox(null);
                    tipoFiltrado = 3;
                    precioMinimo = Convert.ToInt32(ppFiltroNeumatico.PrecioMinimo);
                    precioMaximo = Convert.ToInt32(ppFiltroNeumatico.PrecioMaximo);
                }
                else
                {
                    //No se ingreso rango de precio valido
                    tipoFiltrado = 0;
                }

                if (ppFiltroNeumatico.IsCheckedPirelli)
                {
                    tipoFiltrado = 1;
                    marcaBuscada = 0;
                }
                else if (ppFiltroNeumatico.IsCheckedMichelin)
                {
                    tipoFiltrado = 1;
                    marcaBuscada = 1;
                }
                else if (ppFiltroNeumatico.IsCheckedBridgestone)
                {
                    tipoFiltrado = 1;
                    marcaBuscada = 2;
                }

                if (ppFiltroNeumatico.IsCheckedDisponible)
                {
                    tipoFiltrado = 2;
                    disponibilidadBuscada = 0;
                }
                else if (ppFiltroNeumatico.IsCheckedNoDisponible)
                {
                    tipoFiltrado = 2;
                    disponibilidadBuscada = 1;
                }

                numeroPagina = 0;
                llamarAlListarNeumatico();
            }
        }

        private void llamarAlListarNeumatico()
        {
            //Limpio todos los contenedores de PP
            flowLayoutPanelContenedorPP.ControlRemoved -= flowLayoutPanelContenedorPP_ControlRemoved;
            flowLayoutPanelContenedorPP.Controls.Clear();
            flowLayoutPanelContenedorPP.Refresh();
            flowLayoutPanelContenedorPP.ControlRemoved += flowLayoutPanelContenedorPP_ControlRemoved;
            List<NeumaticoDTO> listaNeumaticos = null;

            Logica.PP.LogicaListarNeumaticos instanciaListar = new Logica.PP.LogicaListarNeumaticos();
            switch (tipoFiltrado)
            {
                case 0:

                    listaNeumaticos = instanciaListar.obtenerListaDeNeumaticos(numeroPagina);
                    break;
                case 1:
                    listaNeumaticos = instanciaListar.filtrarNeumaticoMarca(numeroPagina, marcaBuscada);
                    break;
                case 2:
                    listaNeumaticos = instanciaListar.filtrarNeumaticoDisponibilidad(numeroPagina, disponibilidadBuscada);
                    break;
                case 3:
                    listaNeumaticos = instanciaListar.filtrarNeumaticoRangoPrecio(numeroPagina, precioMinimo, precioMaximo);
                    break;
            }

            foreach (NeumaticoDTO neumatcioDTO in listaNeumaticos)
            {
                CargarPanelesPersonalizados(neumatcioDTO);
            }
        }

        private void botonRedondeadosFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Alternar la visibilidad usando directamente la propiedad Visible
                if (ppFiltroNeumatico.Visible)
                {
                    ppFiltroNeumatico.Visible = false;
                }
                else
                {
                    ppFiltroNeumatico.Visible = true;

                    // Configura la posición del panel justo debajo del botón
                    Point posicionBoton = botonRedondeadosFiltro.PointToScreen(Point.Empty);
                    Point posicionForm = this.PointToClient(posicionBoton);
                    ppFiltroNeumatico.Location = new Point(posicionForm.X - 90, posicionForm.Y + botonRedondeadosFiltro.Height + 5);
                }

            }
        }

        private void timerNeumaticos_Tick(object sender, EventArgs e)
        {
            Logica.Cantidades.CantidadNeumaticos instanciaContarNeumatico = new Logica.Cantidades.CantidadNeumaticos();
            cantidadDeNeumaticos = instanciaContarNeumatico.cantidadDeNeumaticos();
            lblCantidadNeumaticos.Text = "Cantidad de neumáticos: " + cantidadDeNeumaticos;
            switch (tipoFiltrado)
            {
                case 1:
                    cantidadDeNeumaticosFiltro = instanciaContarNeumatico.cantidadDeNeumaticosMarca(marcaBuscada);
                    break;
                case 2:
                    cantidadDeNeumaticosFiltro = instanciaContarNeumatico.cantidadDeNeumaticosDisponibilidad(disponibilidadBuscada);
                    break;
                case 3:
                    cantidadDeNeumaticosFiltro = instanciaContarNeumatico.cantidadDeNeumaticosPrecio(precioMinimo, precioMaximo);
                    break;
            }
        }

        private void botonRedondeadosSiguiente_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (tipoFiltrado != 0)
                {
                    if (cantidadDeNeumaticosFiltro > 4 && cantidadDeNeumaticosFiltro > (numeroPagina + 1) * 4)
                    {
                        numeroPagina++;
                        llamarAlListarNeumatico();
                    }
                }
                else
                {
                    if (cantidadDeNeumaticos > 4 && cantidadDeNeumaticos > (numeroPagina + 1) * 4)
                    {
                        numeroPagina++;
                        llamarAlListarNeumatico();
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
                    llamarAlListarNeumatico();
                }
            }
        }

        private void flowLayoutPanelContenedorPP_ControlRemoved(object sender, ControlEventArgs e)
        {
            llamarAlListarNeumatico();
        }
    }
}
