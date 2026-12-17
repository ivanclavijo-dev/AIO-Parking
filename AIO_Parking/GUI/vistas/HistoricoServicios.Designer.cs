namespace AIO_Parking.GUI.vistas
{
    partial class HistoricoServicios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HistoricoServicios));
            this.timerFechaActual = new System.Windows.Forms.Timer(this.components);
            this.lblHistoricoServicios = new System.Windows.Forms.Label();
            this.lblFechaActual = new System.Windows.Forms.Label();
            this.cantidadHistoricos = new System.Windows.Forms.Label();
            this.flowLayoutPanelContenedorPP = new System.Windows.Forms.FlowLayoutPanel();
            this.ppHistoricoServicios1 = new AIO_Parking.GUI.ControlUsuarios.PPHistoricoServicios();
            this.ppFiltroHistoricos = new AIO_Parking.GUI.ControlUsuarios.Filtros.PPFiltroHistoricos();
            this.botonRedondeadosSiguiente = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosPrevio = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosPDF = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosAtrás = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosFiltro = new AIO_Parking.GUI.BotonRedondeados();
            this.lblTipoABM = new System.Windows.Forms.Label();
            this.lblServicio = new System.Windows.Forms.Label();
            this.lblHora = new System.Windows.Forms.Label();
            this.lblCedula = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            this.lblOperaciones = new System.Windows.Forms.Label();
            this.iconBtnSeleccionar = new FontAwesome.Sharp.IconButton();
            this.lblTipoUsuario = new System.Windows.Forms.Label();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.flowLayoutPanelContenedorPP.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerFechaActual
            // 
            this.timerFechaActual.Enabled = true;
            this.timerFechaActual.Interval = 1;
            this.timerFechaActual.Tick += new System.EventHandler(this.timerFechaActual_Tick);
            // 
            // lblHistoricoServicios
            // 
            this.lblHistoricoServicios.AutoSize = true;
            this.lblHistoricoServicios.BackColor = System.Drawing.Color.Transparent;
            this.lblHistoricoServicios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblHistoricoServicios.Font = new System.Drawing.Font("Quicksand SemiBold", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistoricoServicios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.lblHistoricoServicios.Location = new System.Drawing.Point(78, 9);
            this.lblHistoricoServicios.Name = "lblHistoricoServicios";
            this.lblHistoricoServicios.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblHistoricoServicios.Size = new System.Drawing.Size(229, 30);
            this.lblHistoricoServicios.TabIndex = 131;
            this.lblHistoricoServicios.Text = "Históricos de Servicios";
            this.lblHistoricoServicios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.lblFechaActual.TabIndex = 130;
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
            this.cantidadHistoricos.TabIndex = 134;
            this.cantidadHistoricos.Text = "cantidadHistoricos";
            // 
            // flowLayoutPanelContenedorPP
            // 
            this.flowLayoutPanelContenedorPP.AutoScroll = true;
            this.flowLayoutPanelContenedorPP.Controls.Add(this.ppHistoricoServicios1);
            this.flowLayoutPanelContenedorPP.Location = new System.Drawing.Point(36, 153);
            this.flowLayoutPanelContenedorPP.Name = "flowLayoutPanelContenedorPP";
            this.flowLayoutPanelContenedorPP.Padding = new System.Windows.Forms.Padding(10, 8, 0, 5);
            this.flowLayoutPanelContenedorPP.Size = new System.Drawing.Size(995, 380);
            this.flowLayoutPanelContenedorPP.TabIndex = 151;
            // 
            // ppHistoricoServicios1
            // 
            this.ppHistoricoServicios1.BackColor = System.Drawing.Color.Gainsboro;
            this.ppHistoricoServicios1.CedulaUsuario = 52358975;
            this.ppHistoricoServicios1.Descirpcion = "";
            this.ppHistoricoServicios1.Empleado = "Santiago Alonso";
            this.ppHistoricoServicios1.Fecha = "Fecha";
            this.ppHistoricoServicios1.Hora = "Hora";
            this.ppHistoricoServicios1.IsChecked = false;
            this.ppHistoricoServicios1.Location = new System.Drawing.Point(13, 11);
            this.ppHistoricoServicios1.Name = "ppHistoricoServicios1";
            this.ppHistoricoServicios1.Size = new System.Drawing.Size(970, 65);
            this.ppHistoricoServicios1.TabIndex = 0;
            this.ppHistoricoServicios1.TipoABM = -1;
            this.ppHistoricoServicios1.TipoEmpleado = -1;
            this.ppHistoricoServicios1.TipoServicio = -1;
            // 
            // ppFiltroHistoricos
            // 
            this.ppFiltroHistoricos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.ppFiltroHistoricos.IsCheckedAlta = false;
            this.ppFiltroHistoricos.IsCheckedBaja = false;
            this.ppFiltroHistoricos.IsCheckedModificacion = false;
            this.ppFiltroHistoricos.Location = new System.Drawing.Point(821, 110);
            this.ppFiltroHistoricos.Name = "ppFiltroHistoricos";
            this.ppFiltroHistoricos.Size = new System.Drawing.Size(202, 278);
            this.ppFiltroHistoricos.TabIndex = 154;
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
            this.botonRedondeadosPDF.TabIndex = 133;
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
            this.botonRedondeadosAtrás.TabIndex = 132;
            this.botonRedondeadosAtrás.TamañoBorde = 0;
            this.botonRedondeadosAtrás.TextColor = System.Drawing.Color.Transparent;
            this.botonRedondeadosAtrás.UseVisualStyleBackColor = false;
            this.botonRedondeadosAtrás.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAtrás_MouseClick);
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
            // lblTipoABM
            // 
            this.lblTipoABM.AutoSize = true;
            this.lblTipoABM.BackColor = System.Drawing.Color.White;
            this.lblTipoABM.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoABM.ForeColor = System.Drawing.Color.DimGray;
            this.lblTipoABM.Location = new System.Drawing.Point(841, 125);
            this.lblTipoABM.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTipoABM.Name = "lblTipoABM";
            this.lblTipoABM.Size = new System.Drawing.Size(63, 18);
            this.lblTipoABM.TabIndex = 167;
            this.lblTipoABM.Text = "Tipo ABM";
            // 
            // lblServicio
            // 
            this.lblServicio.AutoSize = true;
            this.lblServicio.BackColor = System.Drawing.Color.White;
            this.lblServicio.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblServicio.ForeColor = System.Drawing.Color.DimGray;
            this.lblServicio.Location = new System.Drawing.Point(738, 125);
            this.lblServicio.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblServicio.Name = "lblServicio";
            this.lblServicio.Size = new System.Drawing.Size(54, 18);
            this.lblServicio.TabIndex = 166;
            this.lblServicio.Text = "Servicio";
            // 
            // lblHora
            // 
            this.lblHora.AutoSize = true;
            this.lblHora.BackColor = System.Drawing.Color.White;
            this.lblHora.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblHora.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.ForeColor = System.Drawing.Color.DimGray;
            this.lblHora.Location = new System.Drawing.Point(274, 125);
            this.lblHora.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(37, 18);
            this.lblHora.TabIndex = 165;
            this.lblHora.Text = "Hora";
            // 
            // lblCedula
            // 
            this.lblCedula.AutoSize = true;
            this.lblCedula.BackColor = System.Drawing.Color.White;
            this.lblCedula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCedula.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCedula.ForeColor = System.Drawing.Color.DimGray;
            this.lblCedula.Location = new System.Drawing.Point(484, 125);
            this.lblCedula.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Size = new System.Drawing.Size(49, 18);
            this.lblCedula.TabIndex = 164;
            this.lblCedula.Text = "Cédula";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.BackColor = System.Drawing.Color.White;
            this.lblId.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblId.ForeColor = System.Drawing.Color.DimGray;
            this.lblId.Location = new System.Drawing.Point(142, 125);
            this.lblId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(19, 18);
            this.lblId.TabIndex = 163;
            this.lblId.Text = "⁯Id";
            // 
            // lblOperaciones
            // 
            this.lblOperaciones.AutoSize = true;
            this.lblOperaciones.BackColor = System.Drawing.Color.White;
            this.lblOperaciones.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblOperaciones.ForeColor = System.Drawing.Color.DimGray;
            this.lblOperaciones.Location = new System.Drawing.Point(928, 125);
            this.lblOperaciones.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOperaciones.Name = "lblOperaciones";
            this.lblOperaciones.Size = new System.Drawing.Size(81, 18);
            this.lblOperaciones.TabIndex = 160;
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
            this.iconBtnSeleccionar.Location = new System.Drawing.Point(86, 125);
            this.iconBtnSeleccionar.Name = "iconBtnSeleccionar";
            this.iconBtnSeleccionar.Size = new System.Drawing.Size(23, 18);
            this.iconBtnSeleccionar.TabIndex = 162;
            this.iconBtnSeleccionar.UseVisualStyleBackColor = false;
            // 
            // lblTipoUsuario
            // 
            this.lblTipoUsuario.AutoSize = true;
            this.lblTipoUsuario.BackColor = System.Drawing.Color.White;
            this.lblTipoUsuario.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoUsuario.ForeColor = System.Drawing.Color.DimGray;
            this.lblTipoUsuario.Location = new System.Drawing.Point(578, 125);
            this.lblTipoUsuario.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTipoUsuario.Name = "lblTipoUsuario";
            this.lblTipoUsuario.Size = new System.Drawing.Size(102, 18);
            this.lblTipoUsuario.TabIndex = 161;
            this.lblTipoUsuario.Text = "Tipo  de Usuario";
            // 
            // lblNombreCompleto
            // 
            this.lblNombreCompleto.AutoSize = true;
            this.lblNombreCompleto.BackColor = System.Drawing.Color.White;
            this.lblNombreCompleto.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombreCompleto.ForeColor = System.Drawing.Color.DimGray;
            this.lblNombreCompleto.Location = new System.Drawing.Point(349, 125);
            this.lblNombreCompleto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNombreCompleto.Name = "lblNombreCompleto";
            this.lblNombreCompleto.Size = new System.Drawing.Size(114, 18);
            this.lblNombreCompleto.TabIndex = 158;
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
            this.lblFecha.Size = new System.Drawing.Size(43, 18);
            this.lblFecha.TabIndex = 159;
            this.lblFecha.Text = "Fecha";
            // 
            // HistoricoServicios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1068, 609);
            this.Controls.Add(this.ppFiltroHistoricos);
            this.Controls.Add(this.lblTipoABM);
            this.Controls.Add(this.lblServicio);
            this.Controls.Add(this.lblHora);
            this.Controls.Add(this.lblCedula);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.lblOperaciones);
            this.Controls.Add(this.iconBtnSeleccionar);
            this.Controls.Add(this.lblTipoUsuario);
            this.Controls.Add(this.lblNombreCompleto);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.botonRedondeadosSiguiente);
            this.Controls.Add(this.botonRedondeadosPrevio);
            this.Controls.Add(this.flowLayoutPanelContenedorPP);
            this.Controls.Add(this.cantidadHistoricos);
            this.Controls.Add(this.botonRedondeadosPDF);
            this.Controls.Add(this.botonRedondeadosAtrás);
            this.Controls.Add(this.lblHistoricoServicios);
            this.Controls.Add(this.lblFechaActual);
            this.Controls.Add(this.botonRedondeadosFiltro);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "HistoricoServicios";
            this.Text = "HistoricoServicios";
            this.Load += new System.EventHandler(this.HistoricoServicios_Load);
            this.flowLayoutPanelContenedorPP.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timerFechaActual;
        private BotonRedondeados botonRedondeadosFiltro;
        private BotonRedondeados botonRedondeadosAtrás;
        private System.Windows.Forms.Label lblHistoricoServicios;
        private System.Windows.Forms.Label lblFechaActual;
        private BotonRedondeados botonRedondeadosPDF;
        private System.Windows.Forms.Label cantidadHistoricos;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelContenedorPP;
        private BotonRedondeados botonRedondeadosSiguiente;
        private BotonRedondeados botonRedondeadosPrevio;
        private ControlUsuarios.Filtros.PPFiltroHistoricos ppFiltroHistoricos;
        private System.Windows.Forms.Label lblTipoABM;
        private System.Windows.Forms.Label lblServicio;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblOperaciones;
        private FontAwesome.Sharp.IconButton iconBtnSeleccionar;
        private System.Windows.Forms.Label lblTipoUsuario;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.Label lblFecha;
        private ControlUsuarios.PPHistoricoServicios ppHistoricoServicios1;
    }
}