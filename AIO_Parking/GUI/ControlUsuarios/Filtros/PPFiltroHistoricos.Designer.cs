namespace AIO_Parking.GUI.ControlUsuarios.Filtros
{
    partial class PPFiltroHistoricos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PPFiltroHistoricos));
            this.lblTipo = new System.Windows.Forms.Label();
            this.panelBaja = new System.Windows.Forms.Panel();
            this.labelBaja = new System.Windows.Forms.Label();
            this.checkBoxBaja = new System.Windows.Forms.CheckBox();
            this.panelAlta = new System.Windows.Forms.Panel();
            this.labelAlta = new System.Windows.Forms.Label();
            this.checkBoxAlta = new System.Windows.Forms.CheckBox();
            this.panelModificacion = new System.Windows.Forms.Panel();
            this.labelModificacion = new System.Windows.Forms.Label();
            this.checkBoxModificacion = new System.Windows.Forms.CheckBox();
            this.panelProgressBar = new AIO_Parking.GUI.PanelGradiente();
            this.botonRedondeadosAplicarFiltro = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosCancelarFiltro = new AIO_Parking.GUI.BotonRedondeados();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.panelBaja.SuspendLayout();
            this.panelAlta.SuspendLayout();
            this.panelModificacion.SuspendLayout();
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
            this.lblTipo.Size = new System.Drawing.Size(137, 19);
            this.lblTipo.TabIndex = 0;
            this.lblTipo.Text = "TIPO DE OPERACIÓN";
            // 
            // panelBaja
            // 
            this.panelBaja.BackColor = System.Drawing.SystemColors.Control;
            this.panelBaja.Controls.Add(this.labelBaja);
            this.panelBaja.Controls.Add(this.checkBoxBaja);
            this.panelBaja.Location = new System.Drawing.Point(8, 85);
            this.panelBaja.Name = "panelBaja";
            this.panelBaja.Size = new System.Drawing.Size(77, 32);
            this.panelBaja.TabIndex = 8;
            // 
            // labelBaja
            // 
            this.labelBaja.AutoSize = true;
            this.labelBaja.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBaja.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.labelBaja.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelBaja.Location = new System.Drawing.Point(29, 6);
            this.labelBaja.Name = "labelBaja";
            this.labelBaja.Size = new System.Drawing.Size(38, 19);
            this.labelBaja.TabIndex = 12;
            this.labelBaja.Text = "Baja";
            this.labelBaja.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkBoxBaja
            // 
            this.checkBoxBaja.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBoxBaja.AutoSize = true;
            this.checkBoxBaja.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBoxBaja.FlatAppearance.BorderSize = 0;
            this.checkBoxBaja.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.checkBoxBaja.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.checkBoxBaja.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.checkBoxBaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxBaja.Image = ((System.Drawing.Image)(resources.GetObject("checkBoxBaja.Image")));
            this.checkBoxBaja.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.checkBoxBaja.Location = new System.Drawing.Point(5, 3);
            this.checkBoxBaja.Name = "checkBoxBaja";
            this.checkBoxBaja.Padding = new System.Windows.Forms.Padding(0, 0, 1, 1);
            this.checkBoxBaja.Size = new System.Drawing.Size(25, 25);
            this.checkBoxBaja.TabIndex = 2;
            this.checkBoxBaja.UseVisualStyleBackColor = true;
            this.checkBoxBaja.CheckedChanged += new System.EventHandler(this.checkBoxBaja_CheckedChanged);
            // 
            // panelAlta
            // 
            this.panelAlta.BackColor = System.Drawing.SystemColors.Control;
            this.panelAlta.Controls.Add(this.labelAlta);
            this.panelAlta.Controls.Add(this.checkBoxAlta);
            this.panelAlta.Location = new System.Drawing.Point(8, 46);
            this.panelAlta.Name = "panelAlta";
            this.panelAlta.Size = new System.Drawing.Size(77, 32);
            this.panelAlta.TabIndex = 13;
            // 
            // labelAlta
            // 
            this.labelAlta.AutoSize = true;
            this.labelAlta.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAlta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.labelAlta.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelAlta.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelAlta.Location = new System.Drawing.Point(29, 6);
            this.labelAlta.Name = "labelAlta";
            this.labelAlta.Size = new System.Drawing.Size(34, 19);
            this.labelAlta.TabIndex = 12;
            this.labelAlta.Text = "Alta";
            this.labelAlta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkBoxAlta
            // 
            this.checkBoxAlta.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBoxAlta.AutoSize = true;
            this.checkBoxAlta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBoxAlta.FlatAppearance.BorderSize = 0;
            this.checkBoxAlta.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.checkBoxAlta.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.checkBoxAlta.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.checkBoxAlta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxAlta.Image = ((System.Drawing.Image)(resources.GetObject("checkBoxAlta.Image")));
            this.checkBoxAlta.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.checkBoxAlta.Location = new System.Drawing.Point(5, 4);
            this.checkBoxAlta.Name = "checkBoxAlta";
            this.checkBoxAlta.Padding = new System.Windows.Forms.Padding(0, 0, 1, 1);
            this.checkBoxAlta.Size = new System.Drawing.Size(25, 25);
            this.checkBoxAlta.TabIndex = 2;
            this.checkBoxAlta.UseVisualStyleBackColor = true;
            this.checkBoxAlta.CheckedChanged += new System.EventHandler(this.checkBoxAlta_CheckedChanged);
            // 
            // panelModificacion
            // 
            this.panelModificacion.BackColor = System.Drawing.SystemColors.Control;
            this.panelModificacion.Controls.Add(this.labelModificacion);
            this.panelModificacion.Controls.Add(this.checkBoxModificacion);
            this.panelModificacion.Location = new System.Drawing.Point(8, 124);
            this.panelModificacion.Name = "panelModificacion";
            this.panelModificacion.Size = new System.Drawing.Size(130, 32);
            this.panelModificacion.TabIndex = 13;
            // 
            // labelModificacion
            // 
            this.labelModificacion.AutoSize = true;
            this.labelModificacion.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelModificacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.labelModificacion.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelModificacion.Location = new System.Drawing.Point(29, 6);
            this.labelModificacion.Name = "labelModificacion";
            this.labelModificacion.Size = new System.Drawing.Size(89, 19);
            this.labelModificacion.TabIndex = 12;
            this.labelModificacion.Text = "Modificación";
            this.labelModificacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkBoxModificacion
            // 
            this.checkBoxModificacion.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBoxModificacion.AutoSize = true;
            this.checkBoxModificacion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBoxModificacion.FlatAppearance.BorderSize = 0;
            this.checkBoxModificacion.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.checkBoxModificacion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.checkBoxModificacion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.checkBoxModificacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxModificacion.Image = ((System.Drawing.Image)(resources.GetObject("checkBoxModificacion.Image")));
            this.checkBoxModificacion.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.checkBoxModificacion.Location = new System.Drawing.Point(5, 3);
            this.checkBoxModificacion.Name = "checkBoxModificacion";
            this.checkBoxModificacion.Padding = new System.Windows.Forms.Padding(0, 0, 1, 1);
            this.checkBoxModificacion.Size = new System.Drawing.Size(25, 25);
            this.checkBoxModificacion.TabIndex = 2;
            this.checkBoxModificacion.UseVisualStyleBackColor = true;
            this.checkBoxModificacion.CheckedChanged += new System.EventHandler(this.checkBoxModificacion_CheckedChanged);
            // 
            // panelProgressBar
            // 
            this.panelProgressBar.Angulo = 80F;
            this.panelProgressBar.ColorAbajo = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelProgressBar.ColorArriba = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(163)))), ((int)(((byte)(217)))));
            this.panelProgressBar.Location = new System.Drawing.Point(-1, 271);
            this.panelProgressBar.Name = "panelProgressBar";
            this.panelProgressBar.Size = new System.Drawing.Size(201, 5);
            this.panelProgressBar.TabIndex = 14;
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
            this.botonRedondeadosAplicarFiltro.Location = new System.Drawing.Point(40, 179);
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
            this.botonRedondeadosCancelarFiltro.Location = new System.Drawing.Point(40, 216);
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
            // panelContenedor
            // 
            this.panelContenedor.BackColor = System.Drawing.Color.White;
            this.panelContenedor.Controls.Add(this.botonRedondeadosCancelarFiltro);
            this.panelContenedor.Controls.Add(this.botonRedondeadosAplicarFiltro);
            this.panelContenedor.Controls.Add(this.panelProgressBar);
            this.panelContenedor.Controls.Add(this.panelModificacion);
            this.panelContenedor.Controls.Add(this.panelAlta);
            this.panelContenedor.Controls.Add(this.panelBaja);
            this.panelContenedor.Controls.Add(this.lblTipo);
            this.panelContenedor.Location = new System.Drawing.Point(1, 1);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(200, 277);
            this.panelContenedor.TabIndex = 1;
            // 
            // PPFiltroHistoricos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.Controls.Add(this.panelContenedor);
            this.Name = "PPFiltroHistoricos";
            this.Size = new System.Drawing.Size(202, 278);
            this.panelBaja.ResumeLayout(false);
            this.panelBaja.PerformLayout();
            this.panelAlta.ResumeLayout(false);
            this.panelAlta.PerformLayout();
            this.panelModificacion.ResumeLayout(false);
            this.panelModificacion.PerformLayout();
            this.panelContenedor.ResumeLayout(false);
            this.panelContenedor.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Panel panelBaja;
        private System.Windows.Forms.Label labelBaja;
        private System.Windows.Forms.CheckBox checkBoxBaja;
        private System.Windows.Forms.Panel panelAlta;
        private System.Windows.Forms.Label labelAlta;
        private System.Windows.Forms.CheckBox checkBoxAlta;
        private System.Windows.Forms.Panel panelModificacion;
        private System.Windows.Forms.Label labelModificacion;
        private System.Windows.Forms.CheckBox checkBoxModificacion;
        private PanelGradiente panelProgressBar;
        public BotonRedondeados botonRedondeadosAplicarFiltro;
        public BotonRedondeados botonRedondeadosCancelarFiltro;
        private System.Windows.Forms.Panel panelContenedor;
    }
}
