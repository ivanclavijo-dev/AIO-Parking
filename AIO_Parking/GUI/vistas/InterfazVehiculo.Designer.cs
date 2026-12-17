namespace AIO_Parking.GUI.vistas
{
    partial class InterfazVehiculo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InterfazVehiculo));
            this.lblVehiculos = new System.Windows.Forms.Label();
            this.lblFechaActual = new System.Windows.Forms.Label();
            this.flowLayoutPanelContenedorPP = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.labelTipoCliente = new System.Windows.Forms.Label();
            this.labelMatricula = new System.Windows.Forms.Label();
            this.labelCedula = new System.Windows.Forms.Label();
            this.labelNombreCompleto = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.labelModelo = new System.Windows.Forms.Label();
            this.timerFechaActual = new System.Windows.Forms.Timer(this.components);
            this.cantidadVehiculos = new System.Windows.Forms.Label();
            this.botonRedondeadosSiguiente = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosPrevio = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosFiltro = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosAñadir = new AIO_Parking.GUI.BotonRedondeados();
            this.ppFiltroVehiculo = new AIO_Parking.GUI.ControlUsuarios.Filtros.PPFiltroVehiculo();
            this.timerContarCantidadVehiculos = new System.Windows.Forms.Timer(this.components);
            this.iconBtnSeleccionar = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // lblVehiculos
            // 
            this.lblVehiculos.AutoSize = true;
            this.lblVehiculos.BackColor = System.Drawing.Color.Transparent;
            this.lblVehiculos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblVehiculos.Font = new System.Drawing.Font("Quicksand SemiBold", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVehiculos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.lblVehiculos.Location = new System.Drawing.Point(25, 3);
            this.lblVehiculos.Name = "lblVehiculos";
            this.lblVehiculos.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblVehiculos.Size = new System.Drawing.Size(104, 30);
            this.lblVehiculos.TabIndex = 21;
            this.lblVehiculos.Text = "Vehículos";
            this.lblVehiculos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFechaActual
            // 
            this.lblFechaActual.AutoSize = true;
            this.lblFechaActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblFechaActual.Font = new System.Drawing.Font("Quicksand", 9.75F);
            this.lblFechaActual.ForeColor = System.Drawing.Color.Black;
            this.lblFechaActual.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblFechaActual.Location = new System.Drawing.Point(26, 35);
            this.lblFechaActual.Name = "lblFechaActual";
            this.lblFechaActual.Size = new System.Drawing.Size(0, 19);
            this.lblFechaActual.TabIndex = 20;
            // 
            // flowLayoutPanelContenedorPP
            // 
            this.flowLayoutPanelContenedorPP.AutoScroll = true;
            this.flowLayoutPanelContenedorPP.Location = new System.Drawing.Point(36, 153);
            this.flowLayoutPanelContenedorPP.Name = "flowLayoutPanelContenedorPP";
            this.flowLayoutPanelContenedorPP.Size = new System.Drawing.Size(995, 380);
            this.flowLayoutPanelContenedorPP.TabIndex = 33;
            this.flowLayoutPanelContenedorPP.ControlRemoved += new System.Windows.Forms.ControlEventHandler(this.flowLayoutPanelContenedorPP_ControlRemoved);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(889, 125);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 18);
            this.label1.TabIndex = 135;
            this.label1.Text = "Operaciones";
            // 
            // labelTipoCliente
            // 
            this.labelTipoCliente.AutoSize = true;
            this.labelTipoCliente.BackColor = System.Drawing.Color.White;
            this.labelTipoCliente.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.labelTipoCliente.ForeColor = System.Drawing.Color.DimGray;
            this.labelTipoCliente.Location = new System.Drawing.Point(491, 125);
            this.labelTipoCliente.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTipoCliente.Name = "labelTipoCliente";
            this.labelTipoCliente.Size = new System.Drawing.Size(77, 18);
            this.labelTipoCliente.TabIndex = 136;
            this.labelTipoCliente.Text = "Tipo Cliente";
            // 
            // labelMatricula
            // 
            this.labelMatricula.AutoSize = true;
            this.labelMatricula.BackColor = System.Drawing.Color.White;
            this.labelMatricula.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.labelMatricula.ForeColor = System.Drawing.Color.DimGray;
            this.labelMatricula.Location = new System.Drawing.Point(145, 125);
            this.labelMatricula.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelMatricula.Name = "labelMatricula";
            this.labelMatricula.Size = new System.Drawing.Size(63, 18);
            this.labelMatricula.TabIndex = 133;
            this.labelMatricula.Text = "Matricula";
            // 
            // labelCedula
            // 
            this.labelCedula.AutoSize = true;
            this.labelCedula.BackColor = System.Drawing.Color.White;
            this.labelCedula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.labelCedula.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.labelCedula.ForeColor = System.Drawing.Color.DimGray;
            this.labelCedula.Location = new System.Drawing.Point(228, 125);
            this.labelCedula.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelCedula.Name = "labelCedula";
            this.labelCedula.Size = new System.Drawing.Size(49, 18);
            this.labelCedula.TabIndex = 134;
            this.labelCedula.Text = "Cédula";
            // 
            // labelNombreCompleto
            // 
            this.labelNombreCompleto.AutoSize = true;
            this.labelNombreCompleto.BackColor = System.Drawing.Color.White;
            this.labelNombreCompleto.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.labelNombreCompleto.ForeColor = System.Drawing.Color.DimGray;
            this.labelNombreCompleto.Location = new System.Drawing.Point(326, 125);
            this.labelNombreCompleto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelNombreCompleto.Name = "labelNombreCompleto";
            this.labelNombreCompleto.Size = new System.Drawing.Size(114, 18);
            this.labelNombreCompleto.TabIndex = 138;
            this.labelNombreCompleto.Text = "Nombre Completo";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.BackColor = System.Drawing.Color.White;
            this.lblMarca.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblMarca.ForeColor = System.Drawing.Color.DimGray;
            this.lblMarca.Location = new System.Drawing.Point(611, 125);
            this.lblMarca.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(45, 18);
            this.lblMarca.TabIndex = 139;
            this.lblMarca.Text = "Marca";
            // 
            // labelModelo
            // 
            this.labelModelo.AutoSize = true;
            this.labelModelo.BackColor = System.Drawing.Color.White;
            this.labelModelo.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.labelModelo.ForeColor = System.Drawing.Color.DimGray;
            this.labelModelo.Location = new System.Drawing.Point(744, 125);
            this.labelModelo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelModelo.Name = "labelModelo";
            this.labelModelo.Size = new System.Drawing.Size(50, 18);
            this.labelModelo.TabIndex = 140;
            this.labelModelo.Text = "Modelo";
            // 
            // timerFechaActual
            // 
            this.timerFechaActual.Enabled = true;
            this.timerFechaActual.Interval = 1;
            this.timerFechaActual.Tick += new System.EventHandler(this.timerFechaActual_Tick);
            // 
            // cantidadVehiculos
            // 
            this.cantidadVehiculos.AutoSize = true;
            this.cantidadVehiculos.BackColor = System.Drawing.Color.White;
            this.cantidadVehiculos.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cantidadVehiculos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(94)))), ((int)(((byte)(113)))));
            this.cantidadVehiculos.Location = new System.Drawing.Point(33, 80);
            this.cantidadVehiculos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cantidadVehiculos.Name = "cantidadVehiculos";
            this.cantidadVehiculos.Size = new System.Drawing.Size(115, 18);
            this.cantidadVehiculos.TabIndex = 141;
            this.cantidadVehiculos.Text = "cantidadVehiculos";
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
            this.botonRedondeadosSiguiente.TabIndex = 144;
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
            this.botonRedondeadosPrevio.TabIndex = 143;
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
            this.botonRedondeadosFiltro.TabIndex = 142;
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
            this.botonRedondeadosAñadir.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold);
            this.botonRedondeadosAñadir.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosAñadir.Icono = null;
            this.botonRedondeadosAñadir.Location = new System.Drawing.Point(882, 27);
            this.botonRedondeadosAñadir.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosAñadir.Name = "botonRedondeadosAñadir";
            this.botonRedondeadosAñadir.RadioBorde = 32;
            this.botonRedondeadosAñadir.Size = new System.Drawing.Size(141, 32);
            this.botonRedondeadosAñadir.TabIndex = 27;
            this.botonRedondeadosAñadir.TamañoBorde = 0;
            this.botonRedondeadosAñadir.Text = "+Añadir Vehículo";
            this.botonRedondeadosAñadir.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosAñadir.UseVisualStyleBackColor = false;
            this.botonRedondeadosAñadir.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAñadir_MouseClick);
            // 
            // ppFiltroVehiculo
            // 
            this.ppFiltroVehiculo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.ppFiltroVehiculo.IsCheckedAuto = false;
            this.ppFiltroVehiculo.IsCheckedCamioneta = false;
            this.ppFiltroVehiculo.IsCheckedCamionP = false;
            this.ppFiltroVehiculo.IsCheckedCamionU = false;
            this.ppFiltroVehiculo.IsCheckedMoto = false;
            this.ppFiltroVehiculo.Location = new System.Drawing.Point(840, 109);
            this.ppFiltroVehiculo.Name = "ppFiltroVehiculo";
            this.ppFiltroVehiculo.Size = new System.Drawing.Size(183, 302);
            this.ppFiltroVehiculo.TabIndex = 145;
            this.ppFiltroVehiculo.Load += new System.EventHandler(this.ppFiltroVehiculo_Load);
            // 
            // timerContarCantidadVehiculos
            // 
            this.timerContarCantidadVehiculos.Enabled = true;
            this.timerContarCantidadVehiculos.Interval = 1;
            this.timerContarCantidadVehiculos.Tick += new System.EventHandler(this.timerContarCantidadVehiculos_Tick);
            // 
            // iconBtnSeleccionar
            // 
            this.iconBtnSeleccionar.BackColor = System.Drawing.Color.White;
            this.iconBtnSeleccionar.FlatAppearance.BorderSize = 0;
            this.iconBtnSeleccionar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.iconBtnSeleccionar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.iconBtnSeleccionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnSeleccionar.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.iconBtnSeleccionar.ForeColor = System.Drawing.Color.DimGray;
            this.iconBtnSeleccionar.IconChar = FontAwesome.Sharp.IconChar.Square;
            this.iconBtnSeleccionar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.iconBtnSeleccionar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconBtnSeleccionar.IconSize = 20;
            this.iconBtnSeleccionar.Location = new System.Drawing.Point(100, 125);
            this.iconBtnSeleccionar.Name = "iconBtnSeleccionar";
            this.iconBtnSeleccionar.Size = new System.Drawing.Size(23, 18);
            this.iconBtnSeleccionar.TabIndex = 137;
            this.iconBtnSeleccionar.UseVisualStyleBackColor = false;
            // 
            // InterfazVehiculo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1071, 609);
            this.Controls.Add(this.ppFiltroVehiculo);
            this.Controls.Add(this.botonRedondeadosSiguiente);
            this.Controls.Add(this.botonRedondeadosPrevio);
            this.Controls.Add(this.botonRedondeadosFiltro);
            this.Controls.Add(this.cantidadVehiculos);
            this.Controls.Add(this.labelModelo);
            this.Controls.Add(this.lblMarca);
            this.Controls.Add(this.labelNombreCompleto);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.iconBtnSeleccionar);
            this.Controls.Add(this.labelTipoCliente);
            this.Controls.Add(this.labelMatricula);
            this.Controls.Add(this.labelCedula);
            this.Controls.Add(this.flowLayoutPanelContenedorPP);
            this.Controls.Add(this.botonRedondeadosAñadir);
            this.Controls.Add(this.lblVehiculos);
            this.Controls.Add(this.lblFechaActual);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "InterfazVehiculo";
            this.Text = "Vehiculo";
            this.Load += new System.EventHandler(this.InterfazVehiculo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblVehiculos;
        private System.Windows.Forms.Label lblFechaActual;
        private BotonRedondeados botonRedondeadosAñadir;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelContenedorPP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelTipoCliente;
        private System.Windows.Forms.Label labelMatricula;
        private System.Windows.Forms.Label labelCedula;
        private System.Windows.Forms.Label labelNombreCompleto;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label labelModelo;
        private System.Windows.Forms.Timer timerFechaActual;
        private System.Windows.Forms.Label cantidadVehiculos;
        private BotonRedondeados botonRedondeadosFiltro;
        private BotonRedondeados botonRedondeadosSiguiente;
        private BotonRedondeados botonRedondeadosPrevio;
        private ControlUsuarios.Filtros.PPFiltroVehiculo ppFiltroVehiculo;
        private System.Windows.Forms.Timer timerContarCantidadVehiculos;
        private FontAwesome.Sharp.IconButton iconBtnSeleccionar;
    }
}