using DTO.ObjetosDTO;
using Logica.Cache;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios.Carrito
{
    public partial class PPCarrito : UserControl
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

        private int valorActual = 0;

        public PPCarrito()
        {
            InitializeComponent();
            InitializeComponentPersonalizado();
        }


        #region Init Personalizado
        private void InitializeComponentPersonalizado()
        {
            //Bordes redondos
            this.BorderStyle = BorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelContenedor.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedor.Width, panelContenedor.Height, 10, 10));

        }
        #endregion


        #region Get & Set
        string matriculaCarrito;
        int precioTotal;
        public string MatriculaCarrito
        {
            get
            {
                return textBoxBordesRedondeadosMatricula.Textos;
            }

            set
            {
                textBoxBordesRedondeadosMatricula.Textos = value;
            }
        }

        public int PrecioTotal
        {
            get
            {
                return Convert.ToInt32(lblPrecioTotal.Text);
            }

            set
            {
                lblPrecioTotal.Text = value.ToString();
            }
        }

        public void cargarArticulos()
        {
            panelContenedor.Controls.Clear();
            CacheCarrito instancia = CacheCarrito.Instance;
            if (instancia.ObtenerNeumaticos() != null)
            {
                PPCanastaArticulos pPCanastaArticulos = new PPCanastaArticulos();

                foreach (NeumaticoDTO neumatico in instancia.ObtenerNeumaticos())
                {
                    pPCanastaArticulos.IdArticulo = neumatico.IdNeumatico;
                    pPCanastaArticulos.MarcaNeumatico = neumatico.Marca;
                    pPCanastaArticulos.Modelo = neumatico.Modelo;
                    pPCanastaArticulos.Precio = neumatico.Servicio.PrecioServicio;
                    pPCanastaArticulos.CantidadNeumaticos = neumatico.Stock;
                    precioTotal = neumatico.Servicio.PrecioServicio;
                    panelContenedor.Controls.Add(pPCanastaArticulos);
                }

                this.PrecioTotal = precioTotal;
            }
        }
        #endregion

        private void botonRedondeadosCancelado_MouseClick(object sender, MouseEventArgs e)
        {
            this.Hide();
        }
    }
}
