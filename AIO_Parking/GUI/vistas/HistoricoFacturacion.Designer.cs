namespace AIO_Parking.GUI.vistas
{
    partial class HistoricoFacturacion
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HistoricoFacturacion));
            this.lblHistoricoFacturacion = new System.Windows.Forms.Label();
            this.lblFechaActual = new System.Windows.Forms.Label();
            this.botonRedondeadosAtrás = new AIO_Parking.GUI.BotonRedondeados();
            this.timerFechaActual = new System.Windows.Forms.Timer(this.components);
            this.botonRedondeadosFiltro = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosPDF = new AIO_Parking.GUI.BotonRedondeados();
            this.cantidadHistoricos = new System.Windows.Forms.Label();
            this.botonRedondeadosSiguiente = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosPrevio = new AIO_Parking.GUI.BotonRedondeados();
            this.flowLayoutPanelContenedorPP = new System.Windows.Forms.FlowLayoutPanel();
            this.ppHistoricoVehiculos1 = new AIO_Parking.GUI.ControlUsuarios.PPHistoricoVehiculos();
            this.lblOperaciones = new System.Windows.Forms.Label();
            this.iconBtnSeleccionar = new FontAwesome.Sharp.IconButton();
            this.lblTipoUsuario = new System.Windows.Forms.Label();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            this.lblCedula = new System.Windows.Forms.Label();
            this.ppFiltroHistoricos = new AIO_Parking.GUI.ControlUsuarios.Filtros.PPFiltroHistoricos();
            this.lblHOra = new System.Windows.Forms.Label();
            this.lblMatricula = new System.Windows.Forms.Label();
            this.lblTipoABM = new System.Windows.Forms.Label();
            this.ppHistoricoVehiculos2 = new AIO_Parking.GUI.ControlUsuarios.PPHistoricoVehiculos();
            this.ppHistoricoVehiculos3 = new AIO_Parking.GUI.ControlUsuarios.PPHistoricoVehiculos();
            this.ppHistoricoVehiculos4 = new AIO_Parking.GUI.ControlUsuarios.PPHistoricoVehiculos();
            this.ppHistoricoVehiculos5 = new AIO_Parking.GUI.ControlUsuarios.PPHistoricoVehiculos();
            this.flowLayoutPanelContenedorPP.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHistoricoFacturacion
            // 
            this.lblHistoricoFacturacion.AutoSize = true;
            this.lblHistoricoFacturacion.BackColor = System.Drawing.Color.Transparent;
            this.lblHistoricoFacturacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblHistoricoFacturacion.Font = new System.Drawing.Font("Quicksand SemiBold", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistoricoFacturacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.lblHistoricoFacturacion.Location = new System.Drawing.Point(78, 9);
            this.lblHistoricoFacturacion.Name = "lblHistoricoFacturacion";
            this.lblHistoricoFacturacion.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblHistoricoFacturacion.Size = new System.Drawing.Size(255, 30);
            this.lblHistoricoFacturacion.TabIndex = 89;
            this.lblHistoricoFacturacion.Text = "Históricos de Facturación";
            this.lblHistoricoFacturacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFechaActual
            // 
            this.lblFechaActual.AutoSize = true;
            this.lblFechaActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblFechaActual.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaActual.ForeColor = System.Drawing.Color.Black;
            this.lblFechaActual.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblFechaActual.Location = new System.Drawing.Point(79, 41);
            this.lblFechaActual.Name = "lblFechaActual";
            this.lblFechaActual.Size = new System.Drawing.Size(0, 19);
            this.lblFechaActual.TabIndex = 88;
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
            this.botonRedondeadosAtrás.Location = new System.Drawing.Point(15, 15);
            this.botonRedondeadosAtrás.Name = "botonRedondeadosAtrás";
            this.botonRedondeadosAtrás.RadioBorde = 40;
            this.botonRedondeadosAtrás.Size = new System.Drawing.Size(40, 40);
            this.botonRedondeadosAtrás.TabIndex = 90;
            this.botonRedondeadosAtrás.TamañoBorde = 0;
            this.botonRedondeadosAtrás.TextColor = System.Drawing.Color.Transparent;
            this.botonRedondeadosAtrás.UseVisualStyleBackColor = false;
            this.botonRedondeadosAtrás.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAtrás_MouseClick);
            // 
            // timerFechaActual
            // 
            this.timerFechaActual.Enabled = true;
            this.timerFechaActual.Interval = 1;
            this.timerFechaActual.Tick += new System.EventHandler(this.timerFechaActual_Tick);
            // 
            // botonRedondeadosFiltro
            // 
            this.botonRedondeadosFiltro.BackColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosFiltro.BackgroundColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosFiltro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosFiltro.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botonRedondeadosFiltro.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosFiltro.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosFiltro.Icono = null;
            this.botonRedondeadosFiltro.Image = ((System.Drawing.Image)(resources.GetObject("botonRedondeadosFiltro.Image")));
            this.botonRedondeadosFiltro.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.botonRedondeadosFiltro.Location = new System.Drawing.Point(929, 72);
            this.botonRedondeadosFiltro.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosFiltro.Name = "botonRedondeadosFiltro";
            this.botonRedondeadosFiltro.Padding = new System.Windows.Forms.Padding(7, 0, 9, 0);
            this.botonRedondeadosFiltro.RadioBorde = 32;
            this.botonRedondeadosFiltro.Size = new System.Drawing.Size(94, 32);
            this.botonRedondeadosFiltro.TabIndex = 129;
            this.botonRedondeadosFiltro.TamañoBorde = 0;
            this.botonRedondeadosFiltro.Text = "Filtros";
            this.botonRedondeadosFiltro.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.botonRedondeadosFiltro.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosFiltro.UseVisualStyleBackColor = false;
            this.botonRedondeadosFiltro.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosFiltro_MouseClick);
            // 
            // botonRedondeadosPDF
            // 
            this.botonRedondeadosPDF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosPDF.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosPDF.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosPDF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botonRedondeadosPDF.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosPDF.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosPDF.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosPDF.Icono = null;
            this.botonRedondeadosPDF.Location = new System.Drawing.Point(882, 27);
            this.botonRedondeadosPDF.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosPDF.Name = "botonRedondeadosPDF";
            this.botonRedondeadosPDF.RadioBorde = 32;
            this.botonRedondeadosPDF.Size = new System.Drawing.Size(141, 32);
            this.botonRedondeadosPDF.TabIndex = 130;
            this.botonRedondeadosPDF.TamañoBorde = 0;
            this.botonRedondeadosPDF.Text = "Generar PDF";
            this.botonRedondeadosPDF.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosPDF.UseVisualStyleBackColor = false;
            // 
            // cantidadHistoricos
            // 
            this.cantidadHistoricos.AutoSize = true;
            this.cantidadHistoricos.BackColor = System.Drawing.Color.White;
            this.cantidadHistoricos.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cantidadHistoricos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(94)))), ((int)(((byte)(113)))));
            this.cantidadHistoricos.Location = new System.Drawing.Point(33, 80);
            this.cantidadHistoricos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cantidadHistoricos.Name = "cantidadHistoricos";
            this.cantidadHistoricos.Size = new System.Drawing.Size(118, 18);
            this.cantidadHistoricos.TabIndex = 131;
            this.cantidadHistoricos.Text = "cantidadHistóricos";
            // 
            // botonRedondeadosSiguiente
            // 
            this.botonRedondeadosSiguiente.BackColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosSiguiente.BackgroundColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosSiguiente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosSiguiente.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosSiguiente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botonRedondeadosSiguiente.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosSiguiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosSiguiente.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosSiguiente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosSiguiente.Icono = null;
            this.botonRedondeadosSiguiente.Image = ((System.Drawing.Image)(resources.GetObject("botonRedondeadosSiguiente.Image")));
            this.botonRedondeadosSiguiente.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.botonRedondeadosSiguiente.Location = new System.Drawing.Point(919, 541);
            this.botonRedondeadosSiguiente.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosSiguiente.Name = "botonRedondeadosSiguiente";
            this.botonRedondeadosSiguiente.Padding = new System.Windows.Forms.Padding(7, 0, 9, 0);
            this.botonRedondeadosSiguiente.RadioBorde = 32;
            this.botonRedondeadosSiguiente.Size = new System.Drawing.Size(112, 32);
            this.botonRedondeadosSiguiente.TabIndex = 141;
            this.botonRedondeadosSiguiente.TamañoBorde = 0;
            this.botonRedondeadosSiguiente.Text = "Siguiente";
            this.botonRedondeadosSiguiente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.botonRedondeadosSiguiente.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosSiguiente.UseVisualStyleBackColor = false;
            // 
            // botonRedondeadosPrevio
            // 
            this.botonRedondeadosPrevio.BackColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosPrevio.BackgroundColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosPrevio.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosPrevio.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosPrevio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botonRedondeadosPrevio.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosPrevio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosPrevio.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosPrevio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPrevio.Icono = null;
            this.botonRedondeadosPrevio.Image = ((System.Drawing.Image)(resources.GetObject("botonRedondeadosPrevio.Image")));
            this.botonRedondeadosPrevio.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.botonRedondeadosPrevio.Location = new System.Drawing.Point(36, 541);
            this.botonRedondeadosPrevio.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosPrevio.Name = "botonRedondeadosPrevio";
            this.botonRedondeadosPrevio.Padding = new System.Windows.Forms.Padding(7, 0, 9, 0);
            this.botonRedondeadosPrevio.RadioBorde = 32;
            this.botonRedondeadosPrevio.Size = new System.Drawing.Size(94, 32);
            this.botonRedondeadosPrevio.TabIndex = 140;
            this.botonRedondeadosPrevio.TamañoBorde = 0;
            this.botonRedondeadosPrevio.Text = "Previo";
            this.botonRedondeadosPrevio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.botonRedondeadosPrevio.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPrevio.UseVisualStyleBackColor = false;
            // 
            // flowLayoutPanelContenedorPP
            // 
            this.flowLayoutPanelContenedorPP.AutoScroll = true;
            this.flowLayoutPanelContenedorPP.Controls.Add(this.ppHistoricoVehiculos1);
            this.flowLayoutPanelContenedorPP.Controls.Add(this.ppHistoricoVehiculos2);
            this.flowLayoutPanelContenedorPP.Controls.Add(this.ppHistoricoVehiculos3);
            this.flowLayoutPanelContenedorPP.Controls.Add(this.ppHistoricoVehiculos4);
            this.flowLayoutPanelContenedorPP.Controls.Add(this.ppHistoricoVehiculos5);
            this.flowLayoutPanelContenedorPP.Location = new System.Drawing.Point(36, 153);
            this.flowLayoutPanelContenedorPP.Margin = new System.Windows.Forms.Padding(3, 3, 3, 8);
            this.flowLayoutPanelContenedorPP.Name = "flowLayoutPanelContenedorPP";
            this.flowLayoutPanelContenedorPP.Padding = new System.Windows.Forms.Padding(10, 8, 0, 5);
            this.flowLayoutPanelContenedorPP.Size = new System.Drawing.Size(995, 380);
            this.flowLayoutPanelContenedorPP.TabIndex = 133;
            // 
            // ppHistoricoVehiculos1
            // 
            this.ppHistoricoVehiculos1.BackColor = System.Drawing.Color.Gainsboro;
            this.ppHistoricoVehiculos1.CedulaUsuario = 52358975;
            this.ppHistoricoVehiculos1.Descirpcion = "";
            this.ppHistoricoVehiculos1.Empleado = "Santiago Alonso";
            this.ppHistoricoVehiculos1.Fecha = "Fecha";
            this.ppHistoricoVehiculos1.Hora = "Hora";
            this.ppHistoricoVehiculos1.IsChecked = false;
            this.ppHistoricoVehiculos1.Location = new System.Drawing.Point(13, 11);
            this.ppHistoricoVehiculos1.Matricula = "ABM1234";
            this.ppHistoricoVehiculos1.Name = "ppHistoricoVehiculos1";
            this.ppHistoricoVehiculos1.Size = new System.Drawing.Size(970, 65);
            this.ppHistoricoVehiculos1.TabIndex = 0;
            this.ppHistoricoVehiculos1.TipoABM = -1;
            this.ppHistoricoVehiculos1.TipoEmpleado = -1;
            // 
            // lblOperaciones
            // 
            this.lblOperaciones.AutoSize = true;
            this.lblOperaciones.BackColor = System.Drawing.Color.White;
            this.lblOperaciones.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblOperaciones.ForeColor = System.Drawing.Color.DimGray;
            this.lblOperaciones.Location = new System.Drawing.Point(924, 125);
            this.lblOperaciones.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOperaciones.Name = "lblOperaciones";
            this.lblOperaciones.Size = new System.Drawing.Size(81, 18);
            this.lblOperaciones.TabIndex = 137;
            this.lblOperaciones.Text = "Operaciones";
            // 
            // iconBtnSeleccionar
            // 
            this.iconBtnSeleccionar.BackColor = System.Drawing.Color.White;
            this.iconBtnSeleccionar.FlatAppearance.BorderSize = 0;
            this.iconBtnSeleccionar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.iconBtnSeleccionar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.iconBtnSeleccionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnSeleccionar.IconChar = FontAwesome.Sharp.IconChar.Square;
            this.iconBtnSeleccionar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.iconBtnSeleccionar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconBtnSeleccionar.IconSize = 20;
            this.iconBtnSeleccionar.Location = new System.Drawing.Point(76, 125);
            this.iconBtnSeleccionar.Name = "iconBtnSeleccionar";
            this.iconBtnSeleccionar.Size = new System.Drawing.Size(23, 18);
            this.iconBtnSeleccionar.TabIndex = 139;
            this.iconBtnSeleccionar.UseVisualStyleBackColor = false;
            // 
            // lblTipoUsuario
            // 
            this.lblTipoUsuario.AutoSize = true;
            this.lblTipoUsuario.BackColor = System.Drawing.Color.White;
            this.lblTipoUsuario.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoUsuario.ForeColor = System.Drawing.Color.DimGray;
            this.lblTipoUsuario.Location = new System.Drawing.Point(570, 125);
            this.lblTipoUsuario.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTipoUsuario.Name = "lblTipoUsuario";
            this.lblTipoUsuario.Size = new System.Drawing.Size(102, 18);
            this.lblTipoUsuario.TabIndex = 138;
            this.lblTipoUsuario.Text = "Tipo  de Usuario";
            // 
            // lblNombreCompleto
            // 
            this.lblNombreCompleto.AutoSize = true;
            this.lblNombreCompleto.BackColor = System.Drawing.Color.White;
            this.lblNombreCompleto.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombreCompleto.ForeColor = System.Drawing.Color.DimGray;
            this.lblNombreCompleto.Location = new System.Drawing.Point(339, 125);
            this.lblNombreCompleto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNombreCompleto.Name = "lblNombreCompleto";
            this.lblNombreCompleto.Size = new System.Drawing.Size(114, 18);
            this.lblNombreCompleto.TabIndex = 134;
            this.lblNombreCompleto.Text = "Nombre Completo";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.BackColor = System.Drawing.Color.White;
            this.lblFecha.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblFecha.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.DimGray;
            this.lblFecha.Location = new System.Drawing.Point(169, 125);
            this.lblFecha.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(43, 18);
            this.lblFecha.TabIndex = 135;
            this.lblFecha.Text = "Fecha";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.BackColor = System.Drawing.Color.White;
            this.lblId.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblId.ForeColor = System.Drawing.Color.DimGray;
            this.lblId.Location = new System.Drawing.Point(133, 125);
            this.lblId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(19, 18);
            this.lblId.TabIndex = 142;
            this.lblId.Text = "⁯Id";
            // 
            // lblCedula
            // 
            this.lblCedula.AutoSize = true;
            this.lblCedula.BackColor = System.Drawing.Color.White;
            this.lblCedula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCedula.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCedula.ForeColor = System.Drawing.Color.DimGray;
            this.lblCedula.Location = new System.Drawing.Point(479, 125);
            this.lblCedula.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Size = new System.Drawing.Size(49, 18);
            this.lblCedula.TabIndex = 143;
            this.lblCedula.Text = "Cédula";
            // 
            // ppFiltroHistoricos
            // 
            this.ppFiltroHistoricos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.ppFiltroHistoricos.IsCheckedAlta = false;
            this.ppFiltroHistoricos.IsCheckedBaja = false;
            this.ppFiltroHistoricos.IsCheckedModificacion = false;
            this.ppFiltroHistoricos.Location = new System.Drawing.Point(817, 109);
            this.ppFiltroHistoricos.Name = "ppFiltroHistoricos";
            this.ppFiltroHistoricos.Size = new System.Drawing.Size(202, 278);
            this.ppFiltroHistoricos.TabIndex = 144;
            // 
            // lblHOra
            // 
            this.lblHOra.AutoSize = true;
            this.lblHOra.BackColor = System.Drawing.Color.White;
            this.lblHOra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblHOra.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHOra.ForeColor = System.Drawing.Color.DimGray;
            this.lblHOra.Location = new System.Drawing.Point(271, 125);
            this.lblHOra.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHOra.Name = "lblHOra";
            this.lblHOra.Size = new System.Drawing.Size(37, 18);
            this.lblHOra.TabIndex = 145;
            this.lblHOra.Text = "Hora";
            // 
            // lblMatricula
            // 
            this.lblMatricula.AutoSize = true;
            this.lblMatricula.BackColor = System.Drawing.Color.White;
            this.lblMatricula.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblMatricula.ForeColor = System.Drawing.Color.DimGray;
            this.lblMatricula.Location = new System.Drawing.Point(720, 125);
            this.lblMatricula.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMatricula.Name = "lblMatricula";
            this.lblMatricula.Size = new System.Drawing.Size(63, 18);
            this.lblMatricula.TabIndex = 146;
            this.lblMatricula.Text = "Matrícula";
            // 
            // lblTipoABM
            // 
            this.lblTipoABM.AutoSize = true;
            this.lblTipoABM.BackColor = System.Drawing.Color.White;
            this.lblTipoABM.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoABM.ForeColor = System.Drawing.Color.DimGray;
            this.lblTipoABM.Location = new System.Drawing.Point(819, 125);
            this.lblTipoABM.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTipoABM.Name = "lblTipoABM";
            this.lblTipoABM.Size = new System.Drawing.Size(63, 18);
            this.lblTipoABM.TabIndex = 147;
            this.lblTipoABM.Text = "Tipo ABM";
            // 
            // ppHistoricoVehiculos2
            // 
            this.ppHistoricoVehiculos2.BackColor = System.Drawing.Color.Gainsboro;
            this.ppHistoricoVehiculos2.CedulaUsuario = 52358975;
            this.ppHistoricoVehiculos2.Descirpcion = "";
            this.ppHistoricoVehiculos2.Empleado = "Santiago Alonso";
            this.ppHistoricoVehiculos2.Fecha = "Fecha";
            this.ppHistoricoVehiculos2.Hora = "Hora";
            this.ppHistoricoVehiculos2.IsChecked = false;
            this.ppHistoricoVehiculos2.Location = new System.Drawing.Point(13, 82);
            this.ppHistoricoVehiculos2.Matricula = "ABM1234";
            this.ppHistoricoVehiculos2.Name = "ppHistoricoVehiculos2";
            this.ppHistoricoVehiculos2.Size = new System.Drawing.Size(970, 65);
            this.ppHistoricoVehiculos2.TabIndex = 1;
            this.ppHistoricoVehiculos2.TipoABM = -1;
            this.ppHistoricoVehiculos2.TipoEmpleado = -1;
            // 
            // ppHistoricoVehiculos3
            // 
            this.ppHistoricoVehiculos3.BackColor = System.Drawing.Color.Gainsboro;
            this.ppHistoricoVehiculos3.CedulaUsuario = 52358975;
            this.ppHistoricoVehiculos3.Descirpcion = "";
            this.ppHistoricoVehiculos3.Empleado = "Santiago Alonso";
            this.ppHistoricoVehiculos3.Fecha = "Fecha";
            this.ppHistoricoVehiculos3.Hora = "Hora";
            this.ppHistoricoVehiculos3.IsChecked = false;
            this.ppHistoricoVehiculos3.Location = new System.Drawing.Point(13, 153);
            this.ppHistoricoVehiculos3.Matricula = "ABM1234";
            this.ppHistoricoVehiculos3.Name = "ppHistoricoVehiculos3";
            this.ppHistoricoVehiculos3.Size = new System.Drawing.Size(970, 65);
            this.ppHistoricoVehiculos3.TabIndex = 2;
            this.ppHistoricoVehiculos3.TipoABM = -1;
            this.ppHistoricoVehiculos3.TipoEmpleado = -1;
            // 
            // ppHistoricoVehiculos4
            // 
            this.ppHistoricoVehiculos4.BackColor = System.Drawing.Color.Gainsboro;
            this.ppHistoricoVehiculos4.CedulaUsuario = 52358975;
            this.ppHistoricoVehiculos4.Descirpcion = "";
            this.ppHistoricoVehiculos4.Empleado = "Santiago Alonso";
            this.ppHistoricoVehiculos4.Fecha = "Fecha";
            this.ppHistoricoVehiculos4.Hora = "Hora";
            this.ppHistoricoVehiculos4.IsChecked = false;
            this.ppHistoricoVehiculos4.Location = new System.Drawing.Point(13, 224);
            this.ppHistoricoVehiculos4.Matricula = "ABM1234";
            this.ppHistoricoVehiculos4.Name = "ppHistoricoVehiculos4";
            this.ppHistoricoVehiculos4.Size = new System.Drawing.Size(970, 65);
            this.ppHistoricoVehiculos4.TabIndex = 3;
            this.ppHistoricoVehiculos4.TipoABM = -1;
            this.ppHistoricoVehiculos4.TipoEmpleado = -1;
            // 
            // ppHistoricoVehiculos5
            // 
            this.ppHistoricoVehiculos5.BackColor = System.Drawing.Color.Gainsboro;
            this.ppHistoricoVehiculos5.CedulaUsuario = 52358975;
            this.ppHistoricoVehiculos5.Descirpcion = "";
            this.ppHistoricoVehiculos5.Empleado = "Santiago Alonso";
            this.ppHistoricoVehiculos5.Fecha = "Fecha";
            this.ppHistoricoVehiculos5.Hora = "Hora";
            this.ppHistoricoVehiculos5.IsChecked = false;
            this.ppHistoricoVehiculos5.Location = new System.Drawing.Point(13, 295);
            this.ppHistoricoVehiculos5.Matricula = "ABM1234";
            this.ppHistoricoVehiculos5.Name = "ppHistoricoVehiculos5";
            this.ppHistoricoVehiculos5.Size = new System.Drawing.Size(970, 65);
            this.ppHistoricoVehiculos5.TabIndex = 4;
            this.ppHistoricoVehiculos5.TipoABM = -1;
            this.ppHistoricoVehiculos5.TipoEmpleado = -1;
            // 
            // HistoricoFacturacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1068, 609);
            this.Controls.Add(this.ppFiltroHistoricos);
            this.Controls.Add(this.lblTipoABM);
            this.Controls.Add(this.lblMatricula);
            this.Controls.Add(this.lblHOra);
            this.Controls.Add(this.lblCedula);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.botonRedondeadosSiguiente);
            this.Controls.Add(this.botonRedondeadosPrevio);
            this.Controls.Add(this.flowLayoutPanelContenedorPP);
            this.Controls.Add(this.lblOperaciones);
            this.Controls.Add(this.iconBtnSeleccionar);
            this.Controls.Add(this.lblTipoUsuario);
            this.Controls.Add(this.lblNombreCompleto);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.cantidadHistoricos);
            this.Controls.Add(this.botonRedondeadosPDF);
            this.Controls.Add(this.botonRedondeadosFiltro);
            this.Controls.Add(this.botonRedondeadosAtrás);
            this.Controls.Add(this.lblHistoricoFacturacion);
            this.Controls.Add(this.lblFechaActual);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Location = new System.Drawing.Point(36, 153);
            this.Name = "HistoricoFacturacion";
            this.Text = "HistoricoFacturacion";
            this.flowLayoutPanelContenedorPP.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private BotonRedondeados botonRedondeadosAtrás;
        private System.Windows.Forms.Label lblHistoricoFacturacion;
        private System.Windows.Forms.Label lblFechaActual;
        private System.Windows.Forms.Timer timerFechaActual;
        private BotonRedondeados botonRedondeadosFiltro;
        private BotonRedondeados botonRedondeadosPDF;
        private System.Windows.Forms.Label cantidadHistoricos;
        private BotonRedondeados botonRedondeadosSiguiente;
        private BotonRedondeados botonRedondeadosPrevio;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelContenedorPP;
        private System.Windows.Forms.Label lblOperaciones;
        private FontAwesome.Sharp.IconButton iconBtnSeleccionar;
        private System.Windows.Forms.Label lblTipoUsuario;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Label lblId;
        private ControlUsuarios.Filtros.PPFiltroHistoricos ppFiltroHistoricos;
        private ControlUsuarios.PPHistoricoVehiculos ppHistoricoVehiculos1;
        private System.Windows.Forms.Label lblHOra;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.Label lblTipoABM;
        private ControlUsuarios.PPHistoricoVehiculos ppHistoricoVehiculos2;
        private ControlUsuarios.PPHistoricoVehiculos ppHistoricoVehiculos3;
        private ControlUsuarios.PPHistoricoVehiculos ppHistoricoVehiculos4;
        private ControlUsuarios.PPHistoricoVehiculos ppHistoricoVehiculos5;
    }
}