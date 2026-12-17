using AIO_Parking.GUI.ControlUsuarios.Plazas;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class Plazas : Form
    {
        #region Código bordes redondeados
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
        #endregion

        private AIO_Parking_Principal formPrincipal; // Agregar esta variable
        public Plazas(AIO_Parking_Principal formPrincipal)
        {
            InitializeComponent();
            InitializeComponentPersonalziado();

            PPPlantaBaja plantaBaja = new PPPlantaBaja(formPrincipal);
            AgregarControlUsuario(plantaBaja);
            this.formPrincipal = formPrincipal;

        }

        #region Component Personalizado
        private void InitializeComponentPersonalziado()
        {

            panelPB.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelPB.Width, panelPB.Height, 5, 5));
            panelP1.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelPB.Width, panelP1.Height, 5, 5));
            panelP2.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelPB.Width, panelP2.Height, 5, 5));

        }
        #endregion

        private void AgregarControlUsuario(UserControl uControl)
        {
            uControl.Dock = DockStyle.Fill;
            panelContenedor.Controls.Clear();
            panelContenedor.Controls.Add(uControl);
            uControl.BringToFront();

        }



        #region FechaActual
        private void timerFechaActual_Tick(object sender, EventArgs e)
        {
            lblFechaActual.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
        }
        #endregion

        #region MouseEvents PB

        private void botonRedondeadosPlantaBaja_MouseClick(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Left)
            {
                panelPB.Visible = true;
                panelP1.Visible = false;
                panelP2.Visible = false;

                PPPlantaBaja plantaBaja = new PPPlantaBaja(formPrincipal);
                AgregarControlUsuario(plantaBaja);
            }

        }

        private void botonRedondeadosPlantaBaja_MouseLeave(object sender, EventArgs e)
        {
            // panelPB.Visible = false;
        }

        private void botonRedondeadosPlantaBaja_MouseEnter(object sender, EventArgs e)
        {
            //  panelPB.Visible = true;
            // panelP1.Visible = false;
            // panelP2.Visible = false;
        }
        #endregion

        #region MouseEvents Piso1
        private void botonRedondeadosPiso1_MouseClick(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Left)
            {
                panelPB.Visible = false;
                panelP1.Visible = true;
                panelP2.Visible = false;

                PPPiso1 piso1 = new PPPiso1(formPrincipal);
                AgregarControlUsuario(piso1);
            }
        }

        private void botonRedondeadosPiso1_MouseEnter(object sender, EventArgs e)
        {
            // panelP1.Visible = true;
        }

        private void botonRedondeadosPiso1_MouseLeave(object sender, EventArgs e)
        {
            // panelP1.Visible = false;
        }
        #endregion

        #region MouseEvents Piso2
        private void botonRedondeadosPiso2_MouseClick(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Left)
            {
                panelPB.Visible = false;
                panelP2.Visible = true;
                panelP1.Visible = false;
                PPPiso2 piso2 = new PPPiso2(formPrincipal);
                AgregarControlUsuario(piso2);
            }
        }

        private void botonRedondeadosPiso2_MouseEnter(object sender, EventArgs e)
        {

            //panelP2.Visible = true;
        }

        private void botonRedondeadosPiso2_MouseLeave(object sender, EventArgs e)
        {
            // panelP2.Visible = false;
        }
        #endregion
    }

}

