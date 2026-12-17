using AIO_Parking.GUI.Notificaciones;
using AIO_Parking.GUI.vistas;
using Logica.Cache;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios
{
    #region Efecto Bordes Redondeados
    public partial class PPNeumaticos : UserControl
    {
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

        private AIO_Parking_Principal AIOPrincipal;
        private int disponibilidad;

        #region Constructores principales
        public PPNeumaticos(AIO_Parking_Principal AIOPrincipal)
        {
            InitializeComponent();
            InitializeComponentPPNeumaticos();
            this.AIOPrincipal = AIOPrincipal;
        }
        #endregion

        #region InitComponent Personalizado
        private void InitializeComponentPPNeumaticos()
        {

            pictureBoxNeumaticos.SizeMode = PictureBoxSizeMode.StretchImage;

            //Bordes redondeados
            this.BorderStyle = BorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelContenedorDatosNeumaticos.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedorDatosNeumaticos.Width, panelContenedorDatosNeumaticos.Height, 10, 10));
            iconButtonEliminar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconButtonEliminar.Width, iconButtonEliminar.Height, 10, 10));
            iconButtonEditar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconButtonEditar.Width, iconButtonEditar.Height, 10, 10));

        }

        #endregion

        #region Getter and Setter para las propiedades
        private DTO.ObjetosDTO.NeumaticoDTO neumatico;

        public DTO.ObjetosDTO.NeumaticoDTO NeumaticoDTO
        {
            get
            {
                return neumatico;
            }
            set
            {
                neumatico = value;
            }
        }

        [Category("Propiedades Personalizadas")]
        public Image ImgNeumatico
        {
            get
            {
                return pictureBoxNeumaticos.Image;
            }

            set
            {
                pictureBoxNeumaticos.Image = value;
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
                    default:
                        lblMarca.Text = "Error";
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
        public int Rodado
        {
            get
            {
                return Convert.ToInt32(lblRodado.Text);
            }
            set
            {
                lblRodado.Text = value.ToString();
            }
        }

        [Category("Propiedades Personalizadas")]
        public int Perfil
        {
            get
            {
                return Convert.ToInt32(lblPerfil.Text);
            }
            set
            {
                lblPerfil.Text = value.ToString();
            }
        }

        [Category("Propiedades Personalizadas")]
        public int Ancho
        {
            get
            {
                return Convert.ToInt32(lblAncho.Text);
            }
            set
            {
                lblAncho.Text = value.ToString();
            }
        }

        [Category("Propiedades Personalizadas")]
        public int PrecioDolares
        {
            get
            {
                return Convert.ToInt32(lblPrecioUSD.Text);
            }
            set
            {
                lblPrecioUSD.Text = value.ToString();
            }
        }

        [Category("Propiedades Personalizadas")]
        public int StockNeumaticos
        {
            get
            {
                return Convert.ToInt32(lblStock.Text);
            }
            set
            {
                lblStock.Text = value.ToString();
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

        public int Disponibilidad
        {
            get { return disponibilidad; }
            set
            {
                disponibilidad = value;
                if (value == 1)
                {
                    lblStock.Text = "No";
                }
            }
        }
        #endregion

        #region Código de Spinner trucho
        private int contadorCantidadNeumaticos = 0;
        private void botonRedondeadosAgregar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (NeumaticoDTO.Servicio.Disponibilidad == 0)
                {
                    if (contadorCantidadNeumaticos < NeumaticoDTO.Stock)
                    {
                        contadorCantidadNeumaticos++; // Incrementa el contador
                        lblCantidad.Text = contadorCantidadNeumaticos.ToString(); // Actualiza el Label
                    }
                }
            }
        }

        private void botonRedondeadosQuitar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (NeumaticoDTO.Servicio.Disponibilidad == 0)
                {
                    if (contadorCantidadNeumaticos > 0)
                    {
                        contadorCantidadNeumaticos--; // Incrementa el contador
                        lblCantidad.Text = contadorCantidadNeumaticos.ToString(); // Actualiza el Label
                    }
                }
            }
        }
        #endregion

        private void iconButtonEliminar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                DialogResult resultado = MessageBox.Show("¿Está seguro que desea eliminar el registro?",
                    "Eliminar Registro",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Question
                    );
                if (resultado != DialogResult.Cancel)
                {
                    Logica.Bajas.LogicaBajaNeumatico bajaNeumatico = new Logica.Bajas.LogicaBajaNeumatico();
                    switch (bajaNeumatico.bajaNeumatico(NeumaticoDTO))
                    {
                        case 0:
                            MostrarPanelNotificaciones(8); //error inesperado no sabemos que sucede
                            break;
                        case 1:
                            this.Dispose();
                            MostrarPanelNotificaciones(3);//borrado correcto
                            break;
                        case 2:
                            MostrarPanelNotificaciones(7);//Error bd
                            break;
                    }
                }
                else
                {
                    MostrarPanelNotificaciones(18); //operación cancelada correctamente
                }
            }
        }

        private void MostrarPanelNotificaciones(int idError)
        {
            PopUpAll_InOne popups = new PopUpAll_InOne(AIOPrincipal, idError);
            popups.MostrarNotificacion();
        }

        private void iconButtonEditar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                AltaNeumatico vistaNeumatico = new AltaNeumatico(AIOPrincipal);
                vistaNeumatico.IdNeumatico = NeumaticoDTO.IdNeumatico;
                vistaNeumatico.IdServicio = NeumaticoDTO.Servicio.IdServicio;
                vistaNeumatico.MarcaNeumatico = NeumaticoDTO.Marca;
                vistaNeumatico.ModeloNeumatico = NeumaticoDTO.Modelo;
                vistaNeumatico.RodadoNeumatico = NeumaticoDTO.Rodado;
                vistaNeumatico.PerfilNeumatico = NeumaticoDTO.Perfil;
                vistaNeumatico.DisponibilidadNeumatico = NeumaticoDTO.Servicio.Disponibilidad;
                vistaNeumatico.AnchoNeumatico = NeumaticoDTO.Ancho.ToString();
                vistaNeumatico.PrecioNeumatico = NeumaticoDTO.Servicio.PrecioServicio.ToString();
                vistaNeumatico.CantidadNeumatico = NeumaticoDTO.Stock;
                vistaNeumatico.RutaImagen = NeumaticoDTO.RutaImagen.ToString();
                vistaNeumatico.ModoModificar = true;
                AIOPrincipal.abrirForm(vistaNeumatico);
            }
        }


        private void botonRedondeadosCarrito_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                CacheCarrito instanciaCache = CacheCarrito.Instance;
                if (NeumaticoDTO.Servicio.Disponibilidad == 0)
                {
                    instanciaCache.AgregarNeumatico(NeumaticoDTO);
                    
                }
            }
        }
    }
}
