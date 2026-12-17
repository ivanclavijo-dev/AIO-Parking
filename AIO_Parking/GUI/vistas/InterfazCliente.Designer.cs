namespace AIO_Parking.GUI.vistas
{
    partial class InterfazCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InterfazCliente));
            this.panelContenedorVistas = new System.Windows.Forms.Panel();
            this.lblOperaciones = new System.Windows.Forms.Label();
            this.lblCelular = new System.Windows.Forms.Label();
            this.labelNombreCompleto = new System.Windows.Forms.Label();
            this.lblCedula = new System.Windows.Forms.Label();
            this.cantidadClientes = new System.Windows.Forms.Label();
            this.flowLayoutPanelContenedorPP = new System.Windows.Forms.FlowLayoutPanel();
            this.lblClientes = new System.Windows.Forms.Label();
            this.lblFechaActual = new System.Windows.Forms.Label();
            this.timerFechaActual = new System.Windows.Forms.Timer(this.components);
            this.timerContarClientes = new System.Windows.Forms.Timer(this.components);
            this.botonRedondeadosSiguiente = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosPrevio = new AIO_Parking.GUI.BotonRedondeados();
            this.botonRedondeadosAñadir = new AIO_Parking.GUI.BotonRedondeados();
            this.iconBtnSeleccionar = new FontAwesome.Sharp.IconButton();
            this.panelContenedorVistas.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContenedorVistas
            // 
            this.panelContenedorVistas.BackColor = System.Drawing.Color.White;
            this.panelContenedorVistas.Controls.Add(this.lblOperaciones);
            this.panelContenedorVistas.Controls.Add(this.iconBtnSeleccionar);
            this.panelContenedorVistas.Controls.Add(this.lblCelular);
            this.panelContenedorVistas.Controls.Add(this.labelNombreCompleto);
            this.panelContenedorVistas.Controls.Add(this.lblCedula);
            this.panelContenedorVistas.Controls.Add(this.botonRedondeadosSiguiente);
            this.panelContenedorVistas.Controls.Add(this.botonRedondeadosPrevio);
            this.panelContenedorVistas.Controls.Add(this.cantidadClientes);
            this.panelContenedorVistas.Controls.Add(this.flowLayoutPanelContenedorPP);
            this.panelContenedorVistas.Controls.Add(this.botonRedondeadosAñadir);
            this.panelContenedorVistas.Controls.Add(this.lblClientes);
            this.panelContenedorVistas.Controls.Add(this.lblFechaActual);
            this.panelContenedorVistas.Location = new System.Drawing.Point(0, 0);
            this.panelContenedorVistas.Name = "panelContenedorVistas";
            this.panelContenedorVistas.Size = new System.Drawing.Size(1068, 609);
            this.panelContenedorVistas.TabIndex = 12;
            // 
            // lblOperaciones
            // 
            this.lblOperaciones.AutoSize = true;
            this.lblOperaciones.BackColor = System.Drawing.Color.White;
            this.lblOperaciones.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblOperaciones.ForeColor = System.Drawing.Color.DimGray;
            this.lblOperaciones.Location = new System.Drawing.Point(853, 122);
            this.lblOperaciones.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOperaciones.Name = "lblOperaciones";
            this.lblOperaciones.Size = new System.Drawing.Size(81, 18);
            this.lblOperaciones.TabIndex = 139;
            this.lblOperaciones.Text = "Operaciones";
            // 
            // lblCelular
            // 
            this.lblCelular.AutoSize = true;
            this.lblCelular.BackColor = System.Drawing.Color.White;
            this.lblCelular.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.lblCelular.ForeColor = System.Drawing.Color.DimGray;
            this.lblCelular.Location = new System.Drawing.Point(658, 125);
            this.lblCelular.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCelular.Name = "lblCelular";
            this.lblCelular.Size = new System.Drawing.Size(58, 18);
            this.lblCelular.TabIndex = 138;
            this.lblCelular.Text = "Teléfono";
            this.lblCelular.Click += new System.EventHandler(this.lblUsuario_Click);
            // 
            // labelNombreCompleto
            // 
            this.labelNombreCompleto.AutoSize = true;
            this.labelNombreCompleto.BackColor = System.Drawing.Color.White;
            this.labelNombreCompleto.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold);
            this.labelNombreCompleto.ForeColor = System.Drawing.Color.DimGray;
            this.labelNombreCompleto.Location = new System.Drawing.Point(245, 125);
            this.labelNombreCompleto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelNombreCompleto.Name = "labelNombreCompleto";
            this.labelNombreCompleto.Size = new System.Drawing.Size(114, 18);
            this.labelNombreCompleto.TabIndex = 136;
            this.labelNombreCompleto.Text = "Nombre Completo";
            // 
            // lblCedula
            // 
            this.lblCedula.AutoSize = true;
            this.lblCedula.BackColor = System.Drawing.Color.White;
            this.lblCedula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCedula.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCedula.ForeColor = System.Drawing.Color.DimGray;
            this.lblCedula.Location = new System.Drawing.Point(468, 122);
            this.lblCedula.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Size = new System.Drawing.Size(49, 18);
            this.lblCedula.TabIndex = 137;
            this.lblCedula.Text = "Cédula";
            // 
            // cantidadClientes
            // 
            this.cantidadClientes.AutoSize = true;
            this.cantidadClientes.BackColor = System.Drawing.Color.White;
            this.cantidadClientes.Font = new System.Drawing.Font("Quicksand", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cantidadClientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(94)))), ((int)(((byte)(113)))));
            this.cantidadClientes.Location = new System.Drawing.Point(33, 77);
            this.cantidadClientes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cantidadClientes.Name = "cantidadClientes";
            this.cantidadClientes.Size = new System.Drawing.Size(107, 18);
            this.cantidadClientes.TabIndex = 133;
            this.cantidadClientes.Text = "cantidadClientes";
            // 
            // flowLayoutPanelContenedorPP
            // 
            this.flowLayoutPanelContenedorPP.AutoScroll = true;
            this.flowLayoutPanelContenedorPP.Location = new System.Drawing.Point(36, 153);
            this.flowLayoutPanelContenedorPP.Name = "flowLayoutPanelContenedorPP";
            this.flowLayoutPanelContenedorPP.Size = new System.Drawing.Size(995, 380);
            this.flowLayoutPanelContenedorPP.TabIndex = 32;
            this.flowLayoutPanelContenedorPP.ControlRemoved += new System.Windows.Forms.ControlEventHandler(this.flowLayoutPanelContenedorPP_ControlRemoved);
            this.flowLayoutPanelContenedorPP.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanelContenedorPP_Paint);
            // 
            // lblClientes
            // 
            this.lblClientes.AutoSize = true;
            this.lblClientes.BackColor = System.Drawing.Color.Transparent;
            this.lblClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblClientes.Font = new System.Drawing.Font("Quicksand SemiBold", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.lblClientes.Location = new System.Drawing.Point(25, 3);
            this.lblClientes.Name = "lblClientes";
            this.lblClientes.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblClientes.Size = new System.Drawing.Size(90, 30);
            this.lblClientes.TabIndex = 30;
            this.lblClientes.Text = "Clientes";
            this.lblClientes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFechaActual
            // 
            this.lblFechaActual.AutoSize = true;
            this.lblFechaActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblFechaActual.Font = new System.Drawing.Font("Quicksand", 9.75F);
            this.lblFechaActual.ForeColor = System.Drawing.Color.Black;
            this.lblFechaActual.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblFechaActual.Location = new System.Drawing.Point(26, 35);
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
            // timerContarClientes
            // 
            this.timerContarClientes.Enabled = true;
            this.timerContarClientes.Interval = 1;
            this.timerContarClientes.Tick += new System.EventHandler(this.timerContarClientes_Tick);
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
            this.botonRedondeadosSiguiente.TabIndex = 135;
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
            this.botonRedondeadosPrevio.TabIndex = 134;
            this.botonRedondeadosPrevio.TamañoBorde = 0;
            this.botonRedondeadosPrevio.Text = "Previo";
            this.botonRedondeadosPrevio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.botonRedondeadosPrevio.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(100)))));
            this.botonRedondeadosPrevio.UseVisualStyleBackColor = false;
            this.botonRedondeadosPrevio.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosPrevio_MouseClick);
            // 
            // botonRedondeadosAñadir
            // 
            this.botonRedondeadosAñadir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosAñadir.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.botonRedondeadosAñadir.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosAñadir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botonRedondeadosAñadir.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosAñadir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosAñadir.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold);
            this.botonRedondeadosAñadir.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosAñadir.Icono = null;
            this.botonRedondeadosAñadir.Location = new System.Drawing.Point(882, 27);
            this.botonRedondeadosAñadir.Margin = new System.Windows.Forms.Padding(2);
            this.botonRedondeadosAñadir.Name = "botonRedondeadosAñadir";
            this.botonRedondeadosAñadir.RadioBorde = 32;
            this.botonRedondeadosAñadir.Size = new System.Drawing.Size(141, 32);
            this.botonRedondeadosAñadir.TabIndex = 31;
            this.botonRedondeadosAñadir.TamañoBorde = 0;
            this.botonRedondeadosAñadir.Text = "+Añadir Cliente";
            this.botonRedondeadosAñadir.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosAñadir.UseVisualStyleBackColor = false;
            this.botonRedondeadosAñadir.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosAñadir_MouseClick);
            // 
            // iconBtnSeleccionar
            // 
            this.iconBtnSeleccionar.BackColor = System.Drawing.Color.White;
            this.iconBtnSeleccionar.FlatAppearance.BorderSize = 0;
            this.iconBtnSeleccionar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.iconBtnSeleccionar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.iconBtnSeleccionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnSeleccionar.IconChar = FontAwesome.Sharp.IconChar.Square;
            this.iconBtnSeleccionar.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.iconBtnSeleccionar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconBtnSeleccionar.IconSize = 20;
            this.iconBtnSeleccionar.Location = new System.Drawing.Point(116, 125);
            this.iconBtnSeleccionar.Name = "iconBtnSeleccionar";
            this.iconBtnSeleccionar.Size = new System.Drawing.Size(23, 18);
            this.iconBtnSeleccionar.TabIndex = 141;
            this.iconBtnSeleccionar.UseVisualStyleBackColor = false;
            // 
            // InterfazCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1068, 609);
            this.Controls.Add(this.panelContenedorVistas);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "InterfazCliente";
            this.Text = "Cliente";
            this.panelContenedorVistas.ResumeLayout(false);
            this.panelContenedorVistas.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelContenedorVistas;
        private BotonRedondeados botonRedondeadosAñadir;
        private System.Windows.Forms.Label lblClientes;
        private System.Windows.Forms.Label lblFechaActual;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelContenedorPP;
        private System.Windows.Forms.Timer timerFechaActual;
        private System.Windows.Forms.Label cantidadClientes;
        private BotonRedondeados botonRedondeadosSiguiente;
        private BotonRedondeados botonRedondeadosPrevio;
        private System.Windows.Forms.Label lblOperaciones;
        private System.Windows.Forms.Label lblCelular;
        private System.Windows.Forms.Label labelNombreCompleto;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Timer timerContarClientes;
        private FontAwesome.Sharp.IconButton iconBtnSeleccionar;
    }
}