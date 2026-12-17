namespace AIO_Parking.GUI.ControlUsuarios.Filtros
{
    partial class PPFiltroUsuario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PPFiltroUsuario));
            this.lblTipo = new System.Windows.Forms.Label();
            this.panelGerente = new System.Windows.Forms.Panel();
            this.labelGerente = new System.Windows.Forms.Label();
            this.checkBoxGerente = new System.Windows.Forms.CheckBox();
            this.panelCajero = new System.Windows.Forms.Panel();
            this.labelCajero = new System.Windows.Forms.Label();
            this.checkBoxCajero = new System.Windows.Forms.CheckBox();
            this.panelJefeServicio = new System.Windows.Forms.Panel();
            this.labelJefeServicio = new System.Windows.Forms.Label();
            this.checkBoxJefeServicio = new System.Windows.Forms.CheckBox();
            this.panelEjecutivoServicio = new System.Windows.Forms.Panel();
            this.labelEjecutivoServicio = new System.Windows.Forms.Label();
            this.checkBoxEjecutivoServicio = new System.Windows.Forms.CheckBox();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.botonRedondeadosCancelarFiltro = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosAplicarFiltro = new AIO_Parking.GUI.BotonRedondeados();
            this.panelProgressBar = new AIO_Parking.GUI.PanelGradiente();
            this.panelGerente.SuspendLayout();
            this.panelCajero.SuspendLayout();
            this.panelJefeServicio.SuspendLayout();
            this.panelEjecutivoServicio.SuspendLayout();
            this.panelContenedor.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipo.ForeColor = System.Drawing.Color.Gray;
            this.lblTipo.Location = new System.Drawing.Point(9, 13);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(120, 19);
            this.lblTipo.TabIndex = 0;
            this.lblTipo.Text = "TIPO DE USUARIO";
            // 
            // panelGerente
            // 
            this.panelGerente.BackColor = System.Drawing.SystemColors.Control;
            this.panelGerente.Controls.Add(this.labelGerente);
            this.panelGerente.Controls.Add(this.checkBoxGerente);
            this.panelGerente.Location = new System.Drawing.Point(8, 85);
            this.panelGerente.Name = "panelGerente";
            this.panelGerente.Size = new System.Drawing.Size(108, 32);
            this.panelGerente.TabIndex = 8;
            // 
            // labelGerente
            // 
            this.labelGerente.AutoSize = true;
            this.labelGerente.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelGerente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.labelGerente.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelGerente.Location = new System.Drawing.Point(29, 6);
            this.labelGerente.Name = "labelGerente";
            this.labelGerente.Size = new System.Drawing.Size(61, 19);
            this.labelGerente.TabIndex = 12;
            this.labelGerente.Text = "Gerente";
            this.labelGerente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkBoxGerente
            // 
            this.checkBoxGerente.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBoxGerente.AutoSize = true;
            this.checkBoxGerente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBoxGerente.FlatAppearance.BorderSize = 0;
            this.checkBoxGerente.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.checkBoxGerente.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.checkBoxGerente.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.checkBoxGerente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxGerente.Image = ((System.Drawing.Image)(resources.GetObject("checkBoxGerente.Image")));
            this.checkBoxGerente.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.checkBoxGerente.Location = new System.Drawing.Point(5, 3);
            this.checkBoxGerente.Name = "checkBoxGerente";
            this.checkBoxGerente.Padding = new System.Windows.Forms.Padding(0, 0, 1, 1);
            this.checkBoxGerente.Size = new System.Drawing.Size(25, 25);
            this.checkBoxGerente.TabIndex = 2;
            this.checkBoxGerente.UseVisualStyleBackColor = true;
            this.checkBoxGerente.CheckedChanged += new System.EventHandler(this.checkBoxGerente_CheckedChanged);
            // 
            // panelCajero
            // 
            this.panelCajero.BackColor = System.Drawing.SystemColors.Control;
            this.panelCajero.Controls.Add(this.labelCajero);
            this.panelCajero.Controls.Add(this.checkBoxCajero);
            this.panelCajero.Location = new System.Drawing.Point(8, 46);
            this.panelCajero.Name = "panelCajero";
            this.panelCajero.Size = new System.Drawing.Size(90, 32);
            this.panelCajero.TabIndex = 13;
            // 
            // labelCajero
            // 
            this.labelCajero.AutoSize = true;
            this.labelCajero.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCajero.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.labelCajero.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelCajero.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelCajero.Location = new System.Drawing.Point(29, 6);
            this.labelCajero.Name = "labelCajero";
            this.labelCajero.Size = new System.Drawing.Size(51, 19);
            this.labelCajero.TabIndex = 12;
            this.labelCajero.Text = "Cajero";
            this.labelCajero.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkBoxCajero
            // 
            this.checkBoxCajero.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBoxCajero.AutoSize = true;
            this.checkBoxCajero.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBoxCajero.FlatAppearance.BorderSize = 0;
            this.checkBoxCajero.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.checkBoxCajero.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.checkBoxCajero.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.checkBoxCajero.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxCajero.Image = ((System.Drawing.Image)(resources.GetObject("checkBoxCajero.Image")));
            this.checkBoxCajero.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.checkBoxCajero.Location = new System.Drawing.Point(5, 4);
            this.checkBoxCajero.Name = "checkBoxCajero";
            this.checkBoxCajero.Padding = new System.Windows.Forms.Padding(0, 0, 1, 1);
            this.checkBoxCajero.Size = new System.Drawing.Size(25, 25);
            this.checkBoxCajero.TabIndex = 2;
            this.checkBoxCajero.UseVisualStyleBackColor = true;
            this.checkBoxCajero.CheckedChanged += new System.EventHandler(this.checkBoxCajero_CheckedChanged);
            // 
            // panelJefeServicio
            // 
            this.panelJefeServicio.BackColor = System.Drawing.SystemColors.Control;
            this.panelJefeServicio.Controls.Add(this.labelJefeServicio);
            this.panelJefeServicio.Controls.Add(this.checkBoxJefeServicio);
            this.panelJefeServicio.Location = new System.Drawing.Point(8, 124);
            this.panelJefeServicio.Name = "panelJefeServicio";
            this.panelJefeServicio.Size = new System.Drawing.Size(150, 32);
            this.panelJefeServicio.TabIndex = 13;
            // 
            // labelJefeServicio
            // 
            this.labelJefeServicio.AutoSize = true;
            this.labelJefeServicio.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelJefeServicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.labelJefeServicio.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelJefeServicio.Location = new System.Drawing.Point(29, 6);
            this.labelJefeServicio.Name = "labelJefeServicio";
            this.labelJefeServicio.Size = new System.Drawing.Size(113, 19);
            this.labelJefeServicio.TabIndex = 12;
            this.labelJefeServicio.Text = "Jefe de Servicio";
            this.labelJefeServicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkBoxJefeServicio
            // 
            this.checkBoxJefeServicio.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBoxJefeServicio.AutoSize = true;
            this.checkBoxJefeServicio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBoxJefeServicio.FlatAppearance.BorderSize = 0;
            this.checkBoxJefeServicio.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.checkBoxJefeServicio.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.checkBoxJefeServicio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.checkBoxJefeServicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxJefeServicio.Image = ((System.Drawing.Image)(resources.GetObject("checkBoxJefeServicio.Image")));
            this.checkBoxJefeServicio.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.checkBoxJefeServicio.Location = new System.Drawing.Point(5, 3);
            this.checkBoxJefeServicio.Name = "checkBoxJefeServicio";
            this.checkBoxJefeServicio.Padding = new System.Windows.Forms.Padding(0, 0, 1, 1);
            this.checkBoxJefeServicio.Size = new System.Drawing.Size(25, 25);
            this.checkBoxJefeServicio.TabIndex = 2;
            this.checkBoxJefeServicio.UseVisualStyleBackColor = true;
            this.checkBoxJefeServicio.CheckedChanged += new System.EventHandler(this.checkBoxJefeServicio_CheckedChanged);
            // 
            // panelEjecutivoServicio
            // 
            this.panelEjecutivoServicio.BackColor = System.Drawing.SystemColors.Control;
            this.panelEjecutivoServicio.Controls.Add(this.labelEjecutivoServicio);
            this.panelEjecutivoServicio.Controls.Add(this.checkBoxEjecutivoServicio);
            this.panelEjecutivoServicio.Location = new System.Drawing.Point(8, 163);
            this.panelEjecutivoServicio.Name = "panelEjecutivoServicio";
            this.panelEjecutivoServicio.Size = new System.Drawing.Size(180, 32);
            this.panelEjecutivoServicio.TabIndex = 13;
            // 
            // labelEjecutivoServicio
            // 
            this.labelEjecutivoServicio.AutoSize = true;
            this.labelEjecutivoServicio.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEjecutivoServicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.labelEjecutivoServicio.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelEjecutivoServicio.Location = new System.Drawing.Point(29, 6);
            this.labelEjecutivoServicio.Name = "labelEjecutivoServicio";
            this.labelEjecutivoServicio.Size = new System.Drawing.Size(141, 19);
            this.labelEjecutivoServicio.TabIndex = 12;
            this.labelEjecutivoServicio.Text = "Ejecutivo de Servicio";
            this.labelEjecutivoServicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkBoxEjecutivoServicio
            // 
            this.checkBoxEjecutivoServicio.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBoxEjecutivoServicio.AutoSize = true;
            this.checkBoxEjecutivoServicio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBoxEjecutivoServicio.FlatAppearance.BorderSize = 0;
            this.checkBoxEjecutivoServicio.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.checkBoxEjecutivoServicio.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.checkBoxEjecutivoServicio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.checkBoxEjecutivoServicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxEjecutivoServicio.Image = ((System.Drawing.Image)(resources.GetObject("checkBoxEjecutivoServicio.Image")));
            this.checkBoxEjecutivoServicio.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.checkBoxEjecutivoServicio.Location = new System.Drawing.Point(5, 3);
            this.checkBoxEjecutivoServicio.Name = "checkBoxEjecutivoServicio";
            this.checkBoxEjecutivoServicio.Padding = new System.Windows.Forms.Padding(0, 0, 1, 1);
            this.checkBoxEjecutivoServicio.Size = new System.Drawing.Size(25, 25);
            this.checkBoxEjecutivoServicio.TabIndex = 2;
            this.checkBoxEjecutivoServicio.UseVisualStyleBackColor = true;
            this.checkBoxEjecutivoServicio.CheckedChanged += new System.EventHandler(this.checkBoxEjecutivoServicio_CheckedChanged);
            // 
            // panelContenedor
            // 
            this.panelContenedor.BackColor = System.Drawing.Color.White;
            this.panelContenedor.Controls.Add(this.botonRedondeadosCancelarFiltro);
            this.panelContenedor.Controls.Add(this.botonRedondeadosAplicarFiltro);
            this.panelContenedor.Controls.Add(this.panelProgressBar);
            this.panelContenedor.Controls.Add(this.panelEjecutivoServicio);
            this.panelContenedor.Controls.Add(this.panelJefeServicio);
            this.panelContenedor.Controls.Add(this.panelCajero);
            this.panelContenedor.Controls.Add(this.panelGerente);
            this.panelContenedor.Controls.Add(this.lblTipo);
            this.panelContenedor.Location = new System.Drawing.Point(1, 1);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(200, 308);
            this.panelContenedor.TabIndex = 0;
            // 
            // botonRedondeadosCancelarFiltro
            // 
            this.botonRedondeadosCancelarFiltro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosCancelarFiltro.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosCancelarFiltro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosCancelarFiltro.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosCancelarFiltro.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.botonRedondeadosCancelarFiltro.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosCancelarFiltro.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosCancelarFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosCancelarFiltro.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosCancelarFiltro.ForeColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosCancelarFiltro.Icono = null;
            this.botonRedondeadosCancelarFiltro.Location = new System.Drawing.Point(40, 251);
            this.botonRedondeadosCancelarFiltro.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosCancelarFiltro.Name = "botonRedondeadosCancelarFiltro";
            this.botonRedondeadosCancelarFiltro.RadioBorde = 32;
            this.botonRedondeadosCancelarFiltro.Size = new System.Drawing.Size(119, 32);
            this.botonRedondeadosCancelarFiltro.TabIndex = 137;
            this.botonRedondeadosCancelarFiltro.TamañoBorde = 0;
            this.botonRedondeadosCancelarFiltro.Text = "Cancelar";
            this.botonRedondeadosCancelarFiltro.TextColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosCancelarFiltro.UseVisualStyleBackColor = false;
            // 
            // botonRedondeadosAplicarFiltro
            // 
            this.botonRedondeadosAplicarFiltro.BackColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosAplicarFiltro.BackgroundColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosAplicarFiltro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosAplicarFiltro.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosAplicarFiltro.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.botonRedondeadosAplicarFiltro.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.botonRedondeadosAplicarFiltro.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosAplicarFiltro.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosAplicarFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosAplicarFiltro.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosAplicarFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosAplicarFiltro.Icono = null;
            this.botonRedondeadosAplicarFiltro.Location = new System.Drawing.Point(40, 214);
            this.botonRedondeadosAplicarFiltro.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosAplicarFiltro.Name = "botonRedondeadosAplicarFiltro";
            this.botonRedondeadosAplicarFiltro.RadioBorde = 32;
            this.botonRedondeadosAplicarFiltro.Size = new System.Drawing.Size(119, 32);
            this.botonRedondeadosAplicarFiltro.TabIndex = 135;
            this.botonRedondeadosAplicarFiltro.TamañoBorde = 0;
            this.botonRedondeadosAplicarFiltro.Text = "Aplicar";
            this.botonRedondeadosAplicarFiltro.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosAplicarFiltro.UseVisualStyleBackColor = false;
            // 
            // panelProgressBar
            // 
            this.panelProgressBar.Angulo = 80F;
            this.panelProgressBar.ColorAbajo = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelProgressBar.ColorArriba = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(163)))), ((int)(((byte)(217)))));
            this.panelProgressBar.Location = new System.Drawing.Point(-1, 303);
            this.panelProgressBar.Name = "panelProgressBar";
            this.panelProgressBar.Size = new System.Drawing.Size(201, 5);
            this.panelProgressBar.TabIndex = 14;
            // 
            // PPFiltroUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.Controls.Add(this.panelContenedor);
            this.Name = "PPFiltroUsuario";
            this.Size = new System.Drawing.Size(202, 310);
            this.panelGerente.ResumeLayout(false);
            this.panelGerente.PerformLayout();
            this.panelCajero.ResumeLayout(false);
            this.panelCajero.PerformLayout();
            this.panelJefeServicio.ResumeLayout(false);
            this.panelJefeServicio.PerformLayout();
            this.panelEjecutivoServicio.ResumeLayout(false);
            this.panelEjecutivoServicio.PerformLayout();
            this.panelContenedor.ResumeLayout(false);
            this.panelContenedor.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Panel panelGerente;
        private System.Windows.Forms.Label labelGerente;
        private System.Windows.Forms.CheckBox checkBoxGerente;
        private System.Windows.Forms.Panel panelCajero;
        private System.Windows.Forms.Label labelCajero;
        private System.Windows.Forms.CheckBox checkBoxCajero;
        private System.Windows.Forms.Panel panelJefeServicio;
        private System.Windows.Forms.Label labelJefeServicio;
        private System.Windows.Forms.CheckBox checkBoxJefeServicio;
        private System.Windows.Forms.Panel panelEjecutivoServicio;
        private System.Windows.Forms.Label labelEjecutivoServicio;
        private System.Windows.Forms.CheckBox checkBoxEjecutivoServicio;
        private PanelGradiente panelProgressBar;
        private System.Windows.Forms.Panel panelContenedor;
        public BotonRedondeados botonRedondeadosAplicarFiltro;
        public BotonRedondeados botonRedondeadosCancelarFiltro;
    }
}
