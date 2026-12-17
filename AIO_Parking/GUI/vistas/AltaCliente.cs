using AIO_Parking.GUI.Notificaciones;
using Logica.Validacion;
using System;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;


namespace AIO_Parking.GUI.vistas
{
    public partial class AltaCliente : Form
    {
        private bool modoModificar = false;

        private PictureBox pictureBoxCirculos;
        private Label lblAltaCliente;
        private BotonRedondeados botonRedondeadosAtrás;
        private BotonRedondeados botonRedondeadosGuardar;
        private Panel panelContenedorTextFields;
        private Label lblApellidoCliente;
        private Label lblTelefonoCliente;
        private Label lblMje1;
        private Label lblNombreCliente;
        private controles.TextBoxBordesRedondeados textBoxBordesRedondeadosTelefono;
        private controles.TextBoxBordesRedondeados textBoxBordesRedondeadosCedulaCliente;
        private controles.TextBoxBordesRedondeados textBoxBordesRedondeadosApellidoCliente;
        private controles.TextBoxBordesRedondeados textBoxBordesRedondeadosNombreCliente;
        private Label lblDatosNeua;
        private Panel panelSombras;
        private Panel panelContenedorDatos;
        private Label lblTelefono2;
        private Label lblCedula2;
        private Label lblNombre2;
        private Label lblTelefono;
        private Label lblCedula;
        private Label lblNombreCompleto;
        private BotonRedondeados botonRedondeadosAñadirFoto;
        private PictureBoxCircular pictureBoxCircularFotoPerfil;
        private Label lblMjeCedula;
        private Label lblCedula1;
        private bool todoBienNombre = false;
        private bool todoBienApellido = false;
        private bool todoBienCedula = false;
        private bool todoBienTelefono = false;
        private Label lblApellido2;
        private Label lblApellido;
        private PictureBoxCircular pictureBoxCircularCheck;
        

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]

        private static extern IntPtr CreateRoundRectRgn
          (
              int nbordeIzquierdo,  // x-coordinate of upper-left corner
              int nbordeSuperior,  // y-coordinate of upper-left corner
              int nbordeDerecho,  // x-coordinate of lower-right corner
              int nbordeInferior, // y-coordinate of lower-right corner
              int nWidthEllipse, // height of ellipse
              int nHeightEllipse // width of ellipse
          );

        private AIO_Parking_Principal AIOprincipal;
        public AltaCliente(AIO_Parking_Principal AIOprincipal)
        {
            InitializeComponent();
            this.AIOprincipal = AIOprincipal;
            initComponentVistaAltaCliente();

            // Suscribir al evento de búsqueda
            AIOprincipal.ppb.BuscarClicked += Ppb_BuscarClicked;
        }

        private void Ppb_BuscarClicked(object sender, EventArgs e)
        {
            // Obtener el texto de búsqueda
            string textoBusqueda = AIOprincipal.ppb.Busqueda;

            // Implementa aquí la lógica de búsqueda específica para AltaCliente
            MessageBox.Show($"Buscando: ");
        }

        // Desuscribirse del evento cuando el formulario se cierra
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            AIOprincipal.ppb.BuscarClicked -= Ppb_BuscarClicked;
            base.OnFormClosing(e);
        }


        private void AltaCliente_Load(object sender, EventArgs e)
        {
            this.AIOprincipal.ppb.iconButtonBuscar.MouseClick += IconButtonBuscar_MouseClick;
        }

        private void IconButtonBuscar_MouseClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Funciona");
        }






        #region Designer Cliente
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AltaCliente));
            this.lblAltaCliente = new System.Windows.Forms.Label();
            this.panelContenedorTextFields = new System.Windows.Forms.Panel();
            this.lblMjeCedula = new System.Windows.Forms.Label();
            this.lblCedula1 = new System.Windows.Forms.Label();
            this.textBoxBordesRedondeadosTelefono = new AIO_Parking.GUI.controles.TextBoxBordesRedondeados();
            this.textBoxBordesRedondeadosCedulaCliente = new AIO_Parking.GUI.controles.TextBoxBordesRedondeados();
            this.botonRedondeadosGuardar = new AIO_Parking.GUI.BotonRedondeados();
            this.textBoxBordesRedondeadosApellidoCliente = new AIO_Parking.GUI.controles.TextBoxBordesRedondeados();
            this.textBoxBordesRedondeadosNombreCliente = new AIO_Parking.GUI.controles.TextBoxBordesRedondeados();
            this.lblApellidoCliente = new System.Windows.Forms.Label();
            this.lblTelefonoCliente = new System.Windows.Forms.Label();
            this.lblMje1 = new System.Windows.Forms.Label();
            this.lblNombreCliente = new System.Windows.Forms.Label();
            this.lblDatosNeua = new System.Windows.Forms.Label();
            this.panelSombras = new System.Windows.Forms.Panel();
            this.panelContenedorDatos = new System.Windows.Forms.Panel();
            this.pictureBoxCircularCheck = new AIO_Parking.GUI.PictureBoxCircular();
            this.lblApellido2 = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblTelefono2 = new System.Windows.Forms.Label();
            this.lblCedula2 = new System.Windows.Forms.Label();
            this.lblNombre2 = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblCedula = new System.Windows.Forms.Label();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.botonRedondeadosAñadirFoto = new AIO_Parking.GUI.BotonRedondeados();
            this.pictureBoxCircularFotoPerfil = new AIO_Parking.GUI.PictureBoxCircular();
            this.pictureBoxCirculos = new System.Windows.Forms.PictureBox();
            this.botonRedondeadosAtrás = new AIO_Parking.GUI.BotonRedondeados();
            this.panelContenedorTextFields.SuspendLayout();
            this.panelSombras.SuspendLayout();
            this.panelContenedorDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCircularCheck)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCircularFotoPerfil)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCirculos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAltaCliente
            // 
            this.lblAltaCliente.AutoSize = true;
            this.lblAltaCliente.BackColor = System.Drawing.Color.Transparent;
            this.lblAltaCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAltaCliente.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAltaCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.lblAltaCliente.Location = new System.Drawing.Point(58, 50);
            this.lblAltaCliente.Name = "lblAltaCliente";
            this.lblAltaCliente.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblAltaCliente.Size = new System.Drawing.Size(135, 23);
            this.lblAltaCliente.TabIndex = 87;
            this.lblAltaCliente.Text = "NUEVO CLIENTE";
            this.lblAltaCliente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContenedorTextFields
            // 
            this.panelContenedorTextFields.BackColor = System.Drawing.Color.White;
            this.panelContenedorTextFields.Controls.Add(this.lblMjeCedula);
            this.panelContenedorTextFields.Controls.Add(this.lblCedula1);
            this.panelContenedorTextFields.Controls.Add(this.textBoxBordesRedondeadosTelefono);
            this.panelContenedorTextFields.Controls.Add(this.textBoxBordesRedondeadosCedulaCliente);
            this.panelContenedorTextFields.Controls.Add(this.botonRedondeadosGuardar);
            this.panelContenedorTextFields.Controls.Add(this.textBoxBordesRedondeadosApellidoCliente);
            this.panelContenedorTextFields.Controls.Add(this.textBoxBordesRedondeadosNombreCliente);
            this.panelContenedorTextFields.Controls.Add(this.lblApellidoCliente);
            this.panelContenedorTextFields.Controls.Add(this.lblTelefonoCliente);
            this.panelContenedorTextFields.Controls.Add(this.lblMje1);
            this.panelContenedorTextFields.Controls.Add(this.lblNombreCliente);
            this.panelContenedorTextFields.Controls.Add(this.lblDatosNeua);
            this.panelContenedorTextFields.Location = new System.Drawing.Point(349, 95);
            this.panelContenedorTextFields.Name = "panelContenedorTextFields";
            this.panelContenedorTextFields.Padding = new System.Windows.Forms.Padding(20);
            this.panelContenedorTextFields.Size = new System.Drawing.Size(642, 383);
            this.panelContenedorTextFields.TabIndex = 88;
            // 
            // lblMjeCedula
            // 
            this.lblMjeCedula.AutoSize = true;
            this.lblMjeCedula.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMjeCedula.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblMjeCedula.Location = new System.Drawing.Point(69, 146);
            this.lblMjeCedula.Name = "lblMjeCedula";
            this.lblMjeCedula.Size = new System.Drawing.Size(137, 14);
            this.lblMjeCedula.TabIndex = 42;
            this.lblMjeCedula.Text = " (sin puntos ni guiones)";
            // 
            // lblCedula1
            // 
            this.lblCedula1.AutoSize = true;
            this.lblCedula1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCedula1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCedula1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCedula1.Location = new System.Drawing.Point(7, 145);
            this.lblCedula1.Name = "lblCedula1";
            this.lblCedula1.Size = new System.Drawing.Size(66, 19);
            this.lblCedula1.TabIndex = 41;
            this.lblCedula1.Text = "Cédula *";
            // 
            // textBoxBordesRedondeadosTelefono
            // 
            this.textBoxBordesRedondeadosTelefono.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeadosTelefono.BordeFocusColor = System.Drawing.SystemColors.ActiveBorder;
            this.textBoxBordesRedondeadosTelefono.ColorBorde = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeadosTelefono.EstiloLinea = false;
            this.textBoxBordesRedondeadosTelefono.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.textBoxBordesRedondeadosTelefono.ForeColor = System.Drawing.Color.DimGray;
            this.textBoxBordesRedondeadosTelefono.Location = new System.Drawing.Point(325, 168);
            this.textBoxBordesRedondeadosTelefono.MarcadorPosicionColor = System.Drawing.Color.Gray;
            this.textBoxBordesRedondeadosTelefono.MarcadorPosicionTexto = "";
            this.textBoxBordesRedondeadosTelefono.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxBordesRedondeadosTelefono.Multilinea = false;
            this.textBoxBordesRedondeadosTelefono.Name = "textBoxBordesRedondeadosTelefono";
            this.textBoxBordesRedondeadosTelefono.Padding = new System.Windows.Forms.Padding(7);
            this.textBoxBordesRedondeadosTelefono.PasswordChar = false;
            this.textBoxBordesRedondeadosTelefono.RadioBorde = 5;
            this.textBoxBordesRedondeadosTelefono.Size = new System.Drawing.Size(278, 34);
            this.textBoxBordesRedondeadosTelefono.TabIndex = 40;
            this.textBoxBordesRedondeadosTelefono.TamañoBorde = 1;
            this.textBoxBordesRedondeadosTelefono.Textos = "";
            this.textBoxBordesRedondeadosTelefono._TextChanged += new System.EventHandler(this.textBoxBordesRedondeadosTelefono__TextChanged);
            // 
            // textBoxBordesRedondeadosCedulaCliente
            // 
            this.textBoxBordesRedondeadosCedulaCliente.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeadosCedulaCliente.BordeFocusColor = System.Drawing.SystemColors.ActiveBorder;
            this.textBoxBordesRedondeadosCedulaCliente.ColorBorde = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeadosCedulaCliente.EstiloLinea = false;
            this.textBoxBordesRedondeadosCedulaCliente.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.textBoxBordesRedondeadosCedulaCliente.ForeColor = System.Drawing.Color.DimGray;
            this.textBoxBordesRedondeadosCedulaCliente.Location = new System.Drawing.Point(11, 169);
            this.textBoxBordesRedondeadosCedulaCliente.MarcadorPosicionColor = System.Drawing.Color.Gray;
            this.textBoxBordesRedondeadosCedulaCliente.MarcadorPosicionTexto = "";
            this.textBoxBordesRedondeadosCedulaCliente.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxBordesRedondeadosCedulaCliente.Multilinea = false;
            this.textBoxBordesRedondeadosCedulaCliente.Name = "textBoxBordesRedondeadosCedulaCliente";
            this.textBoxBordesRedondeadosCedulaCliente.Padding = new System.Windows.Forms.Padding(7);
            this.textBoxBordesRedondeadosCedulaCliente.PasswordChar = false;
            this.textBoxBordesRedondeadosCedulaCliente.RadioBorde = 5;
            this.textBoxBordesRedondeadosCedulaCliente.Size = new System.Drawing.Size(278, 34);
            this.textBoxBordesRedondeadosCedulaCliente.TabIndex = 39;
            this.textBoxBordesRedondeadosCedulaCliente.TamañoBorde = 1;
            this.textBoxBordesRedondeadosCedulaCliente.Textos = "";
            this.textBoxBordesRedondeadosCedulaCliente._TextChanged += new System.EventHandler(this.textBoxBordesRedondeadosCedulaCliente__TextChanged);
            // 
            // botonRedondeadosGuardar
            // 
            this.botonRedondeadosGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosGuardar.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosGuardar.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botonRedondeadosGuardar.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosGuardar.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.botonRedondeadosGuardar.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosGuardar.Icono = null;
            this.botonRedondeadosGuardar.Location = new System.Drawing.Point(493, 339);
            this.botonRedondeadosGuardar.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosGuardar.Name = "botonRedondeadosGuardar";
            this.botonRedondeadosGuardar.RadioBorde = 35;
            this.botonRedondeadosGuardar.Size = new System.Drawing.Size(140, 35);
            this.botonRedondeadosGuardar.TabIndex = 85;
            this.botonRedondeadosGuardar.TamañoBorde = 0;
            this.botonRedondeadosGuardar.Text = "Guardar";
            this.botonRedondeadosGuardar.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosGuardar.UseVisualStyleBackColor = false;
            this.botonRedondeadosGuardar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAñadir_MouseClick);
            // 
            // textBoxBordesRedondeadosApellidoCliente
            // 
            this.textBoxBordesRedondeadosApellidoCliente.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeadosApellidoCliente.BordeFocusColor = System.Drawing.SystemColors.ActiveBorder;
            this.textBoxBordesRedondeadosApellidoCliente.ColorBorde = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeadosApellidoCliente.EstiloLinea = false;
            this.textBoxBordesRedondeadosApellidoCliente.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.textBoxBordesRedondeadosApellidoCliente.ForeColor = System.Drawing.Color.DimGray;
            this.textBoxBordesRedondeadosApellidoCliente.Location = new System.Drawing.Point(325, 80);
            this.textBoxBordesRedondeadosApellidoCliente.MarcadorPosicionColor = System.Drawing.Color.Gray;
            this.textBoxBordesRedondeadosApellidoCliente.MarcadorPosicionTexto = "";
            this.textBoxBordesRedondeadosApellidoCliente.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxBordesRedondeadosApellidoCliente.Multilinea = false;
            this.textBoxBordesRedondeadosApellidoCliente.Name = "textBoxBordesRedondeadosApellidoCliente";
            this.textBoxBordesRedondeadosApellidoCliente.Padding = new System.Windows.Forms.Padding(7);
            this.textBoxBordesRedondeadosApellidoCliente.PasswordChar = false;
            this.textBoxBordesRedondeadosApellidoCliente.RadioBorde = 5;
            this.textBoxBordesRedondeadosApellidoCliente.Size = new System.Drawing.Size(278, 34);
            this.textBoxBordesRedondeadosApellidoCliente.TabIndex = 38;
            this.textBoxBordesRedondeadosApellidoCliente.TamañoBorde = 1;
            this.textBoxBordesRedondeadosApellidoCliente.Textos = "";
            this.textBoxBordesRedondeadosApellidoCliente._TextChanged += new System.EventHandler(this.textBoxBordesRedondeadosApellidoCliente__TextChanged);
            // 
            // textBoxBordesRedondeadosNombreCliente
            // 
            this.textBoxBordesRedondeadosNombreCliente.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeadosNombreCliente.BordeFocusColor = System.Drawing.SystemColors.ActiveBorder;
            this.textBoxBordesRedondeadosNombreCliente.ColorBorde = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeadosNombreCliente.EstiloLinea = false;
            this.textBoxBordesRedondeadosNombreCliente.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.textBoxBordesRedondeadosNombreCliente.ForeColor = System.Drawing.Color.DimGray;
            this.textBoxBordesRedondeadosNombreCliente.Location = new System.Drawing.Point(10, 80);
            this.textBoxBordesRedondeadosNombreCliente.MarcadorPosicionColor = System.Drawing.Color.Gray;
            this.textBoxBordesRedondeadosNombreCliente.MarcadorPosicionTexto = "";
            this.textBoxBordesRedondeadosNombreCliente.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxBordesRedondeadosNombreCliente.Multilinea = false;
            this.textBoxBordesRedondeadosNombreCliente.Name = "textBoxBordesRedondeadosNombreCliente";
            this.textBoxBordesRedondeadosNombreCliente.Padding = new System.Windows.Forms.Padding(7);
            this.textBoxBordesRedondeadosNombreCliente.PasswordChar = false;
            this.textBoxBordesRedondeadosNombreCliente.RadioBorde = 5;
            this.textBoxBordesRedondeadosNombreCliente.Size = new System.Drawing.Size(278, 34);
            this.textBoxBordesRedondeadosNombreCliente.TabIndex = 37;
            this.textBoxBordesRedondeadosNombreCliente.TamañoBorde = 1;
            this.textBoxBordesRedondeadosNombreCliente.Textos = "";
            this.textBoxBordesRedondeadosNombreCliente._TextChanged += new System.EventHandler(this.textBoxBordesRedondeadosNombreCliente__TextChanged);
            // 
            // lblApellidoCliente
            // 
            this.lblApellidoCliente.AutoSize = true;
            this.lblApellidoCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblApellidoCliente.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApellidoCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblApellidoCliente.Location = new System.Drawing.Point(321, 57);
            this.lblApellidoCliente.Name = "lblApellidoCliente";
            this.lblApellidoCliente.Size = new System.Drawing.Size(74, 19);
            this.lblApellidoCliente.TabIndex = 32;
            this.lblApellidoCliente.Text = "Apellido *";
            // 
            // lblTelefonoCliente
            // 
            this.lblTelefonoCliente.AutoSize = true;
            this.lblTelefonoCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTelefonoCliente.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelefonoCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTelefonoCliente.Location = new System.Drawing.Point(321, 145);
            this.lblTelefonoCliente.Name = "lblTelefonoCliente";
            this.lblTelefonoCliente.Size = new System.Drawing.Size(77, 19);
            this.lblTelefonoCliente.TabIndex = 30;
            this.lblTelefonoCliente.Text = "Teléfono *";
            // 
            // lblMje1
            // 
            this.lblMje1.AutoSize = true;
            this.lblMje1.Font = new System.Drawing.Font("Quicksand", 9F);
            this.lblMje1.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblMje1.Location = new System.Drawing.Point(7, 247);
            this.lblMje1.Name = "lblMje1";
            this.lblMje1.Size = new System.Drawing.Size(298, 18);
            this.lblMje1.TabIndex = 17;
            this.lblMje1.Text = "Todos los campos que contienen (*) son obligatorios.";
            // 
            // lblNombreCliente
            // 
            this.lblNombreCliente.AutoSize = true;
            this.lblNombreCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblNombreCliente.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblNombreCliente.Location = new System.Drawing.Point(7, 57);
            this.lblNombreCliente.Name = "lblNombreCliente";
            this.lblNombreCliente.Size = new System.Drawing.Size(72, 19);
            this.lblNombreCliente.TabIndex = 21;
            this.lblNombreCliente.Text = "Nombre *";
            // 
            // lblDatosNeua
            // 
            this.lblDatosNeua.AutoSize = true;
            this.lblDatosNeua.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDatosNeua.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblDatosNeua.Location = new System.Drawing.Point(6, 10);
            this.lblDatosNeua.Name = "lblDatosNeua";
            this.lblDatosNeua.Size = new System.Drawing.Size(142, 19);
            this.lblDatosNeua.TabIndex = 0;
            this.lblDatosNeua.Text = "DATOS DEL CLIENTE";
            // 
            // panelSombras
            // 
            this.panelSombras.BackColor = System.Drawing.Color.Transparent;
            this.panelSombras.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelSombras.BackgroundImage")));
            this.panelSombras.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelSombras.Controls.Add(this.panelContenedorDatos);
            this.panelSombras.Location = new System.Drawing.Point(31, 76);
            this.panelSombras.Name = "panelSombras";
            this.panelSombras.Size = new System.Drawing.Size(293, 403);
            this.panelSombras.TabIndex = 68;
            // 
            // panelContenedorDatos
            // 
            this.panelContenedorDatos.BackColor = System.Drawing.Color.White;
            this.panelContenedorDatos.Controls.Add(this.pictureBoxCircularCheck);
            this.panelContenedorDatos.Controls.Add(this.lblApellido2);
            this.panelContenedorDatos.Controls.Add(this.lblApellido);
            this.panelContenedorDatos.Controls.Add(this.lblTelefono2);
            this.panelContenedorDatos.Controls.Add(this.lblCedula2);
            this.panelContenedorDatos.Controls.Add(this.lblNombre2);
            this.panelContenedorDatos.Controls.Add(this.lblTelefono);
            this.panelContenedorDatos.Controls.Add(this.lblCedula);
            this.panelContenedorDatos.Controls.Add(this.lblNombreCompleto);
            this.panelContenedorDatos.Controls.Add(this.botonRedondeadosAñadirFoto);
            this.panelContenedorDatos.Controls.Add(this.pictureBoxCircularFotoPerfil);
            this.panelContenedorDatos.Location = new System.Drawing.Point(31, 38);
            this.panelContenedorDatos.Name = "panelContenedorDatos";
            this.panelContenedorDatos.Size = new System.Drawing.Size(233, 331);
            this.panelContenedorDatos.TabIndex = 0;
            // 
            // pictureBoxCircularCheck
            // 
            this.pictureBoxCircularCheck.AnguloGradiente = 50F;
            this.pictureBoxCircularCheck.ColorBorde = System.Drawing.Color.RoyalBlue;
            this.pictureBoxCircularCheck.ColorBorde2 = System.Drawing.Color.HotPink;
            this.pictureBoxCircularCheck.EstiloCapBorde = System.Drawing.Drawing2D.DashCap.Flat;
            this.pictureBoxCircularCheck.EstiloLineaBorde = System.Drawing.Drawing2D.DashStyle.Solid;
//           this.pictureBoxCircularCheck.Image = Properties.Resources.iconCheck38;
            this.pictureBoxCircularCheck.Location = new System.Drawing.Point(95, 275);
            this.pictureBoxCircularCheck.Name = "pictureBoxCircularCheck";
            this.pictureBoxCircularCheck.Size = new System.Drawing.Size(40, 40);
            this.pictureBoxCircularCheck.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBoxCircularCheck.TabIndex = 14;
            this.pictureBoxCircularCheck.TabStop = false;
            this.pictureBoxCircularCheck.TamañoBorde = 0;
            // 
            // lblApellido2
            // 
            this.lblApellido2.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblApellido2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblApellido2.Location = new System.Drawing.Point(84, 182);
            this.lblApellido2.Name = "lblApellido2";
            this.lblApellido2.Size = new System.Drawing.Size(122, 22);
            this.lblApellido2.TabIndex = 12;
            // 
            // lblApellido
            // 
            this.lblApellido.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApellido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblApellido.Location = new System.Drawing.Point(23, 183);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(65, 22);
            this.lblApellido.TabIndex = 11;
            this.lblApellido.Text = "Apellido:";
            // 
            // lblTelefono2
            // 
            this.lblTelefono2.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTelefono2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTelefono2.Location = new System.Drawing.Point(84, 244);
            this.lblTelefono2.Name = "lblTelefono2";
            this.lblTelefono2.Size = new System.Drawing.Size(114, 22);
            this.lblTelefono2.TabIndex = 10;
            // 
            // lblCedula2
            // 
            this.lblCedula2.BackColor = System.Drawing.Color.Transparent;
            this.lblCedula2.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCedula2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCedula2.Location = new System.Drawing.Point(72, 213);
            this.lblCedula2.Name = "lblCedula2";
            this.lblCedula2.Size = new System.Drawing.Size(126, 22);
            this.lblCedula2.TabIndex = 9;
            // 
            // lblNombre2
            // 
            this.lblNombre2.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblNombre2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblNombre2.Location = new System.Drawing.Point(80, 152);
            this.lblNombre2.Name = "lblNombre2";
            this.lblNombre2.Size = new System.Drawing.Size(126, 22);
            this.lblNombre2.TabIndex = 8;
            // 
            // lblTelefono
            // 
            this.lblTelefono.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelefono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTelefono.Location = new System.Drawing.Point(22, 245);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(76, 22);
            this.lblTelefono.TabIndex = 5;
            this.lblTelefono.Text = "Teléfono:";
            // 
            // lblCedula
            // 
            this.lblCedula.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCedula.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCedula.Location = new System.Drawing.Point(23, 214);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Size = new System.Drawing.Size(65, 22);
            this.lblCedula.TabIndex = 4;
            this.lblCedula.Text = "Cédula:";
            // 
            // lblNombreCompleto
            // 
            this.lblNombreCompleto.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreCompleto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblNombreCompleto.Location = new System.Drawing.Point(23, 153);
            this.lblNombreCompleto.Name = "lblNombreCompleto";
            this.lblNombreCompleto.Size = new System.Drawing.Size(65, 22);
            this.lblNombreCompleto.TabIndex = 0;
            this.lblNombreCompleto.Text = "Nombre:";
            // 
            // botonRedondeadosAñadirFoto
            // 
            this.botonRedondeadosAñadirFoto.BackColor = System.Drawing.Color.SteelBlue;
            this.botonRedondeadosAñadirFoto.BackgroundColor = System.Drawing.Color.SteelBlue;
            this.botonRedondeadosAñadirFoto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosAñadirFoto.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosAñadirFoto.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosAñadirFoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosAñadirFoto.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosAñadirFoto.Icono = null;
            this.botonRedondeadosAñadirFoto.Image = ((System.Drawing.Image)(resources.GetObject("botonRedondeadosAñadirFoto.Image")));
            this.botonRedondeadosAñadirFoto.Location = new System.Drawing.Point(121, 88);
            this.botonRedondeadosAñadirFoto.Name = "botonRedondeadosAñadirFoto";
            this.botonRedondeadosAñadirFoto.RadioBorde = 40;
            this.botonRedondeadosAñadirFoto.Size = new System.Drawing.Size(40, 40);
            this.botonRedondeadosAñadirFoto.TabIndex = 3;
            this.botonRedondeadosAñadirFoto.TamañoBorde = 0;
            this.botonRedondeadosAñadirFoto.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosAñadirFoto.UseVisualStyleBackColor = false;
            this.botonRedondeadosAñadirFoto.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAñadirFoto_MouseClick);
            // 
            // pictureBoxCircularFotoPerfil
            // 
            this.pictureBoxCircularFotoPerfil.AnguloGradiente = 50F;
            this.pictureBoxCircularFotoPerfil.ColorBorde = System.Drawing.Color.RoyalBlue;
            this.pictureBoxCircularFotoPerfil.ColorBorde2 = System.Drawing.Color.HotPink;
            this.pictureBoxCircularFotoPerfil.EstiloCapBorde = System.Drawing.Drawing2D.DashCap.Flat;
            this.pictureBoxCircularFotoPerfil.EstiloLineaBorde = System.Drawing.Drawing2D.DashStyle.Solid;
            this.pictureBoxCircularFotoPerfil.Location = new System.Drawing.Point(65, 26);
            this.pictureBoxCircularFotoPerfil.Name = "pictureBoxCircularFotoPerfil";
            this.pictureBoxCircularFotoPerfil.Size = new System.Drawing.Size(96, 96);
            this.pictureBoxCircularFotoPerfil.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBoxCircularFotoPerfil.TabIndex = 0;
            this.pictureBoxCircularFotoPerfil.TabStop = false;
            this.pictureBoxCircularFotoPerfil.TamañoBorde = 2;
            // 
            // pictureBoxCirculos
            // 
            this.pictureBoxCirculos.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxCirculos.Image")));
            this.pictureBoxCirculos.Location = new System.Drawing.Point(914, 505);
            this.pictureBoxCirculos.Name = "pictureBoxCirculos";
            this.pictureBoxCirculos.Size = new System.Drawing.Size(203, 106);
            this.pictureBoxCirculos.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxCirculos.TabIndex = 89;
            this.pictureBoxCirculos.TabStop = false;
            // 
            // botonRedondeadosAtrás
            // 
            this.botonRedondeadosAtrás.BackColor = System.Drawing.Color.Transparent;
            this.botonRedondeadosAtrás.BackgroundColor = System.Drawing.Color.Transparent;
            this.botonRedondeadosAtrás.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosAtrás.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosAtrás.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosAtrás.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosAtrás.ForeColor = System.Drawing.Color.Transparent;
            this.botonRedondeadosAtrás.Icono = null;
            this.botonRedondeadosAtrás.Image = ((System.Drawing.Image)(resources.GetObject("botonRedondeadosAtrás.Image")));
            this.botonRedondeadosAtrás.Location = new System.Drawing.Point(14, 14);
            this.botonRedondeadosAtrás.Name = "botonRedondeadosAtrás";
            this.botonRedondeadosAtrás.RadioBorde = 40;
            this.botonRedondeadosAtrás.Size = new System.Drawing.Size(40, 40);
            this.botonRedondeadosAtrás.TabIndex = 86;
            this.botonRedondeadosAtrás.TamañoBorde = 0;
            this.botonRedondeadosAtrás.TextColor = System.Drawing.Color.Transparent;
            this.botonRedondeadosAtrás.UseVisualStyleBackColor = false;
            this.botonRedondeadosAtrás.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAtrás_MouseClick);
            // 
            // AltaCliente
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1068, 609);
            this.Controls.Add(this.panelSombras);
            this.Controls.Add(this.pictureBoxCirculos);
            this.Controls.Add(this.lblAltaCliente);
            this.Controls.Add(this.botonRedondeadosAtrás);
            this.Controls.Add(this.panelContenedorTextFields);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AltaCliente";
            this.panelContenedorTextFields.ResumeLayout(false);
            this.panelContenedorTextFields.PerformLayout();
            this.panelSombras.ResumeLayout(false);
            this.panelContenedorDatos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCircularCheck)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCircularFotoPerfil)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCirculos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        #region InitComponent Personalizado
        private void initComponentVistaAltaCliente()
        {
            //Bordes redondeados de combobox rol y panel foto perfil

            panelContenedorDatos.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedorDatos.Width, panelContenedorDatos.Height, 12, 12));
            pictureBoxCircularCheck.Visible = false;

        }
        #endregion 

        #region Método Mostrar Notificaciones
        private void MostrarPanelNotificaciones(int idError)
        {
            PopUpAll_InOne popups = new PopUpAll_InOne(AIOprincipal, idError);
            popups.MostrarNotificacion();
        }
        #endregion

        #region Eventos Mouseclick
        #region Volver atrás MouseClick
        private void botonRedondeadosAtrás_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                InterfazCliente clientes = new InterfazCliente(this.AIOprincipal);
                AIOprincipal.abrirForm(clientes);
            }
        }
        #endregion

      

        #region Añadir Foto

        private OpenFileDialog fotoPerfil;
        private void botonRedondeadosAñadirFoto_MouseClick(object sender, MouseEventArgs e)
        {
            using (fotoPerfil = new OpenFileDialog())
            {
                fotoPerfil.Filter = "archivos de imagenes (*.png; *.jpg; *.jpeg) | *.png; *.jpg; *.jpeg";
                if (fotoPerfil.ShowDialog() == DialogResult.OK)
                {
                    string rutaImagen = fotoPerfil.FileName;
                    if (pictureBoxCircularFotoPerfil.Image != null)
                    {
                        pictureBoxCircularFotoPerfil.Image.Dispose();
                    }
                    pictureBoxCircularFotoPerfil.Image = Image.FromFile(rutaImagen);
                    pictureBoxCircularFotoPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }

        }
        #endregion
        #endregion



        #region GuardarFotoPerfil
        private string GuardarFotoPerfil(string rutaOriginal)
        {


            if (pictureBoxCircularFotoPerfil.Image != null && !string.IsNullOrEmpty(rutaOriginal))

            {

                //Guardamos las imagenes
                string imgPerfil = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                //Creo una carpeta dentro de la ruta que adjudique para que se guarden todas las fotos.
                string carpetaDestino = Path.Combine(imgPerfil, "FotosPerfil");

                // Crear el directorio si no existe
                Directory.CreateDirectory(carpetaDestino);

                // Generar ruta completa con nombre único y la guardamos
                string fotoDestino = Path.Combine(carpetaDestino, Guid.NewGuid().ToString() + Path.GetExtension(rutaOriginal));

                // Trasladamos la imagen origina se va a copiar en fotoDestino
                File.Copy(rutaOriginal, fotoDestino); // true permite sobrescribir si existe
                                                      // Retornar la ruta de la imagen guardada

                return fotoDestino;


            }
            else
            {
                return null;
            }

        }

        #endregion

        private void AgregarInicialesEnPictureBox()
        {
            // Tomar primera letra del nombre y apellido
            string iniciales = "";
            if (!string.IsNullOrEmpty(textBoxBordesRedondeadosNombreCliente.Textos))
                iniciales += textBoxBordesRedondeadosNombreCliente.Textos[0];
            if (!string.IsNullOrEmpty(textBoxBordesRedondeadosApellidoCliente.Textos))
                iniciales += textBoxBordesRedondeadosApellidoCliente.Textos[0];

            // Crear una imagen con las iniciales
            Bitmap bmp = new Bitmap(pictureBoxCircularFotoPerfil.Width, pictureBoxCircularFotoPerfil.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.SteelBlue); // Color de fondo
                using (Font font = new Font("Calibri", 14, FontStyle.Bold))
                using (Brush brush = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString(iniciales.ToUpper(), font, brush,
                                new RectangleF(0, 0, bmp.Width, bmp.Height), sf);
                }
            }

            pictureBoxCircularFotoPerfil.Image = bmp;
        }

        #region MouseClick AñadirCliente
        private void botonRedondeadosAñadir_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                pictureBoxCircularCheck.Visible = false;
                if (modoModificar)
                {

                    ValidarCamposVacios();
                    ActualizarIconoTjta();
                    // GuardarFotoPerfil();
                    if (todoBienNombre && todoBienApellido && todoBienCedula && todoBienTelefono)
                    {

                        ValidarFormato();
                        ActualizarIconoTjta();
                        if (todoBienNombre && todoBienApellido && todoBienCedula && todoBienTelefono)
                        {
                            string rutaImagen = GuardarFotoPerfil(fotoPerfil.FileName);
                            Logica.Modificacion.LogicaModificacionesClientes logicaModificar = new Logica.Modificacion.LogicaModificacionesClientes();
                            int resultado = logicaModificar.modificarCLiente(textBoxBordesRedondeadosCedulaCliente.Textos, textBoxBordesRedondeadosNombreCliente.Textos, textBoxBordesRedondeadosApellidoCliente.Textos, textBoxBordesRedondeadosTelefono.Textos, rutaImagen);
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

                    if (todoBienNombre && todoBienApellido && todoBienCedula && todoBienTelefono)
                    {
                        ValidarFormato();
                        ActualizarIconoTjta();
                        if (todoBienNombre && todoBienApellido && todoBienCedula && todoBienTelefono)
                        {
                            string rutaImagen = null;
                            if (pictureBoxCircularFotoPerfil.Image != null && fotoPerfil != null)
                            {
                                rutaImagen = GuardarFotoPerfil(fotoPerfil.FileName);
                            }

                            Logica.Altas.LogicaCliente logicaAlta = new Logica.Altas.LogicaCliente();
                            int resultado = logicaAlta.validacionDatosCliente(textBoxBordesRedondeadosCedulaCliente.Textos, textBoxBordesRedondeadosNombreCliente.Textos,
                            textBoxBordesRedondeadosApellidoCliente.Textos, textBoxBordesRedondeadosTelefono.Textos, rutaImagen);

                            switch (resultado)
                            {
                                case 0:
                                    MostrarPanelNotificaciones(10); //error al guardar la información
                                    break;
                                case 1:


                                    LimpiezaDatos();
                                    MostrarPanelNotificaciones(1); //datos guardados correctamente

                                    break;
                                case 2:
                                    MostrarPanelNotificaciones(7); //error de base de datos 
                                    break;
                                case 3:

                                    MostrarPanelNotificaciones(15); //Datos duplicados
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
            }



        }
        #endregion

        #region Validaciones CamposVacios

        private void ValidarCamposVacios()
        {
            // Validación de nombre (campo vacío)
            if (textBoxBordesRedondeadosNombreCliente.Textos == "")
            {
                todoBienNombre = false;
                textBoxBordesRedondeadosNombreCliente.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienNombre = true;
                textBoxBordesRedondeadosNombreCliente.ColorBorde = Color.Transparent;
            }

            // Validación de apellido (campo vacío)
            if (textBoxBordesRedondeadosApellidoCliente.Textos == "")
            {
                todoBienApellido = false;
                textBoxBordesRedondeadosApellidoCliente.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienApellido = true;
                textBoxBordesRedondeadosApellidoCliente.ColorBorde = Color.Transparent;
            }

            // Validación de cédula (campo vacío)
            if (textBoxBordesRedondeadosCedulaCliente.Textos == "")
            {
                todoBienCedula = false;
                textBoxBordesRedondeadosCedulaCliente.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienCedula = true;
                textBoxBordesRedondeadosCedulaCliente.ColorBorde = Color.Transparent;
            }

            // Validación de teléfono (campo vacío)
            if (textBoxBordesRedondeadosTelefono.Textos == "")
            {
                todoBienTelefono = false;
                textBoxBordesRedondeadosTelefono.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienTelefono = true;
                textBoxBordesRedondeadosTelefono.ColorBorde = Color.Transparent;
            }
        }
        #endregion

        #region ValidarFormato
        private void ValidarFormato()
        {
            ValidacionesGenerales validacion = new ValidacionesGenerales();
            // Validación de nombre (debe contener solo letras y longitud válida)
            if (!validacion.validarLetras(textBoxBordesRedondeadosNombreCliente.Textos) ||
                textBoxBordesRedondeadosNombreCliente.Textos.Length <= 2 ||
                textBoxBordesRedondeadosNombreCliente.Textos.Length > 14)
            {
                todoBienNombre = false;
                textBoxBordesRedondeadosNombreCliente.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienNombre = true;
                textBoxBordesRedondeadosNombreCliente.ColorBorde = Color.Transparent;
            }

            // Validación de apellido (debe contener solo letras y longitud válida)
            if (!validacion.validarLetras(textBoxBordesRedondeadosApellidoCliente.Textos) ||
                textBoxBordesRedondeadosApellidoCliente.Textos.Length <= 2 ||
                textBoxBordesRedondeadosApellidoCliente.Textos.Length > 14)
            {
                todoBienApellido = false;
                textBoxBordesRedondeadosApellidoCliente.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienApellido = true;
                textBoxBordesRedondeadosApellidoCliente.ColorBorde = Color.Transparent;
            }

            // Validación de cédula (debe contener solo números y longitud válida)
            if (!validacion.validarNumeros(textBoxBordesRedondeadosCedulaCliente.Textos) ||
                textBoxBordesRedondeadosCedulaCliente.Textos.Length < 7 ||
                textBoxBordesRedondeadosCedulaCliente.Textos.Length > 8)
            {
                todoBienCedula = false;
                textBoxBordesRedondeadosCedulaCliente.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienCedula = true;
                textBoxBordesRedondeadosCedulaCliente.ColorBorde = Color.Transparent;
            }

            // Validación de teléfono (debe conteaner solo números y tener 10 caracteres)
            if (!validacion.validarNumeros(textBoxBordesRedondeadosTelefono.Textos) ||
                textBoxBordesRedondeadosTelefono.Textos.Length != 9)
            {
                todoBienTelefono = false;
                textBoxBordesRedondeadosTelefono.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienTelefono = true;
                textBoxBordesRedondeadosTelefono.ColorBorde = Color.Transparent;
            }
        }
        #endregion

        #region Sección Modificar
        public string NombreCliente
        {
            get { return textBoxBordesRedondeadosNombreCliente.Textos; }
            set { textBoxBordesRedondeadosNombreCliente.Textos = value; }
        }
        public string ApellidoCliente
        {
            get { return textBoxBordesRedondeadosApellidoCliente.Textos; }
            set { textBoxBordesRedondeadosApellidoCliente.Textos = value; }
        }
        public string CedulaCliente
        {
            get { return textBoxBordesRedondeadosCedulaCliente.Textos; }
            set { textBoxBordesRedondeadosCedulaCliente.Textos = value; }
        }
        public string TelefonoCliente
        {
            get { return textBoxBordesRedondeadosTelefono.Textos; }
            set { textBoxBordesRedondeadosTelefono.Textos = value; }
        }

        public bool ModoModificar
        {
            get { return modoModificar; }
            set
            {
                if (value)
                {
                    textBoxBordesRedondeadosCedulaCliente.Enabled = false;
                    lblAltaCliente.Text = "MODIFICAR CLIENTE";

                    modoModificar = true;
                }
                else
                {
                    textBoxBordesRedondeadosCedulaCliente.Enabled = true;
                    lblAltaCliente.Text = "ALTA CLIENTE";

                    modoModificar = false;

                }
            }
        }
        #endregion

        #region LimpiezaDatos
        private void LimpiezaDatos()
        {
            // Limpiar los textos de los TextBox
            textBoxBordesRedondeadosNombreCliente.Textos = "";
            textBoxBordesRedondeadosApellidoCliente.Textos = "";
            textBoxBordesRedondeadosCedulaCliente.Textos = "";
            textBoxBordesRedondeadosTelefono.Textos = "";
            if (pictureBoxCircularFotoPerfil.Image != null)
            {
                pictureBoxCircularFotoPerfil.Image.Dispose();  // Libera los recursos de la imagen
                pictureBoxCircularFotoPerfil.Image = null;     // Limpia el PictureBox

            }


            // Restablecer el color de los bordes a transparente (o al color original)
            textBoxBordesRedondeadosNombreCliente.ColorBorde = Color.Transparent;
            textBoxBordesRedondeadosApellidoCliente.ColorBorde = Color.Transparent;
            textBoxBordesRedondeadosCedulaCliente.ColorBorde = Color.Transparent;
            textBoxBordesRedondeadosTelefono.ColorBorde = Color.Transparent;

            // Restablecer las banderas de validación
            todoBienNombre = false;
            todoBienApellido = false;
            todoBienCedula = false;
            todoBienTelefono = false;


        }
        #endregion

        #region TextChanged
        private void textBoxBordesRedondeadosNombreCliente__TextChanged(object sender, EventArgs e)
        {

            lblNombre2.Text = textBoxBordesRedondeadosNombreCliente.Textos;

        }
        private void textBoxBordesRedondeadosApellidoCliente__TextChanged(object sender, EventArgs e)
        {
            lblApellido2.Text = textBoxBordesRedondeadosApellidoCliente.Textos;

        }


        private void textBoxBordesRedondeadosCedulaCliente__TextChanged(object sender, EventArgs e)
        {

            lblCedula2.Text = textBoxBordesRedondeadosCedulaCliente.Textos;

        }

        private void textBoxBordesRedondeadosTelefono__TextChanged(object sender, EventArgs e)
        {
            lblTelefono2.Text = textBoxBordesRedondeadosTelefono.Textos;

        }
        #endregion

        #region ActualizarIconoTjta
        private void ActualizarIconoTjta()
        {
            // Si todos los campos son válidos, mostramos el ícono de "correcto"
            if (todoBienNombre && todoBienApellido && todoBienCedula && todoBienTelefono)
            {
                pictureBoxCircularCheck.Visible = true;
                pictureBoxCircularCheck.Image = Properties.Resources.iconCheck38; // Icono de correcto
            }
            else
            {
                pictureBoxCircularCheck.Visible = true;
                pictureBoxCircularCheck.Image = Properties.Resources.iconoError; // Icono de error
            }

        }
        #endregion

        
    }

}