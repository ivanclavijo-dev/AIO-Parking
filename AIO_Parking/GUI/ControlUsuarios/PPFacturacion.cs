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
    public partial class PPFacturacion : UserControl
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

        private AIO_Parking_Principal AIOPrincipal;
        private FacturaDTO datosFactura;

        public PPFacturacion(AIO_Parking_Principal AIOPrincipal)
        {
            InitializeComponent();
            InitializeComponentPersonalizado();
            this.AIOPrincipal = AIOPrincipal;

        }

        #region Init Personalizado
        private void InitializeComponentPersonalizado()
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

            botonRedondeadosPagar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, botonRedondeadosPagar.Width, botonRedondeadosPagar.Height, 10, 10));
            iconButtonEliminar.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconButtonEliminar.Width, iconButtonEliminar.Height, 10, 10));
        }
        #endregion

        #region Get and Set
        int idFactura;
        string servicio;
        string matricula;
        string nombreApellido;
        int precioTotal;
        int estadoFactura;
        int metodo;
        bool isBtnChecked = false;

        public FacturaDTO DatosFactura
        {
            get
            {
                return datosFactura;
            }
            set
            {
                datosFactura = value;
            }
        }

        public int IdFactura
        {
            get
            {
                return Convert.ToInt32(lblIdFactura.Text);
            }

            set
            {
                lblIdFactura.Text = value.ToString();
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

        public int Servicio
        {
            get
            {
                return Convert.ToInt32(lblTipoServicio.Text);
            }

            set
            {
                switch (value)
                {
                    case 0:
                        lblTipoServicio.Text = "Servicio Parking";
                        break;
                    case 1:
                        lblTipoServicio.Text = "Servicio Lavado";
                        break;
                    case 2:
                        lblTipoServicio.Text = "Servicio Alineacion";
                        break;
                    case 3:
                        lblTipoServicio.Text = "Servicio Balanceo";
                        break;
                    case 5:
                        lblTipoServicio.Text = "Venta de neumatico";
                        break;
                }
            }
        }

        public string Matricula
        {
            get
            {
                return lblMatricula.Text;
            }

            set
            {
                lblMatricula.Text = value;
            }
        }

        public string NombreApellido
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

        public int EstadoFactura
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
                        lblEstado.Text = "Pendiente";
                        break;
                    case 1:
                        lblEstado.Text = "Pagado";
                        botonRedondeadosPagar.Enabled = false;
                        iconButtonEliminar.Enabled = false;
                        break;
                    case 2:
                        lblEstado.Text = "Cancelada";
                        botonRedondeadosPagar.Enabled = false;
                        iconButtonEliminar.Enabled = false;
                        iconBtnSeleccionar.Enabled = false;
                        break;
                    default:
                        lblEstado.Text = "-";
                        break;
                }
            }
        }

        public bool permitirPagar
        {
            get
            {
                return botonRedondeadosPagar.Enabled;
            }
            set
            {
                if (estadoFactura != 3) {
                botonRedondeadosPagar.Enabled = value;
                } else
                {
                    botonRedondeadosPagar.Enabled = false;
                }
            }
        }

        public int Metodo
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
                        lblMetodo.Text = "Efectivo";
                        break;
                    case 1:
                        lblMetodo.Text = "Débito";
                        break;
                    case 2:
                        lblMetodo.Text = "Crédito";
                        break;
                    default:
                        lblMetodo.Text = "-";
                        break;
                }
            }
        }
        #endregion

        #region Variables
        //------------------ Variables para el efecto del panel ----------------------------
        private int tamañoOriginalWidth;
        private int tamañoOriginalHeight;
        private Point posicionOriginalXY;
        private int incrementoTamaño = 2;
        //----------------------------------------------
        #endregion

        #region TimerEfectoPanel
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
        #endregion

        #region MouseClick Efecto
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

                Logica.Cache.CacheFacturas.Instancia.AgregarFactura(datosFactura);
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

                Logica.Cache.CacheFacturas.Instancia.EliminarFactura(datosFactura);
            }
        }
        #endregion


        #region Evento Mouse Click Pagar
        private void botonRedondeadosPagar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                using (MetodoPago metodo = new MetodoPago())
                {
                    DialogResult resultado = metodo.ShowDialog();
                    if (resultado == DialogResult.OK)
                    {
                        // Asigna el valor del ComboBox al Label
                        lblMetodo.Text = metodo.MetodoSeleccionado;
                        Logica.Modificacion.LogicaModificarFactura logicaModificarFactura = new Logica.Modificacion.LogicaModificarFactura();
                        switch (metodo.MetodoSeleccionado)
                        {
                            case "Efectivo":
                                logicaModificarFactura.pagarFactura(datosFactura.NumFactura, 0);
                                break;
                            case "Débito":
                                logicaModificarFactura.pagarFactura(datosFactura.NumFactura, 1);
                                break;
                            case "Credito":
                                logicaModificarFactura.pagarFactura(datosFactura.NumFactura, 2);
                                break;
                        }
                    }
                    else
                    {
                        lblMetodo.Text = "Cancelado";
                    }
                }


            }
        }
        #endregion
        #region Método Mostrar Notificaciones
        private void MostrarPanelNotificaciones(int idError)
        {
            PopUpAll_InOne popups = new PopUpAll_InOne(AIOPrincipal, idError);
            popups.MostrarNotificacion();
        }
        #endregion
        private void iconButtonEliminar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                DialogResult resultado = MessageBox.Show("¿Está seguro que desea eliminar el registro?",
                  "Eliminar Registro",
                  MessageBoxButtons.OKCancel,
                  MessageBoxIcon.Question);
                if (resultado != DialogResult.Cancel)
                {
                    Logica.Modificacion.LogicaModificarFactura logicaModificarFactura = new Logica.Modificacion.LogicaModificarFactura();
                    switch (logicaModificarFactura.cancelarFactura(datosFactura.NumFactura))
                    {
                        case 0:
                            MostrarPanelNotificaciones(8); //error al cancelar la factura
                            break;
                        case 1:
                            MostrarPanelNotificaciones(4); //operación cancelada correctamente
                            this.Dispose();
                            break;
                    }
                }
                else
                {
                    MostrarPanelNotificaciones(18); //operación cancelada correctamente
                }
            }
        }
    }
}
