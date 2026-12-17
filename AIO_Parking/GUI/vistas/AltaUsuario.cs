using AIO_Parking.GUI.Notificaciones;
using Logica.Validacion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;


namespace AIO_Parking.GUI.vistas
{
    #region Variables
    public partial class AltaUsuario : Form
    {
        private AIO_Parking_Principal AIOprincipal;
        private bool modoModificar = false;
        private bool todoBienNombre = false;
        private bool todoBienApellido = false;
        private bool todoBienCedula = false;
        private bool todoBienUsuario = false;
        private bool todoBienContrasenia = false;
        private bool todoBienComboBox = false;
        #endregion

        #region BOrdes redondeados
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

        #region Constructor
        public AltaUsuario(AIO_Parking_Principal AIOprincipal)
        {
            InitializeComponent();
            initComponentVistaAltaUsuario();
            this.AIOprincipal = AIOprincipal;
            pictureBoxCircularCheck.Visible = false;

        }
        #endregion

        #region algo de TuClase
        public class TuClase
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
        }

        // En tu formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            List<TuClase> listaRoles = new List<TuClase>
            {
                new TuClase { Id = 1, Nombre = "Gerente" },
                new TuClase { Id = 2, Nombre = "Jefe de servicio" },
                new TuClase { Id = 3, Nombre = "Ejecutivo de servicio" },
                new TuClase { Id = 4, Nombre = "Cajero" }
            };

            comboBoxRol.DataSource = listaRoles;
            comboBoxRol.DisplayMember = "Nombre"; // Cambia según la propiedad que deseas mostrar
            comboBoxRol.ValueMember = "Id"; // Cambia según la propiedad que deseas usar como valor
        }
        #endregion

        #region InitPersonalizado
        private void initComponentVistaAltaUsuario()
        {
            //Bordes redondeados de combobox rol y panel foto perfil
            comboBoxRol.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, comboBoxRol.Width, comboBoxRol.Height, 4, 4));
            panelContenedorDatos.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedorDatos.Width, panelContenedorDatos.Height, 12, 12));


        }
        #endregion

        #region Eventos Mouseclick
        #region Volver atrás MouseClick
        private void botonRedondeadosAtrás_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Usuarios usuario = new Usuarios(this.AIOprincipal);
                AIOprincipal.abrirForm(usuario);
            }
        }
        #endregion

        #region Evento Guardar
        private void botonRedondeadosGuardar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (modoModificar)
                {
                    ValidarCamposVacios();


                    // GuardarFotoPerfil();
                    if (todoBienNombre && todoBienApellido && todoBienCedula && todoBienComboBox && todoBienUsuario && todoBienContrasenia)
                    {
                        ActualizarIconoTjta();
                        ValidarFormato();

                        if (todoBienNombre && todoBienApellido && todoBienCedula && todoBienComboBox && todoBienUsuario && todoBienContrasenia)
                        {
                            ActualizarIconoTjta();
                            Logica.Modificacion.LogicaModificacionesUsuarios logicaModificar = new Logica.Modificacion.LogicaModificacionesUsuarios();
                            int resultado = logicaModificar.modificarUsuarios(textBoxBordesRedondeadosNombre.Textos, textBoxBordesRedondeadosApellido.Textos, textBoxBordesRedondeadosUsuario.Textos, textBoxBordesRedondeadosContrasenia.Textos, textBoxBordesRedondeadosCedula.Textos, Convert.ToString(comboBoxRol.SelectedIndex));
                            switch (resultado)
                            {
                                case 0:
                                    MostrarPanelNotificaciones(10); //error al guardar la información
                                    break;
                                case 1:
                                    LimpiezaDatos();
                                    MostrarPanelNotificaciones(2); //datos guardados correctamente

                                    break;
                                case 2:
                                    MostrarPanelNotificaciones(7); //error de base de datos 
                                    break;
                            }
                        }
                        else
                        {
                            MostrarPanelNotificaciones(9); //Datos inválidos
                        }
                    }
                    else
                    {
                        MostrarPanelNotificaciones(16); // Datos Vacíos
                    }
                }
                else
                {
                    ValidarCamposVacios();
                    ActualizarIconoTjta();

                    int valorUsuario = comboBoxRol.SelectedIndex;
                    if (todoBienNombre && todoBienApellido && todoBienCedula && valorUsuario > -1 && todoBienUsuario && todoBienContrasenia)
                    {


                        ValidarFormato();
                        ActualizarIconoTjta();

                        if (todoBienNombre && todoBienApellido && todoBienCedula && valorUsuario > -1 && todoBienUsuario && todoBienContrasenia)
                        {


                            Logica.Altas.LogicaUsuario logicaAlta = new Logica.Altas.LogicaUsuario();
                            int resultado = logicaAlta.validacionDatosUsuario(textBoxBordesRedondeadosCedula.Textos, textBoxBordesRedondeadosNombre.Textos,
                                textBoxBordesRedondeadosApellido.Textos, valorUsuario, textBoxBordesRedondeadosUsuario.Textos, textBoxBordesRedondeadosContrasenia.Textos);

                            switch (resultado)
                            {
                                case 0:
                                    // ActualizarIconoTjta();
                                    MostrarPanelNotificaciones(10); //error al guardar la información
                                    break;
                                case 1:
                                    // ActualizarIconoTjta();
                                    LimpiezaDatos();
                                    MostrarPanelNotificaciones(1); //datos guardados correctamente

                                    break;
                                case 2:
                                    // ActualizarIconoTjta();
                                    MostrarPanelNotificaciones(7); //error de base de datos 
                                    break;
                                case 3:
                                    // ActualizarIconoTjta();
                                    MostrarPanelNotificaciones(15); //Datos duplicados
                                    break;
                            }
                        }
                        else
                        {
                            // ActualizarIconoTjta();
                            MostrarPanelNotificaciones(9); //Datos inválidos
                        }
                    }
                    else
                    {
                        MostrarPanelNotificaciones(16); // Datos Vacíos
                    }
                }

            }
        }
        #endregion
        #endregion

        #region MostrarNotificaciones
        private void MostrarPanelNotificaciones(int idError)
        {
            PopUpAll_InOne popups = new PopUpAll_InOne(AIOprincipal, idError);
            popups.MostrarNotificacion();
        }
        #endregion

        #region Añadir Foto
        private void botonRedondeadosAñadirFoto_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                OpenFileDialog fotoPerfil = new OpenFileDialog();
                fotoPerfil.Filter = "archivos de imagenes (*.png; *.jpg; *.jpeg) | *.png; *.jpg; *.jpeg";
                if (fotoPerfil.ShowDialog() == DialogResult.OK)
                {
                    pictureBoxCircularFotoPerfil.Image = Image.FromFile(fotoPerfil.FileName);
                    pictureBoxCircularFotoPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }
        #endregion


        #region LimpiezaDatos
        private void LimpiezaDatos()
        {
            // Limpiar los textos de los TextBox
            textBoxBordesRedondeadosNombre.Textos = "";
            textBoxBordesRedondeadosApellido.Textos = "";
            textBoxBordesRedondeadosCedula.Textos = "";
            textBoxBordesRedondeadosUsuario.Textos = "";
            textBoxBordesRedondeadosContrasenia.Textos = "";
            lblRol2.Text = "";
            comboBoxRol.SelectedIndex = -1;


            if (pictureBoxCircularFotoPerfil.Image != null)
            {
                pictureBoxCircularFotoPerfil.Image.Dispose();  // Libera los recursos de la imagen
                pictureBoxCircularFotoPerfil.Image = null;     // Limpia el PictureBox

            }

            // Restablecer el color de los bordes a transparente (o al color original)
            textBoxBordesRedondeadosNombre.ColorBorde = Color.Transparent;
            textBoxBordesRedondeadosApellido.ColorBorde = Color.Transparent;
            textBoxBordesRedondeadosCedula.ColorBorde = Color.Transparent;
            textBoxBordesRedondeadosUsuario.ColorBorde = Color.Transparent;
            textBoxBordesRedondeadosContrasenia.ColorBorde = Color.Transparent;
            comboBoxRol.BackColor = Color.WhiteSmoke;
            comboBoxRol.ForeColor = Color.DimGray;



            // Restablecer las banderas de validación
            todoBienNombre = false;
            todoBienApellido = false;
            todoBienCedula = false;
            todoBienUsuario = false;
            todoBienContrasenia = false;
            todoBienComboBox = false;


        }
        #endregion

        #region Validaciones Campos Vacíos
        private void ValidarCamposVacios()
        {
            // Validación de nombre (campo vacío)
            if (textBoxBordesRedondeadosNombre.Textos == "")
            {
                todoBienNombre = false;
                textBoxBordesRedondeadosNombre.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienNombre = true;
                textBoxBordesRedondeadosNombre.ColorBorde = Color.Transparent;
            }

            // Validación de apellido (campo vacío)
            if (textBoxBordesRedondeadosApellido.Textos == "")
            {
                todoBienApellido = false;
                textBoxBordesRedondeadosApellido.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienApellido = true;
                textBoxBordesRedondeadosApellido.ColorBorde = Color.Transparent;
            }

            // Validación de cédula (campo vacío)
            if (textBoxBordesRedondeadosCedula.Textos == "")
            {
                todoBienCedula = false;
                textBoxBordesRedondeadosCedula.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienCedula = true;
                textBoxBordesRedondeadosCedula.ColorBorde = Color.Transparent;
            }

            // Validación de rol
            if (comboBoxRol.SelectedIndex == -1) // Suponiendo que el índice 0 es "Seleccione..."
            {
                todoBienComboBox = false;
                comboBoxRol.BackColor = Color.IndianRed;
                comboBoxRol.ForeColor = Color.White;

            }
            else
            {
                todoBienComboBox = true;
                comboBoxRol.BackColor = Color.WhiteSmoke;
                comboBoxRol.ForeColor = Color.DimGray;

            }


            //Validacion vacio nombre usuario
            if (textBoxBordesRedondeadosUsuario.Textos == "")
            {
                todoBienUsuario = false;
                textBoxBordesRedondeadosUsuario.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienUsuario = true;
                textBoxBordesRedondeadosUsuario.ColorBorde = Color.Transparent;
            }

            //Validacion vacio contrasenia
            if (textBoxBordesRedondeadosContrasenia.Textos == "")
            {
                todoBienContrasenia = false;
                textBoxBordesRedondeadosContrasenia.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienContrasenia = true;
                textBoxBordesRedondeadosContrasenia.ColorBorde = Color.Transparent;
            }


        }
        #endregion


        #region ValidarFormato
        private void ValidarFormato()
        {
            ValidacionesGenerales validacion = new ValidacionesGenerales();
            // Validación de nombre (debe contener solo letras y longitud válida)
            if (!validacion.validarLetras(textBoxBordesRedondeadosNombre.Textos) ||
                textBoxBordesRedondeadosNombre.Textos.Length <= 2 ||
                textBoxBordesRedondeadosNombre.Textos.Length > 14)
            {
                todoBienNombre = false;
                textBoxBordesRedondeadosNombre.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienNombre = true;
                textBoxBordesRedondeadosNombre.ColorBorde = Color.Transparent;
            }

            // Validación de apellido (debe contener solo letras y longitud válida)
            if (!validacion.validarLetras(textBoxBordesRedondeadosApellido.Textos) ||
                textBoxBordesRedondeadosApellido.Textos.Length <= 2 ||
                textBoxBordesRedondeadosApellido.Textos.Length > 14)
            {
                todoBienApellido = false;
                textBoxBordesRedondeadosApellido.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienApellido = true;
                textBoxBordesRedondeadosApellido.ColorBorde = Color.Transparent;
            }

            // Validación de cédula (debe contener solo números y longitud válida)
            if (!validacion.validarNumeros(textBoxBordesRedondeadosCedula.Textos) ||
                textBoxBordesRedondeadosCedula.Textos.Length < 7 ||
                textBoxBordesRedondeadosCedula.Textos.Length > 8)
            {
                todoBienCedula = false;
                textBoxBordesRedondeadosCedula.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienCedula = true;
                textBoxBordesRedondeadosCedula.ColorBorde = Color.WhiteSmoke;
            }
            // Validación de rol
            if (comboBoxRol.SelectedIndex == 1) // Suponiendo que el índice 0 es "Seleccione..."
            {
                todoBienComboBox = false;
                comboBoxRol.BackColor = Color.IndianRed;
                comboBoxRol.ForeColor = Color.White;

            }
            else
            {
                todoBienComboBox = true;
                comboBoxRol.BackColor = Color.WhiteSmoke;
                comboBoxRol.ForeColor = Color.DimGray;

            }
        }
        #endregion



        #region ActualizarIconoTjta
        private void ActualizarIconoTjta()
        {
            if (todoBienNombre && todoBienApellido && todoBienCedula && todoBienComboBox && todoBienUsuario && todoBienContrasenia)
            {
                pictureBoxCircularCheck.Visible = true;
                pictureBoxCircularCheck.Image = Properties.Resources.iconCheck38; // Ícono de correcto


            }
            else
            {
                pictureBoxCircularCheck.Visible = true;
                pictureBoxCircularCheck.Image = Properties.Resources.iconoError; // Ícono de error

            }
        }

        #endregion

        #region SecciónModificar
        public string NombreDelUsuario
        {
            get { return textBoxBordesRedondeadosNombre.Textos; }
            set { textBoxBordesRedondeadosNombre.Textos = value; }
        }
        public string ApellidoUsuario
        {
            get { return textBoxBordesRedondeadosApellido.Textos; }
            set { textBoxBordesRedondeadosApellido.Textos = value; }
        }
        public string CedulaUsuario
        {
            get { return textBoxBordesRedondeadosCedula.Textos; }
            set { textBoxBordesRedondeadosCedula.Textos = value; }
        }
        public int TipoUsuario
        {
            get { return comboBoxRol.SelectedIndex; }
            set { comboBoxRol.SelectedIndex = value; }
        }

        public string NombreUsuario
        {
            get { return textBoxBordesRedondeadosUsuario.Textos; }
            set { textBoxBordesRedondeadosUsuario.Textos = value; }
        }

        public string ContraseñaUsuario
        {
            get { return textBoxBordesRedondeadosContrasenia.Textos; }
            set { textBoxBordesRedondeadosContrasenia.Textos = value; }
        }

        public bool ModoModificar
        {
            get { return modoModificar; }
            set
            {
                if (value)
                {
                    textBoxBordesRedondeadosCedula.Enabled = false;
                    textBoxBordesRedondeadosApellido.Enabled = false;
                    textBoxBordesRedondeadosNombre.Enabled = false;
                    lblAltaUsuario.Text = "MODIFICAR USUARIO";

                    modoModificar = true;
                }
                else
                {
                    textBoxBordesRedondeadosCedula.Enabled = true;
                    textBoxBordesRedondeadosApellido.Enabled = true;
                    textBoxBordesRedondeadosNombre.Enabled = true;
                    lblAltaUsuario.Text = "ALTA USUARIO";

                    modoModificar = false;
                }
            }
        }

        public object ComboBoxRol { get; private set; }
        #endregion

        #region TextChanged
        private void textBoxBordesRedondeadosNombre__TextChanged(object sender, EventArgs e)
        {
            lblNombre1.Text = textBoxBordesRedondeadosNombre.Textos;
        }

        private void textBoxBordesRedondeadosApellido__TextChanged(object sender, EventArgs e)
        {
            lblApellido1.Text = textBoxBordesRedondeadosApellido.Textos;
        }

        private void textBoxBordesRedondeadosCedula__TextChanged(object sender, EventArgs e)
        {
            lblCedula2.Text = textBoxBordesRedondeadosCedula.Textos;
        }

        private void textBoxBordesRedondeadosUsuario__TextChanged(object sender, EventArgs e)
        {
            lblUsuario2.Text = textBoxBordesRedondeadosUsuario.Textos;
        }

        private void textBoxBordesRedondeadosContrasenia__TextChanged(object sender, EventArgs e)
        {
            lblContrasenia2.Text = textBoxBordesRedondeadosContrasenia.Textos;
        }

        private void comboBoxRol_TextChanged(object sender, EventArgs e)
        {
            lblRol2.Text = comboBoxRol.Text;
        }
        #endregion
    }
}