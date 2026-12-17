using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class Home : Form
    {
        private AIO_Parking_Principal AIOprincipal;

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
          (
              int nbordeIzquierdo,  // x-coordinate of upper-left corner
              int nbordeSuperior,  // y-coordinate of upper-left corner
              int nbordeDerecho,  // x-coordinate of lower-right corner
              int nbordeInferior, // y-coordinate of lower-right corner
              int nWidthEllipse, // altura del ellipse
              int nHeightEllipse // ancho del elipse
          );
        public Home(AIO_Parking_Principal AIOprincipal)
        {
            InitializeComponent();
            InitComponentVista();
            this.AIOprincipal = AIOprincipal;
        }



        private void InitComponentVista()
        {
            //Bordes redondos del Paneles
            //panelCarruselHome.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelCarruselHome.Width, panelCarruselHome.Height, 15, 15));



            panelContenedorBienvenido.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedorBienvenido.Width, panelContenedorBienvenido.Height, 5, 5));
            panelContenedorRegistros.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedorRegistros.Width, panelContenedorRegistros.Height, 5, 5));
            // panelRegistroServicios.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelRegistroServicios.Width, panelRegistroServicios.Height, 10, 10));

            //  panelBorde3.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBorde3.Width, panelBorde3.Height, 10, 10));


            /*panelAltaUsuarios.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelAltaUsuarios.Width, panelAltaUsuarios.Height, 15, 15));
            panelAltaCliente.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelAltaCliente.Width, panelAltaCliente.Height, 15, 15));
            panelAltaFacturacion.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelAltaCliente.Width, panelAltaCliente.Height, 15, 15));
            panelMenu1.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelMenu1.Width, panelMenu1.Height, 15, 15));
            panelMenu2.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelMenu2.Width, panelMenu2.Height, 15, 15));
            panelMenu3.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelMenu3.Width, panelMenu3.Height, 15, 15));
            panelParkingAutos.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelParkingAutos.Width, panelParkingAutos.Height, 15, 15));
            panelBusqueda.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBusqueda.Width, panelBusqueda.Height, 15, 15));


            panelParkingMoto.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelParkingMoto.Width, panelParkingMoto.Height, 15, 15));
            panelLavado.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelLavado.Width, panelLavado.Height, 15, 15));
            panelAlineacion.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelAlineacion.Width, panelAlineacion.Height, 15, 15));
            panelNeumatico.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelNeumatico.Width, panelNeumatico.Height, 15, 15));
        */
        }

        private void panelContenedorVistaHome_Paint(object sender, PaintEventArgs e)
        {


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timerFechaActual_Tick(object sender, EventArgs e)
        {
            lblFechaActual.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
        }


        private void botonRedondeadosServicios_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Servicios servicio = new Servicios(this.AIOprincipal);
                AIOprincipal.abrirForm(servicio);
            }
        }

        private void botonRedondeadosNeumáticos_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Neumáticos neumatico = new Neumáticos(this.AIOprincipal);
                AIOprincipal.abrirForm(neumatico);
            }
        }

        private void botonRedondeadosHistoricos_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Historicos historico = new Historicos(this.AIOprincipal);
                AIOprincipal.abrirForm(historico);
            }
        }

        private void botonRedondeadosEstadisticas_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Estadisticas estadistica = new Estadisticas(this.AIOprincipal);
                AIOprincipal.abrirForm(estadistica);
            }
        }
    }
}
