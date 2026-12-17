namespace AIO_Parking.GUI
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.lblBienvenido = new System.Windows.Forms.Label();
            this.lblIniciaSesion = new System.Windows.Forms.Label();
            this.panelContenedorUsuario = new System.Windows.Forms.Panel();
            this.richTextBoxNombreUsuario = new System.Windows.Forms.RichTextBox();
            this.panelIconoUsuario = new System.Windows.Forms.Panel();
            this.panelPassword = new System.Windows.Forms.Panel();
            this.richTextBoxContrasenia = new AIO_Parking.GUI.controles.TextBoxBordesRedondeados();
            this.panelIconoContraseña = new System.Windows.Forms.Panel();
            this.panelContenedorMostrarContraseña = new System.Windows.Forms.Panel();
            this.lblMostrarContraseña = new System.Windows.Forms.Label();
            this.checkBoxMostrarOcultarContraseña = new System.Windows.Forms.CheckBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorker3 = new System.ComponentModel.BackgroundWorker();
            this.panelContenedorCarrusel = new System.Windows.Forms.Panel();
            this.panelSombreadoCarrusel = new System.Windows.Forms.Panel();
            this.panelContenedorCarruselBlanco = new System.Windows.Forms.Panel();
            this.textBoxDescripcionCarrusel = new System.Windows.Forms.TextBox();
            this.carruselPictureBox = new System.Windows.Forms.PictureBox();
            this.ContenedorBtnCarrusel = new System.Windows.Forms.Panel();
            this.pictureBoxBotonesCarrusel6 = new System.Windows.Forms.PictureBox();
            this.pictureBoxBotonesCarrusel5 = new System.Windows.Forms.PictureBox();
            this.pictureBoxBotonesCarrusel4 = new System.Windows.Forms.PictureBox();
            this.pictureBoxBotonesCarrusel3 = new System.Windows.Forms.PictureBox();
            this.pictureBoxBotonesCarrusel2 = new System.Windows.Forms.PictureBox();
            this.pictureBoxBotonesCarrusel1 = new System.Windows.Forms.PictureBox();
            this.panelBtnMinimizar = new System.Windows.Forms.Panel();
            this.panelBtnCerrar = new System.Windows.Forms.Panel();
            this.timerFadeIn = new System.Windows.Forms.Timer(this.components);
            this.timerFadeOut = new System.Windows.Forms.Timer(this.components);
            this.btnRedondeadoIngresar = new AIO_Parking.GUI.BotonRedondeados();
            this.PanelGradienteSubrayadoBienvenido = new AIO_Parking.GUI.PanelGradiente();
            this.panelContenedorUsuario.SuspendLayout();
            this.panelPassword.SuspendLayout();
            this.panelContenedorMostrarContraseña.SuspendLayout();
            this.panelContenedorCarrusel.SuspendLayout();
            this.panelSombreadoCarrusel.SuspendLayout();
            this.panelContenedorCarruselBlanco.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.carruselPictureBox)).BeginInit();
            this.ContenedorBtnCarrusel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBotonesCarrusel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBotonesCarrusel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBotonesCarrusel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBotonesCarrusel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBotonesCarrusel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBotonesCarrusel1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBienvenido
            // 
            resources.ApplyResources(this.lblBienvenido, "lblBienvenido");
            this.lblBienvenido.Name = "lblBienvenido";
            // 
            // lblIniciaSesion
            // 
            resources.ApplyResources(this.lblIniciaSesion, "lblIniciaSesion");
            this.lblIniciaSesion.Name = "lblIniciaSesion";
            // 
            // panelContenedorUsuario
            // 
            this.panelContenedorUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(223)))), ((int)(((byte)(231)))));
            this.panelContenedorUsuario.Controls.Add(this.richTextBoxNombreUsuario);
            this.panelContenedorUsuario.Controls.Add(this.panelIconoUsuario);
            resources.ApplyResources(this.panelContenedorUsuario, "panelContenedorUsuario");
            this.panelContenedorUsuario.Name = "panelContenedorUsuario";
            // 
            // richTextBoxNombreUsuario
            // 
            this.richTextBoxNombreUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(223)))), ((int)(((byte)(231)))));
            this.richTextBoxNombreUsuario.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.richTextBoxNombreUsuario, "richTextBoxNombreUsuario");
            this.richTextBoxNombreUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(72)))), ((int)(((byte)(72)))));
            this.richTextBoxNombreUsuario.Name = "richTextBoxNombreUsuario";
            this.richTextBoxNombreUsuario.MouseClick += new System.Windows.Forms.MouseEventHandler(this.richTextBoxNombreUsuario_MouseClick);
            this.richTextBoxNombreUsuario.Enter += new System.EventHandler(this.richTextBoxNombreUsuario_Enter);
            this.richTextBoxNombreUsuario.KeyDown += new System.Windows.Forms.KeyEventHandler(this.richTextBoxNombreUsuario_KeyDown);
            // 
            // panelIconoUsuario
            // 
            resources.ApplyResources(this.panelIconoUsuario, "panelIconoUsuario");
            this.panelIconoUsuario.Name = "panelIconoUsuario";
            // 
            // panelPassword
            // 
            this.panelPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(223)))), ((int)(((byte)(231)))));
            this.panelPassword.Controls.Add(this.richTextBoxContrasenia);
            this.panelPassword.Controls.Add(this.panelIconoContraseña);
            resources.ApplyResources(this.panelPassword, "panelPassword");
            this.panelPassword.Name = "panelPassword";
            // 
            // richTextBoxContrasenia
            // 
            this.richTextBoxContrasenia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(223)))), ((int)(((byte)(231)))));
            this.richTextBoxContrasenia.BordeFocusColor = System.Drawing.Color.HotPink;
            this.richTextBoxContrasenia.ColorBorde = System.Drawing.Color.Transparent;
            this.richTextBoxContrasenia.EstiloLinea = false;
            resources.ApplyResources(this.richTextBoxContrasenia, "richTextBoxContrasenia");
            this.richTextBoxContrasenia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(72)))), ((int)(((byte)(72)))));
            this.richTextBoxContrasenia.MarcadorPosicionColor = System.Drawing.Color.DarkGray;
            this.richTextBoxContrasenia.MarcadorPosicionTexto = "";
            this.richTextBoxContrasenia.Multilinea = false;
            this.richTextBoxContrasenia.Name = "richTextBoxContrasenia";
            this.richTextBoxContrasenia.PasswordChar = false;
            this.richTextBoxContrasenia.RadioBorde = 0;
            this.richTextBoxContrasenia.TamañoBorde = 0;
            this.richTextBoxContrasenia.Textos = "Ingrese su Contraseña";
            this.richTextBoxContrasenia.Enter += new System.EventHandler(this.richTextBoxContrasenia_Enter);
            this.richTextBoxContrasenia.KeyDown += new System.Windows.Forms.KeyEventHandler(this.richTextBoxContrasenia_KeyDown);
            this.richTextBoxContrasenia.MouseClick += new System.Windows.Forms.MouseEventHandler(this.richTextBoxContrasenia_MouseClick_1);
            // 
            // panelIconoContraseña
            // 
            resources.ApplyResources(this.panelIconoContraseña, "panelIconoContraseña");
            this.panelIconoContraseña.Name = "panelIconoContraseña";
            // 
            // panelContenedorMostrarContraseña
            // 
            this.panelContenedorMostrarContraseña.BackColor = System.Drawing.Color.Transparent;
            this.panelContenedorMostrarContraseña.Controls.Add(this.lblMostrarContraseña);
            this.panelContenedorMostrarContraseña.Controls.Add(this.checkBoxMostrarOcultarContraseña);
            resources.ApplyResources(this.panelContenedorMostrarContraseña, "panelContenedorMostrarContraseña");
            this.panelContenedorMostrarContraseña.Name = "panelContenedorMostrarContraseña";
            // 
            // lblMostrarContraseña
            // 
            resources.ApplyResources(this.lblMostrarContraseña, "lblMostrarContraseña");
            this.lblMostrarContraseña.Name = "lblMostrarContraseña";
            // 
            // checkBoxMostrarOcultarContraseña
            // 
            resources.ApplyResources(this.checkBoxMostrarOcultarContraseña, "checkBoxMostrarOcultarContraseña");
            this.checkBoxMostrarOcultarContraseña.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBoxMostrarOcultarContraseña.FlatAppearance.BorderSize = 0;
            this.checkBoxMostrarOcultarContraseña.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.checkBoxMostrarOcultarContraseña.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.checkBoxMostrarOcultarContraseña.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.checkBoxMostrarOcultarContraseña.Image = global::AIO_Parking.Properties.Resources._3;
            this.checkBoxMostrarOcultarContraseña.Name = "checkBoxMostrarOcultarContraseña";
            this.checkBoxMostrarOcultarContraseña.UseVisualStyleBackColor = true;
            this.checkBoxMostrarOcultarContraseña.CheckedChanged += new System.EventHandler(this.chkCheckedCh);
            // 
            // panelContenedorCarrusel
            // 
            resources.ApplyResources(this.panelContenedorCarrusel, "panelContenedorCarrusel");
            this.panelContenedorCarrusel.Controls.Add(this.panelSombreadoCarrusel);
            this.panelContenedorCarrusel.Name = "panelContenedorCarrusel";
            this.panelContenedorCarrusel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelContenedorCarrusel_MouseMove);
            // 
            // panelSombreadoCarrusel
            // 
            this.panelSombreadoCarrusel.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.panelSombreadoCarrusel, "panelSombreadoCarrusel");
            this.panelSombreadoCarrusel.Controls.Add(this.panelContenedorCarruselBlanco);
            this.panelSombreadoCarrusel.Name = "panelSombreadoCarrusel";
            this.panelSombreadoCarrusel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelSombreadoCarrusel_MouseMove);
            // 
            // panelContenedorCarruselBlanco
            // 
            this.panelContenedorCarruselBlanco.BackColor = System.Drawing.Color.White;
            this.panelContenedorCarruselBlanco.Controls.Add(this.textBoxDescripcionCarrusel);
            this.panelContenedorCarruselBlanco.Controls.Add(this.carruselPictureBox);
            this.panelContenedorCarruselBlanco.Controls.Add(this.ContenedorBtnCarrusel);
            resources.ApplyResources(this.panelContenedorCarruselBlanco, "panelContenedorCarruselBlanco");
            this.panelContenedorCarruselBlanco.Name = "panelContenedorCarruselBlanco";
            // 
            // textBoxDescripcionCarrusel
            // 
            this.textBoxDescripcionCarrusel.BackColor = System.Drawing.Color.White;
            this.textBoxDescripcionCarrusel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.textBoxDescripcionCarrusel, "textBoxDescripcionCarrusel");
            this.textBoxDescripcionCarrusel.Name = "textBoxDescripcionCarrusel";
            // 
            // carruselPictureBox
            // 
            this.carruselPictureBox.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.carruselPictureBox, "carruselPictureBox");
            this.carruselPictureBox.Name = "carruselPictureBox";
            this.carruselPictureBox.TabStop = false;
            // 
            // ContenedorBtnCarrusel
            // 
            this.ContenedorBtnCarrusel.BackColor = System.Drawing.Color.Transparent;
            this.ContenedorBtnCarrusel.Controls.Add(this.pictureBoxBotonesCarrusel6);
            this.ContenedorBtnCarrusel.Controls.Add(this.pictureBoxBotonesCarrusel5);
            this.ContenedorBtnCarrusel.Controls.Add(this.pictureBoxBotonesCarrusel4);
            this.ContenedorBtnCarrusel.Controls.Add(this.pictureBoxBotonesCarrusel3);
            this.ContenedorBtnCarrusel.Controls.Add(this.pictureBoxBotonesCarrusel2);
            this.ContenedorBtnCarrusel.Controls.Add(this.pictureBoxBotonesCarrusel1);
            resources.ApplyResources(this.ContenedorBtnCarrusel, "ContenedorBtnCarrusel");
            this.ContenedorBtnCarrusel.Name = "ContenedorBtnCarrusel";
            // 
            // pictureBoxBotonesCarrusel6
            // 
            resources.ApplyResources(this.pictureBoxBotonesCarrusel6, "pictureBoxBotonesCarrusel6");
            this.pictureBoxBotonesCarrusel6.Name = "pictureBoxBotonesCarrusel6";
            this.pictureBoxBotonesCarrusel6.TabStop = false;
            this.pictureBoxBotonesCarrusel6.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBoxBotonesCarrusel6_MouseClick);
            // 
            // pictureBoxBotonesCarrusel5
            // 
            resources.ApplyResources(this.pictureBoxBotonesCarrusel5, "pictureBoxBotonesCarrusel5");
            this.pictureBoxBotonesCarrusel5.Name = "pictureBoxBotonesCarrusel5";
            this.pictureBoxBotonesCarrusel5.TabStop = false;
            this.pictureBoxBotonesCarrusel5.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBoxBotonesCarrusel5_MouseClick);
            // 
            // pictureBoxBotonesCarrusel4
            // 
            resources.ApplyResources(this.pictureBoxBotonesCarrusel4, "pictureBoxBotonesCarrusel4");
            this.pictureBoxBotonesCarrusel4.Name = "pictureBoxBotonesCarrusel4";
            this.pictureBoxBotonesCarrusel4.TabStop = false;
            this.pictureBoxBotonesCarrusel4.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBoxBotonesCarrusel4_MouseClick);
            // 
            // pictureBoxBotonesCarrusel3
            // 
            resources.ApplyResources(this.pictureBoxBotonesCarrusel3, "pictureBoxBotonesCarrusel3");
            this.pictureBoxBotonesCarrusel3.Name = "pictureBoxBotonesCarrusel3";
            this.pictureBoxBotonesCarrusel3.TabStop = false;
            this.pictureBoxBotonesCarrusel3.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBoxBotonesCarrusel3_MouseClick);
            // 
            // pictureBoxBotonesCarrusel2
            // 
            resources.ApplyResources(this.pictureBoxBotonesCarrusel2, "pictureBoxBotonesCarrusel2");
            this.pictureBoxBotonesCarrusel2.Name = "pictureBoxBotonesCarrusel2";
            this.pictureBoxBotonesCarrusel2.TabStop = false;
            this.pictureBoxBotonesCarrusel2.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBoxBotonesCarrusel2_MouseClick);
            // 
            // pictureBoxBotonesCarrusel1
            // 
            resources.ApplyResources(this.pictureBoxBotonesCarrusel1, "pictureBoxBotonesCarrusel1");
            this.pictureBoxBotonesCarrusel1.Name = "pictureBoxBotonesCarrusel1";
            this.pictureBoxBotonesCarrusel1.TabStop = false;
            this.pictureBoxBotonesCarrusel1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBoxBotonesCarrusel1_MouseClick);
            // 
            // panelBtnMinimizar
            // 
            resources.ApplyResources(this.panelBtnMinimizar, "panelBtnMinimizar");
            this.panelBtnMinimizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelBtnMinimizar.Name = "panelBtnMinimizar";
            this.panelBtnMinimizar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelBtnMinimizar_MouseClick);
            // 
            // panelBtnCerrar
            // 
            resources.ApplyResources(this.panelBtnCerrar, "panelBtnCerrar");
            this.panelBtnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelBtnCerrar.Name = "panelBtnCerrar";
            this.panelBtnCerrar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelBtnCerrar_MouseClick);
            // 
            // timerFadeIn
            // 
            this.timerFadeIn.Interval = 10;
            this.timerFadeIn.Tick += new System.EventHandler(this.timerFadeIn_Tick);
            // 
            // timerFadeOut
            // 
            this.timerFadeOut.Interval = 10;
            this.timerFadeOut.Tick += new System.EventHandler(this.timerFadeOut_Tick);
            // 
            // btnRedondeadoIngresar
            // 
            this.btnRedondeadoIngresar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(185)))), ((int)(((byte)(194)))));
            this.btnRedondeadoIngresar.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(185)))), ((int)(((byte)(194)))));
            resources.ApplyResources(this.btnRedondeadoIngresar, "btnRedondeadoIngresar");
            this.btnRedondeadoIngresar.ColorBorde = System.Drawing.Color.Teal;
            this.btnRedondeadoIngresar.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnRedondeadoIngresar.FlatAppearance.BorderSize = 0;
            this.btnRedondeadoIngresar.ForeColor = System.Drawing.Color.White;
            this.btnRedondeadoIngresar.Icono = null;
            this.btnRedondeadoIngresar.Name = "btnRedondeadoIngresar";
            this.btnRedondeadoIngresar.RadioBorde = 45;
            this.btnRedondeadoIngresar.TamañoBorde = 0;
            this.btnRedondeadoIngresar.TextColor = System.Drawing.Color.White;
            this.btnRedondeadoIngresar.UseMnemonic = false;
            this.btnRedondeadoIngresar.UseVisualStyleBackColor = false;
            this.btnRedondeadoIngresar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.btnRedondeadoIngresar_MouseClick);
            // 
            // PanelGradienteSubrayadoBienvenido
            // 
            this.PanelGradienteSubrayadoBienvenido.Angulo = 0F;
            this.PanelGradienteSubrayadoBienvenido.ColorAbajo = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(163)))), ((int)(((byte)(217)))));
            this.PanelGradienteSubrayadoBienvenido.ColorArriba = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(117)))));
            resources.ApplyResources(this.PanelGradienteSubrayadoBienvenido, "PanelGradienteSubrayadoBienvenido");
            this.PanelGradienteSubrayadoBienvenido.Name = "PanelGradienteSubrayadoBienvenido";
            // 
            // Login
            // 
            this.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.btnRedondeadoIngresar);
            this.Controls.Add(this.PanelGradienteSubrayadoBienvenido);
            this.Controls.Add(this.panelContenedorCarrusel);
            this.Controls.Add(this.panelContenedorMostrarContraseña);
            this.Controls.Add(this.panelPassword);
            this.Controls.Add(this.panelContenedorUsuario);
            this.Controls.Add(this.lblIniciaSesion);
            this.Controls.Add(this.lblBienvenido);
            this.Controls.Add(this.panelBtnMinimizar);
            this.Controls.Add(this.panelBtnCerrar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "Login";
            this.Opacity = 0D;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Login_KeyDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Login_MouseMove);
            this.panelContenedorUsuario.ResumeLayout(false);
            this.panelPassword.ResumeLayout(false);
            this.panelContenedorMostrarContraseña.ResumeLayout(false);
            this.panelContenedorMostrarContraseña.PerformLayout();
            this.panelContenedorCarrusel.ResumeLayout(false);
            this.panelSombreadoCarrusel.ResumeLayout(false);
            this.panelContenedorCarruselBlanco.ResumeLayout(false);
            this.panelContenedorCarruselBlanco.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.carruselPictureBox)).EndInit();
            this.ContenedorBtnCarrusel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBotonesCarrusel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBotonesCarrusel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBotonesCarrusel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBotonesCarrusel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBotonesCarrusel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBotonesCarrusel1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelBtnCerrar;
        private System.Windows.Forms.Panel panelBtnMinimizar;
        private System.Windows.Forms.Label lblBienvenido;
        private System.Windows.Forms.Label lblIniciaSesion;
        private System.Windows.Forms.Panel panelContenedorUsuario;
        private System.Windows.Forms.Panel panelIconoUsuario;
        private System.Windows.Forms.RichTextBox richTextBoxNombreUsuario;
        private System.Windows.Forms.Panel panelPassword;
        private System.Windows.Forms.Panel panelContenedorMostrarContraseña;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.ComponentModel.BackgroundWorker backgroundWorker3;
        private PanelGradiente panelSubrayadoBienvenido;
        private BotonRedondeados btnIngresar;
        private System.Windows.Forms.Panel ContenedorBtnCarrusel;
        private System.Windows.Forms.Panel panelContenedorCarrusel;
        private BotonRedondeados botonRedondeadosIngresar;
        private System.Windows.Forms.Panel panelContenedorCarruselBlanco;
        private System.Windows.Forms.PictureBox carruselPictureBox;
        private System.Windows.Forms.TextBox textBoxDescripcionCarrusel;
        private System.Windows.Forms.PictureBox pictureBoxBotonesCarrusel1;
        private System.Windows.Forms.PictureBox pictureBoxBotonesCarrusel5;
        private System.Windows.Forms.PictureBox pictureBoxBotonesCarrusel4;
        private System.Windows.Forms.PictureBox pictureBoxBotonesCarrusel3;
        private System.Windows.Forms.PictureBox pictureBoxBotonesCarrusel2;
        private System.Windows.Forms.PictureBox pictureBoxBotonesCarrusel6;
        private PanelGradiente panelGradiente1;
        private System.Windows.Forms.Panel panelSombreadoCarrusel;
        private PanelGradiente PanelGradienteSubrayadoBienvenido;
        private BotonRedondeados btnRedondeadoIngresar;
        private System.Windows.Forms.Panel panelIconoContraseña;
        private System.Windows.Forms.CheckBox checkBoxMostrarOcultarContraseña;
        private System.Windows.Forms.Label lblMostrarContraseña;
        private controles.TextBoxBordesRedondeados richTextBoxContrasenia;
        private System.Windows.Forms.Timer timerFadeIn;
        private System.Windows.Forms.Timer timerFadeOut;
    }
}