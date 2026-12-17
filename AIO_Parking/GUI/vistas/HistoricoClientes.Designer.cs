namespace AIO_Parking.GUI.vistas
{
    partial class HistoricoClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HistoricoClientes));
            this.timerFechaActual = new System.Windows.Forms.Timer(this.components);
            this.lblHistoricoClientes = new System.Windows.Forms.Label();
            this.lblFechaActual = new System.Windows.Forms.Label();
            this.cantidadHistoricos = new System.Windows.Forms.Label();
            this.lblCedula = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            this.lblOperaciones = new System.Windows.Forms.Label();
            this.iconBtnSeleccionar = new FontAwesome.Sharp.IconButton();
            this.lblTipoUsuario = new System.Windows.Forms.Label();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.timerCantidadHistoricos = new System.Windows.Forms.Timer(this.components);
            this.lblFechaHora = new System.Windows.Forms.Label();
            this.lblTipoABM = new System.Windows.Forms.Label();
            this.flowLayoutPanelContenedorPP = new System.Windows.Forms.FlowLayoutPanel();
            this.ppHistoricoClientes1 = new AIO_Parking.GUI.ControlUsuarios.PPHistoricoClientes();
            this.ppFiltroHistoricos = new AIO_Parking.GUI.ControlUsuarios.Filtros.PPFiltroHistoricos();
            this.botonRedondeadosSiguiente = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosPrevio = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosPDF = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosAtrás = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosFiltro = new AIO_Parking.GUI.BotonRedondeados();
            this.ppHistoricoClientes2 = new AIO_Parking.GUI.ControlUsuarios.PPHistoricoClientes();
            this.ppHistoricoClientes3 = new AIO_Parking.GUI.ControlUsuarios.PPHistoricoClientes();
            this.ppHistoricoClientes4 = new AIO_Parking.GUI.ControlUsuarios.PPHistoricoClientes();
            this.ppHistoricoClientes5 = new AIO_Parking.GUI.ControlUsuarios.PPHistoricoClientes();
            this.flowLayoutPanelContenedorPP.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerFechaActual
            // 
            this.timerFechaActual.Enabled = true;
            this.timerFechaActual.Interval = 1;
            this.timerFechaActual.Tick += new System.EventHandler(this.timerFechaActual_Tick);
            // 
            // lblHistoricoClientes
            // 
            this.lblHistoricoClientes.AutoSize = true;
            this.lblHistoricoClientes.BackColor = System.Drawing.Color.Transparent;
            this.lblHistoricoClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblHistoricoClientes.Font = new System.Drawing.Font("Quicksand SemiBold", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistoricoClientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.lblHistoricoClientes.Location = new System.Drawing.Point(78, 9);
            this.lblHistoricoClientes.Name = "lblHistoricoClientes";
            this.lblHistoricoClientes.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblHistoricoClientes.Size = new System.Drawing.Size(220, 30);
            this.lblHistoricoClientes.TabIndex = 137;
            this.lblHistoricoClientes.Text = "Históricos de Clientes";
            this.lblHistoricoClientes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.lblFechaActual.TabIndex = 136;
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
            this.cantidadHistoricos.TabIndex = 140;
            this.cantidadHistoricos.Text = "cantidadHistoricos";
            // 
            // lblCedula
            // 
            this.lblCedula.AutoSize = true;
            this.lblCedula.BackColor = System.Drawing.Color.White;
            this.lblCedula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCedula.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCedula.ForeColor = System.Drawing.Color.DimGray;
            this.lblCedula.Location = new System.Drawing.Point(542, 125);
            this.lblCedula.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Size = new System.Drawing.Size(49, 18);
            this.lblCedula.TabIndex = 150;
            this.lblCedula.Text = "Cédula";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.BackColor = System.Drawing.Color.White;
            this.lblId.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblId.ForeColor = System.Drawing.Color.DimGray;
            this.lblId.Location = new System.Drawing.Point(132, 125);
            this.lblId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(19, 18);
            this.lblId.TabIndex = 149;
            this.lblId.Text = "⁯Id";
            // 
            // lblOperaciones
            // 
            this.lblOperaciones.AutoSize = true;
            this.lblOperaciones.BackColor = System.Drawing.Color.White;
            this.lblOperaciones.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblOperaciones.ForeColor = System.Drawing.Color.DimGray;
            this.lblOperaciones.Location = new System.Drawing.Point(926, 125);
            this.lblOperaciones.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOperaciones.Name = "lblOperaciones";
            this.lblOperaciones.Size = new System.Drawing.Size(81, 18);
            this.lblOperaciones.TabIndex = 146;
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
            this.iconBtnSeleccionar.TabIndex = 148;
            this.iconBtnSeleccionar.UseVisualStyleBackColor = false;
            // 
            // lblTipoUsuario
            // 
            this.lblTipoUsuario.AutoSize = true;
            this.lblTipoUsuario.BackColor = System.Drawing.Color.White;
            this.lblTipoUsuario.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoUsuario.ForeColor = System.Drawing.Color.DimGray;
            this.lblTipoUsuario.Location = new System.Drawing.Point(655, 125);
            this.lblTipoUsuario.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTipoUsuario.Name = "lblTipoUsuario";
            this.lblTipoUsuario.Size = new System.Drawing.Size(102, 18);
            this.lblTipoUsuario.TabIndex = 147;
            this.lblTipoUsuario.Text = "Tipo  de Usuario";
            // 
            // lblNombreCompleto
            // 
            this.lblNombreCompleto.AutoSize = true;
            this.lblNombreCompleto.BackColor = System.Drawing.Color.White;
            this.lblNombreCompleto.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombreCompleto.ForeColor = System.Drawing.Color.DimGray;
            this.lblNombreCompleto.Location = new System.Drawing.Point(380, 125);
            this.lblNombreCompleto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNombreCompleto.Name = "lblNombreCompleto";
            this.lblNombreCompleto.Size = new System.Drawing.Size(114, 18);
            this.lblNombreCompleto.TabIndex = 144;
            this.lblNombreCompleto.Text = "Nombre Completo";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.BackColor = System.Drawing.Color.White;
            this.lblFecha.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblFecha.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.DimGray;
            this.lblFecha.Location = new System.Drawing.Point(183, 125);
            this.lblFecha.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(46, 18);
            this.lblFecha.TabIndex = 145;
            this.lblFecha.Text = "Fecha ";
            // 
            // timerCantidadHistoricos
            // 
            this.timerCantidadHistoricos.Enabled = true;
            this.timerCantidadHistoricos.Interval = 1;
            this.timerCantidadHistoricos.Tick += new System.EventHandler(this.timerCantidadHistoricos_Tick);
            // 
            // lblFechaHora
            // 
            this.lblFechaHora.AutoSize = true;
            this.lblFechaHora.BackColor = System.Drawing.Color.White;
            this.lblFechaHora.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblFechaHora.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaHora.ForeColor = System.Drawing.Color.DimGray;
            this.lblFechaHora.Location = new System.Drawing.Point(286, 125);
            this.lblFechaHora.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFechaHora.Name = "lblFechaHora";
            this.lblFechaHora.Size = new System.Drawing.Size(37, 18);
            this.lblFechaHora.TabIndex = 155;
            this.lblFechaHora.Text = "Hora";
            // 
            // lblTipoABM
            // 
            this.lblTipoABM.AutoSize = true;
            this.lblTipoABM.BackColor = System.Drawing.Color.White;
            this.lblTipoABM.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoABM.ForeColor = System.Drawing.Color.DimGray;
            this.lblTipoABM.Location = new System.Drawing.Point(822, 125);
            this.lblTipoABM.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTipoABM.Name = "lblTipoABM";
            this.lblTipoABM.Size = new System.Drawing.Size(63, 18);
            this.lblTipoABM.TabIndex = 156;
            this.lblTipoABM.Text = "Tipo ABM";
            // 
            // flowLayoutPanelContenedorPP
            // 
            this.flowLayoutPanelContenedorPP.AutoScroll = true;
            this.flowLayoutPanelContenedorPP.Controls.Add(this.ppHistoricoClientes1);
            this.flowLayoutPanelContenedorPP.Controls.Add(this.ppHistoricoClientes2);
            this.flowLayoutPanelContenedorPP.Controls.Add(this.ppHistoricoClientes3);
            this.flowLayoutPanelContenedorPP.Controls.Add(this.ppHistoricoClientes4);
            this.flowLayoutPanelContenedorPP.Controls.Add(this.ppHistoricoClientes5);
            this.flowLayoutPanelContenedorPP.Location = new System.Drawing.Point(36, 153);
            this.flowLayoutPanelContenedorPP.Name = "flowLayoutPanelContenedorPP";
            this.flowLayoutPanelContenedorPP.Padding = new System.Windows.Forms.Padding(10, 8, 0, 5);
            this.flowLayoutPanelContenedorPP.Size = new System.Drawing.Size(995, 380);
            this.flowLayoutPanelContenedorPP.TabIndex = 151;
            // 
            // ppHistoricoClientes1
            // 
            this.ppHistoricoClientes1.BackColor = System.Drawing.Color.Gainsboro;
            this.ppHistoricoClientes1.CedulaUsuario = 52358975;
            this.ppHistoricoClientes1.Descirpcion = "";
            this.ppHistoricoClientes1.Empleado = "Santiago Alonso";
            this.ppHistoricoClientes1.Fecha = "Fecha";
            this.ppHistoricoClientes1.Hora = "Hora";
            this.ppHistoricoClientes1.IsChecked = false;
            this.ppHistoricoClientes1.Location = new System.Drawing.Point(13, 11);
            this.ppHistoricoClientes1.Name = "ppHistoricoClientes1";
            this.ppHistoricoClientes1.Size = new System.Drawing.Size(970, 65);
            this.ppHistoricoClientes1.TabIndex = 0;
            this.ppHistoricoClientes1.TipoABM = -1;
            this.ppHistoricoClientes1.TipoEmpleado = -1;
            // 
            // ppFiltroHistoricos
            // 
            this.ppFiltroHistoricos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.ppFiltroHistoricos.IsCheckedAlta = false;
            this.ppFiltroHistoricos.IsCheckedBaja = false;
            this.ppFiltroHistoricos.IsCheckedModificacion = false;
            this.ppFiltroHistoricos.Location = new System.Drawing.Point(820, 110);
            this.ppFiltroHistoricos.Name = "ppFiltroHistoricos";
            this.ppFiltroHistoricos.Size = new System.Drawing.Size(202, 278);
            this.ppFiltroHistoricos.TabIndex = 154;
            this.ppFiltroHistoricos.Load += new System.EventHandler(this.ppFiltroHistoricos_Load);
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
            this.botonRedondeadosSiguiente.TabIndex = 153;
            this.botonRedondeadosSiguiente.TamañoBorde = 0;
            this.botonRedondeadosSiguiente.Text = "Siguiente";
            this.botonRedondeadosSiguiente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.botonRedondeadosSiguiente.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosSiguiente.UseVisualStyleBackColor = false;
            this.botonRedondeadosSiguiente.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosSiguiente_MouseClick);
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
            this.botonRedondeadosPrevio.TabIndex = 152;
            this.botonRedondeadosPrevio.TamañoBorde = 0;
            this.botonRedondeadosPrevio.Text = "Previo";
            this.botonRedondeadosPrevio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.botonRedondeadosPrevio.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPrevio.UseVisualStyleBackColor = false;
            this.botonRedondeadosPrevio.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosPrevio_MouseClick);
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
            this.botonRedondeadosPDF.TabIndex = 139;
            this.botonRedondeadosPDF.TamañoBorde = 0;
            this.botonRedondeadosPDF.Text = "Generar PDF";
            this.botonRedondeadosPDF.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosPDF.UseVisualStyleBackColor = false;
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
            this.botonRedondeadosAtrás.TabIndex = 138;
            this.botonRedondeadosAtrás.TamañoBorde = 0;
            this.botonRedondeadosAtrás.TextColor = System.Drawing.Color.Transparent;
            this.botonRedondeadosAtrás.UseVisualStyleBackColor = false;
            this.botonRedondeadosAtrás.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAtrás_MouseClick_1);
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
            // ppHistoricoClientes2
            // 
            this.ppHistoricoClientes2.BackColor = System.Drawing.Color.Gainsboro;
            this.ppHistoricoClientes2.CedulaUsuario = 52358975;
            this.ppHistoricoClientes2.Descirpcion = "";
            this.ppHistoricoClientes2.Empleado = "Santiago Alonso";
            this.ppHistoricoClientes2.Fecha = "Fecha";
            this.ppHistoricoClientes2.Hora = "Hora";
            this.ppHistoricoClientes2.IsChecked = false;
            this.ppHistoricoClientes2.Location = new System.Drawing.Point(13, 82);
            this.ppHistoricoClientes2.Name = "ppHistoricoClientes2";
            this.ppHistoricoClientes2.Size = new System.Drawing.Size(970, 65);
            this.ppHistoricoClientes2.TabIndex = 1;
            this.ppHistoricoClientes2.TipoABM = -1;
            this.ppHistoricoClientes2.TipoEmpleado = -1;
            // 
            // ppHistoricoClientes3
            // 
            this.ppHistoricoClientes3.BackColor = System.Drawing.Color.Gainsboro;
            this.ppHistoricoClientes3.CedulaUsuario = 52358975;
            this.ppHistoricoClientes3.Descirpcion = "";
            this.ppHistoricoClientes3.Empleado = "Santiago Alonso";
            this.ppHistoricoClientes3.Fecha = "Fecha";
            this.ppHistoricoClientes3.Hora = "Hora";
            this.ppHistoricoClientes3.IsChecked = false;
            this.ppHistoricoClientes3.Location = new System.Drawing.Point(13, 153);
            this.ppHistoricoClientes3.Name = "ppHistoricoClientes3";
            this.ppHistoricoClientes3.Size = new System.Drawing.Size(970, 65);
            this.ppHistoricoClientes3.TabIndex = 2;
            this.ppHistoricoClientes3.TipoABM = -1;
            this.ppHistoricoClientes3.TipoEmpleado = -1;
            // 
            // ppHistoricoClientes4
            // 
            this.ppHistoricoClientes4.BackColor = System.Drawing.Color.Gainsboro;
            this.ppHistoricoClientes4.CedulaUsuario = 52358975;
            this.ppHistoricoClientes4.Descirpcion = "";
            this.ppHistoricoClientes4.Empleado = "Santiago Alonso";
            this.ppHistoricoClientes4.Fecha = "Fecha";
            this.ppHistoricoClientes4.Hora = "Hora";
            this.ppHistoricoClientes4.IsChecked = false;
            this.ppHistoricoClientes4.Location = new System.Drawing.Point(13, 224);
            this.ppHistoricoClientes4.Name = "ppHistoricoClientes4";
            this.ppHistoricoClientes4.Size = new System.Drawing.Size(970, 65);
            this.ppHistoricoClientes4.TabIndex = 3;
            this.ppHistoricoClientes4.TipoABM = -1;
            this.ppHistoricoClientes4.TipoEmpleado = -1;
            // 
            // ppHistoricoClientes5
            // 
            this.ppHistoricoClientes5.BackColor = System.Drawing.Color.Gainsboro;
            this.ppHistoricoClientes5.CedulaUsuario = 52358975;
            this.ppHistoricoClientes5.Descirpcion = "";
            this.ppHistoricoClientes5.Empleado = "Santiago Alonso";
            this.ppHistoricoClientes5.Fecha = "Fecha";
            this.ppHistoricoClientes5.Hora = "Hora";
            this.ppHistoricoClientes5.IsChecked = false;
            this.ppHistoricoClientes5.Location = new System.Drawing.Point(13, 295);
            this.ppHistoricoClientes5.Name = "ppHistoricoClientes5";
            this.ppHistoricoClientes5.Size = new System.Drawing.Size(970, 65);
            this.ppHistoricoClientes5.TabIndex = 4;
            this.ppHistoricoClientes5.TipoABM = -1;
            this.ppHistoricoClientes5.TipoEmpleado = -1;
            // 
            // HistoricoClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1068, 609);
            this.Controls.Add(this.ppFiltroHistoricos);
            this.Controls.Add(this.lblTipoABM);
            this.Controls.Add(this.lblFechaHora);
            this.Controls.Add(this.botonRedondeadosSiguiente);
            this.Controls.Add(this.botonRedondeadosPrevio);
            this.Controls.Add(this.flowLayoutPanelContenedorPP);
            this.Controls.Add(this.lblCedula);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.lblOperaciones);
            this.Controls.Add(this.iconBtnSeleccionar);
            this.Controls.Add(this.lblTipoUsuario);
            this.Controls.Add(this.lblNombreCompleto);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.cantidadHistoricos);
            this.Controls.Add(this.botonRedondeadosPDF);
            this.Controls.Add(this.botonRedondeadosAtrás);
            this.Controls.Add(this.lblHistoricoClientes);
            this.Controls.Add(this.lblFechaActual);
            this.Controls.Add(this.botonRedondeadosFiltro);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "HistoricoClientes";
            this.Text = "HistoricoClientes";
            this.Load += new System.EventHandler(this.HistoricoClientes_Load);
            this.flowLayoutPanelContenedorPP.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timerFechaActual;
        private BotonRedondeados botonRedondeadosFiltro;
        private BotonRedondeados botonRedondeadosAtrás;
        private System.Windows.Forms.Label lblHistoricoClientes;
        private System.Windows.Forms.Label lblFechaActual;
        private BotonRedondeados botonRedondeadosPDF;
        private System.Windows.Forms.Label cantidadHistoricos;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblOperaciones;
        private FontAwesome.Sharp.IconButton iconBtnSeleccionar;
        private System.Windows.Forms.Label lblTipoUsuario;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.Label lblFecha;
        private BotonRedondeados botonRedondeadosSiguiente;
        private BotonRedondeados botonRedondeadosPrevio;
        private System.Windows.Forms.Timer timerCantidadHistoricos;
        private System.Windows.Forms.Label lblFechaHora;
        private System.Windows.Forms.Label lblTipoABM;
        private ControlUsuarios.Filtros.PPFiltroHistoricos ppFiltroHistoricos;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelContenedorPP;
        private ControlUsuarios.PPHistoricoClientes ppHistoricoClientes1;
        private ControlUsuarios.PPHistoricoClientes ppHistoricoClientes2;
        private ControlUsuarios.PPHistoricoClientes ppHistoricoClientes3;
        private ControlUsuarios.PPHistoricoClientes ppHistoricoClientes4;
        private ControlUsuarios.PPHistoricoClientes ppHistoricoClientes5;
    }
}