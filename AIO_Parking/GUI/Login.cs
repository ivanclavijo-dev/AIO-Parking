using AIO_Parking.GUI.Notificaciones;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI
{
    public partial class Login : Form
    {
        #region Code bordes redondeados
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]

        private static extern IntPtr CreateRoundRectRgn
            (
                int nbordeIzquierdo,  // x-coordinate of upper-left corner
                int nbordeSuperior,  // y-coordinate of upper-left corner
                int nbordeDerecho,  // x-coordinate of lower-right corner
                int nbordeInferior, // y-coordinate of lower-right corner
                int nWidthEllipse, // height of ellipse
                int nHeightEllipse // width of ellipse
            );
        #endregion

        #region Contructores
        public Login()
        {

            InitializeComponent();
            initComponentPersonalizado();
            cargarCarruselFotos();
            CarruselDescripcion();
            timerCarrusel();
            // Suscribirse al evento Load
            this.Load += Login_Load;
        }
        #endregion

        #region initComponent Personalizado
        private void initComponentPersonalizado()
        {

            //Bordes redondos del Frame Principal
            this.FormBorderStyle = FormBorderStyle.None;
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 15, 15));

            //Bordes redondos subrayado "Bienvenido"
            PanelGradienteSubrayadoBienvenido.BorderStyle = BorderStyle.None;
            PanelGradienteSubrayadoBienvenido.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, PanelGradienteSubrayadoBienvenido.Width, PanelGradienteSubrayadoBienvenido.Height, 15, 15));

            //Borde redondos panel Usuario
            panelContenedorUsuario.BorderStyle = BorderStyle.None;
            panelContenedorUsuario.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedorUsuario.Width, panelContenedorUsuario.Height, 15, 15));


            //Borde redondos panel Contraseña
            panelPassword.BorderStyle = BorderStyle.None;
            panelPassword.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, panelPassword.Width, panelPassword.Height, 15, 15));

            //Borde redondos panel Carrusel
            panelContenedorCarruselBlanco.BorderStyle = BorderStyle.None;
            panelContenedorCarruselBlanco.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedorCarruselBlanco.Width, panelContenedorCarruselBlanco.Height, 20, 20));


        }
        #endregion

        #region Creación del Timer Carrusel de fotos mediante code
        //Método con el timer para el carrusel automático de fotos
        private void timerCarrusel()
        {

            Timer timerCarrusel = new Timer();
            timerCarrusel.Interval = 3000;
            timerCarrusel.Tick += new EventHandler(timerCarrusel_Tick);
            timerCarrusel.Start();

        }
        #endregion

        #region Array del Carrusel de texto
        //Creamos una variable para el índice y la igualamos
        private int indiceDescripcionCarrusel = 0;

        //Creamos un arreglo tipo string con cada uno de los textos que irá de acuerdo a su índice, separados por
        //coma para identificar a qué índice le corresponde.
        private string[] arrayDescripcionCarrusel = new string[]
        {
            "Estaciona, relájate y déjanos el resto. Somos el estacionamiento de tu confianza.",
            "Un aparcamiento que ofrece comodidad y seguridad, con amplias plazas, vigilancia 24/7, buena iluminación y acceso fácil, asegurando una experiencia sin preocupaciones.",
            "Plazas especiales para motos, garantizando protección y seguridad a nuestros clientes.",
            "Lavado profesional, que mantiene cada auto reluciente, usando productos de alta calidad.",
            "Alineación y Balanceo preciso para un manejo seguro y confortable de tu vehículo, realizado por nuestros mejores mecánicos.",
            "Venta de neumáticos nuevos para mejorar el rendimiento y seguridad de cada auto, adaptados a las necesidades de nuestros clientes."

        };
        #endregion

        #region Lógica que mueve automáticamente Carrusel Texto
        //Método textBox
        private void CarruselDescripcion()
        {

            if (indiceDescripcionCarrusel >= arrayDescripcionCarrusel.Length)
            {
                indiceDescripcionCarrusel = 0;
            }

            textBoxDescripcionCarrusel.Text = arrayDescripcionCarrusel[indiceDescripcionCarrusel];
            indiceDescripcionCarrusel++;
        }
        #endregion

        #region Lógica limpiar puntos del carrusel de fotos
        //---- Lógica del carrusel de fotos automático ----
        //Métodos con CARRUSEL DE FOTOS
        private int imgNum = 1;

        private void limpiarPuntosCarrusel(bool cambiarImagen)
        {
            //Guardo todos los botones en un arreglo para poder iterar sobre ellos
            PictureBox[] pictureBoxes = new PictureBox[]
            {
                pictureBoxBotonesCarrusel1,
                pictureBoxBotonesCarrusel2,
                pictureBoxBotonesCarrusel3,
                pictureBoxBotonesCarrusel4,
                pictureBoxBotonesCarrusel5,
                pictureBoxBotonesCarrusel6
            };


            //Itero sobre ellos cambiandoles al punto vacio en el proceso
            for (int i = 0; i < pictureBoxes.Length; i++)
            {
                pictureBoxes[i].Image = Properties.Resources._1;
            }

            if (cambiarImagen)
            {
                //Pinto el punto de la posicion en la que me encuentro
                pictureBoxes[imgNum - 1].Image = Properties.Resources._2;
            }
        }
        #endregion

        #region Lógica cargar carrusel de fotos
        #endregion

        #region Lógica cargar carrusel de fotos
        private void cargarCarruselFotos()
        {
            limpiarPuntosCarrusel(true);

            // En lugar de cargar desde archivo, cargamos desde recursos
            switch (imgNum)
            {
                case 1:
                    carruselPictureBox.Image = Properties.Resources._20;
                    break;
                case 2:
                    carruselPictureBox.Image = Properties.Resources._21;
                    break;
                case 3:
                    carruselPictureBox.Image = Properties.Resources._22;
                    break;
                case 4:
                    carruselPictureBox.Image = Properties.Resources._23;
                    break;
                case 5:
                    carruselPictureBox.Image = Properties.Resources._24;
                    break;
                case 6:
                    carruselPictureBox.Image = Properties.Resources._25;
                    break;
            }

            imgNum++;

            if (imgNum > 6)
            {
                imgNum = 1;
            }
        }
        #endregion

        #region Timer Carrusel
        private void timerCarrusel_Tick(object sender, EventArgs e)
        {
            cargarCarruselFotos();
            CarruselDescripcion();
        }
        #endregion
        #region Lógica carrusel de fotos manual
        private void pictureBoxBotonesCarrusel1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                limpiarPuntosCarrusel(false);
                pictureBoxBotonesCarrusel1.Image = Properties.Resources._2;
                carruselPictureBox.Image = Properties.Resources._20;
                imgNum = 1;
                textBoxDescripcionCarrusel.Text = arrayDescripcionCarrusel[indiceDescripcionCarrusel = 0];
            }
        }

        private void pictureBoxBotonesCarrusel2_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                limpiarPuntosCarrusel(false);
                pictureBoxBotonesCarrusel2.Image = Properties.Resources._2;
                carruselPictureBox.Image = Properties.Resources._21;
                imgNum = 2;
                textBoxDescripcionCarrusel.Text = arrayDescripcionCarrusel[indiceDescripcionCarrusel = 1];
            }
        }

        private void pictureBoxBotonesCarrusel3_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                limpiarPuntosCarrusel(false);
                pictureBoxBotonesCarrusel3.Image = Properties.Resources._2;
                carruselPictureBox.Image = Properties.Resources._22;
                imgNum = 3;
                textBoxDescripcionCarrusel.Text = arrayDescripcionCarrusel[indiceDescripcionCarrusel = 2];
            }
        }

        private void pictureBoxBotonesCarrusel4_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                limpiarPuntosCarrusel(false);
                pictureBoxBotonesCarrusel4.Image = Properties.Resources._2;
                carruselPictureBox.Image = Properties.Resources._23;
                imgNum = 4;
                textBoxDescripcionCarrusel.Text = arrayDescripcionCarrusel[indiceDescripcionCarrusel = 3];
            }
        }

        private void pictureBoxBotonesCarrusel5_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                limpiarPuntosCarrusel(false);
                pictureBoxBotonesCarrusel5.Image = Properties.Resources._2;
                carruselPictureBox.Image = Properties.Resources._24;
                imgNum = 5;
                textBoxDescripcionCarrusel.Text = arrayDescripcionCarrusel[indiceDescripcionCarrusel = 4];
            }
        }

        private void pictureBoxBotonesCarrusel6_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                limpiarPuntosCarrusel(false);
                pictureBoxBotonesCarrusel6.Image = Properties.Resources._2;
                carruselPictureBox.Image = Properties.Resources._25;
                imgNum = 6;
                textBoxDescripcionCarrusel.Text = arrayDescripcionCarrusel[indiceDescripcionCarrusel = 5];
            }
        }
        #endregion
        //----------------------------- //----------------------------- //-----------------------------
        //---- Fin lógica del carrusel de fotos manual ----

        #region Cerrar App, Minimizar
        //Evento para cerrar la aplicación.
        private void panelBtnCerrar_MouseClick(object sender, MouseEventArgs e)
        {
            Program.Pc.Dispose();
        }

        //Evento para minimizar la aplicación.
        private void panelBtnMinimizar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.WindowState = FormWindowState.Minimized;
            }
        }
        #endregion

        #region Limpieza de los textbox usuario y contraseña
        //---- Lógica del quitar y colocar los textos default del campo del usuario y contraseña ----
        private void richTextBoxNombreUsuario_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (richTextBoxNombreUsuario.Text == "Ingrese su Nombre de Usuario")
                {
                    richTextBoxNombreUsuario.Text = "";
                }

                if (richTextBoxContrasenia.Textos == "")
                {
                    richTextBoxContrasenia.PasswordChar = false;
                    richTextBoxContrasenia.Textos = "Ingrese su Contraseña";
                }
            }
        }

        private void richTextBoxContrasenia_MouseClick_1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (richTextBoxContrasenia.Textos == "Ingrese su Contraseña")
                {
                    richTextBoxContrasenia.Textos = "";
                    richTextBoxContrasenia.PasswordChar = true;
                }

                if (richTextBoxNombreUsuario.Text == "")
                {
                    richTextBoxNombreUsuario.Text = "Ingrese su Nombre de Usuario";
                }
            }
        }
        #endregion

        #region Checked de Mostrar Contraseña
        private void chkCheckedCh(object sender, EventArgs e)
        {
            if (checkBoxMostrarOcultarContraseña.Checked)
            {
                // Si se marca el checkbox, cambia la imagen y muestra la contraseña real
                checkBoxMostrarOcultarContraseña.Image = Properties.Resources._4;
                richTextBoxContrasenia.PasswordChar = false;
            }
            else
            {
                // Si se desmarca, cambia la imagen y oculta la contraseña con puntos
                checkBoxMostrarOcultarContraseña.Image = Properties.Resources._3;
                richTextBoxContrasenia.PasswordChar = true;
            }
        }
        //---- Fin de la lógica del mostrar contraseña ----
        #endregion

        #region Lógica para mover la ventana
        //Método para mover la ventana 
        public int posicionX = 0, posicionY = 0;
        private void Login_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                posicionX = e.X;
                posicionY = e.Y;
            }
            else
            {
                Left = Left + (e.X - posicionX);
                Top = Top + (e.Y - posicionY);
            }
        }

        //Método para mover la ventana desde el panel de sombra del carrusel
        private void panelSombreadoCarrusel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                posicionX = e.X;
                posicionY = e.Y;
            }
            else
            {
                Left = Left + (e.X - posicionX);
                Top = Top + (e.Y - posicionY);
            }
        }
        #endregion

        #region Lógica Login para loguearse
        // ------------- Logica del login -----------------
        private void btnRedondeadoIngresar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Logica.Login.Loguearse logueo = new Logica.Login.Loguearse();

                //Resultado 0 se loguea correctamente
                //Resultado 1 se equivoco en la contraseña
                //Resultado 2 se equivoco en el usuario
                if (richTextBoxNombreUsuario.Text == "Ingrese su Nombre de Usuario" || richTextBoxContrasenia.Textos == "Ingrese su Contraseña" || richTextBoxNombreUsuario.Text == "" || richTextBoxContrasenia.Textos == "")
                {
                    PopUpAll_InOne popUp = new PopUpAll_InOne(this, 9);
                    popUp.MostrarNotificacion();
                }
                else
                {
                    int resultado = logueo.validarDatosLogueo(richTextBoxNombreUsuario.Text, richTextBoxContrasenia.Textos);
                    switch (resultado)
                    {
                        case 0:
                            GUI.AIO_Parking_Principal homeForm = new GUI.AIO_Parking_Principal();
                            this.Dispose();
                            homeForm.Show();
                            break;
                        case 1:
                            PopUpAll_InOne popUp1 = new PopUpAll_InOne(this, 12);
                            popUp1.MostrarNotificacion();
                            break;
                        case 2:
                            PopUpAll_InOne popUp2 = new PopUpAll_InOne(this, 12);
                            popUp2.MostrarNotificacion();
                            break;
                        case 3:
                            PopUpAll_InOne popUp3 = new PopUpAll_InOne(this, 9);
                            break;
                    }
                }
            }
        }
        #endregion

        #region Efecto de Entrada
        int cont = 0;
        private void timerFadeIn_Tick(object sender, EventArgs e)
        {

            if (this.Opacity < 1) //esto equivale a un 100 %
                this.Opacity += 0.05;
            cont += 1;
            if (cont == 100)
            {
                timerFadeIn.Stop();
            }

        }
        #endregion

        #region Evento Load para cargar el efecto fadein
        private void Login_Load(object sender, EventArgs e)
        {
            this.Opacity = 0.0;
            timerFadeIn.Start();
        }
        #endregion

        #region Efecto Salida
        private void timerFadeOut_Tick(object sender, EventArgs e)
        {

            this.Opacity -= 0.1;
            if (this.Opacity == 0)
            {
                timerFadeOut.Stop();
            }

        }
        #endregion

        #region Evento KeyDown
        private void richTextBoxNombreUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            //Se evita el tecleo si el texto del componente es el default
            if (richTextBoxNombreUsuario.Text == "Ingrese su Nombre de Usuario")
            {
                e.Handled = true;
                richTextBoxNombreUsuario.Text = "";
            }

            if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back && richTextBoxNombreUsuario.TextLength == 1)
            {
                richTextBoxNombreUsuario.Text = "Ingrese su Nombre de Usuario";
            }
        }

        private void richTextBoxContrasenia_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back && richTextBoxContrasenia.Textos.Length == 1)
            {
                richTextBoxContrasenia.Text = "Ingrese su Contraseña";
            }
        }

        private void richTextBoxContrasenia_Enter(object sender, EventArgs e)
        {
            if (richTextBoxContrasenia.Textos == "Ingrese su Contraseña")
            {
                richTextBoxContrasenia.Textos = "";
                if (checkBoxMostrarOcultarContraseña.Checked)
                {
                    richTextBoxContrasenia.PasswordChar = false;
                }
                else
                {
                    richTextBoxContrasenia.PasswordChar = true;
                }
            }
            if (richTextBoxNombreUsuario.Text == "")
            {
                richTextBoxNombreUsuario.Text = "Ingrese su Nombre de Usuario";
            }
        }

        private void richTextBoxNombreUsuario_Enter(object sender, EventArgs e)
        {
            if (richTextBoxContrasenia.Textos == "")
            {
                richTextBoxContrasenia.Textos = "Ingrese su Contraseña";
                richTextBoxContrasenia.PasswordChar = false;
            }
        }

        private void Login_KeyDown(object sender, KeyEventArgs e)
        {
            //Evento para logearse con enter
            if (e.KeyCode == Keys.Enter)
            {
                Logica.Login.Loguearse logueo = new Logica.Login.Loguearse();
                int resultado = logueo.validarDatosLogueo(richTextBoxNombreUsuario.Text, richTextBoxContrasenia.Textos);
                //Resultado 0 se loguea correctamente
                //Resultado 1 se equivoco en la contraseña
                //Resultado 2 se equivoco en el usuario

                if (resultado == 0)
                {
                    GUI.AIO_Parking_Principal homeForm = new GUI.AIO_Parking_Principal();
                    this.Dispose();
                    homeForm.Show();
                }
                else if (resultado == 1)
                {
                    PopUpAll_InOne popUp = new PopUpAll_InOne(this, 9);
                    popUp.MostrarNotificacion();
                }
                else
                {
                    PopUpAll_InOne popUp = new PopUpAll_InOne(this, 9);
                    popUp.MostrarNotificacion();
                }
            }
        }
        #endregion

        #region Mover Ventana desde Carrusel
        //Método para mover la ventana desde el panel contenedor del carrusel
        private void panelContenedorCarrusel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                posicionX = e.X;
                posicionY = e.Y;
            }
            else
            {
                Left = Left + (e.X - posicionX);
                Top = Top + (e.Y - posicionY);
            }
        }
        #endregion
    }


}



