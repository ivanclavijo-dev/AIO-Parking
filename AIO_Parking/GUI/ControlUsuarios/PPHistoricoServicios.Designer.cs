namespace AIO_Parking.GUI.ControlUsuarios
{
    partial class PPHistoricoServicios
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
            this.timerEfectoPanel = new System.Windows.Forms.Timer(this.components);
            this.panelContenedorDatos = new System.Windows.Forms.Panel();
            this.lblTipoEmpleado = new System.Windows.Forms.Label();
            this.lblIdFactura = new System.Windows.Forms.Label();
            this.lblCedula = new System.Windows.Forms.Label();
            this.lblTipoABM = new System.Windows.Forms.Label();
            this.iconButtonImprimir = new FontAwesome.Sharp.IconButton();
            this.panelBordeSeleccionado = new System.Windows.Forms.Panel();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblTipoServicio = new System.Windows.Forms.Label();
            this.lblHora = new System.Windows.Forms.Label();
            this.iconBtnSeleccionar = new FontAwesome.Sharp.IconButton();
            this.lblFecha = new System.Windows.Forms.Label();
            this.textBoxBordesRedondeadosDescripcion = new AIO_Parking.GUI.controles.TextBoxBordesRedondeados();
            this.panelContenedorDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerEfectoPanel
            // 
            this.timerEfectoPanel.Tick += new System.EventHandler(this.timerEfectoPanel_Tick);
            // 
            // panelContenedorDatos
            // 
            this.panelContenedorDatos.BackColor = System.Drawing.Color.White;
            this.panelContenedorDatos.Controls.Add(this.lblTipoEmpleado);
            this.panelContenedorDatos.Controls.Add(this.lblIdFactura);
            this.panelContenedorDatos.Controls.Add(this.lblCedula);
            this.panelContenedorDatos.Controls.Add(this.lblTipoABM);
            this.panelContenedorDatos.Controls.Add(this.textBoxBordesRedondeadosDescripcion);
            this.panelContenedorDatos.Controls.Add(this.iconButtonImprimir);
            this.panelContenedorDatos.Controls.Add(this.panelBordeSeleccionado);
            this.panelContenedorDatos.Controls.Add(this.lblUsuario);
            this.panelContenedorDatos.Controls.Add(this.lblTipoServicio);
            this.panelContenedorDatos.Controls.Add(this.lblHora);
            this.panelContenedorDatos.Controls.Add(this.iconBtnSeleccionar);
            this.panelContenedorDatos.Controls.Add(this.lblFecha);
            this.panelContenedorDatos.Location = new System.Drawing.Point(1, 1);
            this.panelContenedorDatos.Name = "panelContenedorDatos";
            this.panelContenedorDatos.Size = new System.Drawing.Size(968, 63);
            this.panelContenedorDatos.TabIndex = 54;
            // 
            // lblTipoEmpleado
            // 
            this.lblTipoEmpleado.AutoSize = true;
            this.lblTipoEmpleado.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoEmpleado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblTipoEmpleado.Location = new System.Drawing.Point(528, 7);
            this.lblTipoEmpleado.Name = "lblTipoEmpleado";
            this.lblTipoEmpleado.Size = new System.Drawing.Size(125, 15);
            this.lblTipoEmpleado.TabIndex = 138;
            this.lblTipoEmpleado.Text = "Ejecutivo de Servicios";
            // 
            // lblIdFactura
            // 
            this.lblIdFactura.AutoSize = true;
            this.lblIdFactura.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblIdFactura.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdFactura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblIdFactura.Location = new System.Drawing.Point(90, 8);
            this.lblIdFactura.Name = "lblIdFactura";
            this.lblIdFactura.Size = new System.Drawing.Size(14, 15);
            this.lblIdFactura.TabIndex = 137;
            this.lblIdFactura.Text = "1";
            // 
            // lblCedula
            // 
            this.lblCedula.AutoSize = true;
            this.lblCedula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCedula.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCedula.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblCedula.Location = new System.Drawing.Point(434, 7);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Size = new System.Drawing.Size(63, 15);
            this.lblCedula.TabIndex = 136;
            this.lblCedula.Text = "52358975";
            // 
            // lblTipoABM
            // 
            this.lblTipoABM.AutoSize = true;
            this.lblTipoABM.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoABM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblTipoABM.Location = new System.Drawing.Point(789, 8);
            this.lblTipoABM.Name = "lblTipoABM";
            this.lblTipoABM.Size = new System.Drawing.Size(80, 15);
            this.lblTipoABM.TabIndex = 135;
            this.lblTipoABM.Text = "Modificación";
            // 
            // iconButtonImprimir
            // 
            this.iconButtonImprimir.BackColor = System.Drawing.Color.Transparent;
            this.iconButtonImprimir.FlatAppearance.BorderSize = 0;
            this.iconButtonImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonImprimir.IconChar = FontAwesome.Sharp.IconChar.FilePdf;
            this.iconButtonImprimir.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.iconButtonImprimir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonImprimir.IconSize = 25;
            this.iconButtonImprimir.Location = new System.Drawing.Point(900, 14);
            this.iconButtonImprimir.Name = "iconButtonImprimir";
            this.iconButtonImprimir.Padding = new System.Windows.Forms.Padding(3, 0, 1, 0);
            this.iconButtonImprimir.Size = new System.Drawing.Size(35, 35);
            this.iconButtonImprimir.TabIndex = 132;
            this.iconButtonImprimir.UseVisualStyleBackColor = false;
            // 
            // panelBordeSeleccionado
            // 
            this.panelBordeSeleccionado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelBordeSeleccionado.Location = new System.Drawing.Point(-1, 0);
            this.panelBordeSeleccionado.Name = "panelBordeSeleccionado";
            this.panelBordeSeleccionado.Size = new System.Drawing.Size(8, 110);
            this.panelBordeSeleccionado.TabIndex = 131;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblUsuario.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblUsuario.Location = new System.Drawing.Point(299, 7);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(95, 15);
            this.lblUsuario.TabIndex = 130;
            this.lblUsuario.Text = "Santiago Alonso";
            // 
            // lblTipoServicio
            // 
            this.lblTipoServicio.AutoSize = true;
            this.lblTipoServicio.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoServicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblTipoServicio.Location = new System.Drawing.Point(688, 7);
            this.lblTipoServicio.Name = "lblTipoServicio";
            this.lblTipoServicio.Size = new System.Drawing.Size(58, 15);
            this.lblTipoServicio.TabIndex = 129;
            this.lblTipoServicio.Text = "Balanceo";
            // 
            // lblHora
            // 
            this.lblHora.AutoSize = true;
            this.lblHora.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblHora.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblHora.Location = new System.Drawing.Point(225, 7);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(34, 15);
            this.lblHora.TabIndex = 128;
            this.lblHora.Text = "Hora";
            // 
            // iconBtnSeleccionar
            // 
            this.iconBtnSeleccionar.BackColor = System.Drawing.Color.Transparent;
            this.iconBtnSeleccionar.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.iconBtnSeleccionar.FlatAppearance.BorderSize = 0;
            this.iconBtnSeleccionar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.iconBtnSeleccionar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.iconBtnSeleccionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnSeleccionar.IconChar = FontAwesome.Sharp.IconChar.Square;
            this.iconBtnSeleccionar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(110)))), ((int)(((byte)(138)))));
            this.iconBtnSeleccionar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconBtnSeleccionar.IconSize = 20;
            this.iconBtnSeleccionar.Location = new System.Drawing.Point(38, 7);
            this.iconBtnSeleccionar.Name = "iconBtnSeleccionar";
            this.iconBtnSeleccionar.Size = new System.Drawing.Size(16, 16);
            this.iconBtnSeleccionar.TabIndex = 126;
            this.iconBtnSeleccionar.UseVisualStyleBackColor = false;
            this.iconBtnSeleccionar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnSeleccionar_MouseClick_1);
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblFecha.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblFecha.Location = new System.Drawing.Point(133, 7);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(39, 15);
            this.lblFecha.TabIndex = 125;
            this.lblFecha.Text = "Fecha";
            // 
            // textBoxBordesRedondeadosDescripcion
            // 
            this.textBoxBordesRedondeadosDescripcion.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textBoxBordesRedondeadosDescripcion.BordeFocusColor = System.Drawing.Color.CornflowerBlue;
            this.textBoxBordesRedondeadosDescripcion.ColorBorde = System.Drawing.SystemColors.Control;
            this.textBoxBordesRedondeadosDescripcion.Enabled = false;
            this.textBoxBordesRedondeadosDescripcion.EstiloLinea = false;
            this.textBoxBordesRedondeadosDescripcion.Font = new System.Drawing.Font("Quicksand SemiBold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxBordesRedondeadosDescripcion.ForeColor = System.Drawing.Color.DimGray;
            this.textBoxBordesRedondeadosDescripcion.Location = new System.Drawing.Point(29, 29);
            this.textBoxBordesRedondeadosDescripcion.MarcadorPosicionColor = System.Drawing.Color.DarkGray;
            this.textBoxBordesRedondeadosDescripcion.MarcadorPosicionTexto = "";
            this.textBoxBordesRedondeadosDescripcion.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxBordesRedondeadosDescripcion.Multilinea = true;
            this.textBoxBordesRedondeadosDescripcion.Name = "textBoxBordesRedondeadosDescripcion";
            this.textBoxBordesRedondeadosDescripcion.Padding = new System.Windows.Forms.Padding(7);
            this.textBoxBordesRedondeadosDescripcion.PasswordChar = false;
            this.textBoxBordesRedondeadosDescripcion.RadioBorde = 7;
            this.textBoxBordesRedondeadosDescripcion.Size = new System.Drawing.Size(850, 25);
            this.textBoxBordesRedondeadosDescripcion.TabIndex = 134;
            this.textBoxBordesRedondeadosDescripcion.TamañoBorde = 1;
            this.textBoxBordesRedondeadosDescripcion.Textos = "";
            // 
            // PPHistoricoServicios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.Controls.Add(this.panelContenedorDatos);
            this.Name = "PPHistoricoServicios";
            this.Size = new System.Drawing.Size(970, 65);
            this.panelContenedorDatos.ResumeLayout(false);
            this.panelContenedorDatos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timerEfectoPanel;
        private System.Windows.Forms.Panel panelContenedorDatos;
        private System.Windows.Forms.Label lblTipoEmpleado;
        private System.Windows.Forms.Label lblIdFactura;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Label lblTipoABM;
        private controles.TextBoxBordesRedondeados textBoxBordesRedondeadosDescripcion;
        private FontAwesome.Sharp.IconButton iconButtonImprimir;
        private System.Windows.Forms.Panel panelBordeSeleccionado;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblTipoServicio;
        private System.Windows.Forms.Label lblHora;
        private FontAwesome.Sharp.IconButton iconBtnSeleccionar;
        private System.Windows.Forms.Label lblFecha;
    }
}
