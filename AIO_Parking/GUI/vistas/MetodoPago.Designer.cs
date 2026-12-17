namespace AIO_Parking.GUI.vistas
{
    partial class MetodoPago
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
            this.panelMenu = new System.Windows.Forms.Panel();
            this.comboBoxMetodo = new System.Windows.Forms.ComboBox();
            this.botonRedondeadosSalida = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosIngreso = new AIO_Parking.GUI.BotonRedondeados();
            this.labelMetodo = new System.Windows.Forms.Label();
            this.panelMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.White;
            this.panelMenu.Controls.Add(this.comboBoxMetodo);
            this.panelMenu.Controls.Add(this.botonRedondeadosSalida);
            this.panelMenu.Controls.Add(this.botonRedondeadosIngreso);
            this.panelMenu.Controls.Add(this.labelMetodo);
            this.panelMenu.Location = new System.Drawing.Point(1, 1);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(177, 183);
            this.panelMenu.TabIndex = 1;
            this.panelMenu.UseWaitCursor = true;
            // 
            // comboBoxMetodo
            // 
            this.comboBoxMetodo.BackColor = System.Drawing.Color.WhiteSmoke;
            this.comboBoxMetodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMetodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxMetodo.Font = new System.Drawing.Font("Quicksand SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.comboBoxMetodo.ForeColor = System.Drawing.Color.DimGray;
            this.comboBoxMetodo.FormattingEnabled = true;
            this.comboBoxMetodo.Items.AddRange(new object[] {
            "Efectivo",
            "Débito",
            "Credito"});
            this.comboBoxMetodo.Location = new System.Drawing.Point(15, 44);
            this.comboBoxMetodo.Name = "comboBoxMetodo";
            this.comboBoxMetodo.Size = new System.Drawing.Size(145, 27);
            this.comboBoxMetodo.TabIndex = 154;
            this.comboBoxMetodo.UseWaitCursor = true;
            // 
            // botonRedondeadosSalida
            // 
            this.botonRedondeadosSalida.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosSalida.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosSalida.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosSalida.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosSalida.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.botonRedondeadosSalida.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosSalida.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosSalida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosSalida.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosSalida.ForeColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosSalida.Icono = null;
            this.botonRedondeadosSalida.Location = new System.Drawing.Point(23, 127);
            this.botonRedondeadosSalida.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosSalida.Name = "botonRedondeadosSalida";
            this.botonRedondeadosSalida.RadioBorde = 32;
            this.botonRedondeadosSalida.Size = new System.Drawing.Size(119, 32);
            this.botonRedondeadosSalida.TabIndex = 153;
            this.botonRedondeadosSalida.TamañoBorde = 0;
            this.botonRedondeadosSalida.Text = "CANCELAR";
            this.botonRedondeadosSalida.TextColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosSalida.UseVisualStyleBackColor = false;
            this.botonRedondeadosSalida.UseWaitCursor = true;
            this.botonRedondeadosSalida.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosSalida_MouseClick);
            // 
            // botonRedondeadosIngreso
            // 
            this.botonRedondeadosIngreso.BackColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosIngreso.BackgroundColor = System.Drawing.SystemColors.Control;
            this.botonRedondeadosIngreso.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosIngreso.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosIngreso.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.botonRedondeadosIngreso.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosIngreso.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosIngreso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosIngreso.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosIngreso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosIngreso.Icono = null;
            this.botonRedondeadosIngreso.Location = new System.Drawing.Point(23, 89);
            this.botonRedondeadosIngreso.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosIngreso.Name = "botonRedondeadosIngreso";
            this.botonRedondeadosIngreso.RadioBorde = 32;
            this.botonRedondeadosIngreso.Size = new System.Drawing.Size(119, 32);
            this.botonRedondeadosIngreso.TabIndex = 152;
            this.botonRedondeadosIngreso.TamañoBorde = 0;
            this.botonRedondeadosIngreso.Text = "Aceptar";
            this.botonRedondeadosIngreso.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosIngreso.UseVisualStyleBackColor = false;
            this.botonRedondeadosIngreso.UseWaitCursor = true;
            this.botonRedondeadosIngreso.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosIngreso_MouseClick);
            // 
            // labelMetodo
            // 
            this.labelMetodo.AutoSize = true;
            this.labelMetodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.labelMetodo.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMetodo.ForeColor = System.Drawing.Color.Gray;
            this.labelMetodo.Location = new System.Drawing.Point(13, 12);
            this.labelMetodo.Name = "labelMetodo";
            this.labelMetodo.Size = new System.Drawing.Size(122, 19);
            this.labelMetodo.TabIndex = 138;
            this.labelMetodo.Text = "MÉTODO DE PAGO";
            this.labelMetodo.UseWaitCursor = true;
            // 
            // MetodoPago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.ClientSize = new System.Drawing.Size(179, 185);
            this.ControlBox = false;
            this.Controls.Add(this.panelMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MetodoPago";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "MetodoPago";
            this.TopMost = true;
            this.UseWaitCursor = true;
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        public BotonRedondeados botonRedondeadosSalida;
        public BotonRedondeados botonRedondeadosIngreso;
        private System.Windows.Forms.Label labelMetodo;
        private System.Windows.Forms.ComboBox comboBoxMetodo;
    }
}