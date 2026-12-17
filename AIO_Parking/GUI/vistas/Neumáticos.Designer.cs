namespace AIO_Parking.GUI.vistas
{
    partial class Neumáticos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Neumáticos));
            this.lblNeumaticos = new System.Windows.Forms.Label();
            this.lblFechaActual = new System.Windows.Forms.Label();
            this.timerFechaActual = new System.Windows.Forms.Timer(this.components);
            this.flowLayoutPanelContenedorPP = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCantidadNeumaticos = new System.Windows.Forms.Label();
            this.timerNeumaticos = new System.Windows.Forms.Timer(this.components);
            this.ppFiltroNeumatico = new AIO_Parking.GUI.ControlUsuarios.Filtros.PPFiltroNeumatico();
            this.botonRedondeadosSiguiente = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosPrevio = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosFiltro = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosAñadir = new AIO_Parking.GUI.BotonRedondeados();
            this.SuspendLayout();
            // 
            // lblNeumaticos
            // 
            this.lblNeumaticos.AutoSize = true;
            this.lblNeumaticos.BackColor = System.Drawing.Color.Transparent;
            this.lblNeumaticos.Font = new System.Drawing.Font("Quicksand SemiBold", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNeumaticos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.lblNeumaticos.Location = new System.Drawing.Point(25, 3);
            this.lblNeumaticos.Name = "lblNeumaticos";
            this.lblNeumaticos.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblNeumaticos.Size = new System.Drawing.Size(127, 30);
            this.lblNeumaticos.TabIndex = 10;
            this.lblNeumaticos.Text = "Neumáticos";
            this.lblNeumaticos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFechaActual
            // 
            this.lblFechaActual.AutoSize = true;
            this.lblFechaActual.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaActual.ForeColor = System.Drawing.Color.Black;
            this.lblFechaActual.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblFechaActual.Location = new System.Drawing.Point(26, 35);
            this.lblFechaActual.Name = "lblFechaActual";
            this.lblFechaActual.Size = new System.Drawing.Size(0, 19);
            this.lblFechaActual.TabIndex = 9;
            // 
            // timerFechaActual
            // 
            this.timerFechaActual.Enabled = true;
            this.timerFechaActual.Interval = 1;
            this.timerFechaActual.Tick += new System.EventHandler(this.timerFechaActual_Tick);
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
            // lblCantidadNeumaticos
            // 
            this.lblCantidadNeumaticos.AutoSize = true;
            this.lblCantidadNeumaticos.BackColor = System.Drawing.Color.White;
            this.lblCantidadNeumaticos.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidadNeumaticos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(94)))), ((int)(((byte)(113)))));
            this.lblCantidadNeumaticos.Location = new System.Drawing.Point(28, 92);
            this.lblCantidadNeumaticos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCantidadNeumaticos.Name = "lblCantidadNeumaticos";
            this.lblCantidadNeumaticos.Size = new System.Drawing.Size(0, 18);
            this.lblCantidadNeumaticos.TabIndex = 35;
            this.lblCantidadNeumaticos.Click += new System.EventHandler(this.cantidadNeumaticos_Click);
            // 
            // timerNeumaticos
            // 
            this.timerNeumaticos.Enabled = true;
            this.timerNeumaticos.Interval = 1;
            this.timerNeumaticos.Tick += new System.EventHandler(this.timerNeumaticos_Tick);
            // 
            // ppFiltroNeumatico
            // 
            this.ppFiltroNeumatico.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.ppFiltroNeumatico.IsCheckedBridgestone = false;
            this.ppFiltroNeumatico.IsCheckedDisponible = false;
            this.ppFiltroNeumatico.IsCheckedMichelin = false;
            this.ppFiltroNeumatico.IsCheckedNoDisponible = false;
            this.ppFiltroNeumatico.IsCheckedPirelli = false;
            this.ppFiltroNeumatico.Location = new System.Drawing.Point(840, 123);
            this.ppFiltroNeumatico.Name = "ppFiltroNeumatico";
            this.ppFiltroNeumatico.PrecioMaximo = "Máx.";
            this.ppFiltroNeumatico.PrecioMinimo = "Mín.";
            this.ppFiltroNeumatico.Size = new System.Drawing.Size(183, 473);
            this.ppFiltroNeumatico.TabIndex = 131;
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
            this.botonRedondeadosSiguiente.TabIndex = 134;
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
            this.botonRedondeadosPrevio.TabIndex = 133;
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
            this.botonRedondeadosFiltro.Location = new System.Drawing.Point(929, 84);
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
            this.botonRedondeadosAñadir.Location = new System.Drawing.Point(842, 35);
            this.botonRedondeadosAñadir.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosAñadir.Name = "botonRedondeadosAñadir";
            this.botonRedondeadosAñadir.RadioBorde = 32;
            this.botonRedondeadosAñadir.Size = new System.Drawing.Size(182, 32);
            this.botonRedondeadosAñadir.TabIndex = 12;
            this.botonRedondeadosAñadir.TamañoBorde = 0;
            this.botonRedondeadosAñadir.Text = "+Añadir Neumáticos";
            this.botonRedondeadosAñadir.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosAñadir.UseVisualStyleBackColor = false;
            this.botonRedondeadosAñadir.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAñadir_MouseClick);
            // 
            // Neumáticos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1071, 609);
            this.Controls.Add(this.ppFiltroNeumatico);
            this.Controls.Add(this.botonRedondeadosSiguiente);
            this.Controls.Add(this.botonRedondeadosPrevio);
            this.Controls.Add(this.botonRedondeadosFiltro);
            this.Controls.Add(this.lblCantidadNeumaticos);
            this.Controls.Add(this.flowLayoutPanelContenedorPP);
            this.Controls.Add(this.botonRedondeadosAñadir);
            this.Controls.Add(this.lblNeumaticos);
            this.Controls.Add(this.lblFechaActual);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Neumáticos";
            this.Text = "pp";
            this.Load += new System.EventHandler(this.Neumáticos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNeumaticos;
        private System.Windows.Forms.Label lblFechaActual;
        private BotonRedondeados botonRedondeadosAñadir;
        private System.Windows.Forms.Timer timerFechaActual;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelContenedorPP;
        private System.Windows.Forms.Label lblCantidadNeumaticos;
        private BotonRedondeados botonRedondeadosFiltro;
        private ControlUsuarios.Filtros.PPFiltroNeumatico ppFiltroNeumatico;
        private BotonRedondeados botonRedondeadosSiguiente;
        private BotonRedondeados botonRedondeadosPrevio;
        private System.Windows.Forms.Timer timerNeumaticos;
    }
}