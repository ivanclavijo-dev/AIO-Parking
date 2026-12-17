using AIO_Parking.GUI.ControlUsuarios;
using DTO.ObjetosDTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class InterfazCliente : Form
    {

        private AIO_Parking_Principal AIOprincipal;
        private int paginaActual = 0;
        private int cantidadClientesTotales = 0;
        private int cantidadClientesBuscados = 0;
        private string DatoDeBusqueda;
        private bool esBusqueda = false;

        public InterfazCliente(AIO_Parking_Principal AIOprincipal)
        {
            InitializeComponent();
            this.AIOprincipal = AIOprincipal;

            // Inicia la carga de clientes después de que el formulario se haya mostrado
            this.Shown += async (s, e) => await CargarClientesAsync();
        }

        // Método asincrónico para cargar los clientes
        private async Task CargarClientesAsync()
        {
            await ListarClientesAsync();
        }

        // Método asincrónico que pide todos los clientes sin filtros específicos
        private async Task ListarClientesAsync()
        {
            Logica.PP.LogicaListarClientes conexionLogicaPP = new Logica.PP.LogicaListarClientes();
            List<ClienteDTOCompleto> listaClientesDTO = await Task.Run(() => conexionLogicaPP.obtenerListaDeClientes(paginaActual));

            foreach (ClienteDTOCompleto clienteDTO in listaClientesDTO)
            {
                CargarPanelPersonalizado(clienteDTO);
                // Permite que la UI se actualice después de cada adición
                await Task.Delay(001);
            }
        }

        // Método que crea y llena los PP para después agregarlos
        private void CargarPanelPersonalizado(ClienteDTOCompleto clienteDTO)
        {
            PPClientes ppCliente = new PPClientes(AIOprincipal);
            ppCliente.Cliente = clienteDTO;
            ppCliente.CedulaUsuario = clienteDTO.Cedula;
            ppCliente.NombreCompletoUsuario = clienteDTO.Nombre + " " + clienteDTO.Apellido;
            ppCliente.Telefono = clienteDTO.Telefono;

            ppCliente.ImagenRuta = clienteDTO.RutaImagen;
            Console.WriteLine($"Ruta de imagen antes de asignar: {clienteDTO.RutaImagen}");

            flowLayoutPanelContenedorPP.Controls.Add(ppCliente);
        }

        private void botonRedondeadosAñadir_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                AltaCliente altaCliente = new AltaCliente(this.AIOprincipal);
                AIOprincipal.abrirForm(altaCliente);
            }
        }

        private void timerFechaActual_Tick(object sender, EventArgs e)
        {
            lblFechaActual.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
        }

        private void flowLayoutPanelContenedorPP_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblUsuario_Click(object sender, EventArgs e)
        {

        }

        private void llamarAlListarClientes()
        {
            //Limpio todos los contenedores de PP
            flowLayoutPanelContenedorPP.ControlRemoved -= flowLayoutPanelContenedorPP_ControlRemoved;
            flowLayoutPanelContenedorPP.Controls.Clear();
            flowLayoutPanelContenedorPP.Refresh();
            flowLayoutPanelContenedorPP.ControlRemoved += flowLayoutPanelContenedorPP_ControlRemoved;
            List<ClienteDTOCompleto> listaClienteDTO = new List<ClienteDTOCompleto>();

            Logica.PP.LogicaListarClientes conexionLogicaPP = new Logica.PP.LogicaListarClientes();

            if (esBusqueda)
            {
                //listaClienteDTO = conexionLogicaPP
            }
            else
            {
                listaClienteDTO = conexionLogicaPP.obtenerListaDeClientes(paginaActual);
            }

            foreach (ClienteDTOCompleto clienteDTO in listaClienteDTO)
            {
                CargarPanelPersonalizado(clienteDTO);
            }
        }

        private void botonRedondeadosPrevio_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (paginaActual > 0)
                {
                    paginaActual--;
                    llamarAlListarClientes();
                }
            }
        }

        private void botonRedondeadosSiguiente_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (esBusqueda)
                {
                    if (cantidadClientesBuscados > 5 && cantidadClientesBuscados > (paginaActual + 1) * 5)
                    {
                        paginaActual++;
                        llamarAlListarClientes();
                    }
                }
                else
                {
                    if (cantidadClientesTotales > 5 && cantidadClientesTotales > (paginaActual + 1) * 5)
                    {
                        paginaActual++;
                        llamarAlListarClientes();
                    }
                }
            }
        }

        private void timerContarClientes_Tick(object sender, EventArgs e)
        {
            Logica.Cantidades.CantidadClientes instanciaCantidadClientes = new Logica.Cantidades.CantidadClientes();
            cantidadClientesTotales = instanciaCantidadClientes.contarCliente();
            cantidadClientes.Text = "Cantidad Clientes: " + cantidadClientesTotales.ToString();
        }

        private void flowLayoutPanelContenedorPP_ControlRemoved(object sender, ControlEventArgs e)
        {
            if (flowLayoutPanelContenedorPP.Controls.Count != 0)
            {
                llamarAlListarClientes();
            }
        }
    }
}