using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace AIO_Parking.GUI
{
    partial class AIO_Parking_Principal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AIO_Parking_Principal));
            this.panelContenedorPerfil = new System.Windows.Forms.Panel();
            this.botonRedondeadosMenuPerfil = new AIO_Parking.GUI.BotonRedondeados();
            this.pictureBoxCircularFotoPerfil = new AIO_Parking.GUI.PictureBoxCircular();
            this.lblNombreApellidoUsuario = new System.Windows.Forms.Label();
            this.panelContenedorVistas = new System.Windows.Forms.Panel();
            this.timerAcordeonServicios = new System.Windows.Forms.Timer(this.components);
            this.timerMenuPerfil = new System.Windows.Forms.Timer(this.components);
            this.timerFadeIn = new System.Windows.Forms.Timer(this.components);
            this.timerFadeOut = new System.Windows.Forms.Timer(this.components);
            this.panelBtnMinimizar = new System.Windows.Forms.Panel();
            this.panelBtnCerrar = new System.Windows.Forms.Panel();
            this.textBoxBordesRedondeadosBuscar = new AIO_Parking.GUI.ControlUsuarios.PPBarraBusqueda.PPBarraBusqueda();
            this.botonRedondeadosCarrito = new AIO_Parking.GUI.BotonRedondeados();
            this.pictureBoxCircularLogo = new AIO_Parking.GUI.PictureBoxCircular();
            this.panelGradienteContenedorOpciones = new AIO_Parking.GUI.PanelGradiente();
            this.iconBtnPlazas = new FontAwesome.Sharp.IconButton();
            this.iconBtnEstadisticas = new FontAwesome.Sharp.IconButton();
            this.iconBtnFacturacion = new FontAwesome.Sharp.IconButton();
            this.flowLayoutPanelAcordeonServicios = new System.Windows.Forms.FlowLayoutPanel();
            this.iconBtnServicios = new FontAwesome.Sharp.IconButton();
            this.iconBtnServiciosGenerales = new FontAwesome.Sharp.IconButton();
            this.iconBtnServiciosNeumaticos = new FontAwesome.Sharp.IconButton();
            this.iconBtnClientes = new FontAwesome.Sharp.IconButton();
            this.iconBtnVehiculos = new FontAwesome.Sharp.IconButton();
            this.iconBtnUsuarios = new FontAwesome.Sharp.IconButton();
            this.iconBtnHome = new FontAwesome.Sharp.IconButton();
            this.iconBtnHistorico = new FontAwesome.Sharp.IconButton();
            this.panelGradiente1 = new AIO_Parking.GUI.PanelGradiente();
            this.lblRol = new System.Windows.Forms.Label();
            this.ppCarrito1 = new AIO_Parking.GUI.ControlUsuarios.Carrito.PPCarrito();
            this.panelContenedorPerfil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCircularFotoPerfil)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCircularLogo)).BeginInit();
            this.panelGradienteContenedorOpciones.SuspendLayout();
            this.flowLayoutPanelAcordeonServicios.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContenedorPerfil
            // 
            this.panelContenedorPerfil.BackColor = System.Drawing.Color.White;
            this.panelContenedorPerfil.Controls.Add(this.botonRedondeadosMenuPerfil);
            this.panelContenedorPerfil.Controls.Add(this.pictureBoxCircularFotoPerfil);
            this.panelContenedorPerfil.Controls.Add(this.lblNombreApellidoUsuario);
            this.panelContenedorPerfil.Location = new System.Drawing.Point(1035, 63);
            this.panelContenedorPerfil.Name = "panelContenedorPerfil";
            this.panelContenedorPerfil.Size = new System.Drawing.Size(233, 40);
            this.panelContenedorPerfil.TabIndex = 10;
            // 
            // botonRedondeadosMenuPerfil
            // 
            this.botonRedondeadosMenuPerfil.BackColor = System.Drawing.Color.White;
            this.botonRedondeadosMenuPerfil.BackgroundColor = System.Drawing.Color.White;
            this.botonRedondeadosMenuPerfil.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosMenuPerfil.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosMenuPerfil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosMenuPerfil.ForeColor = System.Drawing.Color.White;
            this.botonRedondeadosMenuPerfil.Icono = null;
            this.botonRedondeadosMenuPerfil.Image = ((System.Drawing.Image)(resources.GetObject("botonRedondeadosMenuPerfil.Image")));
            this.botonRedondeadosMenuPerfil.Location = new System.Drawing.Point(188, 5);
            this.botonRedondeadosMenuPerfil.Name = "botonRedondeadosMenuPerfil";
            this.botonRedondeadosMenuPerfil.RadioBorde = 30;
            this.botonRedondeadosMenuPerfil.Size = new System.Drawing.Size(30, 30);
            this.botonRedondeadosMenuPerfil.TabIndex = 0;
            this.botonRedondeadosMenuPerfil.TamañoBorde = 0;
            this.botonRedondeadosMenuPerfil.TextColor = System.Drawing.Color.White;
            this.botonRedondeadosMenuPerfil.UseVisualStyleBackColor = false;
            this.botonRedondeadosMenuPerfil.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosMenuPerfil_MouseClick);
            // 
            // pictureBoxCircularFotoPerfil
            // 
            this.pictureBoxCircularFotoPerfil.AnguloGradiente = 50F;
            this.pictureBoxCircularFotoPerfil.ColorBorde = System.Drawing.Color.RoyalBlue;
            this.pictureBoxCircularFotoPerfil.ColorBorde2 = System.Drawing.Color.HotPink;
            this.pictureBoxCircularFotoPerfil.EstiloCapBorde = System.Drawing.Drawing2D.DashCap.Flat;
            this.pictureBoxCircularFotoPerfil.EstiloLineaBorde = System.Drawing.Drawing2D.DashStyle.Solid;
            this.pictureBoxCircularFotoPerfil.Location = new System.Drawing.Point(3, 1);
            this.pictureBoxCircularFotoPerfil.Name = "pictureBoxCircularFotoPerfil";
            this.pictureBoxCircularFotoPerfil.Size = new System.Drawing.Size(36, 36);
            this.pictureBoxCircularFotoPerfil.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBoxCircularFotoPerfil.TabIndex = 5;
            this.pictureBoxCircularFotoPerfil.TabStop = false;
            this.pictureBoxCircularFotoPerfil.TamañoBorde = 2;
            // 
            // lblNombreApellidoUsuario
            // 
            this.lblNombreApellidoUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNombreApellidoUsuario.AutoSize = true;
            this.lblNombreApellidoUsuario.Font = new System.Drawing.Font("Quicksand SemiBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreApellidoUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(53)))), ((int)(((byte)(53)))));
            this.lblNombreApellidoUsuario.Location = new System.Drawing.Point(45, 7);
            this.lblNombreApellidoUsuario.Name = "lblNombreApellidoUsuario";
            this.lblNombreApellidoUsuario.Size = new System.Drawing.Size(137, 24);
            this.lblNombreApellidoUsuario.TabIndex = 4;
            this.lblNombreApellidoUsuario.Text = "Christian Barrios";
            this.lblNombreApellidoUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelContenedorVistas
            // 
            this.panelContenedorVistas.BackColor = System.Drawing.Color.Transparent;
            this.panelContenedorVistas.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelContenedorVistas.Location = new System.Drawing.Point(209, 106);
            this.panelContenedorVistas.Margin = new System.Windows.Forms.Padding(0);
            this.panelContenedorVistas.Name = "panelContenedorVistas";
            this.panelContenedorVistas.Size = new System.Drawing.Size(1086, 609);
            this.panelContenedorVistas.TabIndex = 0;
            this.panelContenedorVistas.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelContenedorVistas_MouseClick);
            // 
            // timerAcordeonServicios
            // 
            this.timerAcordeonServicios.Interval = 1;
            this.timerAcordeonServicios.Tick += new System.EventHandler(this.timerAcordeonServicios_Tick_1);
            // 
            // timerMenuPerfil
            // 
            this.timerMenuPerfil.Enabled = true;
            this.timerMenuPerfil.Interval = 10;
            this.timerMenuPerfil.Tick += new System.EventHandler(this.timerMenuPerfil_Tick);
            // 
            // timerFadeIn
            // 
            this.timerFadeIn.Interval = 5;
            this.timerFadeIn.Tick += new System.EventHandler(this.timerFadeIn_Tick);
            // 
            // timerFadeOut
            // 
            this.timerFadeOut.Interval = 5;
            this.timerFadeOut.Tick += new System.EventHandler(this.timerFadeOut_Tick);
            // 
            // panelBtnMinimizar
            // 
            this.panelBtnMinimizar.BackColor = System.Drawing.Color.White;
            this.panelBtnMinimizar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelBtnMinimizar.BackgroundImage")));
            this.panelBtnMinimizar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.panelBtnMinimizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelBtnMinimizar.Location = new System.Drawing.Point(1204, 12);
            this.panelBtnMinimizar.Name = "panelBtnMinimizar";
            this.panelBtnMinimizar.Size = new System.Drawing.Size(32, 32);
            this.panelBtnMinimizar.TabIndex = 4;
            this.panelBtnMinimizar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelBtnMinimizar_MouseClick);
            // 
            // panelBtnCerrar
            // 
            this.panelBtnCerrar.BackColor = System.Drawing.Color.White;
            this.panelBtnCerrar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelBtnCerrar.BackgroundImage")));
            this.panelBtnCerrar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.panelBtnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelBtnCerrar.Location = new System.Drawing.Point(1236, 12);
            this.panelBtnCerrar.Name = "panelBtnCerrar";
            this.panelBtnCerrar.Size = new System.Drawing.Size(32, 32);
            this.panelBtnCerrar.TabIndex = 2;
            this.panelBtnCerrar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelBtnCerrar_MouseClick_1);
            // 
            // textBoxBordesRedondeadosBuscar
            // 
            this.textBoxBordesRedondeadosBuscar.BackColor = System.Drawing.Color.White;
            this.textBoxBordesRedondeadosBuscar.Busqueda = "";
            this.textBoxBordesRedondeadosBuscar.Location = new System.Drawing.Point(482, 49);
            this.textBoxBordesRedondeadosBuscar.Name = "textBoxBordesRedondeadosBuscar";
            this.textBoxBordesRedondeadosBuscar.Size = new System.Drawing.Size(305, 36);
            this.textBoxBordesRedondeadosBuscar.TabIndex = 84;
            // 
            // botonRedondeadosCarrito
            // 
            this.botonRedondeadosCarrito.BackColor = System.Drawing.Color.Transparent;
            this.botonRedondeadosCarrito.BackgroundColor = System.Drawing.Color.Transparent;
            this.botonRedondeadosCarrito.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.botonRedondeadosCarrito.ColorBorde = System.Drawing.Color.PaleVioletRed;
            this.botonRedondeadosCarrito.FlatAppearance.BorderSize = 0;
            this.botonRedondeadosCarrito.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonRedondeadosCarrito.ForeColor = System.Drawing.Color.Transparent;
            this.botonRedondeadosCarrito.Icono = null;
            this.botonRedondeadosCarrito.Image = ((System.Drawing.Image)(resources.GetObject("botonRedondeadosCarrito.Image")));
            this.botonRedondeadosCarrito.Location = new System.Drawing.Point(989, 64);
            this.botonRedondeadosCarrito.Name = "botonRedondeadosCarrito";
            this.botonRedondeadosCarrito.RadioBorde = 38;
            this.botonRedondeadosCarrito.Size = new System.Drawing.Size(38, 38);
            this.botonRedondeadosCarrito.TabIndex = 82;
            this.botonRedondeadosCarrito.TamañoBorde = 0;
            this.botonRedondeadosCarrito.TextColor = System.Drawing.Color.Transparent;
            this.botonRedondeadosCarrito.UseVisualStyleBackColor = false;
            this.botonRedondeadosCarrito.MouseClick += new System.Windows.Forms.MouseEventHandler(this.botonRedondeadosCarrito_MouseClick);
            // 
            // pictureBoxCircularLogo
            // 
            this.pictureBoxCircularLogo.AnguloGradiente = 50F;
            this.pictureBoxCircularLogo.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxCircularLogo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBoxCircularLogo.BackgroundImage")));
            this.pictureBoxCircularLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pictureBoxCircularLogo.ColorBorde = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(148)))), ((int)(((byte)(231)))));
            this.pictureBoxCircularLogo.ColorBorde2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(160)))), ((int)(((byte)(117)))));
            this.pictureBoxCircularLogo.EstiloCapBorde = System.Drawing.Drawing2D.DashCap.Flat;
            this.pictureBoxCircularLogo.EstiloLineaBorde = System.Drawing.Drawing2D.DashStyle.DashDot;
            this.pictureBoxCircularLogo.Location = new System.Drawing.Point(46, 68);
            this.pictureBoxCircularLogo.Name = "pictureBoxCircularLogo";
            this.pictureBoxCircularLogo.Size = new System.Drawing.Size(109, 109);
            this.pictureBoxCircularLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBoxCircularLogo.TabIndex = 1;
            this.pictureBoxCircularLogo.TabStop = false;
            this.pictureBoxCircularLogo.TamañoBorde = 3;
            // 
            // panelGradienteContenedorOpciones
            // 
            this.panelGradienteContenedorOpciones.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelGradienteContenedorOpciones.Angulo = 80F;
            this.panelGradienteContenedorOpciones.BackColor = System.Drawing.Color.White;
            this.panelGradienteContenedorOpciones.ColorAbajo = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(163)))), ((int)(((byte)(217)))));
            this.panelGradienteContenedorOpciones.ColorArriba = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            this.panelGradienteContenedorOpciones.Controls.Add(this.iconBtnPlazas);
            this.panelGradienteContenedorOpciones.Controls.Add(this.iconBtnEstadisticas);
            this.panelGradienteContenedorOpciones.Controls.Add(this.iconBtnFacturacion);
            this.panelGradienteContenedorOpciones.Controls.Add(this.flowLayoutPanelAcordeonServicios);
            this.panelGradienteContenedorOpciones.Controls.Add(this.iconBtnClientes);
            this.panelGradienteContenedorOpciones.Controls.Add(this.iconBtnVehiculos);
            this.panelGradienteContenedorOpciones.Controls.Add(this.iconBtnUsuarios);
            this.panelGradienteContenedorOpciones.Controls.Add(this.iconBtnHome);
            this.panelGradienteContenedorOpciones.Controls.Add(this.iconBtnHistorico);
            this.panelGradienteContenedorOpciones.Controls.Add(this.panelGradiente1);
            this.panelGradienteContenedorOpciones.Controls.Add(this.lblRol);
            this.panelGradienteContenedorOpciones.Location = new System.Drawing.Point(-23, 105);
            this.panelGradienteContenedorOpciones.Name = "panelGradienteContenedorOpciones";
            this.panelGradienteContenedorOpciones.Size = new System.Drawing.Size(235, 630);
            this.panelGradienteContenedorOpciones.TabIndex = 1;
            this.panelGradienteContenedorOpciones.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelGradienteContenedorOpciones_MouseClick);
            // 
            // iconBtnPlazas
            // 
            this.iconBtnPlazas.BackColor = System.Drawing.Color.Transparent;
            this.iconBtnPlazas.FlatAppearance.BorderSize = 0;
            this.iconBtnPlazas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnPlazas.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconBtnPlazas.ForeColor = System.Drawing.Color.White;
            this.iconBtnPlazas.IconChar = FontAwesome.Sharp.IconChar.Parking;
            this.iconBtnPlazas.IconColor = System.Drawing.Color.White;
            this.iconBtnPlazas.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconBtnPlazas.IconSize = 24;
            this.iconBtnPlazas.Location = new System.Drawing.Point(19, 337);
            this.iconBtnPlazas.Name = "iconBtnPlazas";
            this.iconBtnPlazas.Padding = new System.Windows.Forms.Padding(9, 2, 0, 0);
            this.iconBtnPlazas.Size = new System.Drawing.Size(196, 34);
            this.iconBtnPlazas.TabIndex = 25;
            this.iconBtnPlazas.Text = "Plazas";
            this.iconBtnPlazas.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.iconBtnPlazas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconBtnPlazas.UseVisualStyleBackColor = false;
            this.iconBtnPlazas.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnPlazas_MouseClick);
            this.iconBtnPlazas.MouseEnter += new System.EventHandler(this.iconButtonPlazas_MouseEnter);
            this.iconBtnPlazas.MouseLeave += new System.EventHandler(this.iconButtonPlazas_MouseLeave);
            // 
            // iconBtnEstadisticas
            // 
            this.iconBtnEstadisticas.BackColor = System.Drawing.Color.Transparent;
            this.iconBtnEstadisticas.FlatAppearance.BorderSize = 0;
            this.iconBtnEstadisticas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnEstadisticas.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold);
            this.iconBtnEstadisticas.ForeColor = System.Drawing.Color.White;
            this.iconBtnEstadisticas.IconChar = FontAwesome.Sharp.IconChar.SquarePollVertical;
            this.iconBtnEstadisticas.IconColor = System.Drawing.Color.White;
            this.iconBtnEstadisticas.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconBtnEstadisticas.IconSize = 23;
            this.iconBtnEstadisticas.Location = new System.Drawing.Point(19, 457);
            this.iconBtnEstadisticas.Name = "iconBtnEstadisticas";
            this.iconBtnEstadisticas.Padding = new System.Windows.Forms.Padding(21, 2, 0, 0);
            this.iconBtnEstadisticas.Size = new System.Drawing.Size(196, 34);
            this.iconBtnEstadisticas.TabIndex = 24;
            this.iconBtnEstadisticas.Text = "Estadísticas";
            this.iconBtnEstadisticas.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.iconBtnEstadisticas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconBtnEstadisticas.UseVisualStyleBackColor = false;
            this.iconBtnEstadisticas.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconButtonEstadisticas_MouseClick);
            this.iconBtnEstadisticas.MouseEnter += new System.EventHandler(this.iconButtonEstadisticas_MouseEnter_1);
            this.iconBtnEstadisticas.MouseLeave += new System.EventHandler(this.iconButtonEstadisticas_MouseLeave_1);
            // 
            // iconBtnFacturacion
            // 
            this.iconBtnFacturacion.BackColor = System.Drawing.Color.Transparent;
            this.iconBtnFacturacion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.iconBtnFacturacion.FlatAppearance.BorderSize = 0;
            this.iconBtnFacturacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnFacturacion.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold);
            this.iconBtnFacturacion.ForeColor = System.Drawing.Color.White;
            this.iconBtnFacturacion.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar;
            this.iconBtnFacturacion.IconColor = System.Drawing.Color.White;
            this.iconBtnFacturacion.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconBtnFacturacion.IconSize = 22;
            this.iconBtnFacturacion.Location = new System.Drawing.Point(19, 377);
            this.iconBtnFacturacion.Margin = new System.Windows.Forms.Padding(0);
            this.iconBtnFacturacion.Name = "iconBtnFacturacion";
            this.iconBtnFacturacion.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.iconBtnFacturacion.Size = new System.Drawing.Size(196, 34);
            this.iconBtnFacturacion.TabIndex = 14;
            this.iconBtnFacturacion.Text = "Facturación";
            this.iconBtnFacturacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconBtnFacturacion.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconBtnFacturacion.UseVisualStyleBackColor = false;
            this.iconBtnFacturacion.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconButtonFacturacion_MouseClick);
            this.iconBtnFacturacion.MouseEnter += new System.EventHandler(this.iconButtonFacturacion_MouseEnter);
            this.iconBtnFacturacion.MouseLeave += new System.EventHandler(this.iconButtonFacturacion_MouseLeave);
            // 
            // flowLayoutPanelAcordeonServicios
            // 
            this.flowLayoutPanelAcordeonServicios.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanelAcordeonServicios.Controls.Add(this.iconBtnServicios);
            this.flowLayoutPanelAcordeonServicios.Controls.Add(this.iconBtnServiciosGenerales);
            this.flowLayoutPanelAcordeonServicios.Controls.Add(this.iconBtnServiciosNeumaticos);
            this.flowLayoutPanelAcordeonServicios.Location = new System.Drawing.Point(19, 217);
            this.flowLayoutPanelAcordeonServicios.MaximumSize = new System.Drawing.Size(196, 118);
            this.flowLayoutPanelAcordeonServicios.MinimumSize = new System.Drawing.Size(196, 34);
            this.flowLayoutPanelAcordeonServicios.Name = "flowLayoutPanelAcordeonServicios";
            this.flowLayoutPanelAcordeonServicios.Size = new System.Drawing.Size(196, 34);
            this.flowLayoutPanelAcordeonServicios.TabIndex = 22;
            // 
            // iconBtnServicios
            // 
            this.iconBtnServicios.BackColor = System.Drawing.Color.Transparent;
            this.iconBtnServicios.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.iconBtnServicios.FlatAppearance.BorderSize = 0;
            this.iconBtnServicios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnServicios.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold);
            this.iconBtnServicios.ForeColor = System.Drawing.Color.White;
            this.iconBtnServicios.IconChar = FontAwesome.Sharp.IconChar.SquarePollHorizontal;
            this.iconBtnServicios.IconColor = System.Drawing.Color.White;
            this.iconBtnServicios.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconBtnServicios.IconSize = 22;
            this.iconBtnServicios.Location = new System.Drawing.Point(0, 0);
            this.iconBtnServicios.Margin = new System.Windows.Forms.Padding(0);
            this.iconBtnServicios.Name = "iconBtnServicios";
            this.iconBtnServicios.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.iconBtnServicios.Size = new System.Drawing.Size(196, 34);
            this.iconBtnServicios.TabIndex = 14;
            this.iconBtnServicios.Text = "Servicios";
            this.iconBtnServicios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconBtnServicios.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconBtnServicios.UseVisualStyleBackColor = false;
            this.iconBtnServicios.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnServicios_MouseClick);
            this.iconBtnServicios.MouseEnter += new System.EventHandler(this.iconBtnServicios_MouseEnter);
            this.iconBtnServicios.MouseLeave += new System.EventHandler(this.iconBtnServicios_MouseLeave);
            // 
            // iconBtnServiciosGenerales
            // 
            this.iconBtnServiciosGenerales.BackColor = System.Drawing.Color.Transparent;
            this.iconBtnServiciosGenerales.FlatAppearance.BorderSize = 0;
            this.iconBtnServiciosGenerales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnServiciosGenerales.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconBtnServiciosGenerales.ForeColor = System.Drawing.Color.White;
            this.iconBtnServiciosGenerales.IconChar = FontAwesome.Sharp.IconChar.ScrewdriverWrench;
            this.iconBtnServiciosGenerales.IconColor = System.Drawing.Color.White;
            this.iconBtnServiciosGenerales.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconBtnServiciosGenerales.IconSize = 20;
            this.iconBtnServiciosGenerales.Location = new System.Drawing.Point(0, 40);
            this.iconBtnServiciosGenerales.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.iconBtnServiciosGenerales.Name = "iconBtnServiciosGenerales";
            this.iconBtnServiciosGenerales.Padding = new System.Windows.Forms.Padding(40, 0, 0, 0);
            this.iconBtnServiciosGenerales.Size = new System.Drawing.Size(196, 34);
            this.iconBtnServiciosGenerales.TabIndex = 14;
            this.iconBtnServiciosGenerales.Text = "Generales";
            this.iconBtnServiciosGenerales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconBtnServiciosGenerales.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconBtnServiciosGenerales.UseVisualStyleBackColor = false;
            this.iconBtnServiciosGenerales.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconButtonServiciosGenerales_MouseClick);
            this.iconBtnServiciosGenerales.MouseEnter += new System.EventHandler(this.iconButton2_MouseEnter);
            this.iconBtnServiciosGenerales.MouseLeave += new System.EventHandler(this.iconButtonServiciosGenerales_MouseLeave);
            // 
            // iconBtnServiciosNeumaticos
            // 
            this.iconBtnServiciosNeumaticos.BackColor = System.Drawing.Color.Transparent;
            this.iconBtnServiciosNeumaticos.FlatAppearance.BorderSize = 0;
            this.iconBtnServiciosNeumaticos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnServiciosNeumaticos.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconBtnServiciosNeumaticos.ForeColor = System.Drawing.Color.White;
            this.iconBtnServiciosNeumaticos.IconChar = FontAwesome.Sharp.IconChar.FutbolBall;
            this.iconBtnServiciosNeumaticos.IconColor = System.Drawing.Color.White;
            this.iconBtnServiciosNeumaticos.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconBtnServiciosNeumaticos.IconSize = 20;
            this.iconBtnServiciosNeumaticos.Location = new System.Drawing.Point(0, 80);
            this.iconBtnServiciosNeumaticos.Margin = new System.Windows.Forms.Padding(0, 6, 3, 3);
            this.iconBtnServiciosNeumaticos.Name = "iconBtnServiciosNeumaticos";
            this.iconBtnServiciosNeumaticos.Padding = new System.Windows.Forms.Padding(45, 0, 0, 0);
            this.iconBtnServiciosNeumaticos.Size = new System.Drawing.Size(196, 34);
            this.iconBtnServiciosNeumaticos.TabIndex = 14;
            this.iconBtnServiciosNeumaticos.Text = "Neumáticos";
            this.iconBtnServiciosNeumaticos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconBtnServiciosNeumaticos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconBtnServiciosNeumaticos.UseVisualStyleBackColor = false;
            this.iconBtnServiciosNeumaticos.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconButtonServiciosNeumaticos_MouseClick);
            this.iconBtnServiciosNeumaticos.MouseEnter += new System.EventHandler(this.iconButtonServiciosNeumaticos_MouseEnter);
            this.iconBtnServiciosNeumaticos.MouseLeave += new System.EventHandler(this.iconButtonServiciosNeumaticos_MouseLeave);
            // 
            // iconBtnClientes
            // 
            this.iconBtnClientes.BackColor = System.Drawing.Color.Transparent;
            this.iconBtnClientes.FlatAppearance.BorderSize = 0;
            this.iconBtnClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnClientes.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconBtnClientes.ForeColor = System.Drawing.Color.White;
            this.iconBtnClientes.IconChar = FontAwesome.Sharp.IconChar.UserTie;
            this.iconBtnClientes.IconColor = System.Drawing.Color.White;
            this.iconBtnClientes.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconBtnClientes.IconSize = 22;
            this.iconBtnClientes.Location = new System.Drawing.Point(19, 257);
            this.iconBtnClientes.Name = "iconBtnClientes";
            this.iconBtnClientes.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.iconBtnClientes.Size = new System.Drawing.Size(196, 34);
            this.iconBtnClientes.TabIndex = 16;
            this.iconBtnClientes.Text = "Clientes";
            this.iconBtnClientes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconBtnClientes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconBtnClientes.UseVisualStyleBackColor = false;
            this.iconBtnClientes.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnClientes_MouseClick_1);
            this.iconBtnClientes.MouseEnter += new System.EventHandler(this.iconBtnClientes_MouseEnter);
            this.iconBtnClientes.MouseLeave += new System.EventHandler(this.iconBtnClientes_MouseLeave);
            // 
            // iconBtnVehiculos
            // 
            this.iconBtnVehiculos.BackColor = System.Drawing.Color.Transparent;
            this.iconBtnVehiculos.FlatAppearance.BorderSize = 0;
            this.iconBtnVehiculos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnVehiculos.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold);
            this.iconBtnVehiculos.ForeColor = System.Drawing.Color.White;
            this.iconBtnVehiculos.IconChar = FontAwesome.Sharp.IconChar.Car;
            this.iconBtnVehiculos.IconColor = System.Drawing.Color.White;
            this.iconBtnVehiculos.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconBtnVehiculos.IconSize = 22;
            this.iconBtnVehiculos.Location = new System.Drawing.Point(19, 297);
            this.iconBtnVehiculos.Name = "iconBtnVehiculos";
            this.iconBtnVehiculos.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.iconBtnVehiculos.Size = new System.Drawing.Size(196, 34);
            this.iconBtnVehiculos.TabIndex = 13;
            this.iconBtnVehiculos.Text = "Vehículos";
            this.iconBtnVehiculos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconBtnVehiculos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconBtnVehiculos.UseVisualStyleBackColor = false;
            this.iconBtnVehiculos.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnVehiculos_MouseClick);
            this.iconBtnVehiculos.MouseEnter += new System.EventHandler(this.iconBtnVehiculos_MouseEnter);
            this.iconBtnVehiculos.MouseLeave += new System.EventHandler(this.iconBtnVehiculos_MouseLeave);
            // 
            // iconBtnUsuarios
            // 
            this.iconBtnUsuarios.BackColor = System.Drawing.Color.Transparent;
            this.iconBtnUsuarios.FlatAppearance.BorderSize = 0;
            this.iconBtnUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnUsuarios.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold);
            this.iconBtnUsuarios.ForeColor = System.Drawing.Color.White;
            this.iconBtnUsuarios.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            this.iconBtnUsuarios.IconColor = System.Drawing.Color.White;
            this.iconBtnUsuarios.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconBtnUsuarios.IconSize = 24;
            this.iconBtnUsuarios.Location = new System.Drawing.Point(19, 177);
            this.iconBtnUsuarios.Name = "iconBtnUsuarios";
            this.iconBtnUsuarios.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.iconBtnUsuarios.Size = new System.Drawing.Size(196, 34);
            this.iconBtnUsuarios.TabIndex = 12;
            this.iconBtnUsuarios.Text = "Usuarios";
            this.iconBtnUsuarios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconBtnUsuarios.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconBtnUsuarios.UseVisualStyleBackColor = false;
            this.iconBtnUsuarios.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnUsuarios_MouseClick);
            this.iconBtnUsuarios.MouseEnter += new System.EventHandler(this.iconBtnUsuarios_MouseEnter);
            this.iconBtnUsuarios.MouseLeave += new System.EventHandler(this.iconBtnUsuarios_MouseLeave);
            // 
            // iconBtnHome
            // 
            this.iconBtnHome.BackColor = System.Drawing.Color.Transparent;
            this.iconBtnHome.FlatAppearance.BorderSize = 0;
            this.iconBtnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnHome.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconBtnHome.ForeColor = System.Drawing.Color.White;
            this.iconBtnHome.IconChar = FontAwesome.Sharp.IconChar.House;
            this.iconBtnHome.IconColor = System.Drawing.Color.White;
            this.iconBtnHome.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconBtnHome.IconSize = 22;
            this.iconBtnHome.Location = new System.Drawing.Point(19, 137);
            this.iconBtnHome.Name = "iconBtnHome";
            this.iconBtnHome.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.iconBtnHome.Size = new System.Drawing.Size(196, 34);
            this.iconBtnHome.TabIndex = 7;
            this.iconBtnHome.Text = "Home";
            this.iconBtnHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconBtnHome.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconBtnHome.UseVisualStyleBackColor = false;
            this.iconBtnHome.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnHome_MouseClick);
            this.iconBtnHome.MouseEnter += new System.EventHandler(this.iconBtnHome_MouseEnter);
            this.iconBtnHome.MouseLeave += new System.EventHandler(this.iconBtnHome_MouseLeave);
            // 
            // iconBtnHistorico
            // 
            this.iconBtnHistorico.BackColor = System.Drawing.Color.Transparent;
            this.iconBtnHistorico.FlatAppearance.BorderSize = 0;
            this.iconBtnHistorico.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconBtnHistorico.Font = new System.Drawing.Font("Quicksand", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconBtnHistorico.ForeColor = System.Drawing.Color.White;
            this.iconBtnHistorico.IconChar = FontAwesome.Sharp.IconChar.ClockFour;
            this.iconBtnHistorico.IconColor = System.Drawing.Color.White;
            this.iconBtnHistorico.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconBtnHistorico.IconSize = 24;
            this.iconBtnHistorico.Location = new System.Drawing.Point(19, 417);
            this.iconBtnHistorico.Name = "iconBtnHistorico";
            this.iconBtnHistorico.Padding = new System.Windows.Forms.Padding(16, 1, 0, 0);
            this.iconBtnHistorico.Size = new System.Drawing.Size(196, 34);
            this.iconBtnHistorico.TabIndex = 19;
            this.iconBtnHistorico.Text = "Históricos";
            this.iconBtnHistorico.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.iconBtnHistorico.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconBtnHistorico.UseVisualStyleBackColor = false;
            this.iconBtnHistorico.MouseClick += new System.Windows.Forms.MouseEventHandler(this.iconBtnHistorico_MouseClick);
            this.iconBtnHistorico.MouseEnter += new System.EventHandler(this.iconButtonHistorico_MouseEnter);
            this.iconBtnHistorico.MouseLeave += new System.EventHandler(this.iconButtonHistorico_MouseLeave);
            // 
            // panelGradiente1
            // 
            this.panelGradiente1.Angulo = 10F;
            this.panelGradiente1.ColorAbajo = System.Drawing.Color.White;
            this.panelGradiente1.ColorArriba = System.Drawing.SystemColors.Control;
            this.panelGradiente1.Location = new System.Drawing.Point(45, 118);
            this.panelGradiente1.Name = "panelGradiente1";
            this.panelGradiente1.Size = new System.Drawing.Size(170, 1);
            this.panelGradiente1.TabIndex = 1;
            // 
            // lblRol
            // 
            this.lblRol.AutoSize = true;
            this.lblRol.BackColor = System.Drawing.Color.Transparent;
            this.lblRol.Font = new System.Drawing.Font("Quicksand SemiBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRol.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblRol.Location = new System.Drawing.Point(57, 85);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(147, 24);
            this.lblRol.TabIndex = 0;
            this.lblRol.Text = "Rol de Empleados";
            this.lblRol.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ppCarrito1
            // 
            this.ppCarrito1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(132)))), ((int)(((byte)(153)))));
            this.ppCarrito1.Location = new System.Drawing.Point(901, 102);
            this.ppCarrito1.MatriculaCarrito = "";
            this.ppCarrito1.Name = "ppCarrito1";
            this.ppCarrito1.PrecioTotal = 200;
            this.ppCarrito1.Size = new System.Drawing.Size(215, 574);
            this.ppCarrito1.TabIndex = 85;
            // 
            // AIO_Parking_Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 715);
            this.ControlBox = false;
            this.Controls.Add(this.ppCarrito1);
            this.Controls.Add(this.textBoxBordesRedondeadosBuscar);
            this.Controls.Add(this.botonRedondeadosCarrito);
            this.Controls.Add(this.pictureBoxCircularLogo);
            this.Controls.Add(this.panelGradienteContenedorOpciones);
            this.Controls.Add(this.panelContenedorPerfil);
            this.Controls.Add(this.panelBtnMinimizar);
            this.Controls.Add(this.panelBtnCerrar);
            this.Controls.Add(this.panelContenedorVistas);
            this.DisplayHeader = false;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AIO_Parking_Principal";
            this.Opacity = 0D;
            this.Padding = new System.Windows.Forms.Padding(0, 30, 0, 0);
            this.Resizable = false;
            this.ShadowType = MetroFramework.Forms.MetroForm.MetroFormShadowType.None;
            this.Style = MetroFramework.MetroColorStyle.White;
            this.Theme = MetroFramework.MetroThemeStyle.Light;
            this.TransparencyKey = System.Drawing.Color.Teal;
            this.Load += new System.EventHandler(this.AIO_Parking_Principal_Load);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.AIO_Parking_Principal_MouseClick);
            this.Resize += new System.EventHandler(this.AIO_Parking_Principal_Resize);
            this.panelContenedorPerfil.ResumeLayout(false);
            this.panelContenedorPerfil.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCircularFotoPerfil)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCircularLogo)).EndInit();
            this.panelGradienteContenedorOpciones.ResumeLayout(false);
            this.panelGradienteContenedorOpciones.PerformLayout();
            this.flowLayoutPanelAcordeonServicios.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private PanelGradiente panelGradienteContenedorOpciones;
        private System.Windows.Forms.Panel panelBtnCerrar;
        private System.Windows.Forms.Panel panelBtnMinimizar;
        private PictureBoxCircular pictureBoxCircularLogo;
        private System.Windows.Forms.Label lblRol;
        private PanelGradiente panelGradiente1;
        private PictureBoxCircular pictureBoxCircularFotoPerfil;
        private System.Windows.Forms.Label lblNombreApellidoUsuario;
        private FontAwesome.Sharp.IconButton iconBtnHome;
        private FontAwesome.Sharp.IconButton iconBtnUsuarios;
        private FontAwesome.Sharp.IconButton iconBtnVehiculos;
        private FontAwesome.Sharp.IconButton iconBtnClientes;
        private FontAwesome.Sharp.IconButton iconBtnHistorico;
        private System.Windows.Forms.Panel panelContenedorVistas;
        private BotonRedondeados botonRedondeadosMenuPerfil;
        private FontAwesome.Sharp.IconButton iconBtnFacturacion;
        private System.Windows.Forms.Timer timerAcordeonServicios;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelAcordeonServicios;
        private FontAwesome.Sharp.IconButton iconBtnServicios;
        private FontAwesome.Sharp.IconButton iconBtnServiciosGenerales;
        private FontAwesome.Sharp.IconButton iconBtnServiciosNeumaticos;
        public System.Windows.Forms.Panel panelContenedorPerfil;
        private System.Windows.Forms.Timer timerMenuPerfil;
        private System.Windows.Forms.Timer timerFadeIn;
        private System.Windows.Forms.Timer timerFadeOut;
        private FontAwesome.Sharp.IconButton iconBtnEstadisticas;
        private FontAwesome.Sharp.IconButton iconBtnPlazas;
        private BotonRedondeados botonRedondeadosCarrito;
        private ControlUsuarios.PPBarraBusqueda.PPBarraBusqueda textBoxBordesRedondeadosBuscar;
        private ControlUsuarios.Carrito.PPCarrito ppCarrito1;
    }
}