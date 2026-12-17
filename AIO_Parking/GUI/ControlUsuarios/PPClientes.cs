using AIO_Parking.GUI.Notificaciones;
using AIO_Parking.GUI.vistas;
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios
{
    public partial class PPClientes : UserControl
    {
        private AIO_Parking_Principal AIOprincipal;
        private Image imgPerfil;
        private string imagenRuta;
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


        public PPClientes(AIO_Parking_Principal aio)
        {
            InitializeComponent();
            InitializeComponentPPClientePersonalizado();
            AIOprincipal = aio;


        }

        public PPClientes()
        {
        }

        #region InitComponent Personalizado
        private void InitializeComponentPPClientePersonalizado()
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
        #endregion

        #region Getter and Setter para las propiedades

        private DTO.ObjetosDTO.ClienteDTOCompleto cliente;

        public DTO.ObjetosDTO.ClienteDTOCompleto Cliente
        {
            get
            {
                return cliente;
            }

            set
            {
                cliente = value;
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
                // Si ya hay una imagen, devolverla
                if (pictureBoxCircularFotoPerfil.Image != null)
                    return pictureBoxCircularFotoPerfil.Image;

                // Cargar la imagen desde la ruta si existe
                if (!string.IsNullOrEmpty(ImagenRuta) && System.IO.File.Exists(ImagenRuta))
                {
                    try
                    {
                        Image imagen = Image.FromFile(ImagenRuta);
                        // Redimensionar si es necesario
                        if (imagen.Width > 100 || imagen.Height > 100)
                        {
                            imagen = ResizeImage(imagen, 100, 100);
                        }

                        pictureBoxCircularFotoPerfil.Image = imagen;
                        pictureBoxCircularFotoPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
                        return imagen;
                    }
                    catch
                    {
                        return null; // O imagen por defecto
                    }
                }

                return null; // O imagen por defecto
            }
            set
            {
                pictureBoxCircularFotoPerfil.Image = value;
                pictureBoxCircularFotoPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private Image ResizeImage(Image imgToResize, int maxWidth, int maxHeight)
        {
            {

                // Calcula las nuevas dimensiones manteniendo la proporción
                int sourceWidth = imgToResize.Width;
                int sourceHeight = imgToResize.Height;
                float nPercent = 0;
                float nPercentW = ((float)maxWidth / (float)sourceWidth);
                float nPercentH = ((float)maxHeight / (float)sourceHeight);

                nPercent = Math.Min(nPercentW, nPercentH);

                int destWidth = (int)(sourceWidth * nPercent);
                int destHeight = (int)(sourceHeight * nPercent);

                Bitmap b = new Bitmap(destWidth, destHeight);
                using (Graphics g = Graphics.FromImage(b))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.DrawImage(imgToResize, 0, 0, destWidth, destHeight);
                }
                return b;
            }
        }

        public string ImagenRuta
        {
            get { return imagenRuta; }
            set
            {
                imagenRuta = value;
                // Opcional: Cargar la imagen automáticamente al cambiar la ruta
                if (!string.IsNullOrEmpty(imagenRuta) && System.IO.File.Exists(imagenRuta))
                {
                    pictureBoxCircularFotoPerfil.Image = Image.FromFile(imagenRuta);
                    pictureBoxCircularFotoPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
                }

            }
        }


        // Resto de tus métodos...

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
        public string Telefono
        {
            get
            {
                return lblTelefono.Text;
            }

            set
            {
                lblTelefono.Text = value;
            }
        }
        #endregion

        #region ActualizarImagen
        // Método para actualizar imagen de perfil
        public void ActualizarImagenPerfil(string rutaImagen)
        {
            try
            {
                using (FileStream fs = new FileStream(rutaImagen, FileMode.Open, FileAccess.Read))
                {
                    pictureBoxCircularFotoPerfil.Image = Image.FromStream(fs);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar imagen de perfil: {ex.Message}");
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

        #region Evento MouseClick Checked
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
        }

        //---------------- Fin Timer para el efecto del panel -------------------

        #endregion

        #region Eventos



        #endregion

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
                    Logica.Bajas.LogicaBajaCliente conexionLogica = new Logica.Bajas.LogicaBajaCliente();
                    switch (conexionLogica.bajaCliente(Cliente.Cedula))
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

        private void MostrarPanelNotificaciones(int idError)
        {
            PopUpAll_InOne popups = new PopUpAll_InOne(AIOprincipal, idError);
            popups.MostrarNotificacion();
        }

        private void iconButtonEditar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                AltaCliente vistaCliente = new AltaCliente(AIOprincipal);
                vistaCliente.CedulaCliente = Cliente.Cedula.ToString();
                vistaCliente.NombreCliente = Cliente.Nombre;
                vistaCliente.ApellidoCliente = Cliente.Apellido;
                vistaCliente.CedulaCliente = Cliente.Cedula.ToString();
                vistaCliente.TelefonoCliente = Cliente.Telefono.ToString();

                vistaCliente.ModoModificar = true;
                AIOprincipal.abrirForm(vistaCliente);

            }
        }
    }
}