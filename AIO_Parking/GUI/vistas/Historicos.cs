using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class Historicos : Form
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
        public Historicos(AIO_Parking_Principal AIOprincipal)
        {
            InitializeComponent();
            initComponentHistorico();
            this.AIOprincipal = AIOprincipal;

        }
        private void initComponentHistorico()
        {
            //Bordes redondeados         

            panelHistoricoServicios.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelHistoricoServicios.Width, panelHistoricoServicios.Height, 15, 15));
            panelHistoricoClientes.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelHistoricoClientes.Width, panelHistoricoClientes.Height, 15, 15));
            panelHistoricoVehiculos.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelHistoricoVehiculos.Width, panelHistoricoVehiculos.Height, 15, 15));
            panelHistoricoFactura.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelHistoricoFactura.Width, panelHistoricoFactura.Height, 15, 15));

            panelBorde.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBorde.Width, panelBorde.Height, 15, 15));
            panelBorde2.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBorde2.Width, panelBorde2.Height, 15, 15));
            panelBorde3.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBorde3.Width, panelBorde3.Height, 15, 15));
            panelBorde4.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBorde4.Width, panelBorde4.Height, 15, 15));



        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Historicos_Load(object sender, EventArgs e)
        {

        }

        private void lblDescripcionClientes_Click(object sender, EventArgs e)
        {

        }

        private void timerFechaActual_Tick(object sender, EventArgs e)
        {
            lblFechaActual.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
        }

        private void botonRedondeados1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                HistoricoServicios historicoServicios = new HistoricoServicios(this.AIOprincipal);
                AIOprincipal.abrirForm(historicoServicios);
            }
        }

        private void botonRedondeados2_Click(object sender, EventArgs e)
        {

        }

        private void botonRedondeadosVerHC_MouseClick(object sender, MouseEventArgs e)
        {
            HistoricoClientes historicoClientes = new HistoricoClientes(this.AIOprincipal);
            AIOprincipal.abrirForm(historicoClientes);
        }

        private void botonRedondeadosVerHV_MouseClick(object sender, MouseEventArgs e)
        {
            HistoricoVehiculos historicovehiculos = new HistoricoVehiculos(this.AIOprincipal);
            AIOprincipal.abrirForm(historicovehiculos);
        }

        private void botonRedondeadosVerHF_MouseClick(object sender, MouseEventArgs e)
        {
            HistoricoFacturacion historicoFacturacion = new HistoricoFacturacion(this.AIOprincipal);
            AIOprincipal.abrirForm(historicoFacturacion);
        }
    }
}
