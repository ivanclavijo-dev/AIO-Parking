using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AIO_Parking.GUI
{
    public partial class PantallaCarga : Form
    {
        private int velocidadPanel = 5;  // Cantidad de píxeles que el panel avanza en cada tick.
        private int posicionPanel = 0;  // Posición actual del panel en la barra.
        private int cantidadVueltas = 0;  // Cantidad de vueltas que ha dado el panel.
        private int vueltasTotales = 3;  // Número total de vueltas que debe dar el panel.
        int cont = 0; //contador para la opacidad

        #region Code Bordes redondeados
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
        public PantallaCarga()
        {
            InitializeComponent();
            InitializeComponentMainPersonalizado();


        }

        private async void InitializeComponentMainPersonalizado()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelContenedorProgressBar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedorProgressBar.Width, panelContenedorProgressBar.Height, 5, 5));
            panelProgressBar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelProgressBar.Width, panelProgressBar.Height, 5, 5));
            await Task.Delay(1000); //Es un un delay para que el timer de la progress bar no funcione hasta que la pantalla se muestra, recien ahi carga
            timerProgressBar.Start();
        }

        private void timerProgressBar_Tick(object sender, EventArgs e)
        {
            // Mueve el panel hacia la derecha.
            posicionPanel += velocidadPanel;

            // Si el panel alcanza el borde derecho del contenedor.
            if (posicionPanel >= panelContenedorProgressBar.Width)
            {
                // Reinicia la posición del panel para que parezca un ciclo continuo.
                posicionPanel = -panelProgressBar.Width;  // Lo posiciona justo fuera de la vista a la izquierda.
                cantidadVueltas++;  // Cuenta una vuelta.
            }

            // Actualiza la posición del panel.
            panelProgressBar.Left = posicionPanel;

            // Luego de dar las vueltas que le indiquemos, detiene el temporizador.
            if (cantidadVueltas >= vueltasTotales)
            {
                timerProgressBar.Stop();
                timerFadeOut.Start();
                Login login = new Login();
                this.Hide();
                login.Show();

            }
        }


        private void timerFadein_Tick(object sender, EventArgs e)
        {

            if (this.Opacity < 1) //esto equivale a un 100 %, si la opacidad es menor al 100%
                                  //el form comienza con 0% desde el inicio
                this.Opacity += 0.05; //entonces la opacidad va aumentando de a 0.05%
            cont += 1; //indica las vueltas
            if (cont == 100) //Esto indica que una vez que el contador llegue al 100, la opacidad no aumenta más y se detiene 
            {
                timerFadein.Stop();
            }

        }

        private void PantallaCarga_Load(object sender, EventArgs e)
        {
            this.Opacity = 0.0; //esto es para controlar que el form este en una opacidad 0
            timerFadein.Start();
        }

        private void timerFadeOut_Tick(object sender, EventArgs e)
        {
            this.Opacity -= 0.1;
            if (this.Opacity == 0)
            {
                timerFadeOut.Stop();
            }
        }
    }

}
