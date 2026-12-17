namespace AIO_Parking.GUI.ControlUsuarios.PPBarraBusqueda
{
    partial class PPBarraBusqueda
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
            this.iconButtonBuscar = new FontAwesome.Sharp.IconButton();
            this.textBoxBordesRedondeadosBuscar = new AIO_Parking.GUI.controles.TextBoxBordesRedondeados();
            this.SuspendLayout();
            // 
            // iconButtonBuscar
            // 
            this.iconButtonBuscar.BackColor = System.Drawing.SystemColors.Control;
            this.iconButtonBuscar.FlatAppearance.BorderColor = System.Drawing.SystemColors.Control;
            this.iconButtonBuscar.FlatAppearance.BorderSize = 0;
            this.iconButtonBuscar.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control;
            this.iconButtonBuscar.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control;
            this.iconButtonBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonBuscar.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.iconButtonBuscar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.iconButtonBuscar.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonBuscar.IconSize = 28;
            this.iconButtonBuscar.Location = new System.Drawing.Point(255, 4);
            this.iconButtonBuscar.Name = "iconButtonBuscar";
            this.iconButtonBuscar.Padding = new System.Windows.Forms.Padding(0, 0, 1, 0);
            this.iconButtonBuscar.Size = new System.Drawing.Size(28, 28);
            this.iconButtonBuscar.TabIndex = 124;
            this.iconButtonBuscar.UseVisualStyleBackColor = false;
            this.iconButtonBuscar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconButtonBuscar_MouseClick_1);
            // 
            // textBoxBordesRedondeadosBuscar
            // 
            this.textBoxBordesRedondeadosBuscar.BackColor = System.Drawing.SystemColors.Control;
            this.textBoxBordesRedondeadosBuscar.BordeFocusColor = System.Drawing.SystemColors.Control;
            this.textBoxBordesRedondeadosBuscar.ColorBorde = System.Drawing.SystemColors.Control;
            this.textBoxBordesRedondeadosBuscar.EstiloLinea = false;
            this.textBoxBordesRedondeadosBuscar.Font = new System.Drawing.Font("Quicksand SemiBold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxBordesRedondeadosBuscar.ForeColor = System.Drawing.Color.DimGray;
            this.textBoxBordesRedondeadosBuscar.Location = new System.Drawing.Point(4, 1);
            this.textBoxBordesRedondeadosBuscar.MarcadorPosicionColor = System.Drawing.Color.DarkGray;
            this.textBoxBordesRedondeadosBuscar.MarcadorPosicionTexto = "";
            this.textBoxBordesRedondeadosBuscar.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxBordesRedondeadosBuscar.Multilinea = false;
            this.textBoxBordesRedondeadosBuscar.Name = "textBoxBordesRedondeadosBuscar";
            this.textBoxBordesRedondeadosBuscar.Padding = new System.Windows.Forms.Padding(13, 7, 7, 7);
            this.textBoxBordesRedondeadosBuscar.PasswordChar = false;
            this.textBoxBordesRedondeadosBuscar.RadioBorde = 15;
            this.textBoxBordesRedondeadosBuscar.Size = new System.Drawing.Size(297, 34);
            this.textBoxBordesRedondeadosBuscar.TabIndex = 125;
            this.textBoxBordesRedondeadosBuscar.TamañoBorde = 2;
            this.textBoxBordesRedondeadosBuscar.Textos = "Buscar";
            this.textBoxBordesRedondeadosBuscar.Enter += new System.EventHandler(this.textBoxBordesRedondeadosBuscar_Enter_1);
            // 
            // PPBarraBusqueda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.iconButtonBuscar);
            this.Controls.Add(this.textBoxBordesRedondeadosBuscar);
            this.Name = "PPBarraBusqueda";
            this.Size = new System.Drawing.Size(305, 36);
            this.ResumeLayout(false);

        }

        #endregion
        public FontAwesome.Sharp.IconButton iconButtonBuscar;
        private controles.TextBoxBordesRedondeados textBoxBordesRedondeadosBuscar;
    }
}
