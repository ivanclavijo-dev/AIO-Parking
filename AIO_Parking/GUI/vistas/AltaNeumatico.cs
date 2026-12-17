using AIO_Parking.GUI.Notificaciones;
using Logica.Validacion;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class AltaNeumatico : Form
    {

        #region Código bordes redondeados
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

        private AIO_Parking_Principal AIOprincipal;
        private bool modoModificar = false;
        private bool todoBienMarca = false;
        private bool todoBienModelo = false;
        private bool todoBienRodado = false;
        private bool todoBienPerfil = false;
        private bool todoBienDisponibilidad = false;
        private bool todoBienAncho = false;
        private bool todoBienPrecio = false;
        private bool todoBienStock = false;
        private int idServicio = -1;
        private int idNeumatico = -1;
        private string rutaImagen;



        public AltaNeumatico(AIO_Parking_Principal AIOprincipal)
        {
            InitializeComponent();
            InitializeComponentAltaNeumaticos();
            this.AIOprincipal = AIOprincipal;

        }


        private void InitializeComponentAltaNeumaticos()
        {
            panelContenedor.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedor.Width, panelContenedor.Height, 10, 10));
            pictureBoxFoto2.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, pictureBoxFoto2.Width, pictureBoxFoto2.Height, 10, 10));
            panelBorde.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBorde.Width, panelBorde.Height, 10, 10));

        }

        private void botonRedondeadosAñadir_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (modoModificar)
                {

                    ValidarCamposVacios();
                    // GuardarFotoPerfil();
                    if (todoBienMarca && todoBienModelo && todoBienRodado && todoBienPerfil && todoBienDisponibilidad && todoBienAncho && todoBienPrecio && todoBienStock)
                    {
                        ValidarFormato();
                        if (todoBienMarca && todoBienModelo && todoBienRodado && todoBienPerfil && todoBienDisponibilidad && todoBienAncho && todoBienPrecio && todoBienStock)
                        {
                            int marca = comboBoxMarca.SelectedIndex;
                            string modelo = textBoxBordesRedondeadosModelo.Textos;
                            int rodado = Convert.ToInt32(comboBoxRodado.SelectedItem);
                            int perfil = Convert.ToInt32(comboBoxPerfil.SelectedItem);
                            int disponibilidad = comboBoxDisponibilidad.SelectedIndex;
                            int ancho = Convert.ToInt32(textBoxAncho.Textos);
                            int precio = Convert.ToInt32(textBoxBordesRedondeadosPrecio.Textos);
                            int stock = (int)numericUpDownCantidad.Value;
                            int id = idNeumatico;


                            Logica.Modificacion.LogicaModificacionesNeumaticos logicaModificar = new Logica.Modificacion.LogicaModificacionesNeumaticos();
                            int resultado = logicaModificar.modificarNeumatico(id, marca, modelo, rodado, perfil, ancho, stock, rutaImagen);

                            Logica.Modificacion.LogicaModificacionesServicio logicaModificarServicio = new Logica.Modificacion.LogicaModificacionesServicio();
                            int resultadoDos = logicaModificarServicio.modificarServicio(idServicio, precio, disponibilidad);
                            switch (resultado)
                            {
                                case 0:
                                    MostrarPanelNotificaciones(10); //error al guardar la información
                                    break;
                                case 1:
                                    LimpiezaDatos();
                                    MostrarPanelNotificaciones(2); //datos guardados correctamente

                                    break;
                                case 2:
                                    MostrarPanelNotificaciones(7); //error de base de datos 
                                    break;
                            }
                        }
                        else
                        {
                            MostrarPanelNotificaciones(9); //Datos inválidos
                        }
                    }
                    else
                    {
                        MostrarPanelNotificaciones(16); // Datos Vacíos
                    }
                }
                else
                {
                    ValidarCamposVacios();
                    if (todoBienMarca && todoBienModelo && todoBienRodado && todoBienPerfil && todoBienDisponibilidad && todoBienAncho && todoBienPrecio && todoBienStock)
                    {
                        ValidarFormato();
                        if (todoBienMarca && todoBienModelo && todoBienRodado && todoBienPerfil && todoBienDisponibilidad && todoBienAncho && todoBienPrecio && todoBienStock)
                        {
                            int marca = comboBoxMarca.SelectedIndex;
                            string modelo = textBoxBordesRedondeadosModelo.Textos;
                            int rodado = Convert.ToInt32(comboBoxRodado.SelectedItem);
                            int perfil = Convert.ToInt32(comboBoxPerfil.SelectedItem);
                            int disponibilidad = comboBoxDisponibilidad.SelectedIndex;
                            int ancho = Convert.ToInt32(textBoxAncho.Textos);
                            int precio = Convert.ToInt32(textBoxBordesRedondeadosPrecio.Textos);
                            int stock = (int)numericUpDownCantidad.Value;

                            Logica.Altas.LogicaNeumatico logicaAlta = new Logica.Altas.LogicaNeumatico();
                            switch (logicaAlta.altaNeumatico(marca, modelo, rodado, perfil, disponibilidad, ancho, precio, stock, ""))
                            {
                                case 0:
                                    MostrarPanelNotificaciones(10); //error al guardar la información
                                    break;
                                case 1:
                                    LimpiezaDatos();
                                    MostrarPanelNotificaciones(1); //datos guardados correctamente

                                    break;
                                case 2:
                                    MostrarPanelNotificaciones(7); //error de base de datos 
                                    break;
                                case 3:

                                    MostrarPanelNotificaciones(15); //Datos duplicados
                                    break;
                            }
                        }
                        else
                        {
                            MostrarPanelNotificaciones(9); //Datos inválidos
                        }
                    }
                    else
                    {
                        MostrarPanelNotificaciones(16); // Datos Vacíos
                    }

                }
            }
        }

        #region Mouse Click Atrás y Añadir
        private void botonRedondeadosAtrás_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Servicios servicio = new Servicios(this.AIOprincipal);
                AIOprincipal.abrirForm(servicio);
            }
        }


        private void botonRedondeadosAñadirFoto_MouseClick_1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                OpenFileDialog foto = new OpenFileDialog();
                foto.Filter = "archivos de imagenes (*.png; *.jpg; *.jpeg) | *.png; *.jpg; *.jpeg";
                if (foto.ShowDialog() == DialogResult.OK)
                {
                    pictureBoxFoto2.Image = Image.FromFile(foto.FileName);
                    pictureBoxFoto2.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }
        #endregion

        #region LimpiezaDatos
        private void LimpiezaDatos()
        {
            // Limpiar los textos de los TextBox
            textBoxAncho.Textos = "";
            textBoxBordesRedondeadosModelo.Textos = "";
            textBoxBordesRedondeadosPrecio.Textos = "";

            // Restablecer el color de los bordes a transparente (o al color original)
            textBoxBordesRedondeadosPrecio.ColorBorde = Color.Transparent;
            textBoxAncho.ColorBorde = Color.Transparent;
            textBoxBordesRedondeadosModelo.ColorBorde = Color.Transparent;



            // Restablecer las banderas de validación
            todoBienAncho = false;
            todoBienDisponibilidad = false;
            todoBienMarca = false;
            todoBienModelo = false;
            todoBienPerfil = false;
            todoBienPrecio = false;
            todoBienRodado = false;
            todoBienStock = false;
        }
        #endregion

        #region ValidarCampos Vacios
        private void ValidarCamposVacios()
        {
            // Validación del modelo (campo vacío)
            if (textBoxBordesRedondeadosModelo.Textos == "")
            {
                todoBienModelo = false;
                textBoxBordesRedondeadosModelo.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienModelo = true;
                textBoxBordesRedondeadosModelo.ColorBorde = Color.Transparent;
            }

            // Validación del ancho (campo vacío)
            if (textBoxAncho.Textos == "")
            {
                todoBienAncho = false;
                textBoxAncho.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienAncho = true;
                textBoxAncho.ColorBorde = Color.Transparent;
            }

            // Validación del precio (campo vacío)
            if (textBoxBordesRedondeadosPrecio.Textos == "")
            {
                todoBienPrecio = false;
                textBoxBordesRedondeadosPrecio.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienPrecio = true;
                textBoxBordesRedondeadosPrecio.ColorBorde = Color.Transparent;
            }

            // Validación de disponibilidad (combo box vacío)
            if (comboBoxDisponibilidad.SelectedIndex == -1)
            {
                todoBienDisponibilidad = false;
                comboBoxDisponibilidad.BackColor = Color.IndianRed;
                comboBoxDisponibilidad.ForeColor = Color.White;
            }
            else
            {
                todoBienDisponibilidad = true;
                comboBoxDisponibilidad.BackColor = Color.WhiteSmoke;
                comboBoxDisponibilidad.ForeColor = Color.DimGray;
            }

            // Validación de marca (combo box vacío)
            if (comboBoxMarca.SelectedIndex == -1)
            {
                todoBienMarca = false;
                comboBoxMarca.BackColor = Color.IndianRed;
                comboBoxMarca.ForeColor = Color.White;
            }
            else
            {
                todoBienMarca = true;
                comboBoxMarca.BackColor = Color.WhiteSmoke;
                comboBoxMarca.ForeColor = Color.DimGray;
            }

            // Validación del rodado (combo box vacío)
            if (comboBoxRodado.SelectedIndex == -1)
            {
                todoBienRodado = false;
                comboBoxRodado.BackColor = Color.IndianRed;
                comboBoxRodado.ForeColor = Color.White;
            }
            else
            {
                todoBienRodado = true;
                comboBoxRodado.BackColor = Color.WhiteSmoke;
                comboBoxRodado.ForeColor = Color.DimGray;
            }

            // Validación del perfil (combo box vacío)
            if (comboBoxPerfil.SelectedIndex == -1)
            {
                todoBienPerfil = false;
                comboBoxPerfil.BackColor = Color.IndianRed;
                comboBoxPerfil.ForeColor = Color.White;
            }
            else
            {
                todoBienPerfil = true;
                comboBoxPerfil.BackColor = Color.WhiteSmoke;
                comboBoxPerfil.ForeColor = Color.DimGray;
            }

            // Validación del stock (numeric up down vacío)
            if ((int)numericUpDownCantidad.Value == 0)
            {
                todoBienStock = false;
                numericUpDownCantidad.BackColor = Color.IndianRed;
            }
            else
            {
                todoBienStock = true;
                numericUpDownCantidad.BackColor = Color.WhiteSmoke;
            }
        }
        #endregion

        #region ValidarFormatos
        private void ValidarFormato()
        {
            ValidacionesGenerales validacion = new ValidacionesGenerales();

            // Validación del modelo (letras y números)
            if (!validacion.validarLetrasyNumeros(textBoxBordesRedondeadosModelo.Textos))
            {
                todoBienModelo = false;
                textBoxBordesRedondeadosModelo.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienModelo = true;
                textBoxBordesRedondeadosModelo.ColorBorde = Color.Transparent;
            }

            // Validación del ancho (solo números y mayor o igual a 0)
            if (!validacion.validarNumeros(textBoxAncho.Textos) || Convert.ToInt32(textBoxAncho.Textos) < 0)
            {
                todoBienAncho = false;
                textBoxAncho.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienAncho = true;
                textBoxAncho.ColorBorde = Color.Transparent;
            }

            // Validación del precio (solo números y mayor o igual a 0)
            if (!validacion.validarNumeros(textBoxBordesRedondeadosPrecio.Textos) || Convert.ToInt32(textBoxBordesRedondeadosPrecio.Textos) < 0)
            {
                todoBienPrecio = false;
                textBoxBordesRedondeadosPrecio.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienPrecio = true;
                textBoxBordesRedondeadosPrecio.ColorBorde = Color.Transparent;
            }
        }
        #endregion

        #region Notificaciones
        private void MostrarPanelNotificaciones(int idError)
        {
            PopUpAll_InOne popups = new PopUpAll_InOne(AIOprincipal, idError);
            popups.MostrarNotificacion();
        }
        #endregion

        #region Propiedades

        public int IdServicio
        {
            get { return idServicio; }
            set { idServicio = value; }
        }
        public int IdNeumatico
        {
            get { return idNeumatico; }
            set { idNeumatico = value; }
        }
        public int MarcaNeumatico
        {
            get { return comboBoxMarca.SelectedIndex; }
            set { comboBoxMarca.SelectedIndex = value; }
        }
        public string ModeloNeumatico
        {
            get { return textBoxBordesRedondeadosModelo.Textos; }
            set { textBoxBordesRedondeadosModelo.Textos = value; }
        }
        public int RodadoNeumatico
        {
            get { return comboBoxRodado.SelectedIndex; }
            set { comboBoxRodado.SelectedIndex = value; }
        }
        public int PerfilNeumatico
        {
            get { return comboBoxPerfil.SelectedIndex; }
            set { comboBoxPerfil.SelectedIndex = value; }
        }
        public int DisponibilidadNeumatico
        {
            get { return comboBoxDisponibilidad.SelectedIndex; }
            set { comboBoxDisponibilidad.SelectedIndex = value; }
        }
        public string AnchoNeumatico
        {
            get { return textBoxAncho.Textos; }
            set { textBoxAncho.Textos = value; }
        }
        public string PrecioNeumatico
        {
            get { return textBoxBordesRedondeadosPrecio.Textos; }
            set { textBoxBordesRedondeadosPrecio.Textos = value; }
        }

        public int CantidadNeumatico
        {
            get { return (int)numericUpDownCantidad.Value; }
            set { numericUpDownCantidad.Value = value; }
        }

        public string RutaImagen
        {
            get { return rutaImagen; }
            set { rutaImagen = value; }
        }

        public bool ModoModificar
        {
            get { return modoModificar; }
            set
            {
                if (value)
                {

                    lblAltaNeumatico.Text = "MODIFICAR NEUMÁTICO";

                    modoModificar = true;
                }
            }
        }
        #endregion
    }
}
