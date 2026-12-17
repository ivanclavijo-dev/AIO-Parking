using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{

    public partial class MenuPerfil : Form
    {
        private AIO_Parking_Principal aioparking;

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

        #region Constructores principales de la vista
        public MenuPerfil(AIO_Parking_Principal aioparking)
        {
            InitializeComponent();
            InitializeComponentPPMenuPerfil();
            this.aioparking = aioparking;
        }
        #endregion

        #region InitComponent Personalizado
        private void InitializeComponentPPMenuPerfil()
        {


            //Bordes redondos del Frame Principal
            this.FormBorderStyle = FormBorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelBordeExterno.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBordeExterno.Width, panelBordeExterno.Height, 10, 10));
            panelBordeInterno.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBordeInterno.Width, panelBordeInterno.Height, 10, 10));

        }

        #endregion

        #region Eventos Mouse CLick
        private void iconBtnCerrarSesion_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                aioparking.cerrarForm();
            }
        }
        #endregion



    }
}
