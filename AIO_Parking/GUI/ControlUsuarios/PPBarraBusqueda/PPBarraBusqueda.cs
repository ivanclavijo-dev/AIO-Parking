using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios.PPBarraBusqueda
{
    public partial class PPBarraBusqueda : UserControl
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

        // Declara el evento
        // Evento personalizado para la búsqueda
        public event EventHandler BuscarClicked;

        public PPBarraBusqueda()
        {
            InitializeComponent();
            // Asegúrate de que este evento está conectado
            iconButtonBuscar.MouseClick += IconButtonBuscar_MouseClick;
            // Agregar el evento
            this.BorderStyle = BorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));
            iconButtonBuscar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconButtonBuscar.Width, iconButtonBuscar.Height, 10, 10));


        }

        private void IconButtonBuscar_MouseClick(object sender, MouseEventArgs e)
        {
            // Invoca el evento BuscarClicked
            BuscarClicked?.Invoke(this, EventArgs.Empty);
        }
        #region Get and Set
        private string busqueda;

        public string Busqueda
        {
            get
            {
                return textBoxBordesRedondeadosBuscar.Textos;
            }

            set
            {
                textBoxBordesRedondeadosBuscar.Textos = value;
            }
        }


        private void textBoxBordesRedondeadosBuscar_Leave(object sender, EventArgs e)
        {
            if (textBoxBordesRedondeadosBuscar.Textos == "")

                textBoxBordesRedondeadosBuscar.Textos = "Buscar";
            textBoxBordesRedondeadosBuscar.ForeColor = Color.DimGray;
        }

        private void textBoxBordesRedondeadosBuscar_Enter_1(object sender, EventArgs e)
        {
            if (textBoxBordesRedondeadosBuscar.Textos == "Buscar")
                textBoxBordesRedondeadosBuscar.Textos = "";
            textBoxBordesRedondeadosBuscar.ForeColor = Color.FromArgb(70, 80, 100);
        }

        public void iconButtonBuscar_MouseClick_1(object sender, MouseEventArgs e)
        {
         OnMouseClick(e);   
        }
    }
}
#endregion
