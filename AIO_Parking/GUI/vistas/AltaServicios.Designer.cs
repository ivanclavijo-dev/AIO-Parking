namespace AIO_Parking.GUI.vistas
{
    partial class AltaServicios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AltaServicios));
            this.lblAltaUsuario = new System.Windows.Forms.Label();
            this.pictureBoxCirculos = new System.Windows.Forms.PictureBox();
            this.panelContenedorTextFields = new System.Windows.Forms.Panel();
            this.lblTipoAB = new System.Windows.Forms.Label();
            this.comboBoxTipoAB = new System.Windows.Forms.ComboBox();
            this.comboBoxTipoVehiculos = new System.Windows.Forms.ComboBox();
            this.lblTipoVehiculo = new System.Windows.Forms.Label();
            this.comboBoxTipoServicio = new System.Windows.Forms.ComboBox();
            this.lblMjeTiempoEstimado = new System.Windows.Forms.Label();
            this.lblTiempoEstimado = new System.Windows.Forms.Label();
            this.textBoxBordesRedondeados1 = new AIO_Parking.GUI.controles.TextBoxBordesRedondeados();
            this.botonRedondeadosGuardar = new AIO_Parking.GUI.BotonRedondeados();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.textBoxBordesRedondeadosPrecio = new AIO_Parking.GUI.controles.TextBoxBordesRedondeados();
            this.lblMje1 = new System.Windows.Forms.Label();
            this.comboBoxDisponibilidad = new System.Windows.Forms.ComboBox();
            this.lblDisponibilidad = new System.Windows.Forms.Label();
            this.lblServicio = new System.Windows.Forms.Label();
            this.lblDatosServicios = new System.Windows.Forms.Label();
            this.botonRedondeadosAtrás = new AIO_Parking.GUI.BotonRedondeados();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCirculos)).BeginInit();
            this.panelContenedorTextFields.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblAltaUsuario
            // 
            this.lblAltaUsuario.AutoSize = true;
            this.lblAltaUsuario.BackColor = System.Drawing.Color.Transparent;
            this.lblAltaUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAltaUsuario.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAltaUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.lblAltaUsuario.Location = new System.Drawing.Point(58, 50);
            this.lblAltaUsuario.Name = "lblAltaUsuario";
            this.lblAltaUsuario.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblAltaUsuario.Size = new System.Drawing.Size(145, 23);
            this.lblAltaUsuario.TabIndex = 70;
            this.lblAltaUsuario.Text = "NUEVO SERVICIO";
            this.lblAltaUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBoxCirculos
            // 
            this.pictureBoxCirculos.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxCirculos.Image")));
            this.pictureBoxCirculos.Location = new System.Drawing.Point(914, 504);
            this.pictureBoxCirculos.Name = "pictureBoxCirculos";
            this.pictureBoxCirculos.Size = new System.Drawing.Size(203, 108);
            this.pictureBoxCirculos.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxCirculos.TabIndex = 75;
            this.pictureBoxCirculos.TabStop = false;
            // 
            // panelContenedorTextFields
            // 
            this.panelContenedorTextFields.BackColor = System.Drawing.Color.White;
            this.panelContenedorTextFields.Controls.Add(this.lblTipoAB);
            this.panelContenedorTextFields.Controls.Add(this.comboBoxTipoAB);
            this.panelContenedorTextFields.Controls.Add(this.comboBoxTipoVehiculos);
            this.panelContenedorTextFields.Controls.Add(this.lblTipoVehiculo);
            this.panelContenedorTextFields.Controls.Add(this.comboBoxTipoServicio);
            this.panelContenedorTextFields.Controls.Add(this.lblMjeTiempoEstimado);
            this.panelContenedorTextFields.Controls.Add(this.lblTiempoEstimado);
            this.panelContenedorTextFields.Controls.Add(this.textBoxBordesRedondeados1);
            this.panelContenedorTextFields.Controls.Add(this.botonRedondeadosGuardar);
            this.panelContenedorTextFields.Controls.Add(this.lblPrecio);
            this.panelContenedorTextFields.Controls.Add(this.textBoxBordesRedondeadosPrecio);
            this.panelContenedorTextFields.Controls.Add(this.lblMje1);
            this.panelContenedorTextFields.Controls.Add(this.comboBoxDisponibilidad);
            this.panelContenedorTextFields.Controls.Add(this.lblDisponibilidad);
            this.panelContenedorTextFields.Controls.Add(this.lblServicio);
            this.panelContenedorTextFields.Controls.Add(this.lblDatosServicios);
            this.panelContenedorTextFields.Location = new System.Drawing.Point(62, 95);
            this.panelContenedorTextFields.Name = "panelContenedorTextFields";
            this.panelContenedorTextFields.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.panelContenedorTextFields.Size = new System.Drawing.Size(958, 393);
            this.panelContenedorTextFields.TabIndex = 76;
            // 
            // lblTipoAB
            // 
            this.lblTipoAB.AutoSize = true;
            this.lblTipoAB.Enabled = false;
            this.lblTipoAB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTipoAB.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoAB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTipoAB.Location = new System.Drawing.Point(288, 55);
            this.lblTipoAB.Name = "lblTipoAB";
            this.lblTipoAB.Size = new System.Drawing.Size(133, 19);
            this.lblTipoAB.TabIndex = 84;
            this.lblTipoAB.Text = "Tipo de Balanceo *";
            // 
            // comboBoxTipoAB
            // 
            this.comboBoxTipoAB.BackColor = System.Drawing.Color.WhiteSmoke;
            this.comboBoxTipoAB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTipoAB.Enabled = false;
            this.comboBoxTipoAB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxTipoAB.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.comboBoxTipoAB.ForeColor = System.Drawing.Color.DimGray;
            this.comboBoxTipoAB.FormattingEnabled = true;
            this.comboBoxTipoAB.Items.AddRange(new object[] {
            "Montaje neumático",
            "1 Tren - R17",
            "Válvula"});
            this.comboBoxTipoAB.Location = new System.Drawing.Point(289, 83);
            this.comboBoxTipoAB.Name = "comboBoxTipoAB";
            this.comboBoxTipoAB.Size = new System.Drawing.Size(185, 27);
            this.comboBoxTipoAB.TabIndex = 83;
            // 
            // comboBoxTipoVehiculos
            // 
            this.comboBoxTipoVehiculos.BackColor = System.Drawing.Color.WhiteSmoke;
            this.comboBoxTipoVehiculos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTipoVehiculos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxTipoVehiculos.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.comboBoxTipoVehiculos.ForeColor = System.Drawing.Color.DimGray;
            this.comboBoxTipoVehiculos.FormattingEnabled = true;
            this.comboBoxTipoVehiculos.Items.AddRange(new object[] {
            "Auto",
            "Moto",
            "Camioneta",
            "Pequeño Camión",
            "Pequeño Utilitario"});
            this.comboBoxTipoVehiculos.Location = new System.Drawing.Point(534, 83);
            this.comboBoxTipoVehiculos.Name = "comboBoxTipoVehiculos";
            this.comboBoxTipoVehiculos.Size = new System.Drawing.Size(207, 27);
            this.comboBoxTipoVehiculos.TabIndex = 82;
            // 
            // lblTipoVehiculo
            // 
            this.lblTipoVehiculo.AutoSize = true;
            this.lblTipoVehiculo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTipoVehiculo.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoVehiculo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTipoVehiculo.Location = new System.Drawing.Point(534, 55);
            this.lblTipoVehiculo.Name = "lblTipoVehiculo";
            this.lblTipoVehiculo.Size = new System.Drawing.Size(128, 19);
            this.lblTipoVehiculo.TabIndex = 81;
            this.lblTipoVehiculo.Text = "Tipo de Vehículo *";
            // 
            // comboBoxTipoServicio
            // 
            this.comboBoxTipoServicio.BackColor = System.Drawing.Color.WhiteSmoke;
            this.comboBoxTipoServicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTipoServicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxTipoServicio.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.comboBoxTipoServicio.ForeColor = System.Drawing.Color.DimGray;
            this.comboBoxTipoServicio.FormattingEnabled = true;
            this.comboBoxTipoServicio.Items.AddRange(new object[] {
            "Parking",
            "Lavado",
            "Alineación",
            "Balanceo"});
            this.comboBoxTipoServicio.Location = new System.Drawing.Point(2, 83);
            this.comboBoxTipoServicio.Name = "comboBoxTipoServicio";
            this.comboBoxTipoServicio.Size = new System.Drawing.Size(227, 27);
            this.comboBoxTipoServicio.TabIndex = 80;
            // 
            // lblMjeTiempoEstimado
            // 
            this.lblMjeTiempoEstimado.AutoSize = true;
            this.lblMjeTiempoEstimado.BackColor = System.Drawing.Color.Transparent;
            this.lblMjeTiempoEstimado.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMjeTiempoEstimado.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblMjeTiempoEstimado.Location = new System.Drawing.Point(661, 152);
            this.lblMjeTiempoEstimado.Name = "lblMjeTiempoEstimado";
            this.lblMjeTiempoEstimado.Size = new System.Drawing.Size(80, 14);
            this.lblMjeTiempoEstimado.TabIndex = 79;
            this.lblMjeTiempoEstimado.Text = " (en minutos)";
            // 
            // lblTiempoEstimado
            // 
            this.lblTiempoEstimado.AutoSize = true;
            this.lblTiempoEstimado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTiempoEstimado.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTiempoEstimado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTiempoEstimado.Location = new System.Drawing.Point(534, 148);
            this.lblTiempoEstimado.Name = "lblTiempoEstimado";
            this.lblTiempoEstimado.Size = new System.Drawing.Size(133, 19);
            this.lblTiempoEstimado.TabIndex = 78;
            this.lblTiempoEstimado.Text = "Tiempo estimado *";
            // 
            // textBoxBordesRedondeados1
            // 
            this.textBoxBordesRedondeados1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeados1.BordeFocusColor = System.Drawing.SystemColors.ActiveBorder;
            this.textBoxBordesRedondeados1.ColorBorde = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeados1.EstiloLinea = false;
            this.textBoxBordesRedondeados1.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.textBoxBordesRedondeados1.ForeColor = System.Drawing.Color.DimGray;
            this.textBoxBordesRedondeados1.Location = new System.Drawing.Point(537, 174);
            this.textBoxBordesRedondeados1.MarcadorPosicionColor = System.Drawing.Color.Gray;
            this.textBoxBordesRedondeados1.MarcadorPosicionTexto = "";
            this.textBoxBordesRedondeados1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxBordesRedondeados1.Multilinea = false;
            this.textBoxBordesRedondeados1.Name = "textBoxBordesRedondeados1";
            this.textBoxBordesRedondeados1.Padding = new System.Windows.Forms.Padding(7, 7, 7, 7);
            this.textBoxBordesRedondeados1.PasswordChar = false;
            this.textBoxBordesRedondeados1.RadioBorde = 5;
            this.textBoxBordesRedondeados1.Size = new System.Drawing.Size(207, 34);
            this.textBoxBordesRedondeados1.TabIndex = 77;
            this.textBoxBordesRedondeados1.TamañoBorde = 1;
            this.textBoxBordesRedondeados1.Textos = "";
            // 
            // botonRedondeadosGuardar
            // 
            this.botonRedondeadosGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosGuardar.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosGuardar.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botonRedondeadosGuardar.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosGuardar.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosGuardar.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosGuardar.Icono = null;
            this.botonRedondeadosGuardar.Location = new System.Drawing.Point(766, 336);
            this.botonRedondeadosGuardar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.botonRedondeadosGuardar.Name = "botonRedondeadosGuardar";
            this.botonRedondeadosGuardar.RadioBorde = 35;
            this.botonRedondeadosGuardar.Size = new System.Drawing.Size(140, 35);
            this.botonRedondeadosGuardar.TabIndex = 76;
            this.botonRedondeadosGuardar.TamañoBorde = 0;
            this.botonRedondeadosGuardar.Text = "Guardar";
            this.botonRedondeadosGuardar.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosGuardar.UseVisualStyleBackColor = false;
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPrecio.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblPrecio.Location = new System.Drawing.Point(288, 149);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(83, 19);
            this.lblPrecio.TabIndex = 21;
            this.lblPrecio.Text = "Precio $U *";
            // 
            // textBoxBordesRedondeadosPrecio
            // 
            this.textBoxBordesRedondeadosPrecio.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeadosPrecio.BordeFocusColor = System.Drawing.SystemColors.ActiveBorder;
            this.textBoxBordesRedondeadosPrecio.ColorBorde = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeadosPrecio.EstiloLinea = false;
            this.textBoxBordesRedondeadosPrecio.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.textBoxBordesRedondeadosPrecio.ForeColor = System.Drawing.Color.DimGray;
            this.textBoxBordesRedondeadosPrecio.Location = new System.Drawing.Point(289, 174);
            this.textBoxBordesRedondeadosPrecio.MarcadorPosicionColor = System.Drawing.Color.Gray;
            this.textBoxBordesRedondeadosPrecio.MarcadorPosicionTexto = "";
            this.textBoxBordesRedondeadosPrecio.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxBordesRedondeadosPrecio.Multilinea = false;
            this.textBoxBordesRedondeadosPrecio.Name = "textBoxBordesRedondeadosPrecio";
            this.textBoxBordesRedondeadosPrecio.Padding = new System.Windows.Forms.Padding(7, 7, 7, 7);
            this.textBoxBordesRedondeadosPrecio.PasswordChar = false;
            this.textBoxBordesRedondeadosPrecio.RadioBorde = 5;
            this.textBoxBordesRedondeadosPrecio.Size = new System.Drawing.Size(185, 34);
            this.textBoxBordesRedondeadosPrecio.TabIndex = 20;
            this.textBoxBordesRedondeadosPrecio.TamañoBorde = 1;
            this.textBoxBordesRedondeadosPrecio.Textos = "";
            // 
            // lblMje1
            // 
            this.lblMje1.AutoSize = true;
            this.lblMje1.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMje1.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblMje1.Location = new System.Drawing.Point(2, 237);
            this.lblMje1.Name = "lblMje1";
            this.lblMje1.Size = new System.Drawing.Size(298, 18);
            this.lblMje1.TabIndex = 17;
            this.lblMje1.Text = "Todos los campos que contienen (*) son obligatorios.";
            this.lblMje1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxDisponibilidad
            // 
            this.comboBoxDisponibilidad.BackColor = System.Drawing.Color.WhiteSmoke;
            this.comboBoxDisponibilidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDisponibilidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxDisponibilidad.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.comboBoxDisponibilidad.ForeColor = System.Drawing.Color.DimGray;
            this.comboBoxDisponibilidad.FormattingEnabled = true;
            this.comboBoxDisponibilidad.Items.AddRange(new object[] {
            "Disponible",
            "No Disponible"});
            this.comboBoxDisponibilidad.Location = new System.Drawing.Point(2, 180);
            this.comboBoxDisponibilidad.Name = "comboBoxDisponibilidad";
            this.comboBoxDisponibilidad.Size = new System.Drawing.Size(227, 27);
            this.comboBoxDisponibilidad.TabIndex = 15;
            // 
            // lblDisponibilidad
            // 
            this.lblDisponibilidad.AutoSize = true;
            this.lblDisponibilidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDisponibilidad.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisponibilidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblDisponibilidad.Location = new System.Drawing.Point(1, 156);
            this.lblDisponibilidad.Name = "lblDisponibilidad";
            this.lblDisponibilidad.Size = new System.Drawing.Size(114, 19);
            this.lblDisponibilidad.TabIndex = 8;
            this.lblDisponibilidad.Text = "Disponibilidad *";
            // 
            // lblServicio
            // 
            this.lblServicio.AutoSize = true;
            this.lblServicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblServicio.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblServicio.Location = new System.Drawing.Point(1, 55);
            this.lblServicio.Name = "lblServicio";
            this.lblServicio.Size = new System.Drawing.Size(123, 19);
            this.lblServicio.TabIndex = 4;
            this.lblServicio.Text = "Tipo de Servicio *";
            // 
            // lblDatosServicios
            // 
            this.lblDatosServicios.AutoSize = true;
            this.lblDatosServicios.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDatosServicios.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblDatosServicios.Location = new System.Drawing.Point(1, 10);
            this.lblDatosServicios.Name = "lblDatosServicios";
            this.lblDatosServicios.Size = new System.Drawing.Size(150, 19);
            this.lblDatosServicios.TabIndex = 0;
            this.lblDatosServicios.Text = "DATOS DE SERVICIOS";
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
            this.botonRedondeadosAtrás.TabIndex = 74;
            this.botonRedondeadosAtrás.TamañoBorde = 0;
            this.botonRedondeadosAtrás.TextColor = System.Drawing.Color.Transparent;
            this.botonRedondeadosAtrás.UseVisualStyleBackColor = false;
            this.botonRedondeadosAtrás.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAtrás_MouseClick);
            // 
            // AltaServicios
            // 
            this.AccessibleName = "AIO Parking";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1071, 609);
            this.Controls.Add(this.panelContenedorTextFields);
            this.Controls.Add(this.pictureBoxCirculos);
            this.Controls.Add(this.botonRedondeadosAtrás);
            this.Controls.Add(this.lblAltaUsuario);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(480, 425);
            this.Name = "AltaServicios";
            this.Text = " ";
            this.Load += new System.EventHandler(this.AltaServicios_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCirculos)).EndInit();
            this.panelContenedorTextFields.ResumeLayout(false);
            this.panelContenedorTextFields.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblAltaUsuario;
        private BotonRedondeados botonRedondeadosAtrás;
        private System.Windows.Forms.PictureBox pictureBoxCirculos;
        private System.Windows.Forms.Panel panelContenedorTextFields;
        private System.Windows.Forms.ComboBox comboBoxTipoVehiculos;
        private System.Windows.Forms.Label lblTipoVehiculo;
        private System.Windows.Forms.ComboBox comboBoxTipoServicio;
        private System.Windows.Forms.Label lblMjeTiempoEstimado;
        private System.Windows.Forms.Label lblTiempoEstimado;
        private controles.TextBoxBordesRedondeados textBoxBordesRedondeados1;
        private BotonRedondeados botonRedondeadosGuardar;
        private System.Windows.Forms.Label lblPrecio;
        private controles.TextBoxBordesRedondeados textBoxBordesRedondeadosPrecio;
        private System.Windows.Forms.Label lblMje1;
        private System.Windows.Forms.ComboBox comboBoxDisponibilidad;
        private System.Windows.Forms.Label lblDisponibilidad;
        private System.Windows.Forms.Label lblServicio;
        private System.Windows.Forms.Label lblDatosServicios;
        private System.Windows.Forms.ComboBox comboBoxTipoAB;
        private System.Windows.Forms.Label lblTipoAB;
    }
}