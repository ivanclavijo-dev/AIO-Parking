namespace AIO_Parking.GUI.ControlUsuarios
{
    partial class PPUsuarios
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
        public void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PPUsuarios));
            this.timerEfectoPanel = new System.Windows.Forms.Timer(this.components);
            this.timerEfectoLeavePanel = new System.Windows.Forms.Timer(this.components);
            this.panelSombraAbajo = new System.Windows.Forms.Panel();
            this.panelContenedorDatos = new System.Windows.Forms.Panel();
            this.panelBordeSeleccionado = new System.Windows.Forms.Panel();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblTipoUsuario = new System.Windows.Forms.Label();
            this.lblCedula = new System.Windows.Forms.Label();
            this.pictureBoxCircularFotoPerfil = new AIO_Parking.GUI.PictureBoxCircular();
            this.iconBtnSeleccionar = new FontAwesome.Sharp.IconButton();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.iconButtonEditar = new FontAwesome.Sharp.IconButton();
            this.iconButtonEliminar = new FontAwesome.Sharp.IconButton();
            this.panelSombraAbajo.SuspendLayout();
            this.panelContenedorDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCircularFotoPerfil)).BeginInit();
            this.SuspendLayout();
            // 
            // timerEfectoPanel
            // 
            this.timerEfectoPanel.Interval = 10;
            this.timerEfectoPanel.Tick += new System.EventHandler(this.timerEfectoPanel_Tick);
            // 
            // timerEfectoLeavePanel
            // 
            this.timerEfectoLeavePanel.Interval = 10;
            // 
            // panelSombraAbajo
            // 
            this.panelSombraAbajo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelSombraAbajo.BackgroundImage")));
            this.panelSombraAbajo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panelSombraAbajo.Controls.Add(this.panelContenedorDatos);
            this.panelSombraAbajo.Location = new System.Drawing.Point(0, 2);
            this.panelSombraAbajo.Name = "panelSombraAbajo";
            this.panelSombraAbajo.Size = new System.Drawing.Size(967, 70);
            this.panelSombraAbajo.TabIndex = 1;
            // 
            // panelContenedorDatos
            // 
            this.panelContenedorDatos.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelContenedorDatos.Controls.Add(this.panelBordeSeleccionado);
            this.panelContenedorDatos.Controls.Add(this.lblUsuario);
            this.panelContenedorDatos.Controls.Add(this.lblTipoUsuario);
            this.panelContenedorDatos.Controls.Add(this.lblCedula);
            this.panelContenedorDatos.Controls.Add(this.pictureBoxCircularFotoPerfil);
            this.panelContenedorDatos.Controls.Add(this.iconBtnSeleccionar);
            this.panelContenedorDatos.Controls.Add(this.lblNombreCompleto);
            this.panelContenedorDatos.Controls.Add(this.iconButtonEditar);
            this.panelContenedorDatos.Controls.Add(this.iconButtonEliminar);
            this.panelContenedorDatos.Location = new System.Drawing.Point(18, 6);
            this.panelContenedorDatos.Name = "panelContenedorDatos";
            this.panelContenedorDatos.Size = new System.Drawing.Size(931, 52);
            this.panelContenedorDatos.TabIndex = 0;
            // 
            // panelBordeSeleccionado
            // 
            this.panelBordeSeleccionado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelBordeSeleccionado.Location = new System.Drawing.Point(0, 0);
            this.panelBordeSeleccionado.Name = "panelBordeSeleccionado";
            this.panelBordeSeleccionado.Size = new System.Drawing.Size(10, 66);
            this.panelBordeSeleccionado.TabIndex = 131;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblUsuario.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblUsuario.Location = new System.Drawing.Point(487, 18);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(73, 18);
            this.lblUsuario.TabIndex = 130;
            this.lblUsuario.Text = "dbasigaluz";
            // 
            // lblTipoUsuario
            // 
            this.lblTipoUsuario.AutoSize = true;
            this.lblTipoUsuario.Font = new System.Drawing.Font("Calibri", 11.25F);
            this.lblTipoUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblTipoUsuario.Location = new System.Drawing.Point(618, 18);
            this.lblTipoUsuario.Name = "lblTipoUsuario";
            this.lblTipoUsuario.Size = new System.Drawing.Size(141, 18);
            this.lblTipoUsuario.TabIndex = 129;
            this.lblTipoUsuario.Text = "Ejecutivo de Servicios";
            // 
            // lblCedula
            // 
            this.lblCedula.AutoSize = true;
            this.lblCedula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCedula.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCedula.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblCedula.Location = new System.Drawing.Point(370, 17);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Size = new System.Drawing.Size(64, 18);
            this.lblCedula.TabIndex = 128;
            this.lblCedula.Text = "53781328";
            // 
            // pictureBoxCircularFotoPerfil
            // 
            this.pictureBoxCircularFotoPerfil.AnguloGradiente = 50F;
            this.pictureBoxCircularFotoPerfil.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBoxCircularFotoPerfil.ColorBorde = System.Drawing.Color.RoyalBlue;
            this.pictureBoxCircularFotoPerfil.ColorBorde2 = System.Drawing.Color.HotPink;
            this.pictureBoxCircularFotoPerfil.EstiloCapBorde = System.Drawing.Drawing2D.DashCap.Flat;
            this.pictureBoxCircularFotoPerfil.EstiloLineaBorde = System.Drawing.Drawing2D.DashStyle.Solid;
            this.pictureBoxCircularFotoPerfil.Location = new System.Drawing.Point(100, 6);
            this.pictureBoxCircularFotoPerfil.Name = "pictureBoxCircularFotoPerfil";
            this.pictureBoxCircularFotoPerfil.Size = new System.Drawing.Size(39, 39);
            this.pictureBoxCircularFotoPerfil.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBoxCircularFotoPerfil.TabIndex = 127;
            this.pictureBoxCircularFotoPerfil.TabStop = false;
            this.pictureBoxCircularFotoPerfil.TamañoBorde = 2;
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
            this.iconBtnSeleccionar.Location = new System.Drawing.Point(52, 19);
            this.iconBtnSeleccionar.Name = "iconBtnSeleccionar";
            this.iconBtnSeleccionar.Size = new System.Drawing.Size(16, 16);
            this.iconBtnSeleccionar.TabIndex = 126;
            this.iconBtnSeleccionar.UseVisualStyleBackColor = false;
            this.iconBtnSeleccionar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnSeleccionar_MouseClick);
            // 
            // lblNombreCompleto
            // 
            this.lblNombreCompleto.AutoSize = true;
            this.lblNombreCompleto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblNombreCompleto.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreCompleto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.lblNombreCompleto.Location = new System.Drawing.Point(157, 17);
            this.lblNombreCompleto.Name = "lblNombreCompleto";
            this.lblNombreCompleto.Size = new System.Drawing.Size(118, 18);
            this.lblNombreCompleto.TabIndex = 125;
            this.lblNombreCompleto.Text = "Dahiana Basigaluz";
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
            this.iconButtonEditar.Location = new System.Drawing.Point(818, 9);
            this.iconButtonEditar.Name = "iconButtonEditar";
            this.iconButtonEditar.Padding = new System.Windows.Forms.Padding(3, 0, 1, 0);
            this.iconButtonEditar.Size = new System.Drawing.Size(35, 35);
            this.iconButtonEditar.TabIndex = 122;
            this.iconButtonEditar.UseVisualStyleBackColor = false;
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
            this.iconButtonEliminar.Location = new System.Drawing.Point(859, 9);
            this.iconButtonEliminar.Name = "iconButtonEliminar";
            this.iconButtonEliminar.Padding = new System.Windows.Forms.Padding(2, 0, 1, 0);
            this.iconButtonEliminar.Size = new System.Drawing.Size(35, 35);
            this.iconButtonEliminar.TabIndex = 121;
            this.iconButtonEliminar.UseVisualStyleBackColor = false;
            this.iconButtonEliminar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconButtonEliminar_MouseClick);
            // 
            // PPUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.panelSombraAbajo);
            this.DoubleBuffered = true;
            this.Name = "PPUsuarios";
            this.Size = new System.Drawing.Size(968, 70);
            this.panelSombraAbajo.ResumeLayout(false);
            this.panelContenedorDatos.ResumeLayout(false);
            this.panelContenedorDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCircularFotoPerfil)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelContenedorDatos;
        private System.Windows.Forms.Panel panelBordeSeleccionado;
        private System.Windows.Forms.Panel panelSombraAbajo;
        private System.Windows.Forms.Timer timerEfectoPanel;
        public FontAwesome.Sharp.IconButton iconButtonEditar;
        public FontAwesome.Sharp.IconButton iconButtonEliminar;
        public FontAwesome.Sharp.IconButton iconBtnSeleccionar;
        private PictureBoxCircular pictureBoxCircularFotoPerfil;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Label lblTipoUsuario;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Timer timerEfectoLeavePanel;
    }
}
