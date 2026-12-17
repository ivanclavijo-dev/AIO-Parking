 namespace AIO_Parking.GUI.ControlUsuarios
{
    partial class PPVehiculos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PPVehiculos));
            this.panelContenedorDatos = new System.Windows.Forms.Panel();
            this.iconButtonFactura = new FontAwesome.Sharp.IconButton();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblModelo = new System.Windows.Forms.Label();
            this.panelBordeSeleccionado = new System.Windows.Forms.Panel();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.lblTipoCliente = new System.Windows.Forms.Label();
            this.lblCedulaDueño = new System.Windows.Forms.Label();
            this.iconBtnSeleccionar = new FontAwesome.Sharp.IconButton();
            this.lblHistoricoMatricula = new System.Windows.Forms.Label();
            this.iconButtonEditar = new FontAwesome.Sharp.IconButton();
            this.iconButtonEliminar = new FontAwesome.Sharp.IconButton();
            this.panelSombraAbajo = new System.Windows.Forms.Panel();
            this.timerEfectoPanel = new System.Windows.Forms.Timer(this.components);
            this.panelContenedorDatos.SuspendLayout();
            this.panelSombraAbajo.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContenedorDatos
            // 
            this.panelContenedorDatos.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelContenedorDatos.Controls.Add(this.iconButtonFactura);
            this.panelContenedorDatos.Controls.Add(this.lblMarca);
            this.panelContenedorDatos.Controls.Add(this.lblModelo);
            this.panelContenedorDatos.Controls.Add(this.panelBordeSeleccionado);
            this.panelContenedorDatos.Controls.Add(this.lblNombreCompleto);
            this.panelContenedorDatos.Controls.Add(this.lblTipoCliente);
            this.panelContenedorDatos.Controls.Add(this.lblCedulaDueño);
            this.panelContenedorDatos.Controls.Add(this.iconBtnSeleccionar);
            this.panelContenedorDatos.Controls.Add(this.lblHistoricoMatricula);
            this.panelContenedorDatos.Controls.Add(this.iconButtonEditar);
            this.panelContenedorDatos.Controls.Add(this.iconButtonEliminar);
            this.panelContenedorDatos.Location = new System.Drawing.Point(18, 6);
            this.panelContenedorDatos.Name = "panelContenedorDatos";
            this.panelContenedorDatos.Size = new System.Drawing.Size(950, 52);
            this.panelContenedorDatos.TabIndex = 48;
            // 
            // iconButtonFactura
            // 
            this.iconButtonFactura.BackColor = System.Drawing.Color.WhiteSmoke;
            this.iconButtonFactura.Enabled = false;
            this.iconButtonFactura.FlatAppearance.BorderSize = 0;
            this.iconButtonFactura.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonFactura.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar;
            this.iconButtonFactura.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.iconButtonFactura.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonFactura.IconSize = 25;
            this.iconButtonFactura.Location = new System.Drawing.Point(888, 9);
            this.iconButtonFactura.Name = "iconButtonFactura";
            this.iconButtonFactura.Padding = new System.Windows.Forms.Padding(3, 0, 1, 0);
            this.iconButtonFactura.Size = new System.Drawing.Size(35, 35);
            this.iconButtonFactura.TabIndex = 138;
            this.iconButtonFactura.UseVisualStyleBackColor = false;
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblMarca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblMarca.Location = new System.Drawing.Point(544, 17);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(104, 18);
            this.lblMarca.TabIndex = 133;
            this.lblMarca.Text = "Mercedes-Benz";
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblModelo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblModelo.Location = new System.Drawing.Point(675, 17);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(96, 18);
            this.lblModelo.TabIndex = 132;
            this.lblModelo.Text = "Aventador SVJ";
            // 
            // panelBordeSeleccionado
            // 
            this.panelBordeSeleccionado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelBordeSeleccionado.Location = new System.Drawing.Point(0, 0);
            this.panelBordeSeleccionado.Name = "panelBordeSeleccionado";
            this.panelBordeSeleccionado.Size = new System.Drawing.Size(10, 66);
            this.panelBordeSeleccionado.TabIndex = 131;
            // 
            // lblNombreCompleto
            // 
            this.lblNombreCompleto.AutoSize = true;
            this.lblNombreCompleto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblNombreCompleto.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblNombreCompleto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblNombreCompleto.Location = new System.Drawing.Point(258, 17);
            this.lblNombreCompleto.Name = "lblNombreCompleto";
            this.lblNombreCompleto.Size = new System.Drawing.Size(140, 18);
            this.lblNombreCompleto.TabIndex = 130;
            this.lblNombreCompleto.Text = "María José Fernández";
            // 
            // lblTipoCliente
            // 
            this.lblTipoCliente.AutoSize = true;
            this.lblTipoCliente.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblTipoCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblTipoCliente.Location = new System.Drawing.Point(423, 17);
            this.lblTipoCliente.Name = "lblTipoCliente";
            this.lblTipoCliente.Size = new System.Drawing.Size(96, 18);
            this.lblTipoCliente.TabIndex = 129;
            this.lblTipoCliente.Text = "Extraordinario";
            // 
            // lblCedulaDueño
            // 
            this.lblCedulaDueño.AutoSize = true;
            this.lblCedulaDueño.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCedulaDueño.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblCedulaDueño.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblCedulaDueño.Location = new System.Drawing.Point(160, 18);
            this.lblCedulaDueño.Name = "lblCedulaDueño";
            this.lblCedulaDueño.Size = new System.Drawing.Size(64, 18);
            this.lblCedulaDueño.TabIndex = 128;
            this.lblCedulaDueño.Text = "53781328";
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
            this.iconBtnSeleccionar.Location = new System.Drawing.Point(35, 19);
            this.iconBtnSeleccionar.Name = "iconBtnSeleccionar";
            this.iconBtnSeleccionar.Size = new System.Drawing.Size(16, 16);
            this.iconBtnSeleccionar.TabIndex = 126;
            this.iconBtnSeleccionar.UseVisualStyleBackColor = false;
            this.iconBtnSeleccionar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnSeleccionar_MouseClick_1);
            // 
            // lblHistoricoMatricula
            // 
            this.lblHistoricoMatricula.AutoSize = true;
            this.lblHistoricoMatricula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblHistoricoMatricula.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblHistoricoMatricula.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblHistoricoMatricula.Location = new System.Drawing.Point(76, 18);
            this.lblHistoricoMatricula.Name = "lblHistoricoMatricula";
            this.lblHistoricoMatricula.Size = new System.Drawing.Size(59, 18);
            this.lblHistoricoMatricula.TabIndex = 125;
            this.lblHistoricoMatricula.Text = "ASE1234";
            // 
            // iconButtonEditar
            // 
            this.iconButtonEditar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.iconButtonEditar.FlatAppearance.BorderSize = 0;
            this.iconButtonEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonEditar.IconChar = FontAwesome.Sharp.IconChar.Edit;
            this.iconButtonEditar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.iconButtonEditar.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.iconButtonEditar.IconSize = 25;
            this.iconButtonEditar.Location = new System.Drawing.Point(806, 8);
            this.iconButtonEditar.Name = "iconButtonEditar";
            this.iconButtonEditar.Padding = new System.Windows.Forms.Padding(3, 0, 1, 0);
            this.iconButtonEditar.Size = new System.Drawing.Size(35, 35);
            this.iconButtonEditar.TabIndex = 122;
            this.iconButtonEditar.UseVisualStyleBackColor = false;
            this.iconButtonEditar.Click += new System.EventHandler(this.iconButtonEditar_Click);
            this.iconButtonEditar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconButtonEditar_MouseClick);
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
            this.iconButtonEliminar.Location = new System.Drawing.Point(847, 8);
            this.iconButtonEliminar.Name = "iconButtonEliminar";
            this.iconButtonEliminar.Padding = new System.Windows.Forms.Padding(2, 0, 1, 0);
            this.iconButtonEliminar.Size = new System.Drawing.Size(35, 35);
            this.iconButtonEliminar.TabIndex = 121;
            this.iconButtonEliminar.UseVisualStyleBackColor = false;
            this.iconButtonEliminar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconButtonEliminar_MouseClick);
            // 
            // panelSombraAbajo
            // 
            this.panelSombraAbajo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelSombraAbajo.BackgroundImage")));
            this.panelSombraAbajo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panelSombraAbajo.Controls.Add(this.panelContenedorDatos);
            this.panelSombraAbajo.Location = new System.Drawing.Point(0, 0);
            this.panelSombraAbajo.Name = "panelSombraAbajo";
            this.panelSombraAbajo.Size = new System.Drawing.Size(985, 72);
            this.panelSombraAbajo.TabIndex = 49;
            // 
            // timerEfectoPanel
            // 
            this.timerEfectoPanel.Interval = 10;
            this.timerEfectoPanel.Tick += new System.EventHandler(this.timerEfectoPanel_Tick_1);
            // 
            // PPVehiculos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelSombraAbajo);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "PPVehiculos";
            this.Size = new System.Drawing.Size(985, 70);
            this.panelContenedorDatos.ResumeLayout(false);
            this.panelContenedorDatos.PerformLayout();
            this.panelSombraAbajo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContenedorDatos;
        private System.Windows.Forms.Panel panelBordeSeleccionado;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.Label lblTipoCliente;
        private System.Windows.Forms.Label lblCedulaDueño;
        private FontAwesome.Sharp.IconButton iconBtnSeleccionar;
        private System.Windows.Forms.Label lblHistoricoMatricula;
        private FontAwesome.Sharp.IconButton iconButtonEditar;
        private FontAwesome.Sharp.IconButton iconButtonEliminar;
        private System.Windows.Forms.Panel panelSombraAbajo;
        private System.Windows.Forms.Timer timerEfectoPanel;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblModelo;
        private FontAwesome.Sharp.IconButton iconButtonFactura;
    }
}
