using AIO_Parking.GUI.ControlUsuarios;
using AIO_Parking.GUI.ControlUsuarios.PPBarraBusqueda;
using DTO.ObjetosDTO;
using System;
using System.Collections.Generic;
//using AIO_Parking.GUI.Filtros;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace AIO_Parking.GUI.vistas
{

    public partial class Usuarios : Form
    {
        private AIO_Parking_Principal AIOprincipal;
        private bool esFiltrar = false;
        private int tipoEmpleado = -1;
        private int paginaActual = 0;
        private int totalUsuarios = 0;
        private int totalUsuariosFiltrados = 0;

        private PPBarraBusqueda barraBusqueda; // Agregamos referencia al control

        public Usuarios(AIO_Parking_Principal aio)
        {
            InitializeComponent();

            //Hacemos invisible el panel
            ppFiltroUsuario.Visible = false;

            AIOprincipal = aio;
            this.Shown += async (s, e) => await CargarUsuariosAsync();
            timerCantidadTotal.Start();
            this.Load += new EventHandler(Usuarios_Load);
            // Suscribimos al evento de la barra de búsqueda que está en AIOPrincipal
            {
                // AIOprincipal.PPBarraBusqueda.MouseClick += BarraBusqueda_MouseClick;
            }

        }

        private void BarraBusqueda_MouseClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show("dkljasdlkajksl");
        }




        // Método asincrónico para cargar los usuarios
        private async Task CargarUsuariosAsync()
        {
            await listarUsuariosAsync();

        }

        #region Método ListarUsuarios
        //Metodo que pide todos los usuarios sin filtros especificos
        private async Task listarUsuariosAsync()
        {
            Logica.PP.LogicaListarUsuarios conexionLogicaPP = new Logica.PP.LogicaListarUsuarios();
            List<UsuarioDTO> listaUsuariosDTO = await Task.Run(() => conexionLogicaPP.obtenerListaDeUsuarios(0));
            foreach (UsuarioDTO usuarioDTO in listaUsuariosDTO)
            {
                CargarPanelesPersonalizados(usuarioDTO);
                // Permite que la UI se actualice después de cada adición
                await Task.Delay(001);
                flowLayoutPanelContenedorPP.Refresh();
            }
        }
        #endregion

        #region Método CargarPP
        //Metodo que crea y llena los PP para despues agregarlos, reutilizenlo para cualquier filtro o busqueda
        private void CargarPanelesPersonalizados(UsuarioDTO usuarioDTO)
        {
            PPUsuarios ppUsuario = new PPUsuarios(AIOprincipal);
            ppUsuario.UsuarioDTO = usuarioDTO;
            ppUsuario.CedulaUsuario = usuarioDTO.Cedula;
            ppUsuario.NombreCompletoUsuario = usuarioDTO.Nombre + " " + usuarioDTO.Apellido;
            ppUsuario.Usuario = usuarioDTO.Usuario;
            ppUsuario.TipoUsuario = usuarioDTO.TipoEmpleado;
            flowLayoutPanelContenedorPP.Controls.Add(ppUsuario);
        }
        #endregion

        #region Evento Load

        private void Usuarios_Load(object sender, EventArgs e)
        {
            ppFiltroUsuario.botonRedondeadosAplicarFiltro.MouseClick += botonRedondeadosAplicarFiltro_MouseClick;
            ppFiltroUsuario.botonRedondeadosCancelarFiltro.MouseClick += BotonRedondeadosCancelarFiltro_MouseClick;

        }

        #endregion

        #region Evento MouseClickCancelarF
        private void BotonRedondeadosCancelarFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            esFiltrar = false;
            tipoEmpleado = 0;
            llamarAlListarUsuarios();
        }
        #endregion

        #region Timer Fecha y Hora

        private void timerFechaActual_Tick(object sender, EventArgs e)
        {
            lblFechaActual.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
        }
        #endregion

        #region Evento MouseClick Filtro y ubicación del mismo
        private void botonRedondeadosFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Alternar la visibilidad usando directamente la propiedad Visible
                if (ppFiltroUsuario.Visible)
                {
                    ppFiltroUsuario.Visible = false;
                }
                else
                {
                    ppFiltroUsuario.Visible = true;

                    // Configura la posición del panel justo debajo del botón
                    Point posicionBoton = botonRedondeadosFiltro.PointToScreen(Point.Empty);
                    Point posicionForm = this.PointToClient(posicionBoton);
                    ppFiltroUsuario.Location = new Point(posicionForm.X - 110, posicionForm.Y + botonRedondeadosFiltro.Height + 5);
                }

            }
        }
        #endregion

        #region Evento MouseClickAñadir
        private void botonRedondeadosAñadir_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                AltaUsuario altaUsuario = new AltaUsuario(AIOprincipal);
                AIOprincipal.abrirForm(altaUsuario);
            }

        }
        #endregion

        #region Evento MouseClickAplicarF
        private void botonRedondeadosAplicarFiltro_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (ppFiltroUsuario.IsCheckedGerente)
                {
                    esFiltrar = true;
                    paginaActual = 0;
                    tipoEmpleado = 0;
                    llamarAlListarUsuarios();
                }
                else if (ppFiltroUsuario.IsCheckedJefeServicio)
                {
                    esFiltrar = true;
                    paginaActual = 0;
                    tipoEmpleado = 1;
                    llamarAlListarUsuarios();
                }
                else if (ppFiltroUsuario.IsCheckedEjecutivoServicio)
                {
                    esFiltrar = true;
                    paginaActual = 0;
                    tipoEmpleado = 2;
                    llamarAlListarUsuarios();
                }
                else
                {
                    esFiltrar = true;
                    paginaActual = 0;
                    tipoEmpleado = 3;
                    llamarAlListarUsuarios();
                }
            }
        }

        private void llamarAlListarUsuarios()
        {
            //Limpio todos los contenedores de PP
            flowLayoutPanelContenedorPP.ControlRemoved -= flowLayoutPanelContenedorPP_ControlRemoved;
            flowLayoutPanelContenedorPP.Controls.Clear();
            flowLayoutPanelContenedorPP.Refresh();
            flowLayoutPanelContenedorPP.ControlRemoved += flowLayoutPanelContenedorPP_ControlRemoved;
            List<UsuarioDTO> listaUsuariosDTO;

            Logica.PP.LogicaListarUsuarios conexionLogicaPP = new Logica.PP.LogicaListarUsuarios();
            if (esFiltrar)
            {
                listaUsuariosDTO = conexionLogicaPP.obtenerFiltroDeUsuario(tipoEmpleado, paginaActual);
            }
            else
            {
                listaUsuariosDTO = conexionLogicaPP.obtenerListaDeUsuarios(paginaActual);
            }

            foreach (UsuarioDTO usuarioDTO in listaUsuariosDTO)
            {
                CargarPanelesPersonalizados(usuarioDTO);
            }
        }
        #endregion

        #region Evento MouseClick Cambiar Pagina
        private void botonRedondeadosSiguiente_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (esFiltrar)
                {
                    if (totalUsuariosFiltrados > 5 && totalUsuariosFiltrados > (paginaActual + 1) * 5)
                    {
                        paginaActual++;
                        llamarAlListarUsuarios();
                    }
                }
                else
                {
                    if (totalUsuarios > 5 && totalUsuarios > (paginaActual + 1) * 5)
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
        #endregion

        #region Timer para cantidad de clientes
        private void timerCantidadTotal_Tick(object sender, EventArgs e)
        {
            Logica.Cantidades.CantidadUsuarios instanciaCantidadUsuarios = new Logica.Cantidades.CantidadUsuarios();
            totalUsuarios = instanciaCantidadUsuarios.contarUsuarios();
            totalUsuariosFiltrados = instanciaCantidadUsuarios.contarUsuariosFiltrados(tipoEmpleado);
            cantidadUsuarios.Text = "Cantidad Usuarios: " + totalUsuarios.ToString();
        }
        #endregion


        private void flowLayoutPanelContenedorPP_ControlRemoved(object sender, ControlEventArgs e)
        {
            llamarAlListarUsuarios();
        }


    }
}
