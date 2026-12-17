using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios
{
    public partial class PPHistoricoServicios : UserControl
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


        public PPHistoricoServicios()
        {
            InitializeComponent();
            InitializeComponentPPHistoricoServiciosPersonalizado();
        }

        #region InitComponent Personalizado
        private void InitializeComponentPPHistoricoServiciosPersonalizado()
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
            //iconButtonVer.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconButtonVer.Width, iconButtonVer.Height, 10, 10));
            //iconButtonEditar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconButtonVer.Width, iconButtonVer.Height, 10, 10));
            //iconButtonEliminar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconButtonVer.Width, iconButtonVer.Height, 10, 10));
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
        public string Fecha
        {
            get
            {
                return lblFecha.Text;
            }

            set
            {
                lblFecha.Text = value.ToString();
            }
        }

        [Category("Propiedades Personalizadas")]
        public string Hora
        {
            get
            {
                // Convierte el texto del label a entero usando Convert.ToInt32
                return lblHora.Text;
            }

            set
            {
                // Solo establece el valor numérico como texto
                lblHora.Text = value;
            }
        }

        [Category("Propiedades Personalizadas")]
        public string Empleado
        {
            get
            {
                // Convierte el texto del label a entero usando Convert.ToInt32
                return lblUsuario.Text;
            }

            set
            {
                // Solo establece el valor numérico como texto
                lblUsuario.Text = value;
            }
        }


        private int cedulaUsuario;
        public int CedulaUsuario
        {
            get
            {
                return Convert.ToInt32(lblCedula.Text);
            }

            set
            {
                lblCedula.Text = value.ToString();
            }
        }

        [Category("Propiedades Personalizadas")]
        public int TipoEmpleado
        {
            get
            {
                // Aquí podríamos devolver un valor numérico basado en el texto del lblTipoUsuario,
                // pero en este caso solo te interesa asignar el texto basado en el valor.
                return -1; // Devuelve un valor por defecto si es necesario
            }
            set
            {
                // Según el valor asignado, mostramos el texto correspondiente en el label
                if (value == 0)
                {
                    lblTipoEmpleado.Text = "Gerente";
                }
                else if (value == 1)
                {
                    lblTipoEmpleado.Text = "Jefe de Servicios";
                }
                else if (value == 2)
                {
                    lblTipoEmpleado.Text = "Ejecutivo de Servicios";
                }
                else if (value == 3)
                {
                    lblTipoEmpleado.Text = "Cajero";
                }
            }
        }


        [Category("Propiedades Personalizadas")]
        private int tipoServicio;
        public int TipoServicio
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
                    lblTipoServicio.Text = "Parking";
                }
                else if (value == 1)
                {
                    lblTipoServicio.Text = "Lavado";
                }
                else if (value == 2)
                {
                    lblTipoServicio.Text = "Alineación";
                }
                else if (value == 3)
                {
                    lblTipoServicio.Text = "Balanceo";
                }
                else
                {
                    lblTipoServicio.Text = "Otros";
                }
            }
        }

        [Category("Propiedades Personalizadas")]
        private int tipoABM;
        public int TipoABM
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
                    lblTipoABM.Text = "Alta";
                }
                else if (value == 1)
                {
                    lblTipoABM.Text = "Baja";
                }
                else if (value == 2)
                {
                    lblTipoABM.Text = "Modificación";
                }
                else
                {
                    lblTipoABM.Text = "Otro";
                }
            }
        }


        private string descirpcion;
        public string Descirpcion
        {
            get
            {
                return textBoxBordesRedondeadosDescripcion.Textos;
            }

            set
            {
                textBoxBordesRedondeadosDescripcion.Textos = value;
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

        private void iconBtnSeleccionar_MouseClick(object sender, MouseEventArgs e)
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
          
        }

        //---------------- Fin Timer para el efecto del panel -------------------

        #endregion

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
    }
}
