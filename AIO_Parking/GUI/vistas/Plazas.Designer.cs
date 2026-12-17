namespace AIO_Parking.GUI.vistas
{
    partial class Plazas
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
            this.lblPlazas = new System.Windows.Forms.Label();
            this.timerFechaActual = new System.Windows.Forms.Timer(this.components);
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panelContenedorTabs = new System.Windows.Forms.Panel();
            this.lblFechaActual = new System.Windows.Forms.Label();
            this.panelP2 = new AIO_Parking.GUI.PanelGradiente();
            this.botonRedondeadosPiso2 = new AIO_Parking.GUI.BotonRedondeados();
            this.panelP1 = new AIO_Parking.GUI.PanelGradiente();
            this.panelGradiente1 = new AIO_Parking.GUI.PanelGradiente();
            this.panelPB = new AIO_Parking.GUI.PanelGradiente();
            this.botonRedondeadosPiso1 = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosPlantaBaja = new AIO_Parking.GUI.BotonRedondeados();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1.SuspendLayout();
            this.panelContenedorTabs.SuspendLayout();
            this.panelP1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPlazas
            // 
            this.lblPlazas.AutoSize = true;
            this.lblPlazas.BackColor = System.Drawing.Color.Transparent;
            this.lblPlazas.Font = new System.Drawing.Font("Quicksand SemiBold", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlazas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.lblPlazas.Location = new System.Drawing.Point(25, 3);
            this.lblPlazas.Name = "lblPlazas";
            this.lblPlazas.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblPlazas.Size = new System.Drawing.Size(74, 30);
            this.lblPlazas.TabIndex = 11;
            this.lblPlazas.Text = "Plazas";
            this.lblPlazas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timerFechaActual
            // 
            this.timerFechaActual.Enabled = true;
            this.timerFechaActual.Interval = 1;
            this.timerFechaActual.Tick += new System.EventHandler(this.timerFechaActual_Tick);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.panelContenedorTabs);
            this.flowLayoutPanel1.Controls.Add(this.panelContenedor);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(13, 82);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1043, 505);
            this.flowLayoutPanel1.TabIndex = 31;
            // 
            // panelContenedorTabs
            // 
            this.panelContenedorTabs.Controls.Add(this.panelP2);
            this.panelContenedorTabs.Controls.Add(this.botonRedondeadosPiso2);
            this.panelContenedorTabs.Controls.Add(this.panelP1);
            this.panelContenedorTabs.Controls.Add(this.panelPB);
            this.panelContenedorTabs.Controls.Add(this.botonRedondeadosPiso1);
            this.panelContenedorTabs.Controls.Add(this.botonRedondeadosPlantaBaja);
            this.panelContenedorTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelContenedorTabs.Location = new System.Drawing.Point(3, 3);
            this.panelContenedorTabs.Name = "panelContenedorTabs";
            this.panelContenedorTabs.Size = new System.Drawing.Size(1040, 49);
            this.panelContenedorTabs.TabIndex = 0;
            // 
            // lblFechaActual
            // 
            this.lblFechaActual.AllowDrop = true;
            this.lblFechaActual.AutoSize = true;
            this.lblFechaActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblFechaActual.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaActual.ForeColor = System.Drawing.Color.Black;
            this.lblFechaActual.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblFechaActual.Location = new System.Drawing.Point(26, 35);
            this.lblFechaActual.Name = "lblFechaActual";
            this.lblFechaActual.Size = new System.Drawing.Size(0, 19);
            this.lblFechaActual.TabIndex = 30;
            // 
            // panelP2
            // 
            this.panelP2.Angulo = 80F;
            this.panelP2.ColorAbajo = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelP2.ColorArriba = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(163)))), ((int)(((byte)(217)))));
            this.panelP2.Location = new System.Drawing.Point(264, 39);
            this.panelP2.Name = "panelP2";
            this.panelP2.Size = new System.Drawing.Size(119, 5);
            this.panelP2.TabIndex = 18;
            this.panelP2.Visible = false;
            // 
            // botonRedondeadosPiso2
            // 
            this.botonRedondeadosPiso2.BackColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosPiso2.BackgroundColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosPiso2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosPiso2.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosPiso2.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.botonRedondeadosPiso2.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.botonRedondeadosPiso2.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosPiso2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.botonRedondeadosPiso2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.botonRedondeadosPiso2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosPiso2.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosPiso2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPiso2.Icono = null;
            this.botonRedondeadosPiso2.Location = new System.Drawing.Point(263, 4);
            this.botonRedondeadosPiso2.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosPiso2.Name = "botonRedondeadosPiso2";
            this.botonRedondeadosPiso2.RadioBorde = 15;
            this.botonRedondeadosPiso2.Size = new System.Drawing.Size(119, 40);
            this.botonRedondeadosPiso2.TabIndex = 138;
            this.botonRedondeadosPiso2.TamañoBorde = 0;
            this.botonRedondeadosPiso2.Text = "Piso 2";
            this.botonRedondeadosPiso2.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPiso2.UseVisualStyleBackColor = false;
            this.botonRedondeadosPiso2.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosPiso2_MouseClick);
            this.botonRedondeadosPiso2.MouseEnter += new System.EventHandler(this.botonRedondeadosPiso2_MouseEnter);
            this.botonRedondeadosPiso2.MouseLeave += new System.EventHandler(this.botonRedondeadosPiso2_MouseLeave);
            // 
            // panelP1
            // 
            this.panelP1.Angulo = 80F;
            this.panelP1.ColorAbajo = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelP1.ColorArriba = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(163)))), ((int)(((byte)(217)))));
            this.panelP1.Controls.Add(this.panelGradiente1);
            this.panelP1.Location = new System.Drawing.Point(139, 39);
            this.panelP1.Name = "panelP1";
            this.panelP1.Size = new System.Drawing.Size(119, 5);
            this.panelP1.TabIndex = 16;
            this.panelP1.Visible = false;
            // 
            // panelGradiente1
            // 
            this.panelGradiente1.Angulo = 80F;
            this.panelGradiente1.ColorAbajo = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelGradiente1.ColorArriba = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(163)))), ((int)(((byte)(217)))));
            this.panelGradiente1.Location = new System.Drawing.Point(0, 0);
            this.panelGradiente1.Name = "panelGradiente1";
            this.panelGradiente1.Size = new System.Drawing.Size(119, 5);
            this.panelGradiente1.TabIndex = 17;
            this.panelGradiente1.Visible = false;
            // 
            // panelPB
            // 
            this.panelPB.Angulo = 80F;
            this.panelPB.ColorAbajo = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelPB.ColorArriba = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(163)))), ((int)(((byte)(217)))));
            this.panelPB.Location = new System.Drawing.Point(15, 39);
            this.panelPB.Name = "panelPB";
            this.panelPB.Size = new System.Drawing.Size(119, 5);
            this.panelPB.TabIndex = 15;
            this.panelPB.Visible = false;
            // 
            // botonRedondeadosPiso1
            // 
            this.botonRedondeadosPiso1.BackColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosPiso1.BackgroundColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosPiso1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosPiso1.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosPiso1.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.botonRedondeadosPiso1.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.botonRedondeadosPiso1.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosPiso1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.botonRedondeadosPiso1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.botonRedondeadosPiso1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosPiso1.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosPiso1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPiso1.Icono = null;
            this.botonRedondeadosPiso1.Location = new System.Drawing.Point(138, 4);
            this.botonRedondeadosPiso1.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosPiso1.Name = "botonRedondeadosPiso1";
            this.botonRedondeadosPiso1.RadioBorde = 15;
            this.botonRedondeadosPiso1.Size = new System.Drawing.Size(119, 40);
            this.botonRedondeadosPiso1.TabIndex = 137;
            this.botonRedondeadosPiso1.TamañoBorde = 0;
            this.botonRedondeadosPiso1.Text = "Piso 1";
            this.botonRedondeadosPiso1.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPiso1.UseVisualStyleBackColor = false;
            this.botonRedondeadosPiso1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosPiso1_MouseClick);
            this.botonRedondeadosPiso1.MouseEnter += new System.EventHandler(this.botonRedondeadosPiso1_MouseEnter);
            this.botonRedondeadosPiso1.MouseLeave += new System.EventHandler(this.botonRedondeadosPiso1_MouseLeave);
            // 
            // botonRedondeadosPlantaBaja
            // 
            this.botonRedondeadosPlantaBaja.BackColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosPlantaBaja.BackgroundColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosPlantaBaja.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosPlantaBaja.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosPlantaBaja.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.botonRedondeadosPlantaBaja.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.botonRedondeadosPlantaBaja.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosPlantaBaja.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.botonRedondeadosPlantaBaja.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.botonRedondeadosPlantaBaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosPlantaBaja.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosPlantaBaja.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPlantaBaja.Icono = null;
            this.botonRedondeadosPlantaBaja.Location = new System.Drawing.Point(14, 4);
            this.botonRedondeadosPlantaBaja.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosPlantaBaja.Name = "botonRedondeadosPlantaBaja";
            this.botonRedondeadosPlantaBaja.Padding = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.botonRedondeadosPlantaBaja.RadioBorde = 15;
            this.botonRedondeadosPlantaBaja.Size = new System.Drawing.Size(119, 40);
            this.botonRedondeadosPlantaBaja.TabIndex = 136;
            this.botonRedondeadosPlantaBaja.TamañoBorde = 0;
            this.botonRedondeadosPlantaBaja.Text = "Planta Baja";
            this.botonRedondeadosPlantaBaja.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPlantaBaja.UseVisualStyleBackColor = false;
            this.botonRedondeadosPlantaBaja.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosPlantaBaja_MouseClick);
            this.botonRedondeadosPlantaBaja.MouseEnter += new System.EventHandler(this.botonRedondeadosPlantaBaja_MouseEnter);
            this.botonRedondeadosPlantaBaja.MouseLeave += new System.EventHandler(this.botonRedondeadosPlantaBaja_MouseLeave);
            // 
            // panelContenedor
            // 
            this.panelContenedor.Location = new System.Drawing.Point(3, 58);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(1040, 447);
            this.panelContenedor.TabIndex = 1;
            // 
            // Plazas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1068, 609);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.lblFechaActual);
            this.Controls.Add(this.lblPlazas);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Plazas";
            this.Text = "Plazas";
            this.flowLayoutPanel1.ResumeLayout(false);
            this.panelContenedorTabs.ResumeLayout(false);
            this.panelP1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPlazas;
        private System.Windows.Forms.Timer timerFechaActual;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel panelContenedorTabs;
        private System.Windows.Forms.Label lblFechaActual;
        public BotonRedondeados botonRedondeadosPiso2;
        public BotonRedondeados botonRedondeadosPiso1;
        public BotonRedondeados botonRedondeadosPlantaBaja;
        private PanelGradiente panelPB;
        private PanelGradiente panelP2;
        private PanelGradiente panelP1;
        private PanelGradiente panelGradiente1;
        private System.Windows.Forms.Panel panelContenedor;
    }
}