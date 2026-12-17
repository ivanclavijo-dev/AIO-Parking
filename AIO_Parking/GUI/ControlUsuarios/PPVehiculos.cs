using AIO_Parking.GUI.Notificaciones;
using AIO_Parking.GUI.vistas;
using DTO.ObjetosDTO;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios
{
    public partial class PPVehiculos : UserControl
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
        private AIO_Parking_Principal AIOprincipal;
        private VehiculoDTO vehiculo;

        public PPVehiculos(AIO_Parking_Principal aio)
        {
            InitializeComponent();
            InitializeComponentPPHistoricoVehiculosPesonalizado();
            AIOprincipal = aio;
        }

        #region InitComponent Personalizado
        private void InitializeComponentPPHistoricoVehiculosPesonalizado()
        {
            //------------------ Instrucciones para el efecto del panel ----------------------------
            //Invisibilidad de paneles
            panelBordeSeleccionado.Visible = false;

            //Guardo Tamaños por defecto
            tamañoOriginalWidth = panelContenedorDatos.Width;
            tamañoOriginalHeight = panelContenedorDatos.Height;

            //Locación por defecto del panel
            posicionOriginalXY = panelContenedorDatos.Location;
            //---------------------------------------------


            //Bordes redondos del Frame Principal
            this.BorderStyle = BorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelContenedorDatos.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedorDatos.Width, panelContenedorDatos.Height, 10, 10));
            iconButtonFactura.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconButtonFactura.Width, iconButtonFactura.Height, 10, 10));

            iconButtonEditar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconButtonEditar.Width, iconButtonEditar.Height, 10, 10));
            iconButtonEliminar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconButtonEliminar.Width, iconButtonEliminar.Height, 10, 10));
        }
        #endregion

        #region Getter and Setter para las propiedades
        [Category("Propiedades Personalizadas")]
        public bool IsChecked
        {
            get
            {
                return isBtnChecked;
            }

            set
            {
                isBtnChecked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public VehiculoDTO Vehiculo
        {
            get
            {
                return vehiculo;
            }
            set
            {
                vehiculo = value;
            }
        }

        [Category("Propiedades Personalizadas")]
        public string Matricula
        {
            get
            {
                return lblHistoricoMatricula.Text;
            }
            set
            {
                lblHistoricoMatricula.Text = value;
            }
        }

        [Category("Propiedades Personalizadas")]
        public int CedulaDueño
        {
            get
            {
                // Convierte el texto del label a entero usando Convert.ToInt32
                return Convert.ToInt32(lblCedulaDueño.Text);
            }
            set
            {
                // Solo establece el valor numérico como texto
                lblCedulaDueño.Text = value.ToString();
            }
        }

        [Category("Propiedades Personalizadas")]
        public string NombreCompleto
        {
            get
            {
                return lblNombreCompleto.Text;
            }
            set
            {
                lblNombreCompleto.Text = value;
            }
        }

        [Category("Propiedades Personalizadas")]
        public int Tipo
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
                        lblTipoCliente.Text = "Eventual";
                        break;
                    case 1:
                        lblTipoCliente.Text = "Sistematico";
                        break;
                    case 2:
                        lblTipoCliente.Text = "Mensual";
                        break;
                    case 3:
                        lblTipoCliente.Text = "Excepcional";
                        break;
                }
            }
        }

        [Category("Propiedades Personalizadas")]
        public string Marca
        {
            get
            {
                return lblMarca.Text;
            }
            set
            {
                lblMarca.Text = value;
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
        #endregion

        #region Efecto del Panel
        //------------------ Variables para el efecto del panel ----------------------------
        private int tamañoOriginalWidth;
        private int tamañoOriginalHeight;
        private Point posicionOriginalXY;
        private int incrementoTamaño = 2;
        //----------------------------------------------

        bool isBtnChecked = false;

        private void iconBtnSeleccionar_MouseClick_1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isBtnChecked = !isBtnChecked;

                // Cambiar el icono según el estado
                if (isBtnChecked)
                {
                    this.iconBtnSeleccionar.IconChar = FontAwesome.Sharp.IconChar.SquareCheck;
                    this.iconBtnSeleccionar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(110)))), ((int)(((byte)(138)))));
                    this.iconBtnSeleccionar.IconFont = FontAwesome.Sharp.IconFont.Auto;
                    this.iconBtnSeleccionar.IconSize = 20;
                    panelBordeSeleccionado.Visible = true;
                    timerEfectoPanel.Start(); //timer para el efecto del panel


                }
                else
                {
                    iconBtnSeleccionar.IconChar = FontAwesome.Sharp.IconChar.Square;
                    // Ocultar el borde cuando el mouse sale
                    panelBordeSeleccionado.Visible = false;


                    // Detener el Timer y restaurar el tamaño original del panel
                    timerEfectoPanel.Stop();
                    panelContenedorDatos.Width = tamañoOriginalWidth;
                    panelContenedorDatos.Height = tamañoOriginalHeight;

                    // Restaurar la posición original del panel
                    panelContenedorDatos.Location = posicionOriginalXY;

                }
            }
        }
        #endregion

        #region Timer efecto panel
        //---------------- Timer para el efecto del panel -------------------
        private void timerEfectoPanel_Tick_1(object sender, EventArgs e)
        {
            if (panelContenedorDatos.Width < tamañoOriginalWidth + 10)  // Tamaño máximo
            {
                panelContenedorDatos.Width += incrementoTamaño;
                panelContenedorDatos.Height += incrementoTamaño;

                // Mover el panel ligeramente hacia arriba y la izquierda
                panelContenedorDatos.Location = new Point(
                panelContenedorDatos.Location.X + incrementoTamaño / 2,
                panelContenedorDatos.Location.Y - incrementoTamaño / 2);

                // Mostrar los paneles adicionales (borde y sombra)
                panelBordeSeleccionado.Visible = true;
            }
        }



        //---------------- Fin Timer para el efecto del panel -------------------
        #endregion


        #region Eventos MouseClick Ver, Editar y Eliminar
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
                    Logica.Bajas.LogicaBajaVehiculos conexionLogica = new Logica.Bajas.LogicaBajaVehiculos();
                    switch (conexionLogica.bajaVehiculos(Vehiculo.Matricula, Vehiculo.Cliente.Cedula))
                    {
                        case 0:
                            MostrarPanelNotificaciones(8);
                            break;
                        case 1:
                            this.Dispose();
                            MostrarPanelNotificaciones(3);
                            break;
                        case 2:
                            MostrarPanelNotificaciones(7);
                            break;
                    }
                }
                else
                {
                    MostrarPanelNotificaciones(18); //operación cancelada correctamente
                }
            }
        }
        #endregion
        private void MostrarPanelNotificaciones(int idError)
        {
            PopUpAll_InOne popups = new PopUpAll_InOne(AIOprincipal, idError);
            popups.MostrarNotificacion();
        }

        private void iconButtonEditar_Click(object sender, EventArgs e)
        {

        }

        private void iconButtonEditar_MouseClick(object sender, MouseEventArgs e)
        {
            if (Vehiculo.TipoCliente == 0 || Vehiculo.TipoCliente == 3)
            {


                if (e.Button == MouseButtons.Left)
                {
                    AltaVehiculo vistaVehiculo = new AltaVehiculo(AIOprincipal);
                    vistaVehiculo.TipoDeCliente = Vehiculo.TipoCliente;
                    vistaVehiculo.MatriculaVehiculo = Vehiculo.Matricula;
                    vistaVehiculo.MarcaVehiculo = Vehiculo.Marca;
                    vistaVehiculo.ModeloVehiculo = vehiculo.Modelo;
                    vistaVehiculo.TipoDeVehiculo = vehiculo.TipoVehiculo;
                    vistaVehiculo.ModoDesarrollo = true;
                    AIOprincipal.abrirForm(vistaVehiculo);


                }
            }
        }

        private void iconButtonFactura_Click(object sender, EventArgs e)
        {

        }
    }
}
