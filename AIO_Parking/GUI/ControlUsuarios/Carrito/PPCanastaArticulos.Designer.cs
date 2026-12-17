namespace AIO_Parking.GUI.ControlUsuarios.Carrito
{
    partial class PPCanastaArticulos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PPCanastaArticulos));
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.panelBordeCantidad = new System.Windows.Forms.Panel();
            this.panelCantidad = new System.Windows.Forms.Panel();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblSignoPrecio = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblModelo = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.botonRedondeadosQuitar = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosAgregar = new AIO_Parking.GUI.BotonRedondeados();
            this.iconButtonEliminar = new FontAwesome.Sharp.IconButton();
            this.panelContenedor.SuspendLayout();
            this.panelBordeCantidad.SuspendLayout();
            this.panelCantidad.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContenedor
            // 
            this.panelContenedor.BackColor = System.Drawing.Color.White;
            this.panelContenedor.Controls.Add(this.panelBordeCantidad);
            this.panelContenedor.Controls.Add(this.lblSignoPrecio);
            this.panelContenedor.Controls.Add(this.lblPrecio);
            this.panelContenedor.Controls.Add(this.iconButtonEliminar);
            this.panelContenedor.Controls.Add(this.lblModelo);
            this.panelContenedor.Controls.Add(this.lblMarca);
            this.panelContenedor.Location = new System.Drawing.Point(1, 1);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(191, 118);
            this.panelContenedor.TabIndex = 1;
            // 
            // panelBordeCantidad
            // 
            this.panelBordeCantidad.BackColor = System.Drawing.Color.Gainsboro;
            this.panelBordeCantidad.Controls.Add(this.panelCantidad);
            this.panelBordeCantidad.Location = new System.Drawing.Point(66, 73);
            this.panelBordeCantidad.Name = "panelBordeCantidad";
            this.panelBordeCantidad.Size = new System.Drawing.Size(111, 36);
            this.panelBordeCantidad.TabIndex = 131;
            // 
            // panelCantidad
            // 
            this.panelCantidad.BackColor = System.Drawing.Color.White;
            this.panelCantidad.Controls.Add(this.lblCantidad);
            this.panelCantidad.Controls.Add(this.botonRedondeadosQuitar);
            this.panelCantidad.Controls.Add(this.botonRedondeadosAgregar);
            this.panelCantidad.Location = new System.Drawing.Point(1, 1);
            this.panelCantidad.Name = "panelCantidad";
            this.panelCantidad.Size = new System.Drawing.Size(109, 34);
            this.panelCantidad.TabIndex = 0;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.BackColor = System.Drawing.Color.Transparent;
            this.lblCantidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCantidad.Font = new System.Drawing.Font("Quicksand SemiBold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblCantidad.Location = new System.Drawing.Point(37, 5);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblCantidad.Size = new System.Drawing.Size(19, 23);
            this.lblCantidad.TabIndex = 135;
            this.lblCantidad.Text = "0";
            this.lblCantidad.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSignoPrecio
            // 
            this.lblSignoPrecio.AutoSize = true;
            this.lblSignoPrecio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblSignoPrecio.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSignoPrecio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblSignoPrecio.Location = new System.Drawing.Point(13, 58);
            this.lblSignoPrecio.Name = "lblSignoPrecio";
            this.lblSignoPrecio.Size = new System.Drawing.Size(17, 19);
            this.lblSignoPrecio.TabIndex = 130;
            this.lblSignoPrecio.Text = "$";
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPrecio.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblPrecio.Location = new System.Drawing.Point(25, 58);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(33, 19);
            this.lblPrecio.TabIndex = 129;
            this.lblPrecio.Text = "500";
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblModelo.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModelo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblModelo.Location = new System.Drawing.Point(13, 35);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(131, 18);
            this.lblModelo.TabIndex = 127;
            this.lblModelo.Text = "P Zero Corsa System";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblMarca.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblMarca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblMarca.Location = new System.Drawing.Point(13, 12);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(83, 18);
            this.lblMarca.TabIndex = 126;
            this.lblMarca.Text = "Bridgestone";
            // 
            // botonRedondeadosQuitar
            // 
            this.botonRedondeadosQuitar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.botonRedondeadosQuitar.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.botonRedondeadosQuitar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosQuitar.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosQuitar.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosQuitar.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosQuitar.Icono = null;
            this.botonRedondeadosQuitar.Image = ((System.Drawing.Image)(resources.GetObject("botonRedondeadosQuitar.Image")));
            this.botonRedondeadosQuitar.Location = new System.Drawing.Point(8, 4);
            this.botonRedondeadosQuitar.Name = "botonRedondeadosQuitar";
            this.botonRedondeadosQuitar.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.botonRedondeadosQuitar.RadioBorde = 25;
            this.botonRedondeadosQuitar.Size = new System.Drawing.Size(25, 25);
            this.botonRedondeadosQuitar.TabIndex = 134;
            this.botonRedondeadosQuitar.TamañoBorde = 0;
            this.botonRedondeadosQuitar.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosQuitar.UseVisualStyleBackColor = false;
            this.botonRedondeadosQuitar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosQuitar_MouseClick_1);
            // 
            // botonRedondeadosAgregar
            // 
            this.botonRedondeadosAgregar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.botonRedondeadosAgregar.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.botonRedondeadosAgregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosAgregar.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosAgregar.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosAgregar.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosAgregar.Icono = null;
            this.botonRedondeadosAgregar.Image = ((System.Drawing.Image)(resources.GetObject("botonRedondeadosAgregar.Image")));
            this.botonRedondeadosAgregar.Location = new System.Drawing.Point(75, 4);
            this.botonRedondeadosAgregar.Name = "botonRedondeadosAgregar";
            this.botonRedondeadosAgregar.RadioBorde = 25;
            this.botonRedondeadosAgregar.Size = new System.Drawing.Size(25, 25);
            this.botonRedondeadosAgregar.TabIndex = 133;
            this.botonRedondeadosAgregar.TamañoBorde = 0;
            this.botonRedondeadosAgregar.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosAgregar.UseVisualStyleBackColor = false;
            this.botonRedondeadosAgregar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAgregar_MouseClick_1);
            // 
            // iconButtonEliminar
            // 
            this.iconButtonEliminar.BackColor = System.Drawing.Color.White;
            this.iconButtonEliminar.FlatAppearance.BorderSize = 0;
            this.iconButtonEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonEliminar.ForeColor = System.Drawing.Color.White;
            this.iconButtonEliminar.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            this.iconButtonEliminar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.iconButtonEliminar.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonEliminar.IconSize = 20;
            this.iconButtonEliminar.Location = new System.Drawing.Point(153, 9);
            this.iconButtonEliminar.Name = "iconButtonEliminar";
            this.iconButtonEliminar.Padding = new System.Windows.Forms.Padding(2, 0, 1, 0);
            this.iconButtonEliminar.Size = new System.Drawing.Size(25, 25);
            this.iconButtonEliminar.TabIndex = 128;
            this.iconButtonEliminar.UseVisualStyleBackColor = false;
            // 
            // PPCanastaArticulos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.Controls.Add(this.panelContenedor);
            this.Name = "PPCanastaArticulos";
            this.Size = new System.Drawing.Size(193, 120);
            this.panelContenedor.ResumeLayout(false);
            this.panelContenedor.PerformLayout();
            this.panelBordeCantidad.ResumeLayout(false);
            this.panelCantidad.ResumeLayout(false);
            this.panelCantidad.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Panel panelBordeCantidad;
        private System.Windows.Forms.Panel panelCantidad;
        private System.Windows.Forms.Label lblCantidad;
        private BotonRedondeados botonRedondeadosQuitar;
        private BotonRedondeados botonRedondeadosAgregar;
        private System.Windows.Forms.Label lblSignoPrecio;
        private System.Windows.Forms.Label lblPrecio;
        public FontAwesome.Sharp.IconButton iconButtonEliminar;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.Label lblMarca;
    }
}
