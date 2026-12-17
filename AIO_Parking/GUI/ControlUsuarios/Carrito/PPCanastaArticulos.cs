using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios.Carrito
{
    public partial class PPCanastaArticulos : UserControl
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
        public PPCanastaArticulos()
        {
            InitializeComponent();
            InitializeComponentPP();
        }

        #region InitPersonalizado
        private void InitializeComponentPP()
        {
            this.BorderStyle = BorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelContenedor.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedor.Width, panelContenedor.Height, 10, 10));
            panelBordeCantidad.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBordeCantidad.Width, panelBordeCantidad.Height, 10, 10));
            panelCantidad.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelCantidad.Width, panelCantidad.Height, 10, 10));

        }
        #endregion

        #region Getter and Setter para las propiedades
        [Category("Propiedades Personalizadas")]
        private int idArticulo;
        public int IdArticulo
        {
            get
            {
                return idArticulo;
            }

            set
            {
                idArticulo = value;
            }
        }


        [Category("Propiedades Personalizadas")]
        public int MarcaNeumatico
        {
            get
            {
                return -1;
            }
            set
            {
                switch (value)
                {
                    case 0:
                        lblMarca.Text = "Pirelli";
                        break;
                    case 1:
                        lblMarca.Text = "Michelin";
                        break;
                    case 2:
                        lblMarca.Text = "Bridgestone";
                        break;
                }
            }

        }

        [Category("Propiedades Personalizadas")]
        public string Modelo
        {
            get
            {
                return lblModelo.Text;
            }
            set
            {
                lblModelo.Text = value;
            }
        }


        [Category("Propiedades Personalizadas")]
        public int Precio
        {
            get
            {
                return Convert.ToInt32(lblPrecio.Text);
            }
            set
            {
                lblPrecio.Text = value.ToString();
            }
        }


        [Category("Propiedades Personalizadas")]
        public int CantidadNeumaticos
        {
            get
            {
                return Convert.ToInt32(lblCantidad.Text);
            }
            set
            {
                lblCantidad.Text = value.ToString();
            }
        }
        #endregion

        #region Código de Spinner trucho
        private int contadorCantidadNeumaticos = 0;

        private void botonRedondeadosQuitar_MouseClick_1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (contadorCantidadNeumaticos > 0)
                {
                    contadorCantidadNeumaticos--; // Incrementa el contador
                    lblCantidad.Text = contadorCantidadNeumaticos.ToString(); // Actualiza el Label
                }
            }

        }

        private void botonRedondeadosAgregar_MouseClick_1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (contadorCantidadNeumaticos < CantidadNeumaticos)
                {
                    contadorCantidadNeumaticos++; // Incrementa el contador
                    lblCantidad.Text = contadorCantidadNeumaticos.ToString(); // Actualiza el Label
                }
            }
        }

        #endregion

        #region OtrosEventosMouseClick
        private void iconButtonEliminar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
            }

        }
        #endregion
    }
}
