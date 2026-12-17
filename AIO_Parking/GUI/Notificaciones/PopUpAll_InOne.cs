using System;
using System.Collections.Generic;
using System.Drawing;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;



namespace AIO_Parking.GUI.Notificaciones
{
    public partial class PopUpAll_InOne : MetroFramework.Forms.MetroForm
    {
        public Form AIO_Parking_Principal;
        string rutaExito = @"sonidoNotificaciones\sonidoExito.wav";
        string rutaError = @"sonidoNotificaciones\sonidoError.wav";
        string rutaAdvertencia = @"sonidoNotificaciones\sonidoAdvertencia.wav";
        string rutaInfo = @"sonidoNotificaciones\sonidoInfo.wav";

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

        #region Constructor principal
        public PopUpAll_InOne(Form principal, int idError)
        {
            InitializeComponent();
            AIO_Parking_Principal = principal;
            InitComponentPopUpsPersonalizado();

            // Actualiza la ubicación en cada cambio
            AIO_Parking_Principal.LocationChanged += (s, e) => ObtenerPosicionEnFormPrincipal(this);

            //Colores del texto y progress bar, no borrar por ahora
            //Color advertencia rgb: 247,203,41 ok
            //color error grave rgb: 227,50,45 ok
            //color error rgb: 227,50,45 ok
            //color éxito rgb: 57,155,53 ok
            //color info rgb: 18,136,191 ok
            #endregion


            switch (idError)
            {
                case 1:
                    SonidosNotificaciones();
                    soundPlayers["sonidoExito"].Play();
                    lblTipoAlerta.Text = "ÉXITO";
                    lblMensajeAlerta.Text = "Datos guardados correctamente."; //Se utiliza cuando se guarda correctamente un dato
                    ColorProgressBarPersonalizado = Color.FromArgb(57, 155, 53);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoExito;
                    break;

                case 2:
                    SonidosNotificaciones();
                    soundPlayers["sonidoExito"].Play();
                    lblTipoAlerta.Text = "ÉXITO";
                    lblMensajeAlerta.Text = "Cambios aplicados con éxito."; //Se utiliza cuando se modifica un cambio correctamente
                    ColorProgressBarPersonalizado = Color.FromArgb(57, 155, 53);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoExito;

                    break;
                case 3:
                    SonidosNotificaciones();
                    soundPlayers["sonidoExito"].Play();
                    lblTipoAlerta.Text = "ÉXITO";
                    lblMensajeAlerta.Text = "Registro eliminado correctamente."; //Se utiliza cuando se elimina un registro correctamente
                    ColorProgressBarPersonalizado = Color.FromArgb(57, 155, 53);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoExito;
                    break;

                case 4:
                    SonidosNotificaciones();
                    soundPlayers["sonidoExito"].Play();
                    lblTipoAlerta.Text = "ÉXITO";
                    lblMensajeAlerta.Text = "Operación completada con éxito."; //Se utiliza cuando se realiza una venta exitosamente o se genera un pdf correctamente
                    ColorProgressBarPersonalizado = Color.FromArgb(57, 155, 53);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoExito;
                    break;
                case 5:
                    SonidosNotificaciones();
                    soundPlayers["sonidoExito"].Play();
                    lblTipoAlerta.Text = "ÉXITO";
                    lblMensajeAlerta.Text = "Usuario creado éxitosamente."; //Se utiliza al crear un usuario correctamente
                    ColorProgressBarPersonalizado = Color.FromArgb(57, 155, 53);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoExito;
                    break;
                case 6:
                    SonidosNotificaciones();
                    soundPlayers["sonidoExito"].Play();
                    lblTipoAlerta.Text = "ÉXITO";
                    lblMensajeAlerta.Text = "Sesión iniciada con éxito."; //Se utiliza cuando una sesión se inicia correctamente
                    ColorProgressBarPersonalizado = Color.FromArgb(57, 155, 53);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoExito;
                    break;
                case 7:
                    SonidosNotificaciones();
                    soundPlayers["sonidoError"].Play();
                    lblTipoAlerta.Text = "ERROR CRÍTICO";
                    lblMensajeAlerta.Text = "Error al conectar con la base de datos."; //Se utiliza cuando al iniciar sesión u otro no se puede ya que no se conecta a la base de datos
                    ColorProgressBarPersonalizado = Color.FromArgb(227, 50, 45);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoPeligro;
                    break;
                case 8:
                    SonidosNotificaciones();
                    soundPlayers["sonidoError"].Play();
                    lblTipoAlerta.Text = "ERROR CRÍTICO";
                    lblMensajeAlerta.Text = "Error inesperado. Intente nuevamente."; //Se utiliza cuando al eliminar sucede un error por alguna excepción o cuando se cuelga y no se pudo realizar las operaciones
                    ColorProgressBarPersonalizado = Color.FromArgb(227, 50, 45);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoPeligro;
                    break;
                case 9:
                    SonidosNotificaciones();
                    soundPlayers["sonidoError"].Play();
                    lblTipoAlerta.Text = "ERROR";
                    lblMensajeAlerta.Text = "Datos inválidos. Verifique."; //Se utiliza cuando al llenar los textbox el usuario coloca un dato que no corresponde, como letras en la cédula o números en el nombre
                    ColorProgressBarPersonalizado = Color.FromArgb(227, 50, 45);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoError;
                    break;
                case 10:
                    SonidosNotificaciones();
                    soundPlayers["sonidoError"].Play();
                    lblTipoAlerta.Text = "ERROR";
                    lblMensajeAlerta.Text = "No se pudo guardar la información."; //Se utiliza cuando no se puede guardar un registro como un usuario, un cliente, etc
                    ColorProgressBarPersonalizado = Color.FromArgb(227, 50, 45);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoError;
                    break;
                case 11:
                    SonidosNotificaciones();
                    soundPlayers["sonidoError"].Play();
                    lblTipoAlerta.Text = "ERROR";
                    lblMensajeAlerta.Text = "No se pudo completar la operación."; //Se utiliza cuando generamos un pdf y surge un error que no permite que se complete la operacion o cuando una venta no puede realizarse
                    ColorProgressBarPersonalizado = Color.FromArgb(227, 50, 45);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoError;
                    break;
                case 12:
                    SonidosNotificaciones();
                    soundPlayers["sonidoError"].Play();
                    lblTipoAlerta.Text = "ERROR";
                    lblMensajeAlerta.Text = "Fallo en la autentificación del usuario."; //Se utiliza cuando se coloca el usuario incorrectamente
                    ColorProgressBarPersonalizado = Color.FromArgb(227, 50, 45);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoError;
                    break;
                case 13:
                    SonidosNotificaciones();
                    soundPlayers["sonidoError"].Play();
                    lblTipoAlerta.Text = "ERROR";
                    lblMensajeAlerta.Text = "No es posible eliminar el usuario en sesión."; //Se utiliza cuando un usuario se quiere eliminar asimismo estando en sesion
                    ColorProgressBarPersonalizado = Color.FromArgb(227, 50, 45);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoError;
                    break;
                case 14:
                    SonidosNotificaciones();
                    soundPlayers["sonidoError"].Play();
                    lblTipoAlerta.Text = "ERROR";
                    lblMensajeAlerta.Text = "Este usuario ya existe. Intenta nuevamente."; //Se utiliza cuando ya hay un usuario no un cliente, con el mismo nombre.
                    ColorProgressBarPersonalizado = Color.FromArgb(227, 50, 45);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoError;
                    break;
                case 15:
                    SonidosNotificaciones();
                    soundPlayers["sonidoAdvertencia"].Play();
                    lblTipoAlerta.Text = "ADVERTENCIA";
                    lblMensajeAlerta.Text = "Se detectaron datos duplicados."; //Se utiliza cuando estamos guardando un dato y este ya existe
                    ColorProgressBarPersonalizado = Color.FromArgb(255, 179, 0);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoAdvertencia;
                    break;
                case 16:
                    SonidosNotificaciones();
                    soundPlayers["sonidoAdvertencia"].Play();
                    lblTipoAlerta.Text = "ADVERTENCIA";
                    lblMensajeAlerta.Text = "Campos obligatorios sin completar."; //Se utiliza al guardar con datos vacíos que deben completarse
                    ColorProgressBarPersonalizado = Color.FromArgb(255, 179, 0);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoAdvertencia;
                    break;
                case 17:
                    SonidosNotificaciones();
                    soundPlayers["sonidoAdvertencia"].Play();
                    lblTipoAlerta.Text = "INFO";
                    lblMensajeAlerta.Text = "Plaza reservada por expirar.";
                    ColorProgressBarPersonalizado = Color.FromArgb(18, 136, 191); //Se utiliza para notificar al usuario que una plaza estará disponible pronto 
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoInfo;
                    break;
                case 18:
                    SonidosNotificaciones();
                    soundPlayers["sonidoInfo"].Play();
                    lblTipoAlerta.Text = "INFO";
                    lblMensajeAlerta.Text = "Operación cancelada exitosamente."; //Se utiliza cuando cancelamos una operación como cancelar una venta, cancelar la generación de una factura o cancelar el eliminar
                    ColorProgressBarPersonalizado = Color.FromArgb(18, 136, 191);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoInfo;
                    break;
                case 19:
                    SonidosNotificaciones();
                    soundPlayers["sonidoInfo"].Play();
                    lblTipoAlerta.Text = "INFO";
                    lblMensajeAlerta.Text = "Plaza reservada próxima a iniciar."; //Se utiliza cuando un usuario quiere registrar un vehículo en una plaza ya asignada a un mensual o sistemático y esta a punto de 
                    ColorProgressBarPersonalizado = Color.FromArgb(18, 136, 191); //comenzar su horario
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoInfo;
                    break;
                case 20:
                    SonidosNotificaciones();
                    soundPlayers["sonidoInfo"].Play();
                    lblTipoAlerta.Text = "INFO";
                    lblMensajeAlerta.Text = "Plaza reservada. Elija otra.";
                    ColorProgressBarPersonalizado = Color.FromArgb(18, 136, 191); //Se utiliza cuando ya hay una plaza asignada en el momento que se registra el vehículo o cuando 
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoInfo; //se quiere ingresar un vehículo a una plaza que ya está asignada y el que la alquila no vino, en su horario aunque no venga
                    break; //no se puede asignar porque no corresponde
                case 21:
                    SonidosNotificaciones();
                    soundPlayers["sonidoInfo"].Play();
                    lblTipoAlerta.Text = "INFO";
                    lblMensajeAlerta.Text = "No se encontraron resultados."; //Se utiliza cuando se realiza una búsqueda y el dato no existe
                    ColorProgressBarPersonalizado = Color.FromArgb(18, 136, 191);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoInfo;
                    break;
                case 22:
                    SonidosNotificaciones();
                    soundPlayers["sonidoInfo"].Play();
                    lblTipoAlerta.Text = "INFO";
                    lblMensajeAlerta.Text = "Plaza Ocupada. Elija otra.";
                    ColorProgressBarPersonalizado = Color.FromArgb(18, 136, 191); //Se utiliza cuando ya hay una plaza asignada en el momento que se registra el vehículo o cuando 
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoInfo; //se quiere ingresar un vehículo a una plaza que ya está asignada y el que la alquila no vino, en su horario aunque no venga
                    break; //no se puede asignar porque no corresponde

                case 23:
                    SonidosNotificaciones();
                    soundPlayers["sonidoInfo"].Play();
                    lblTipoAlerta.Text = "INFO";
                    lblMensajeAlerta.Text = "Servicio no disponible para este vehículo.";
                    ColorProgressBarPersonalizado = Color.FromArgb(18, 136, 191); //Se utiliza cuando ya hay una plaza asignada en el momento que se registra el vehículo o cuando 
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoInfo; //se quiere ingresar un vehículo a una plaza que ya está asignada y el que la alquila no vino, en su horario aunque no venga
                    break; //no se puede asignar porque no corresponde
                default:
                    SonidosNotificaciones();
                    soundPlayers["sonidoError"].Play();
                    lblTipoAlerta.Text = "ERROR CRÍTICO";
                    lblMensajeAlerta.Text = "Error en el procesamiento de la solicitud."; //Error por default en caso de que se rompa el código este u otro
                    ColorProgressBarPersonalizado = Color.FromArgb(227, 50, 45);
                    pictureBoxIconoAlerta.Image = Properties.Resources.iconoPeligro;
                    break;

            }

        }

        #region InitComponent personalizado
        //-------- MÉTODO PRINCIPAL CON LOS ESTILOS DE LOS COMPONENTES ---------------
        private void InitComponentPopUpsPersonalizado()
        {

            this.FormBorderStyle = FormBorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelNotificacion.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelNotificacion.Width, panelNotificacion.Height, 10, 10));
            panelBorde.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBorde.Width, panelBorde.Height, 10, 10));
        }
        #endregion

        #region Getter and Setters // Propiedades
        public Color ColorProgressBarPersonalizado
        {
            get { return panelProgressBarPersonalizado.BackColor; }
            set { panelBorde.BackColor = panelProgressBarPersonalizado.BackColor = lblTipoAlerta.ForeColor = lblMensajeAlerta.ForeColor = value; }
        }

        public Image IconoAlerta
        {
            get { return pictureBoxIconoAlerta.Image; }
            set { pictureBoxIconoAlerta.Image = value; }
        }

        public string TituloTipoAlerta
        {
            get { return lblTipoAlerta.Text; }
            set { lblTipoAlerta.Text = value; }
        }


        public string MensajeAlerta
        {
            get { return lblMensajeAlerta.Text; }
            set { lblMensajeAlerta.Text = value; }
        }
        #endregion

        #region Método para mostrar las notificaciones en la esquina
        private int alturaFinal; // Almacena la posición final de la notificación

        public void MostrarNotificacion()
        {
            ObtenerPosicionEnFormPrincipal(this);
            alturaFinal = this.Location.Y - 10; // Calcula la altura final
            timerEfectoDesplazamientoHaciaArriba.Start();

            // Timer que controla el desplazamiento
            timerEfectoAnimadopanelProgressBarPersonalizado.Start(); //Inicia el temporizador para la barra de progreso
            this.ShowDialog(); //Muestra la notificación
        }
        #endregion

        #region Método sonidos notificación
        private Dictionary<string, SoundPlayer> soundPlayers;

        public void SonidosNotificaciones()
        {
            soundPlayers = new Dictionary<string, SoundPlayer>
            {
                {"sonidoExito", new SoundPlayer(Properties.Resources.sonidoExito) },
                {"sonidoError", new SoundPlayer(Properties.Resources.sonidoError) },
                {"sonidoAdvertencia", new SoundPlayer(Properties.Resources.sonidoAdvertencia) },
                {"sonidoInfo", new SoundPlayer(Properties.Resources.sonidoInfo) }
            };
        }
        #endregion


        #region Ubicación de la notificacion en AIOParkingPrincipal
        public void ObtenerPosicionEnFormPrincipal(Form principal)
        {
            // Obtener la ubicación del formulario principal para ubicar el popUp
            int posX = AIO_Parking_Principal.Location.X + AIO_Parking_Principal.Width - this.Width - 20; // 25 píxeles de margen
            int posY = AIO_Parking_Principal.Location.Y + AIO_Parking_Principal.Height - this.Height - 8;

            // Asegurarse de que la posición no se salga de la pantalla cuando arrastro la ventana
            if (posX < 0) posX = 0;
            if (posY < 0) posY = 0;

            // Establece la nueva ubicación del panel de notificación
            this.Location = new Point(posX, posY);

        }
        #endregion

        #region Timer Efecto Desplazamiento hacía arriba
        private int desplazamiento = 10; // Define cuánto quiero que se desplace hacia arriba
        private void timerEfectoDesplazamientoHaciaArriba_Tick(object sender, EventArgs e)
        {
            // Mueve el control hacia arriba
            this.Top -= desplazamiento;

            // Detiene el temporizador si ha alcanzado la altura final deseada
            if (this.Top <= alturaFinal)
            {
                timerEfectoDesplazamientoHaciaArriba.Stop();

            }

        }
        #endregion

        #region Timer Efecto animado progress bar personalizada
        private void timerEfectoAnimadopanelProgressBarPersonalizado_Tick(object sender, EventArgs e)
        {
            panelProgressBarPersonalizado.Width = panelProgressBarPersonalizado.Width + 2;

            if (panelProgressBarPersonalizado.Width >= 330)
            {
                timerEfectoAnimadopanelProgressBarPersonalizado.Stop();
                this.Close();
            }
        }

        #endregion

    }
}