
using AIO_Parking.GUI.Notificaciones;
using AIO_Parking.GUI.vistas;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios

{
    public partial class PPUsuarios : UserControl
    {
        private AIO_Parking_Principal AIOprincipal;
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
        public PPUsuarios(AIO_Parking_Principal aio)
        {
            InitializeComponent();
            InitComponentPPUsuarios();
            AIOprincipal = aio;
        }
        #endregion

        #region InitComponent Personalizado
        private void InitComponentPPUsuarios()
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


            pictureBoxCircularFotoPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
        }
        #endregion InitComponent

        #region Getter and Setter para las propiedades

        private DTO.ObjetosDTO.UsuarioDTO usuario;

        public DTO.ObjetosDTO.UsuarioDTO UsuarioDTO
        {
            get
            {
                return usuario;
            }

            set
            {
                usuario = value;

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
        public Image ImgPerfil
        {
            get
            {
                return pictureBoxCircularFotoPerfil.Image;
            }
            set
            {
                pictureBoxCircularFotoPerfil.Image = value;
            }
        }

        [Category("Propiedades Personalizadas")]
        public string NombreCompletoUsuario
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
        public int CedulaUsuario
        {
            get
            {
                // Convierte el texto del label a entero usando Convert.ToInt32
                return Convert.ToInt32(lblCedula.Text);
            }
            set
            {
                // Solo establece el valor numérico como texto
                lblCedula.Text = value.ToString();
            }
        }

        [Category("Propiedades Personalizadas")]
        public string Usuario
        {
            get
            {
                return lblUsuario.Text;
            }
            set
            {
                lblUsuario.Text = value;
            }
        }

        [Category("Propiedades Personalizadas")]
        public int TipoUsuario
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
                    lblTipoUsuario.Text = "Gerente";
                }
                else if (value == 1)
                {
                    lblTipoUsuario.Text = "Jefe de Servicios";
                }
                else if (value == 2)
                {
                    lblTipoUsuario.Text = "Ejecutivo de Servicios";
                }
                else if (value == 3)
                {
                    lblTipoUsuario.Text = "Cajero";
                }
            }
        }
        #endregion

        #region Efecto del Panel
        //------------------ Variables para el efecto del panel ----------------------------
        private int tamañoOriginalWidth;
        private int tamañoOriginalHeight;
        private Point posicionOriginalXY;
        private int incrementoTamaño = 4;
        //----------------------------------------------

        bool isBtnChecked = false;

        #region Evento MouseClick
        private void iconBtnSeleccionar_MouseClick(object sender, MouseEventArgs e)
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

        #region Timer Efecto Panel
        //---------------- Timer para el efecto del panel -------------------
        private void timerEfectoPanel_Tick(object sender, EventArgs e)
        {
            // Aumentar el tamaño del panel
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
        }        //---------------- Fin Timer para el efecto del panel -------------------
        #endregion

        #endregion

        #region Manejo de Eventos de los botones ver, editar y eliminar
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
                    Logica.Bajas.LogicaBajaUsuarios conexionLogica = new Logica.Bajas.LogicaBajaUsuarios();
                    switch (conexionLogica.bajaUsuarios(UsuarioDTO.Cedula))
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
                        case 3:
                            MostrarPanelNotificaciones(20);
                            break;
                    }
                }
                else
                {
                    MostrarPanelNotificaciones(18); //operación cancelada correctamente
                }
            }
            #endregion

        }
        private void MostrarPanelNotificaciones(int idError)
        {
            PopUpAll_InOne popups = new PopUpAll_InOne(AIOprincipal, idError);
            popups.MostrarNotificacion();
        }

        private void panelContenedorDatos_Paint(object sender, PaintEventArgs e)
        {

        }

        private void iconButtonEditar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                AltaUsuario vistaUsuario = new AltaUsuario(AIOprincipal);
                vistaUsuario.NombreDelUsuario = usuario.Nombre;
                vistaUsuario.ApellidoUsuario = usuario.Apellido;
                vistaUsuario.NombreUsuario = usuario.Usuario;
                vistaUsuario.CedulaUsuario = usuario.Cedula.ToString();
                vistaUsuario.ContraseñaUsuario = usuario.Contraseña;
                vistaUsuario.TipoUsuario = usuario.TipoEmpleado;


                vistaUsuario.ModoModificar = true;
                AIOprincipal.abrirForm(vistaUsuario);

            }
        }
    }
}
