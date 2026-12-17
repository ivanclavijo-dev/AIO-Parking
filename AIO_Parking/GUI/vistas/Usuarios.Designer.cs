namespace AIO_Parking.GUI.vistas
{
    partial class Usuarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Usuarios));
            this.timerFechaActual = new System.Windows.Forms.Timer(this.components);
            this.timerFiltro = new System.Windows.Forms.Timer(this.components);
            this.lblCedula = new System.Windows.Forms.Label();
            this.lblUsuarios = new System.Windows.Forms.Label();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.lblFechaActual = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.cantidadUsuarios = new System.Windows.Forms.Label();
            this.lblTipoUsuario = new System.Windows.Forms.Label();
            this.iconBtnSeleccionar = new FontAwesome.Sharp.IconButton();
            this.lblOperaciones = new System.Windows.Forms.Label();
            this.flowLayoutPanelContenedorPP = new System.Windows.Forms.FlowLayoutPanel();
            this.panelDock = new System.Windows.Forms.Panel();
            this.ppFiltroUsuario = new AIO_Parking.GUI.ControlUsuarios.Filtros.PPFiltroUsuario();
            this.botonRedondeadosSiguiente = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosPrevio = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosFiltro = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosAñadir = new AIO_Parking.GUI.BotonRedondeados();
            this.timerCantidadTotal = new System.Windows.Forms.Timer(this.components);
            this.panelDock.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerFechaActual
            // 
            this.timerFechaActual.Enabled = true;
            this.timerFechaActual.Interval = 1;
            this.timerFechaActual.Tick += new System.EventHandler(this.timerFechaActual_Tick);
            // 
            // timerFiltro
            // 
            this.timerFiltro.Enabled = true;
            this.timerFiltro.Interval = 10;
            // 
            // lblCedula
            // 
            this.lblCedula.AutoSize = true;
            this.lblCedula.BackColor = System.Drawing.Color.White;
            this.lblCedula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCedula.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCedula.ForeColor = System.Drawing.Color.DimGray;
            this.lblCedula.Location = new System.Drawing.Point(426, 125);
            this.lblCedula.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Size = new System.Drawing.Size(49, 18);
            this.lblCedula.TabIndex = 14;
            this.lblCedula.Text = "Cédula";
            // 
            // lblUsuarios
            // 
            this.lblUsuarios.AutoSize = true;
            this.lblUsuarios.BackColor = System.Drawing.Color.Transparent;
            this.lblUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblUsuarios.Font = new System.Drawing.Font("Quicksand SemiBold", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.lblUsuarios.Location = new System.Drawing.Point(25, 3);
            this.lblUsuarios.Name = "lblUsuarios";
            this.lblUsuarios.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblUsuarios.Size = new System.Drawing.Size(96, 30);
            this.lblUsuarios.TabIndex = 27;
            this.lblUsuarios.Text = "Usuarios";
            this.lblUsuarios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNombreCompleto
            // 
            this.lblNombreCompleto.AutoSize = true;
            this.lblNombreCompleto.BackColor = System.Drawing.Color.White;
            this.lblNombreCompleto.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombreCompleto.ForeColor = System.Drawing.Color.DimGray;
            this.lblNombreCompleto.Location = new System.Drawing.Point(214, 125);
            this.lblNombreCompleto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNombreCompleto.Name = "lblNombreCompleto";
            this.lblNombreCompleto.Size = new System.Drawing.Size(114, 18);
            this.lblNombreCompleto.TabIndex = 13;
            this.lblNombreCompleto.Text = "Nombre Completo";
            // 
            // lblFechaActual
            // 
            this.lblFechaActual.AutoSize = true;
            this.lblFechaActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblFechaActual.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaActual.ForeColor = System.Drawing.Color.Black;
            this.lblFechaActual.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblFechaActual.Location = new System.Drawing.Point(26, 35);
            this.lblFechaActual.Name = "lblFechaActual";
            this.lblFechaActual.Size = new System.Drawing.Size(0, 19);
            this.lblFechaActual.TabIndex = 26;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.BackColor = System.Drawing.Color.White;
            this.lblUsuario.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsuario.ForeColor = System.Drawing.Color.DimGray;
            this.lblUsuario.Location = new System.Drawing.Point(544, 125);
            this.lblUsuario.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(52, 18);
            this.lblUsuario.TabIndex = 15;
            this.lblUsuario.Text = "Usuario";
            // 
            // cantidadUsuarios
            // 
            this.cantidadUsuarios.AutoSize = true;
            this.cantidadUsuarios.BackColor = System.Drawing.Color.White;
            this.cantidadUsuarios.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cantidadUsuarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(94)))), ((int)(((byte)(113)))));
            this.cantidadUsuarios.Location = new System.Drawing.Point(33, 80);
            this.cantidadUsuarios.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cantidadUsuarios.Name = "cantidadUsuarios";
            this.cantidadUsuarios.Size = new System.Drawing.Size(0, 18);
            this.cantidadUsuarios.TabIndex = 29;
            // 
            // lblTipoUsuario
            // 
            this.lblTipoUsuario.AutoSize = true;
            this.lblTipoUsuario.BackColor = System.Drawing.Color.White;
            this.lblTipoUsuario.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoUsuario.ForeColor = System.Drawing.Color.DimGray;
            this.lblTipoUsuario.Location = new System.Drawing.Point(675, 125);
            this.lblTipoUsuario.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTipoUsuario.Name = "lblTipoUsuario";
            this.lblTipoUsuario.Size = new System.Drawing.Size(102, 18);
            this.lblTipoUsuario.TabIndex = 20;
            this.lblTipoUsuario.Text = "Tipo  de Usuario";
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
            this.iconBtnSeleccionar.Location = new System.Drawing.Point(107, 125);
            this.iconBtnSeleccionar.Name = "iconBtnSeleccionar";
            this.iconBtnSeleccionar.Size = new System.Drawing.Size(23, 18);
            this.iconBtnSeleccionar.TabIndex = 127;
            this.iconBtnSeleccionar.UseVisualStyleBackColor = false;
            // 
            // lblOperaciones
            // 
            this.lblOperaciones.AutoSize = true;
            this.lblOperaciones.BackColor = System.Drawing.Color.White;
            this.lblOperaciones.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblOperaciones.ForeColor = System.Drawing.Color.DimGray;
            this.lblOperaciones.Location = new System.Drawing.Point(877, 125);
            this.lblOperaciones.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOperaciones.Name = "lblOperaciones";
            this.lblOperaciones.Size = new System.Drawing.Size(81, 18);
            this.lblOperaciones.TabIndex = 16;
            this.lblOperaciones.Text = "Operaciones";
            // 
            // flowLayoutPanelContenedorPP
            // 
            this.flowLayoutPanelContenedorPP.AutoScroll = true;
            this.flowLayoutPanelContenedorPP.Location = new System.Drawing.Point(36, 153);
            this.flowLayoutPanelContenedorPP.Name = "flowLayoutPanelContenedorPP";
            this.flowLayoutPanelContenedorPP.Size = new System.Drawing.Size(995, 380);
            this.flowLayoutPanelContenedorPP.TabIndex = 0;
            this.flowLayoutPanelContenedorPP.ControlRemoved += new System.Windows.Forms.ControlEventHandler(this.flowLayoutPanelContenedorPP_ControlRemoved);
            // 
            // panelDock
            // 
            this.panelDock.BackColor = System.Drawing.Color.White;
            this.panelDock.Controls.Add(this.ppFiltroUsuario);
            this.panelDock.Controls.Add(this.botonRedondeadosSiguiente);
            this.panelDock.Controls.Add(this.botonRedondeadosPrevio);
            this.panelDock.Controls.Add(this.botonRedondeadosFiltro);
            this.panelDock.Controls.Add(this.flowLayoutPanelContenedorPP);
            this.panelDock.Controls.Add(this.lblOperaciones);
            this.panelDock.Controls.Add(this.iconBtnSeleccionar);
            this.panelDock.Controls.Add(this.lblTipoUsuario);
            this.panelDock.Controls.Add(this.cantidadUsuarios);
            this.panelDock.Controls.Add(this.lblUsuario);
            this.panelDock.Controls.Add(this.lblFechaActual);
            this.panelDock.Controls.Add(this.lblNombreCompleto);
            this.panelDock.Controls.Add(this.lblUsuarios);
            this.panelDock.Controls.Add(this.botonRedondeadosAñadir);
            this.panelDock.Controls.Add(this.lblCedula);
            this.panelDock.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelDock.Location = new System.Drawing.Point(0, 0);
            this.panelDock.Name = "panelDock";
            this.panelDock.Size = new System.Drawing.Size(1071, 609);
            this.panelDock.TabIndex = 28;
            // 
            // ppFiltroUsuario
            // 
            this.ppFiltroUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.ppFiltroUsuario.IsCheckedCajero = false;
            this.ppFiltroUsuario.IsCheckedEjecutivoServicio = false;
            this.ppFiltroUsuario.IsCheckedGerente = false;
            this.ppFiltroUsuario.IsCheckedJefeServicio = false;
            this.ppFiltroUsuario.Location = new System.Drawing.Point(821, 109);
            this.ppFiltroUsuario.Name = "ppFiltroUsuario";
            this.ppFiltroUsuario.Size = new System.Drawing.Size(202, 310);
            this.ppFiltroUsuario.TabIndex = 135;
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
            this.botonRedondeadosSiguiente.TabIndex = 132;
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
            this.botonRedondeadosPrevio.TabIndex = 131;
            this.botonRedondeadosPrevio.TamañoBorde = 0;
            this.botonRedondeadosPrevio.Text = "Previo";
            this.botonRedondeadosPrevio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.botonRedondeadosPrevio.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPrevio.UseVisualStyleBackColor = false;
            this.botonRedondeadosPrevio.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosPrevio_MouseClick);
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
            this.botonRedondeadosFiltro.TabIndex = 128;
            this.botonRedondeadosFiltro.TamañoBorde = 0;
            this.botonRedondeadosFiltro.Text = "Filtros";
            this.botonRedondeadosFiltro.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.botonRedondeadosFiltro.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosFiltro.UseVisualStyleBackColor = false;
            this.botonRedondeadosFiltro.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosFiltro_MouseClick);
            // 
            // botonRedondeadosAñadir
            // 
            this.botonRedondeadosAñadir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosAñadir.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosAñadir.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosAñadir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botonRedondeadosAñadir.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosAñadir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosAñadir.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosAñadir.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosAñadir.Icono = null;
            this.botonRedondeadosAñadir.Location = new System.Drawing.Point(882, 27);
            this.botonRedondeadosAñadir.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosAñadir.Name = "botonRedondeadosAñadir";
            this.botonRedondeadosAñadir.RadioBorde = 32;
            this.botonRedondeadosAñadir.Size = new System.Drawing.Size(141, 32);
            this.botonRedondeadosAñadir.TabIndex = 11;
            this.botonRedondeadosAñadir.TamañoBorde = 0;
            this.botonRedondeadosAñadir.Text = "+Añadir Usuario";
            this.botonRedondeadosAñadir.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosAñadir.UseVisualStyleBackColor = false;
            this.botonRedondeadosAñadir.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAñadir_MouseClick);
            // 
            // timerCantidadTotal
            // 
            this.timerCantidadTotal.Enabled = true;
            this.timerCantidadTotal.Interval = 1;
            this.timerCantidadTotal.Tick += new System.EventHandler(this.timerCantidadTotal_Tick);
            // 
            // Usuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1071, 609);
            this.Controls.Add(this.panelDock);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Usuarios";
            this.Text = "Usuarios";
            this.Load += new System.EventHandler(this.Usuarios_Load);
            this.panelDock.ResumeLayout(false);
            this.panelDock.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timerFechaActual;
        private System.Windows.Forms.Timer timerFiltro;
        private System.Windows.Forms.Label lblCedula;
        private BotonRedondeados botonRedondeadosAñadir;
        private System.Windows.Forms.Label lblUsuarios;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.Label lblFechaActual;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label cantidadUsuarios;
        private System.Windows.Forms.Label lblTipoUsuario;
        private FontAwesome.Sharp.IconButton iconBtnSeleccionar;
        private System.Windows.Forms.Label lblOperaciones;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelContenedorPP;
        private BotonRedondeados botonRedondeadosFiltro;
        private BotonRedondeados botonRedondeadosPrevio;
        private BotonRedondeados botonRedondeadosSiguiente;
        private System.Windows.Forms.Panel panelDock;
        private ControlUsuarios.Filtros.PPFiltroUsuario ppFiltroUsuario;
        private System.Windows.Forms.Timer timerCantidadTotal;
    }
}