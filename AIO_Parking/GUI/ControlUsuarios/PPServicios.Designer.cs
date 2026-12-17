namespace AIO_Parking.GUI.ControlUsuarios
{
    partial class PPServicios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PPServicios));
            this.panelContenedorDatos = new System.Windows.Forms.Panel();
            this.lblTipoVehiculo = new System.Windows.Forms.Label();
            this.lblTiempoEstimado = new System.Windows.Forms.Label();
            this.panelBordeSeleccionado = new System.Windows.Forms.Panel();
            this.lblPrecioServicio = new System.Windows.Forms.Label();
            this.lblDisponibilidad = new System.Windows.Forms.Label();
            this.lblTipoServicio = new System.Windows.Forms.Label();
            this.iconBtnSeleccionar = new FontAwesome.Sharp.IconButton();
            this.lblIdServicio = new System.Windows.Forms.Label();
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
            this.panelContenedorDatos.Controls.Add(this.lblTipoVehiculo);
            this.panelContenedorDatos.Controls.Add(this.lblTiempoEstimado);
            this.panelContenedorDatos.Controls.Add(this.panelBordeSeleccionado);
            this.panelContenedorDatos.Controls.Add(this.lblPrecioServicio);
            this.panelContenedorDatos.Controls.Add(this.lblDisponibilidad);
            this.panelContenedorDatos.Controls.Add(this.lblTipoServicio);
            this.panelContenedorDatos.Controls.Add(this.iconBtnSeleccionar);
            this.panelContenedorDatos.Controls.Add(this.lblIdServicio);
            this.panelContenedorDatos.Controls.Add(this.iconButtonEditar);
            this.panelContenedorDatos.Controls.Add(this.iconButtonEliminar);
            this.panelContenedorDatos.Location = new System.Drawing.Point(18, 6);
            this.panelContenedorDatos.Name = "panelContenedorDatos";
            this.panelContenedorDatos.Size = new System.Drawing.Size(931, 52);
            this.panelContenedorDatos.TabIndex = 48;
            // 
            // lblTipoVehiculo
            // 
            this.lblTipoVehiculo.AutoSize = true;
            this.lblTipoVehiculo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTipoVehiculo.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblTipoVehiculo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblTipoVehiculo.Location = new System.Drawing.Point(350, 17);
            this.lblTipoVehiculo.Name = "lblTipoVehiculo";
            this.lblTipoVehiculo.Size = new System.Drawing.Size(111, 18);
            this.lblTipoVehiculo.TabIndex = 133;
            this.lblTipoVehiculo.Text = "Camión utilitario";
            this.lblTipoVehiculo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTiempoEstimado
            // 
            this.lblTiempoEstimado.AutoSize = true;
            this.lblTiempoEstimado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTiempoEstimado.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblTiempoEstimado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblTiempoEstimado.Location = new System.Drawing.Point(704, 17);
            this.lblTiempoEstimado.Name = "lblTiempoEstimado";
            this.lblTiempoEstimado.Size = new System.Drawing.Size(58, 18);
            this.lblTiempoEstimado.TabIndex = 132;
            this.lblTiempoEstimado.Text = "00:03:00";
            // 
            // panelBordeSeleccionado
            // 
            this.panelBordeSeleccionado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelBordeSeleccionado.Location = new System.Drawing.Point(0, 0);
            this.panelBordeSeleccionado.Name = "panelBordeSeleccionado";
            this.panelBordeSeleccionado.Size = new System.Drawing.Size(10, 66);
            this.panelBordeSeleccionado.TabIndex = 131;
            // 
            // lblPrecioServicio
            // 
            this.lblPrecioServicio.AutoSize = true;
            this.lblPrecioServicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPrecioServicio.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblPrecioServicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblPrecioServicio.Location = new System.Drawing.Point(492, 17);
            this.lblPrecioServicio.Name = "lblPrecioServicio";
            this.lblPrecioServicio.Size = new System.Drawing.Size(36, 18);
            this.lblPrecioServicio.TabIndex = 130;
            this.lblPrecioServicio.Text = "4500";
            // 
            // lblDisponibilidad
            // 
            this.lblDisponibilidad.AutoSize = true;
            this.lblDisponibilidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDisponibilidad.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblDisponibilidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblDisponibilidad.Location = new System.Drawing.Point(567, 17);
            this.lblDisponibilidad.Name = "lblDisponibilidad";
            this.lblDisponibilidad.Size = new System.Drawing.Size(96, 18);
            this.lblDisponibilidad.TabIndex = 129;
            this.lblDisponibilidad.Text = "No Disponible";
            // 
            // lblTipoServicio
            // 
            this.lblTipoServicio.AutoSize = true;
            this.lblTipoServicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTipoServicio.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblTipoServicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblTipoServicio.Location = new System.Drawing.Point(118, 17);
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
            this.iconBtnSeleccionar.Location = new System.Drawing.Point(42, 19);
            this.iconBtnSeleccionar.Name = "iconBtnSeleccionar";
            this.iconBtnSeleccionar.Size = new System.Drawing.Size(16, 16);
            this.iconBtnSeleccionar.TabIndex = 126;
            this.iconBtnSeleccionar.UseVisualStyleBackColor = false;
            this.iconBtnSeleccionar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnSeleccionar_MouseClick_1);
            // 
            // lblIdServicio
            // 
            this.lblIdServicio.AutoSize = true;
            this.lblIdServicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblIdServicio.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblIdServicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblIdServicio.Location = new System.Drawing.Point(79, 18);
            this.lblIdServicio.Name = "lblIdServicio";
            this.lblIdServicio.Size = new System.Drawing.Size(15, 18);
            this.lblIdServicio.TabIndex = 125;
            this.lblIdServicio.Text = "1";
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
            this.iconButtonEditar.Location = new System.Drawing.Point(817, 9);
            this.iconButtonEditar.Name = "iconButtonEditar";
            this.iconButtonEditar.Padding = new System.Windows.Forms.Padding(3, 0, 1, 0);
            this.iconButtonEditar.Size = new System.Drawing.Size(35, 35);
            this.iconButtonEditar.TabIndex = 122;
            this.iconButtonEditar.UseVisualStyleBackColor = false;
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
            this.iconButtonEliminar.Location = new System.Drawing.Point(858, 9);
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
            this.panelSombraAbajo.Location = new System.Drawing.Point(0, 2);
            this.panelSombraAbajo.Name = "panelSombraAbajo";
            this.panelSombraAbajo.Size = new System.Drawing.Size(967, 70);
            this.panelSombraAbajo.TabIndex = 49;
            // 
            // timerEfectoPanel
            // 
            this.timerEfectoPanel.Interval = 10;
            this.timerEfectoPanel.Tick += new System.EventHandler(this.timerEfectoPanel_Tick);
            // 
            // PPServicios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelSombraAbajo);
            this.Name = "PPServicios";
            this.Size = new System.Drawing.Size(968, 70);
            this.panelContenedorDatos.ResumeLayout(false);
            this.panelContenedorDatos.PerformLayout();
            this.panelSombraAbajo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContenedorDatos;
        private System.Windows.Forms.Panel panelBordeSeleccionado;
        private System.Windows.Forms.Label lblPrecioServicio;
        private System.Windows.Forms.Label lblDisponibilidad;
        private System.Windows.Forms.Label lblTipoServicio;
        private FontAwesome.Sharp.IconButton iconBtnSeleccionar;
        private System.Windows.Forms.Label lblIdServicio;
        private FontAwesome.Sharp.IconButton iconButtonEditar;
        private FontAwesome.Sharp.IconButton iconButtonEliminar;
        private System.Windows.Forms.Panel panelSombraAbajo;
        private System.Windows.Forms.Label lblTiempoEstimado;
        private System.Windows.Forms.Timer timerEfectoPanel;
        private System.Windows.Forms.Label lblTipoVehiculo;
    }
}
