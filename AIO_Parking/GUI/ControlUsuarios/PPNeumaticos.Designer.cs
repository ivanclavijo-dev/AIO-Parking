namespace AIO_Parking.GUI.ControlUsuarios
{
    partial class PPNeumaticos
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PPNeumaticos));
            this.panelSombra = new System.Windows.Forms.Panel();
            this.panelContenedorDatosNeumaticos = new System.Windows.Forms.Panel();
            this.lblModelo = new System.Windows.Forms.Label();
            this.iconButtonEditar = new FontAwesome.Sharp.IconButton();
            this.iconButtonEliminar = new FontAwesome.Sharp.IconButton();
            this.lblPrecioUSD = new System.Windows.Forms.Label();
            this.lblAncho = new System.Windows.Forms.Label();
            this.lblAncho2 = new System.Windows.Forms.Label();
            this.lblRodado = new System.Windows.Forms.Label();
            this.lblDisponibilidad = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblPerfil = new System.Windows.Forms.Label();
            this.lblPerfil2 = new System.Windows.Forms.Label();
            this.lblRodado2 = new System.Windows.Forms.Label();
            this.panelSpinner = new System.Windows.Forms.Panel();
            this.botonRedondeadosQuitar = new AIO_Parking.GUI.BotonRedondeados();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.botonRedondeadosAgregar = new AIO_Parking.GUI.BotonRedondeados();
            this.lblPrecioUSD2 = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.botonRedondeadosCarrito = new AIO_Parking.GUI.BotonRedondeados();
            this.pictureBoxNeumaticos = new System.Windows.Forms.PictureBox();
            this.panelSombra.SuspendLayout();
            this.panelContenedorDatosNeumaticos.SuspendLayout();
            this.panelSpinner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxNeumaticos)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSombra
            // 
            this.panelSombra.BackColor = System.Drawing.Color.Transparent;
            this.panelSombra.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelSombra.BackgroundImage")));
            this.panelSombra.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelSombra.Controls.Add(this.panelContenedorDatosNeumaticos);
            this.panelSombra.Location = new System.Drawing.Point(-5, -8);
            this.panelSombra.Name = "panelSombra";
            this.panelSombra.Size = new System.Drawing.Size(228, 456);
            this.panelSombra.TabIndex = 69;
            // 
            // panelContenedorDatosNeumaticos
            // 
            this.panelContenedorDatosNeumaticos.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelContenedorDatosNeumaticos.Controls.Add(this.lblModelo);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.iconButtonEditar);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.iconButtonEliminar);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.lblPrecioUSD);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.lblAncho);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.lblAncho2);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.lblRodado);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.lblDisponibilidad);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.lblStock);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.lblPerfil);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.lblPerfil2);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.lblRodado2);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.panelSpinner);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.lblPrecioUSD2);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.lblMarca);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.botonRedondeadosCarrito);
            this.panelContenedorDatosNeumaticos.Controls.Add(this.pictureBoxNeumaticos);
            this.panelContenedorDatosNeumaticos.Location = new System.Drawing.Point(19, 31);
            this.panelContenedorDatosNeumaticos.Name = "panelContenedorDatosNeumaticos";
            this.panelContenedorDatosNeumaticos.Size = new System.Drawing.Size(193, 396);
            this.panelContenedorDatosNeumaticos.TabIndex = 70;
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblModelo.Font = new System.Drawing.Font("Quicksand SemiBold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModelo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(120)))), ((int)(((byte)(130)))));
            this.lblModelo.Location = new System.Drawing.Point(18, 234);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(53, 21);
            this.lblModelo.TabIndex = 124;
            this.lblModelo.Text = "Marca";
            // 
            // iconButtonEditar
            // 
            this.iconButtonEditar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.iconButtonEditar.FlatAppearance.BorderSize = 0;
            this.iconButtonEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonEditar.IconChar = FontAwesome.Sharp.IconChar.Edit;
            this.iconButtonEditar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.iconButtonEditar.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonEditar.IconSize = 22;
            this.iconButtonEditar.Location = new System.Drawing.Point(124, 8);
            this.iconButtonEditar.Name = "iconButtonEditar";
            this.iconButtonEditar.Padding = new System.Windows.Forms.Padding(3, 0, 1, 0);
            this.iconButtonEditar.Size = new System.Drawing.Size(25, 25);
            this.iconButtonEditar.TabIndex = 123;
            this.iconButtonEditar.UseVisualStyleBackColor = false;
            this.iconButtonEditar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconButtonEditar_MouseClick);
            // 
            // iconButtonEliminar
            // 
            this.iconButtonEliminar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.iconButtonEliminar.FlatAppearance.BorderSize = 0;
            this.iconButtonEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonEliminar.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            this.iconButtonEliminar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.iconButtonEliminar.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonEliminar.IconSize = 21;
            this.iconButtonEliminar.Location = new System.Drawing.Point(156, 8);
            this.iconButtonEliminar.Name = "iconButtonEliminar";
            this.iconButtonEliminar.Padding = new System.Windows.Forms.Padding(2, 0, 1, 0);
            this.iconButtonEliminar.Size = new System.Drawing.Size(25, 25);
            this.iconButtonEliminar.TabIndex = 122;
            this.iconButtonEliminar.UseVisualStyleBackColor = false;
            this.iconButtonEliminar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconButtonEliminar_MouseClick);
            // 
            // lblPrecioUSD
            // 
            this.lblPrecioUSD.AutoSize = true;
            this.lblPrecioUSD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPrecioUSD.Font = new System.Drawing.Font("Quicksand", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioUSD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.lblPrecioUSD.Location = new System.Drawing.Point(54, 312);
            this.lblPrecioUSD.Name = "lblPrecioUSD";
            this.lblPrecioUSD.Size = new System.Drawing.Size(39, 24);
            this.lblPrecioUSD.TabIndex = 22;
            this.lblPrecioUSD.Text = "500";
            // 
            // lblAncho
            // 
            this.lblAncho.AutoSize = true;
            this.lblAncho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAncho.Font = new System.Drawing.Font("Quicksand SemiBold", 10F, System.Drawing.FontStyle.Bold);
            this.lblAncho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(120)))), ((int)(((byte)(130)))));
            this.lblAncho.Location = new System.Drawing.Point(140, 285);
            this.lblAncho.Name = "lblAncho";
            this.lblAncho.Size = new System.Drawing.Size(31, 21);
            this.lblAncho.TabIndex = 21;
            this.lblAncho.Text = "185";
            // 
            // lblAncho2
            // 
            this.lblAncho2.AutoSize = true;
            this.lblAncho2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAncho2.Font = new System.Drawing.Font("Quicksand SemiBold", 10F, System.Drawing.FontStyle.Bold);
            this.lblAncho2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(120)))), ((int)(((byte)(130)))));
            this.lblAncho2.Location = new System.Drawing.Point(93, 284);
            this.lblAncho2.Name = "lblAncho2";
            this.lblAncho2.Size = new System.Drawing.Size(51, 21);
            this.lblAncho2.TabIndex = 20;
            this.lblAncho2.Text = "Ancho";
            // 
            // lblRodado
            // 
            this.lblRodado.AutoSize = true;
            this.lblRodado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblRodado.Font = new System.Drawing.Font("Quicksand SemiBold", 10F, System.Drawing.FontStyle.Bold);
            this.lblRodado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(120)))), ((int)(((byte)(130)))));
            this.lblRodado.Location = new System.Drawing.Point(79, 258);
            this.lblRodado.Name = "lblRodado";
            this.lblRodado.Size = new System.Drawing.Size(23, 21);
            this.lblRodado.TabIndex = 19;
            this.lblRodado.Text = "16";
            // 
            // lblDisponibilidad
            // 
            this.lblDisponibilidad.AutoSize = true;
            this.lblDisponibilidad.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisponibilidad.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblDisponibilidad.Location = new System.Drawing.Point(75, 340);
            this.lblDisponibilidad.Name = "lblDisponibilidad";
            this.lblDisponibilidad.Size = new System.Drawing.Size(77, 14);
            this.lblDisponibilidad.TabIndex = 18;
            this.lblDisponibilidad.Text = "Disponibles:";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStock.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblStock.Location = new System.Drawing.Point(149, 340);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(13, 14);
            this.lblStock.TabIndex = 17;
            this.lblStock.Text = "0";
            // 
            // lblPerfil
            // 
            this.lblPerfil.AutoSize = true;
            this.lblPerfil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPerfil.Font = new System.Drawing.Font("Quicksand SemiBold", 10F, System.Drawing.FontStyle.Bold);
            this.lblPerfil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(120)))), ((int)(((byte)(130)))));
            this.lblPerfil.Location = new System.Drawing.Point(60, 285);
            this.lblPerfil.Name = "lblPerfil";
            this.lblPerfil.Size = new System.Drawing.Size(26, 21);
            this.lblPerfil.TabIndex = 13;
            this.lblPerfil.Text = "55";
            // 
            // lblPerfil2
            // 
            this.lblPerfil2.AutoSize = true;
            this.lblPerfil2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPerfil2.Font = new System.Drawing.Font("Quicksand SemiBold", 10F, System.Drawing.FontStyle.Bold);
            this.lblPerfil2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(120)))), ((int)(((byte)(130)))));
            this.lblPerfil2.Location = new System.Drawing.Point(18, 285);
            this.lblPerfil2.Name = "lblPerfil2";
            this.lblPerfil2.Size = new System.Drawing.Size(45, 21);
            this.lblPerfil2.TabIndex = 12;
            this.lblPerfil2.Text = "Perfil";
            // 
            // lblRodado2
            // 
            this.lblRodado2.AutoSize = true;
            this.lblRodado2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblRodado2.Font = new System.Drawing.Font("Quicksand SemiBold", 10F, System.Drawing.FontStyle.Bold);
            this.lblRodado2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(120)))), ((int)(((byte)(130)))));
            this.lblRodado2.Location = new System.Drawing.Point(18, 258);
            this.lblRodado2.Name = "lblRodado2";
            this.lblRodado2.Size = new System.Drawing.Size(65, 21);
            this.lblRodado2.TabIndex = 11;
            this.lblRodado2.Text = "Rodado";
            // 
            // panelSpinner
            // 
            this.panelSpinner.Controls.Add(this.botonRedondeadosQuitar);
            this.panelSpinner.Controls.Add(this.lblCantidad);
            this.panelSpinner.Controls.Add(this.botonRedondeadosAgregar);
            this.panelSpinner.Location = new System.Drawing.Point(72, 357);
            this.panelSpinner.Name = "panelSpinner";
            this.panelSpinner.Size = new System.Drawing.Size(100, 32);
            this.panelSpinner.TabIndex = 10;
            // 
            // botonRedondeadosQuitar
            // 
            this.botonRedondeadosQuitar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosQuitar.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosQuitar.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosQuitar.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosQuitar.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosQuitar.Icono = null;
            this.botonRedondeadosQuitar.Image = ((System.Drawing.Image)(resources.GetObject("botonRedondeadosQuitar.Image")));
            this.botonRedondeadosQuitar.Location = new System.Drawing.Point(3, 4);
            this.botonRedondeadosQuitar.Name = "botonRedondeadosQuitar";
            this.botonRedondeadosQuitar.RadioBorde = 24;
            this.botonRedondeadosQuitar.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.botonRedondeadosQuitar.Size = new System.Drawing.Size(24, 24);
            this.botonRedondeadosQuitar.TabIndex = 3;
            this.botonRedondeadosQuitar.TamañoBorde = 0;
            this.botonRedondeadosQuitar.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosQuitar.UseVisualStyleBackColor = false;
            this.botonRedondeadosQuitar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosQuitar_MouseClick);
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.BackColor = System.Drawing.Color.Transparent;
            this.lblCantidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCantidad.Font = new System.Drawing.Font("Quicksand SemiBold", 14F, System.Drawing.FontStyle.Bold);
            this.lblCantidad.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblCantidad.Location = new System.Drawing.Point(32, 1);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblCantidad.Size = new System.Drawing.Size(24, 28);
            this.lblCantidad.TabIndex = 5;
            this.lblCantidad.Text = "0";
            this.lblCantidad.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // botonRedondeadosAgregar
            // 
            this.botonRedondeadosAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosAgregar.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosAgregar.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosAgregar.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosAgregar.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosAgregar.Icono = null;
            this.botonRedondeadosAgregar.Image = ((System.Drawing.Image)(resources.GetObject("botonRedondeadosAgregar.Image")));
            this.botonRedondeadosAgregar.Location = new System.Drawing.Point(72, 4);
            this.botonRedondeadosAgregar.Name = "botonRedondeadosAgregar";
            this.botonRedondeadosAgregar.RadioBorde = 24;
            this.botonRedondeadosAgregar.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.botonRedondeadosAgregar.Size = new System.Drawing.Size(24, 24);
            this.botonRedondeadosAgregar.TabIndex = 2;
            this.botonRedondeadosAgregar.TamañoBorde = 0;
            this.botonRedondeadosAgregar.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosAgregar.UseVisualStyleBackColor = false;
            this.botonRedondeadosAgregar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAgregar_MouseClick);
            // 
            // lblPrecioUSD2
            // 
            this.lblPrecioUSD2.AutoSize = true;
            this.lblPrecioUSD2.Font = new System.Drawing.Font("Quicksand", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioUSD2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.lblPrecioUSD2.Location = new System.Drawing.Point(18, 312);
            this.lblPrecioUSD2.Name = "lblPrecioUSD2";
            this.lblPrecioUSD2.Size = new System.Drawing.Size(46, 24);
            this.lblPrecioUSD2.TabIndex = 9;
            this.lblPrecioUSD2.Text = "USD ";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblMarca.Font = new System.Drawing.Font("Quicksand SemiBold", 10F, System.Drawing.FontStyle.Bold);
            this.lblMarca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.lblMarca.Location = new System.Drawing.Point(18, 212);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(91, 21);
            this.lblMarca.TabIndex = 8;
            this.lblMarca.Text = "Bridgestone";
            // 
            // botonRedondeadosCarrito
            // 
            this.botonRedondeadosCarrito.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosCarrito.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosCarrito.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosCarrito.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosCarrito.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosCarrito.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosCarrito.Icono = null;
            this.botonRedondeadosCarrito.Image = ((System.Drawing.Image)(resources.GetObject("botonRedondeadosCarrito.Image")));
            this.botonRedondeadosCarrito.Location = new System.Drawing.Point(126, 176);
            this.botonRedondeadosCarrito.Name = "botonRedondeadosCarrito";
            this.botonRedondeadosCarrito.RadioBorde = 37;
            this.botonRedondeadosCarrito.Size = new System.Drawing.Size(37, 37);
            this.botonRedondeadosCarrito.TabIndex = 1;
            this.botonRedondeadosCarrito.TamañoBorde = 0;
            this.botonRedondeadosCarrito.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosCarrito.UseVisualStyleBackColor = false;
            this.botonRedondeadosCarrito.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosCarrito_MouseClick);
            // 
            // pictureBoxNeumaticos
            // 
            this.pictureBoxNeumaticos.Location = new System.Drawing.Point(17, 42);
            this.pictureBoxNeumaticos.Name = "pictureBoxNeumaticos";
            this.pictureBoxNeumaticos.Size = new System.Drawing.Size(159, 160);
            this.pictureBoxNeumaticos.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxNeumaticos.TabIndex = 0;
            this.pictureBoxNeumaticos.TabStop = false;
            // 
            // PPNeumaticos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panelSombra);
            this.Name = "PPNeumaticos";
            this.Size = new System.Drawing.Size(224, 448);
            this.panelSombra.ResumeLayout(false);
            this.panelContenedorDatosNeumaticos.ResumeLayout(false);
            this.panelContenedorDatosNeumaticos.PerformLayout();
            this.panelSpinner.ResumeLayout(false);
            this.panelSpinner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxNeumaticos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSombra;
        private System.Windows.Forms.Panel panelContenedorDatosNeumaticos;
        private BotonRedondeados botonRedondeadosCarrito;
        private System.Windows.Forms.PictureBox pictureBoxNeumaticos;
        private BotonRedondeados botonRedondeadosAgregar;
        private BotonRedondeados botonRedondeadosQuitar;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblPrecioUSD2;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Panel panelSpinner;
        private System.Windows.Forms.Label lblRodado2;
        private System.Windows.Forms.Label lblPerfil2;
        private System.Windows.Forms.Label lblPerfil;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDisponibilidad;
        private System.Windows.Forms.Label lblRodado;
        private System.Windows.Forms.Label lblAncho2;
        private System.Windows.Forms.Label lblAncho;
        private System.Windows.Forms.Label lblPrecioUSD;
        private FontAwesome.Sharp.IconButton iconButtonEliminar;
        public FontAwesome.Sharp.IconButton iconButtonEditar;
        private System.Windows.Forms.Label lblModelo;
    }
}
