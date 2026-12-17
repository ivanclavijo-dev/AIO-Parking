using AIO_Parking.GUI.Notificaciones;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios
{
    public partial class PPServicios : UserControl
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
        private AIO_Parking_Principal aio;

        public PPServicios(AIO_Parking_Principal aioParking)
        {
            aio = aioParking;
            InitializeComponent();
            InitializeComponentPPServiciosPersonalizado();
        }

        #region InitComponent Personalizado
        private void InitializeComponentPPServiciosPersonalizado()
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

            iconButtonEditar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconButtonEditar.Width, iconButtonEditar.Height, 10, 10));
            iconButtonEliminar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconButtonEliminar.Width, iconButtonEliminar.Height, 10, 10));
        }
        #endregion

        private DTO.ObjetosDTO.ServicioDTO servicio;

        #region Getter and Setter para las propiedades
        public DTO.ObjetosDTO.ServicioDTO Servicio
        {
            get
            {
                return servicio;
            }

            set
            {
                servicio = value;
            }
        }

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
        public int Id
        {
            get
            {
                return Convert.ToInt32(lblIdServicio.Text);
            }

            set
            {
                lblIdServicio.Text = value.ToString();
            }
        }

        [Category("Propiedades Personalizadas")]
        public string NombreServicio
        {
            get
            {
                return lblTipoServicio.Text;
            }
            set
            {
                lblTipoServicio.Text = value;
            }
        }

        [Category("Propiedades Personalizadas")]
        public int TipoServicio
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
                        lblTipoServicio.Text = "Parking";
                        break;
                    case 1:
                        lblTipoServicio.Text = "Lavado";
                        break;
                    case 2:
                        lblTipoServicio.Text = "Alineación";
                        break;
                    case 3:
                        lblTipoServicio.Text = "Balanceo";
                        break;

                }
            }
        }

        public int TipoVehiculo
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
                        lblTipoVehiculo.Text = "Auto";
                        break;
                    case 1:
                        lblTipoVehiculo.Text = "Moto";
                        break;
                    case 2:
                        lblTipoVehiculo.Text = "Camioneta";
                        break;
                    case 3:
                        lblTipoVehiculo.Text = "Pequeño Camión";
                        break;
                    case 4:
                        lblTipoVehiculo.Text = "Pequeño Utilitario";
                        break;
                    default:
                        lblTipoVehiculo.Text = "-";
                        break;
                }
            }
        }

        [Category("Propiedades Personalizadas")]
        public int Precio
        {
            get
            {
                // Convierte el texto del label a entero usando Convert.ToInt32
                return Convert.ToInt32(lblPrecioServicio.Text);
            }

            set
            {
                // Solo establece el valor numérico como texto
                lblPrecioServicio.Text = value.ToString();
            }
        }

        [Category("Propiedades Personalizadas")]
        public int Disponibilidad
        {
            get
            {
                return -1;
            }
            set
            {

                // Según el valor asignado, mostramos el texto correspondiente en el label
                if (value == 0)
                {
                    lblDisponibilidad.Text = "Disponible";
                }
                else if (value == 1)
                {
                    lblDisponibilidad.Text = "No Disponible";
                }
                else if (value == 2)
                {
                    lblDisponibilidad.Text = "Error";
                }
            }
        }

        [Category("Propiedades Personalizadas")]
        public TimeSpan TiempoEstimado
        {
            get
            {
                if (lblTiempoEstimado.Text == "-")
                {
                    return TimeSpan.Parse("00:00:00");
                }
                else
                {
                    return TimeSpan.Parse(lblTiempoEstimado.Text);
                }
            }
            set
            {
                if (value.ToString() != "00:00:00")
                {
                    lblTiempoEstimado.Text = value.ToString();
                }
                else
                {
                    lblTiempoEstimado.Text = "-";
                }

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

        #endregion

        #region Timer efecto panel
        //---------------- Timer para el efecto del panel -------------------
        private void timerEfectoPanel_Tick(object sender, EventArgs e)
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
                    Logica.Bajas.LogicaBajaServiciosGenerales conexionLogica = new Logica.Bajas.LogicaBajaServiciosGenerales();
                    if (servicio.Disponibilidad != 1)
                    {
                        switch (conexionLogica.bajaServiciosGenerales(Servicio))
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
                }
                else
                {
                    MostrarPanelNotificaciones(22);
                }
            }
            else
            {
                MostrarPanelNotificaciones(18); //operación cancelada correctamente
            }
        }

        private void MostrarPanelNotificaciones(int idError)
        {
            PopUpAll_InOne popups = new PopUpAll_InOne(aio, idError);
            popups.MostrarNotificacion();
        }
    }
}
