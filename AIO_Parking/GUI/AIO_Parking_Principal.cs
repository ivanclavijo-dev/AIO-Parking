using AIO_Parking.GUI.ControlUsuarios.Carrito;
using AIO_Parking.GUI.ControlUsuarios.PPBarraBusqueda;
using AIO_Parking.GUI.vistas;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace AIO_Parking.GUI
{
    public partial class AIO_Parking_Principal : MetroFramework.Forms.MetroForm
    {


        // Propiedad pública para acceder a la barra de búsqueda
       
        private PPCarrito carrito;
        PPCarrito ppCarrito = new PPCarrito();

        #region Code Bordes redondeados
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
            (
                int nbordeIzquierdo,  // x-coordinate of upper-left corner
                int nbordeSuperior,  // y-coordinate of upper-left corner
                int nbordeDerecho,  // x-coordinate of lower-right corner
                int nbordeInferior, // y-coordinate of lower-right corner
                int nWidthEllipse, // altura del ellipse
                int nHeightEllipse // ancho del elipse
            );
        #endregion


        public PPBarraBusqueda ppb;
        PPBarraBusqueda ppbb = new PPBarraBusqueda();
       

        #region Constructores principales
        public AIO_Parking_Principal()
        {

            InitializeComponent();
            InitComponentAIOPrincipal();
            DesactivarComponentes();
            this.Opacity = 1; // La opacidad comience en 1

            ppb = new PPBarraBusqueda();
        }
        #endregion


      

        #region Timer para acordeonServicios
        // Método con el menú acordeón con efecto suave usando timer para que no sea brusco
        bool expandirServicios = false;



        private void timerAcordeonServicios_Tick_1(object sender, EventArgs e)
        {
            if (expandirServicios == false)
            {

                // Expandir el panel de servicios
                flowLayoutPanelAcordeonServicios.Height += 15;

                if (flowLayoutPanelAcordeonServicios.Height >= flowLayoutPanelAcordeonServicios.MaximumSize.Height)
                {
                    timerAcordeonServicios.Stop();

                    // Ajusta las posiciones de los botones al expandir
                    iconBtnClientes.Location = new System.Drawing.Point(19, flowLayoutPanelAcordeonServicios.Bottom); // Distancia de -5 píxeles
                    iconBtnVehiculos.Location = new System.Drawing.Point(19, iconBtnClientes.Bottom + 8);
                    iconBtnPlazas.Location = new System.Drawing.Point(19, iconBtnVehiculos.Bottom + 8);
                    iconBtnFacturacion.Location = new System.Drawing.Point(19, iconBtnPlazas.Bottom + 8);
                    iconBtnHistorico.Location = new System.Drawing.Point(19, iconBtnFacturacion.Bottom + 8);
                    iconBtnEstadisticas.Location = new System.Drawing.Point(19, iconBtnHistorico.Bottom + 8);


                    expandirServicios = true;
                }
            }
            else
            {
                // Contraer el panel de servicios
                flowLayoutPanelAcordeonServicios.Height -= 15;

                if (flowLayoutPanelAcordeonServicios.Height <= flowLayoutPanelAcordeonServicios.MinimumSize.Height)
                {
                    timerAcordeonServicios.Stop();

                    // Ajusta las posiciones de los botones al contraer
                    iconBtnClientes.Location = new System.Drawing.Point(19, flowLayoutPanelAcordeonServicios.Bottom + 5); // Distancia de 5 píxeles
                    iconBtnVehiculos.Location = new System.Drawing.Point(19, iconBtnClientes.Bottom + 8);
                    iconBtnPlazas.Location = new System.Drawing.Point(19, iconBtnVehiculos.Bottom + 8);
                    iconBtnFacturacion.Location = new System.Drawing.Point(19, iconBtnPlazas.Bottom + 8);
                    iconBtnHistorico.Location = new System.Drawing.Point(19, iconBtnFacturacion.Bottom + 8);
                    iconBtnEstadisticas.Location = new System.Drawing.Point(19, iconBtnHistorico.Bottom + 8);


                    expandirServicios = false;
                }
            }
        }


        #endregion

        #region InitComponent personalizado
        private MenuPerfil menuPerfil;



        //-------- MÉTODO PRINCIPAL CON LOS ESTILOS DE LOS COMPONENTES ---------------
        private void InitComponentAIOPrincipal()
        {
            abrirForm(new Home(this));


            //Llamada a la logica del login para poder extraer la posicion del usuario en el arreglo de todos los usuarios del sistema y asi saber sus datos para trabajar con estos
            Logica.Cache.CacheLogin informacionCache = Logica.Cache.CacheLogin.ObtenerInstancia();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = informacionCache.ObtenerEmpleadoLogueadoDTO();

            //Coloco el nombre y apellido del usuario que se logueo en el label
            lblNombreApellidoUsuario.Text = empleadoLogueado.Nombre + " " + empleadoLogueado.Apellido;

            //Bordes redondos del Frame Principal
            this.FormBorderStyle = FormBorderStyle.None;
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 15, 15));

            //Bordes redondos del Panel Contenedor de opciones
            panelGradienteContenedorOpciones.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(1, 1, panelGradienteContenedorOpciones.Width, Height, 50, 50));



            //Desactivar buscador
            textBoxBordesRedondeadosBuscar.Visible = false;

            //Menú perfil
            menuPerfil = new MenuPerfil(this);
            menuPerfil.TopMost = true; //Mostramos a este menú por encima de todos los forms



        }
        #endregion

        #region Método para ubicar el menú perfil
        private void timerMenuPerfil_Tick(object sender, EventArgs e)
        {
            if (menuPerfil == null || menuPerfil.IsDisposed)
            {
                menuPerfil = new MenuPerfil(this);

            }

            Point ubicacionPanelPerfilAIO = panelContenedorPerfil.Location;

        }
        #endregion

        #region Desactivación de componentes según rol
        public void DesactivarComponentes()
        {
            //Llamada a la logica del login para poder extraer la posicion del usuario en el arreglo de todos los usuarios del sistema y asi saber sus datos para trabajar con estos
            Logica.Cache.CacheLogin informacionCache = Logica.Cache.CacheLogin.ObtenerInstancia();
            DTO.ObjetosDTO.UsuarioDTO empleadoLogueado = informacionCache.ObtenerEmpleadoLogueadoDTO();

            //Separlo el codigo entre cada tipo de usuario para facilitarme la activación y desactivación de las interfaces dependiendo el tipo de usuario
            switch (empleadoLogueado.TipoEmpleado)
            {
                //Usuario Gerente
                case 0:
                    //Coloco el rol del usuario en el lbl del menu arriba izquierda
                    lblRol.Text = "Gerente";
                    //Centro el lbl
                    lblRol.Location = new System.Drawing.Point(88, 85);

                    Console.WriteLine("Usuario" + iconBtnUsuarios.Location);
                    Console.WriteLine("Servicio" + iconBtnServicios.Location);
                    Console.WriteLine("Servicio general" + iconBtnServiciosGenerales.Location);
                    Console.WriteLine("Servicio neumaticos" + iconBtnServiciosNeumaticos.Location);
                    Console.WriteLine("Clientes" + iconBtnClientes.Location);
                    Console.WriteLine("Vehiculos" + iconBtnVehiculos.Location);
                    Console.WriteLine("Historico" + iconBtnHistorico.Location);
                    Console.WriteLine("Estadisticas" + iconBtnEstadisticas.Location);
                    Console.WriteLine("Plazas" + iconBtnPlazas.Location);


                    break;
                //Usuario Jefe de Servicios
                case 1:
                    //Coloco el rol del usuario en el lbl del menu arriba izquierda
                    lblRol.Text = "Jefe de Servicios";
                    //Centro el lbl
                    lblRol.Location = new System.Drawing.Point(60, 85);

                    //Oculto los botones que no tiene acceso el rango
                    iconBtnEstadisticas.Visible = false;
                    iconBtnHistorico.Visible = false;
                    break;
                //Usuario Ejecutivo de Servicos
                case 2:
                    //Coloco el rol del usuario en el lbl del menu arriba izquierda
                    lblRol.Text = "Ejecutivo de Servicos";
                    //Centro el lbl
                    lblRol.Location = new System.Drawing.Point(47, 85);

                    iconBtnClientes.Location = new System.Drawing.Point(19, 177);
                    iconBtnServicios.Location = new System.Drawing.Point(19, 137);
                    iconBtnVehiculos.Location = new System.Drawing.Point(19, 217);
                    iconBtnPlazas.Location = new System.Drawing.Point(19, 257);
                    

                    //Oculto los botones que no tiene acceso el rango
                    iconBtnEstadisticas.Visible = false;
                    iconBtnHistorico.Visible = false;

                    iconBtnUsuarios.Visible = false;
                    break;
                //Usuario Cajero
                case 3:
                    //Coloco el rol del usuario en el lbl del menu arriba izquierda
                    lblRol.Text = "Cajero";
                    //Centro el lbl
                    lblRol.Location = new System.Drawing.Point(94, 85);
                    iconBtnFacturacion.Location = new System.Drawing.Point(19, 177);

                    //Oculto los botones que no tiene acceso el rango
                    iconBtnEstadisticas.Visible = false;
                    iconBtnUsuarios.Visible = false;
                    iconBtnClientes.Visible = false;
                    iconBtnVehiculos.Visible = false;
                    iconBtnHistorico.Visible = false;
                    iconBtnPlazas.Visible = false;
                    iconBtnServicios.Visible = false;
                    iconBtnServiciosGenerales.Visible = false;
                    iconBtnServiciosNeumaticos.Visible = false;
                    break;
            }
        }
        #endregion

        #region Abrir Menu Perfil
        public void abrirMenuPerfil(object formhija)
        {
            Form fh = formhija as Form;

            if (fh != null)
            {
                fh.TopLevel = false;
                fh.FormBorderStyle = FormBorderStyle.None;



                // Establecer la ubicación del formulario dentro del panel
                fh.Location = new Point(800, 1);

                fh.Dock = DockStyle.None; // Asegurarse de que no se dockee para que puedas moverlo
                if (!this.panelContenedorVistas.Controls.Contains(fh))
                {
                    this.panelContenedorVistas.Controls.Add(fh);
                }

                this.panelContenedorVistas.Tag = fh;
                fh.BringToFront();
                fh.Show();
            }


        }
        #endregion

        #region Cerrar Sesion AIO
        public void cerrarForm()
        {
            this.Hide();
            timerFadeOut.Start();
            Login reabrirLogin = new Login();
            Thread.Sleep(1200);
            reabrirLogin.Show();

        }
        #endregion

        #region AbrirForm en Contenedor
        //MÉTODO PARA ABRIR FORM DENTRO DE UN PANEL
        //PARA USARLO: abrirForm(new nombreForm());
        public void abrirForm(object formhija)
        {
            Form fh = formhija as Form;

            // Verificar si el formulario ya está en el panel
            foreach (Form form in this.panelContenedorVistas.Controls)
            {
                if (form.GetType() == fh.GetType())
                {
                    form.BringToFront();
                    return;
                }
            }


            // Si hay un formulario actual en el panel, ciérralo y deséchalo

            if (this.panelContenedorVistas.Controls.Count > 0)
            {
                Form formAntiguo = this.panelContenedorVistas.Controls[0] as Form;
                formAntiguo.Close();
                formAntiguo.Dispose();
            }


            fh.TopLevel = false;
            fh.FormBorderStyle = FormBorderStyle.None;
            fh.Dock = DockStyle.Fill;
            this.panelContenedorVistas.Controls.Add(fh);
            this.panelContenedorVistas.Tag = fh;
            fh.Show();
        }
        #endregion

        #region CerrarApp
        //Evento para cerrar la aplicación
        private void panelBtnCerrar_MouseClick_1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                timerFadeOut.Start();
                Program.Pc.Dispose();
            }
        }
        #endregion

        #region MinimizarApp
        //Evento para minimizar la ventana
        private void panelBtnMinimizar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                timerFadeOut.Start();
            }
        }

        //Me permite maximizar la ventana y minimizarla luego de haber clickeado por primera vez en el boton de minimizar
        private void AIO_Parking_Principal_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                // Inicia el efecto de fade out antes de minimizar
                timerFadeOut.Start();
            }
            else if (this.WindowState == FormWindowState.Normal)
            {

                this.Opacity = 1;
                // Inicia el efecto de fade in
                timerFadeIn.Start();
            }
        }
        #endregion

        #region Eventos MouseClic para mostrar vistas
        //---Eventos para abrir las vistas de cada opción----

        private void iconBtnServicios_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ppCarrito1.Visible = false;
                timerAcordeonServicios.Start();


            }
        }
        private void iconBtnVehiculos_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ppCarrito1.Visible = false;
                textBoxBordesRedondeadosBuscar.Visible = true;

                abrirForm(new InterfazVehiculo(this));
            }
        }


        private void iconBtnPlazas_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ppCarrito1.Visible = false;
                textBoxBordesRedondeadosBuscar.Visible = false;

                abrirForm(new Plazas(this));

            }
        }


        private MenuPerfil menuPerfilForm = null;

        private void botonRedondeadosMenuPerfil_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Si el formulario ya existe
                if (menuPerfilForm != null)
                {
                    // Verificar si el formulario está visible
                    if (menuPerfilForm.Visible)
                    {
                        menuPerfilForm.Hide(); // Ocultar el formulario si ya está visible
                    }
                    else
                    {
                        abrirMenuPerfil(menuPerfilForm); // Mostrar el formulario si está oculto
                    }
                }
                else
                {
                    // Si el formulario no existe, crearlo y mostrarlo
                    menuPerfilForm = new MenuPerfil(this);
                    abrirMenuPerfil(menuPerfilForm);
                    ppCarrito1.Visible = false;
                }
            }
        }



        private void iconBtnHome_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ppCarrito1.Visible = false;
                textBoxBordesRedondeadosBuscar.Visible = false;
                abrirForm(new Home(this));
            }
        }



        private void iconBtnHistorico_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                textBoxBordesRedondeadosBuscar.Visible = true;
                ppCarrito1.Visible = false;
                abrirForm(new Historicos(this));
            }
        }

        private void iconBtnClientes_MouseClick_1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                textBoxBordesRedondeadosBuscar.Visible = true;
                ppCarrito1.Visible = false;
                abrirForm(new InterfazCliente(this));
            }
        }

        private void iconBtnUsuarios_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                textBoxBordesRedondeadosBuscar.Visible = true;
                ppCarrito1.Visible = false;
                abrirForm(new Usuarios(this));
            }
        }

        private void iconButtonFacturacion_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                textBoxBordesRedondeadosBuscar.Visible = true;
                ppCarrito1.Visible = false;
                abrirForm(new Facturación(this));
            }
        }


        private void iconButtonServiciosGenerales_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                textBoxBordesRedondeadosBuscar.Visible = true;
                ppCarrito1.Visible = false;
                abrirForm(new Servicios(this));
            }
        }

        private void iconButtonServiciosNeumaticos_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                textBoxBordesRedondeadosBuscar.Visible = false;
                ppCarrito1.Visible = false;
                abrirForm(new Neumáticos(this));
            }
        }


        private void iconButtonEstadisticas_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                textBoxBordesRedondeadosBuscar.Visible = false;
                ppCarrito1.Visible = false;
                abrirForm(new Estadisticas(this));
            }
        }


        private void botonRedondeadosCarrito_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Alternar visibilidad de ppCarrito
                ppCarrito1.Visible = !ppCarrito1.Visible;
                if (ppCarrito.Visible)
                {
                    ppCarrito1.cargarArticulos();
                }
            }
        }

        private void AIO_Parking_Principal_MouseClick(object sender, MouseEventArgs e)
        {
            // Verificar si el clic fue fuera del área de ppCarrito
            if (!ppCarrito1.Bounds.Contains(e.Location) && ppCarrito1.Visible)
            {
                // Ocultar ppCarrito si se hace clic fuera de su área
                ppCarrito1.Visible = false;
            }
        }
        //------------FIN EVENTOS MOSTRAR VISTAS--------------------------------
        #endregion

        #region Eventos MouseEntered
        //----- INICIO DE EVENTOS PARA RESALTADOS DE BOTONES -------

        private void iconBtnHome_MouseEnter(object sender, EventArgs e)
        {
            //Borde redondeado del botón
            iconBtnHome.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconBtnHome.Width, iconBtnHome.Height, 10, 10));

            //Almacenamos en una variable el color hexadecimal
            string colorHexadecimalBoton = "#089790";

            //Utilizamos el código correspondiente para adjudicarlo al botón
            iconBtnHome.BackColor = System.Drawing.ColorTranslator.FromHtml(colorHexadecimalBoton);

        }

        private void iconBtnUsuarios_MouseEnter(object sender, EventArgs e)
        {
            //Borde redondeado del botón
            iconBtnUsuarios.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconBtnUsuarios.Width, iconBtnUsuarios.Height, 10, 10));

            //Almacenamos en una variable el color hexadecimal
            string colorHexadecimalBoton = "#089790";

            //Utilizamos el código correspondiente para adjudicarlo al botón
            iconBtnUsuarios.BackColor = System.Drawing.ColorTranslator.FromHtml(colorHexadecimalBoton);
        }



        private void iconBtnClientes_MouseEnter(object sender, EventArgs e)
        {
            //Borde redondeado del botón
            iconBtnClientes.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconBtnClientes.Width, iconBtnClientes.Height, 10, 10));

            //Almacenamos en una variable el color hexadecimal
            string colorHexadecimalBoton = "#089790";

            //Utilizamos el código correspondiente para adjudicarlo al botón
            iconBtnClientes.BackColor = System.Drawing.ColorTranslator.FromHtml(colorHexadecimalBoton);

        }

        private void iconBtnVehiculos_MouseEnter(object sender, EventArgs e)
        {
            //Borde redondeado del botón
            iconBtnVehiculos.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconBtnVehiculos.Width, iconBtnVehiculos.Height, 10, 10));

            //Almacenamos en una variable el color hexadecimal
            string colorHexadecimalBoton = "#089790";

            //Utilizamos el código correspondiente para adjudicarlo al botón
            iconBtnVehiculos.BackColor = System.Drawing.ColorTranslator.FromHtml(colorHexadecimalBoton);
        }

        private void iconButtonHistorico_MouseEnter(object sender, EventArgs e)
        {
            //Borde redondeado del botón
            iconBtnHistorico.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconBtnHistorico.Width, iconBtnHistorico.Height, 10, 10));

            //Almacenamos en una variable el color hexadecimal
            string colorHexadecimalBoton = "#089790";

            //Utilizamos el código correspondiente para adjudicarlo al botón
            iconBtnHistorico.BackColor = System.Drawing.ColorTranslator.FromHtml(colorHexadecimalBoton);
        }

        private void iconButtonFacturacion_MouseEnter(object sender, EventArgs e)
        {
            //Borde redondeado del botón
            iconBtnFacturacion.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconBtnFacturacion.Width, iconBtnFacturacion.Height, 10, 10));

            //Almacenamos en una variable el color hexadecimal
            string colorHexadecimalBoton = "#089790";

            //Utilizamos el código correspondiente para adjudicarlo al botón
            iconBtnFacturacion.BackColor = System.Drawing.ColorTranslator.FromHtml(colorHexadecimalBoton);

        }


        private void iconBtnServicios_MouseEnter(object sender, EventArgs e)
        {
            //Borde redondeado del botón
            iconBtnServicios.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconBtnServicios.Width, iconBtnServicios.Height, 10, 10));

            //Almacenamos en una variable el color hexadecimal
            string colorHexadecimalBoton = "#089790";

            //Utilizamos el código correspondiente para adjudicarlo al botón
            iconBtnServicios.BackColor = System.Drawing.ColorTranslator.FromHtml(colorHexadecimalBoton);

        }

        private void iconButton2_MouseEnter(object sender, EventArgs e)
        {
            //Borde redondeado del botón
            iconBtnServiciosGenerales.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconBtnServiciosGenerales.Width, iconBtnServiciosGenerales.Height, 10, 10));

            //Almacenamos en una variable el color hexadecimal
            string colorHexadecimalBoton = "#089790";

            //Utilizamos el código correspondiente para adjudicarlo al botón
            iconBtnServiciosGenerales.BackColor = System.Drawing.ColorTranslator.FromHtml(colorHexadecimalBoton);

        }

        private void iconButtonServiciosNeumaticos_MouseEnter(object sender, EventArgs e)
        {
            //Borde redondeado del botón
            iconBtnServiciosNeumaticos.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconBtnServiciosNeumaticos.Width, iconBtnServiciosNeumaticos.Height, 10, 10));

            //Almacenamos en una variable el color hexadecimal
            string colorHexadecimalBoton = "#089790";

            //Utilizamos el código correspondiente para adjudicarlo al botón
            iconBtnServiciosNeumaticos.BackColor = System.Drawing.ColorTranslator.FromHtml(colorHexadecimalBoton);
        }
        private void iconButtonEstadisticas_MouseEnter_1(object sender, EventArgs e)
        {
            //Borde redondeado del botón
            iconBtnEstadisticas.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconBtnEstadisticas.Width, iconBtnEstadisticas.Height, 10, 10));

            //Almacenamos en una variable el color hexadecimal
            string colorHexadecimalBoton = "#089790";

            //Utilizamos el código correspondiente para adjudicarlo al botón
            iconBtnEstadisticas.BackColor = System.Drawing.ColorTranslator.FromHtml(colorHexadecimalBoton);
        }


        private void iconButtonPlazas_MouseEnter(object sender, EventArgs e)
        {
            //Borde redondeado del botón
            iconBtnPlazas.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, iconBtnPlazas.Width, iconBtnPlazas.Height, 10, 10));

            //Almacenamos en una variable el color hexadecimal
            string colorHexadecimalBoton = "#089790";

            //Utilizamos el código correspondiente para adjudicarlo al botón
            iconBtnPlazas.BackColor = System.Drawing.ColorTranslator.FromHtml(colorHexadecimalBoton);
        }

        //------ FIN DEL EVENTO DE RESALTADO --------
        #endregion

        #region Eventos MouseLeave
        //------ EVENTOS PARA SACAR RESALTADO DE LOS BOTONES -------
        private void iconBtnHome_MouseLeave(object sender, EventArgs e)
        {
            //Volvemos al modo transparente, el botón
            iconBtnHome.BackColor = Color.Transparent;
        }

        private void iconBtnUsuarios_MouseLeave(object sender, EventArgs e)
        {
            iconBtnUsuarios.BackColor = Color.Transparent;
        }
        private void iconBtnServicios_MouseLeave(object sender, EventArgs e)
        {
            iconBtnServicios.BackColor = Color.Transparent;
        }

        private void iconBtnClientes_MouseLeave(object sender, EventArgs e)
        {
            iconBtnClientes.BackColor = Color.Transparent;
        }

        private void iconBtnVehiculos_MouseLeave(object sender, EventArgs e)
        {
            iconBtnVehiculos.BackColor = Color.Transparent;
        }


        private void iconButtonHistorico_MouseLeave(object sender, EventArgs e)
        {
            iconBtnHistorico.BackColor = Color.Transparent;
        }


        private void iconButtonFacturacion_MouseLeave(object sender, EventArgs e)
        {
            iconBtnFacturacion.BackColor = Color.Transparent;
        }


        private void iconButtonServiciosGenerales_MouseLeave(object sender, EventArgs e)
        {
            iconBtnServiciosGenerales.BackColor = Color.Transparent;
        }


        private void iconButtonServiciosNeumaticos_MouseLeave(object sender, EventArgs e)
        {
            iconBtnServiciosNeumaticos.BackColor = Color.Transparent;
        }

        private void iconButtonPlazas_MouseLeave(object sender, EventArgs e)
        {
            iconBtnPlazas.BackColor = Color.Transparent;
        }

        private void iconButtonEstadisticas_MouseLeave_1(object sender, EventArgs e)
        {
            iconBtnEstadisticas.BackColor = Color.Transparent;
        }

        //------- FIN EVENTO LEAVE ---------
        #endregion

        #region Efecto entrada / FadeIn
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

        #region Efecto salida / FadeOut
        private void timerFadeOut_Tick(object sender, EventArgs e)
        {
            this.Opacity -= 0.1;
            if (this.Opacity == 0)
            {
                timerFadeOut.Stop();
                this.WindowState = FormWindowState.Minimized; // Minimiza la ventana
            }
        }











        #endregion

        #region Evento Load AIO
        private void AIO_Parking_Principal_Load(object sender, EventArgs e)
        {
            this.Opacity = 0.0;
            timerFadeIn.Start();
            // Ajustar la ubicación del control ppCarrito justo debajo del botón btnCarrito
            ppCarrito1.Location = new Point(botonRedondeadosCarrito.Left - 100, botonRedondeadosCarrito.Bottom + 5);
            ppCarrito1.Visible = false; // Asegurarse de que esté oculto al inicio

        }
        #endregion

        private void panelGradienteContenedorOpciones_MouseClick(object sender, MouseEventArgs e)
        {
            ppCarrito1.Visible = false;
        }

        private void panelContenedorVistas_MouseClick(object sender, MouseEventArgs e)
        {
            ppCarrito1.Visible = false;
        }
    }
}

