namespace AIO_Parking.GUI.ControlUsuarios
{
    partial class PPFacturacion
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PPFacturacion));
            this.panelSombraAbajo = new System.Windows.Forms.Panel();
            this.panelContenedorDatos = new System.Windows.Forms.Panel();
            this.botonRedondeadosPagar = new AIO_Parking.GUI.BotonRedondeados();
            this.lblMetodo = new System.Windows.Forms.Label();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.lblMatricula = new System.Windows.Forms.Label();
            this.panelBordeSeleccionado = new System.Windows.Forms.Panel();
            this.lblPrecioTotal = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblTipoServicio = new System.Windows.Forms.Label();
            this.iconBtnSeleccionar = new FontAwesome.Sharp.IconButton();
            this.lblIdFactura = new System.Windows.Forms.Label();
            this.iconButtonEliminar = new FontAwesome.Sharp.IconButton();
            this.timerEfectoPanel = new System.Windows.Forms.Timer(this.components);
            this.panelSombraAbajo.SuspendLayout();
            this.panelContenedorDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSombraAbajo
            // 
            this.panelSombraAbajo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelSombraAbajo.BackgroundImage")));
            this.panelSombraAbajo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panelSombraAbajo.Controls.Add(this.panelContenedorDatos);
            this.panelSombraAbajo.Location = new System.Drawing.Point(1, 0);
            this.panelSombraAbajo.Name = "panelSombraAbajo";
            this.panelSombraAbajo.Size = new System.Drawing.Size(980, 72);
            this.panelSombraAbajo.TabIndex = 51;
            // 
            // panelContenedorDatos
            // 
            this.panelContenedorDatos.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelContenedorDatos.Controls.Add(this.botonRedondeadosPagar);
            this.panelContenedorDatos.Controls.Add(this.lblMetodo);
            this.panelContenedorDatos.Controls.Add(this.lblNombreCompleto);
            this.panelContenedorDatos.Controls.Add(this.lblMatricula);
            this.panelContenedorDatos.Controls.Add(this.panelBordeSeleccionado);
            this.panelContenedorDatos.Controls.Add(this.lblPrecioTotal);
            this.panelContenedorDatos.Controls.Add(this.lblEstado);
            this.panelContenedorDatos.Controls.Add(this.lblTipoServicio);
            this.panelContenedorDatos.Controls.Add(this.iconBtnSeleccionar);
            this.panelContenedorDatos.Controls.Add(this.lblIdFactura);
            this.panelContenedorDatos.Controls.Add(this.iconButtonEliminar);
            this.panelContenedorDatos.Location = new System.Drawing.Point(18, 6);
            this.panelContenedorDatos.Name = "panelContenedorDatos";
            this.panelContenedorDatos.Size = new System.Drawing.Size(945, 52);
            this.panelContenedorDatos.TabIndex = 48;
            // 
            // botonRedondeadosPagar
            // 
            this.botonRedondeadosPagar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.botonRedondeadosPagar.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.botonRedondeadosPagar.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosPagar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botonRedondeadosPagar.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosPagar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosPagar.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonRedondeadosPagar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPagar.Icono = null;
            this.botonRedondeadosPagar.Location = new System.Drawing.Point(801, 14);
            this.botonRedondeadosPagar.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosPagar.Name = "botonRedondeadosPagar";
            this.botonRedondeadosPagar.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.botonRedondeadosPagar.RadioBorde = 25;
            this.botonRedondeadosPagar.Size = new System.Drawing.Size(75, 25);
            this.botonRedondeadosPagar.TabIndex = 136;
            this.botonRedondeadosPagar.TamañoBorde = 0;
            this.botonRedondeadosPagar.Text = "Pagar";
            this.botonRedondeadosPagar.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPagar.UseVisualStyleBackColor = false;
            this.botonRedondeadosPagar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosPagar_MouseClick);
            // 
            // lblMetodo
            // 
            this.lblMetodo.AutoSize = true;
            this.lblMetodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblMetodo.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblMetodo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblMetodo.Location = new System.Drawing.Point(619, 17);
            this.lblMetodo.Name = "lblMetodo";
            this.lblMetodo.Size = new System.Drawing.Size(57, 18);
            this.lblMetodo.TabIndex = 135;
            this.lblMetodo.Text = "Efectivo";
            // 
            // lblNombreCompleto
            // 
            this.lblNombreCompleto.AutoSize = true;
            this.lblNombreCompleto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblNombreCompleto.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblNombreCompleto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblNombreCompleto.Location = new System.Drawing.Point(419, 17);
            this.lblNombreCompleto.Name = "lblNombreCompleto";
            this.lblNombreCompleto.Size = new System.Drawing.Size(108, 18);
            this.lblNombreCompleto.TabIndex = 134;
            this.lblNombreCompleto.Text = "Christian Barrios";
            // 
            // lblMatricula
            // 
            this.lblMatricula.AutoSize = true;
            this.lblMatricula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblMatricula.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblMatricula.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblMatricula.Location = new System.Drawing.Point(333, 17);
            this.lblMatricula.Name = "lblMatricula";
            this.lblMatricula.Size = new System.Drawing.Size(60, 18);
            this.lblMatricula.TabIndex = 133;
            this.lblMatricula.Text = "ABE1234";
            this.lblMatricula.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelBordeSeleccionado
            // 
            this.panelBordeSeleccionado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelBordeSeleccionado.Location = new System.Drawing.Point(0, 0);
            this.panelBordeSeleccionado.Name = "panelBordeSeleccionado";
            this.panelBordeSeleccionado.Size = new System.Drawing.Size(10, 66);
            this.panelBordeSeleccionado.TabIndex = 131;
            // 
            // lblPrecioTotal
            // 
            this.lblPrecioTotal.AutoSize = true;
            this.lblPrecioTotal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPrecioTotal.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblPrecioTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblPrecioTotal.Location = new System.Drawing.Point(555, 17);
            this.lblPrecioTotal.Name = "lblPrecioTotal";
            this.lblPrecioTotal.Size = new System.Drawing.Size(36, 18);
            this.lblPrecioTotal.TabIndex = 130;
            this.lblPrecioTotal.Text = "4500";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblEstado.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblEstado.Location = new System.Drawing.Point(702, 17);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(73, 18);
            this.lblEstado.TabIndex = 129;
            this.lblEstado.Text = "Pendiente";
            // 
            // lblTipoServicio
            // 
            this.lblTipoServicio.AutoSize = true;
            this.lblTipoServicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTipoServicio.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblTipoServicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblTipoServicio.Location = new System.Drawing.Point(104, 17);
            this.lblTipoServicio.Name = "lblTipoServicio";
            this.lblTipoServicio.Size = new System.Drawing.Size(197, 18);
            this.lblTipoServicio.TabIndex = 128;
            this.lblTipoServicio.Text = "Balanceo + montaje neumático";
            this.lblTipoServicio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // iconBtnSeleccionar
            // 
            this.iconBtnSeleccionar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.iconBtnSeleccionar.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.iconBtnSeleccionar.FlatAppearance.BorderSize = 0;
            this.iconBtnSeleccionar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.iconBtnSeleccionar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.iconBtnSeleccionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnSeleccionar.IconChar = FontAwesome.Sharp.IconChar.Square;
            this.iconBtnSeleccionar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(110)))), ((int)(((byte)(138)))));
            this.iconBtnSeleccionar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconBtnSeleccionar.IconSize = 20;
            this.iconBtnSeleccionar.Location = new System.Drawing.Point(38, 19);
            this.iconBtnSeleccionar.Name = "iconBtnSeleccionar";
            this.iconBtnSeleccionar.Size = new System.Drawing.Size(16, 16);
            this.iconBtnSeleccionar.TabIndex = 126;
            this.iconBtnSeleccionar.UseVisualStyleBackColor = false;
            this.iconBtnSeleccionar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnSeleccionar_MouseClick);
            // 
            // lblIdFactura
            // 
            this.lblIdFactura.AutoSize = true;
            this.lblIdFactura.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblIdFactura.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblIdFactura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblIdFactura.Location = new System.Drawing.Point(75, 18);
            this.lblIdFactura.Name = "lblIdFactura";
            this.lblIdFactura.Size = new System.Drawing.Size(15, 18);
            this.lblIdFactura.TabIndex = 125;
            this.lblIdFactura.Text = "1";
            // 
            // iconButtonEliminar
            // 
            this.iconButtonEliminar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.iconButtonEliminar.FlatAppearance.BorderSize = 0;
            this.iconButtonEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonEliminar.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            this.iconButtonEliminar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.iconButtonEliminar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonEliminar.IconSize = 25;
            this.iconButtonEliminar.Location = new System.Drawing.Point(881, 9);
            this.iconButtonEliminar.Name = "iconButtonEliminar";
            this.iconButtonEliminar.Padding = new System.Windows.Forms.Padding(2, 0, 1, 0);
            this.iconButtonEliminar.Size = new System.Drawing.Size(35, 35);
            this.iconButtonEliminar.TabIndex = 121;
            this.iconButtonEliminar.UseVisualStyleBackColor = false;
            this.iconButtonEliminar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconButtonEliminar_MouseClick);
            // 
            // timerEfectoPanel
            // 
            this.timerEfectoPanel.Interval = 10;
            this.timerEfectoPanel.Tick += new System.EventHandler(this.timerEfectoPanel_Tick);
            // 
            // PPFacturacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelSombraAbajo);
            this.Name = "PPFacturacion";
            this.Size = new System.Drawing.Size(983, 70);
            this.panelSombraAbajo.ResumeLayout(false);
            this.panelContenedorDatos.ResumeLayout(false);
            this.panelContenedorDatos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSombraAbajo;
        private System.Windows.Forms.Panel panelContenedorDatos;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.Panel panelBordeSeleccionado;
        private System.Windows.Forms.Label lblPrecioTotal;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblTipoServicio;
        private FontAwesome.Sharp.IconButton iconBtnSeleccionar;
        private System.Windows.Forms.Label lblIdFactura;
        private FontAwesome.Sharp.IconButton iconButtonEliminar;
        private System.Windows.Forms.Label lblMetodo;
        private BotonRedondeados botonRedondeadosPagar;
        private System.Windows.Forms.Timer timerEfectoPanel;
    }
}
