namespace AIO_Parking.GUI.vistas
{
    partial class Facturación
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Facturación));
            this.lblFacturaciónServicios = new System.Windows.Forms.Label();
            this.lblFechaActual = new System.Windows.Forms.Label();
            this.timerFechaActual = new System.Windows.Forms.Timer(this.components);
            this.flowLayoutPanelContenedorPP = new System.Windows.Forms.FlowLayoutPanel();
            this.timerCantidades = new System.Windows.Forms.Timer(this.components);
            this.cantidadUsuarios = new System.Windows.Forms.Label();
            this.botonRedondeadosSiguiente = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosPrevio = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosGenerar = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosFiltro = new AIO_Parking.GUI.BotonRedondeados();
            this.SuspendLayout();
            // 
            // lblFacturaciónServicios
            // 
            this.lblFacturaciónServicios.AutoSize = true;
            this.lblFacturaciónServicios.BackColor = System.Drawing.Color.Transparent;
            this.lblFacturaciónServicios.Font = new System.Drawing.Font("Quicksand SemiBold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacturaciónServicios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.lblFacturaciónServicios.Location = new System.Drawing.Point(25, 3);
            this.lblFacturaciónServicios.Name = "lblFacturaciónServicios";
            this.lblFacturaciónServicios.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblFacturaciónServicios.Size = new System.Drawing.Size(133, 31);
            this.lblFacturaciónServicios.TabIndex = 30;
            this.lblFacturaciónServicios.Text = "Facturación";
            this.lblFacturaciónServicios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFechaActual
            // 
            this.lblFechaActual.AutoSize = true;
            this.lblFechaActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblFechaActual.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaActual.ForeColor = System.Drawing.Color.Black;
            this.lblFechaActual.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblFechaActual.Location = new System.Drawing.Point(26, 34);
            this.lblFechaActual.Name = "lblFechaActual";
            this.lblFechaActual.Size = new System.Drawing.Size(0, 19);
            this.lblFechaActual.TabIndex = 29;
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
            this.flowLayoutPanelContenedorPP.TabIndex = 131;
            this.flowLayoutPanelContenedorPP.ControlRemoved += new System.Windows.Forms.ControlEventHandler(this.flowLayoutPanelContenedorPP_ControlRemoved);
            // 
            // timerCantidades
            // 
            this.timerCantidades.Enabled = true;
            this.timerCantidades.Interval = 1;
            this.timerCantidades.Tick += new System.EventHandler(this.timerCantidades_Tick);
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
            this.cantidadUsuarios.TabIndex = 135;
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
            // botonRedondeadosGenerar
            // 
            this.botonRedondeadosGenerar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosGenerar.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosGenerar.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosGenerar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botonRedondeadosGenerar.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosGenerar.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold);
            this.botonRedondeadosGenerar.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosGenerar.Icono = null;
            this.botonRedondeadosGenerar.Location = new System.Drawing.Point(882, 27);
            this.botonRedondeadosGenerar.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosGenerar.Name = "botonRedondeadosGenerar";
            this.botonRedondeadosGenerar.RadioBorde = 32;
            this.botonRedondeadosGenerar.Size = new System.Drawing.Size(141, 32);
            this.botonRedondeadosGenerar.TabIndex = 130;
            this.botonRedondeadosGenerar.TamañoBorde = 0;
            this.botonRedondeadosGenerar.Text = "Generar PDF";
            this.botonRedondeadosGenerar.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosGenerar.UseVisualStyleBackColor = false;
            this.botonRedondeadosGenerar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosGenerar_MouseClick);
            // 
            // botonRedondeadosFiltro
            // 
            this.botonRedondeadosFiltro.BackColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosFiltro.BackgroundColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosFiltro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosFiltro.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botonRedondeadosFiltro.Enabled = false;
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
            this.botonRedondeadosFiltro.Visible = false;
            // 
            // Facturación
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1068, 609);
            this.Controls.Add(this.cantidadUsuarios);
            this.Controls.Add(this.botonRedondeadosSiguiente);
            this.Controls.Add(this.botonRedondeadosPrevio);
            this.Controls.Add(this.flowLayoutPanelContenedorPP);
            this.Controls.Add(this.botonRedondeadosGenerar);
            this.Controls.Add(this.botonRedondeadosFiltro);
            this.Controls.Add(this.lblFacturaciónServicios);
            this.Controls.Add(this.lblFechaActual);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Facturación";
            this.Text = "Facturación";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFacturaciónServicios;
        private System.Windows.Forms.Label lblFechaActual;
        private System.Windows.Forms.Timer timerFechaActual;
        private BotonRedondeados botonRedondeadosFiltro;
        private BotonRedondeados botonRedondeadosGenerar;
        private BotonRedondeados botonRedondeadosSiguiente;
        private BotonRedondeados botonRedondeadosPrevio;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelContenedorPP;
        private System.Windows.Forms.Timer timerCantidades;
        private System.Windows.Forms.Label cantidadUsuarios;
    }
}