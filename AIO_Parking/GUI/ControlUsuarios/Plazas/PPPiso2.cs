using AIO_Parking.GUI.Notificaciones;
using DTO.ObjetosDTO;
using Logica.Validacion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios.Plazas
{
    public partial class PPPiso2 : UserControl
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

        #region Variables
        private List<PlazaDTO> plazaDTOs;

        // Inicializa una lista de PictureBox que se usará para las plazas
        private List<PictureBox> pictureBoxes = new List<PictureBox>();
        private PPMenuDesplegable menu; // Declaración del menú desplegable
        private Dictionary<PictureBox, Plaza> plazas; // Diccionario que mapea un PictureBox con una plaza
        private PictureBox pictureBoxClicked; // Imagen de la plaza seleccionada

        private enum EstadoPlaza { Libre, Ocupado, Reservado } // Enum que representa el estado de las plazas
        private TextBox textBoxBordesRedondeadosMatricula;
        private AIO_Parking_Principal AIOprincipal;
        private Dictionary<int, Label> idToLabelMap; // Nuevo diccionario para mapear IDs con Labels
        #endregion

        #region Init Por Defecto
        public PPPiso2(AIO_Parking_Principal AIOprincipal)
        {
            InitializeComponent();
            InitializeComponentPersonalizado();
            InicializarPictureBoxes();
            InicializarLabelsMatricula();
            InicializarLabelsP2Fila3();
            ingresarMatriculas();

            menu = new PPMenuDesplegable(); // Instanciamos el menú desplegable
            menu.Visible = false; // Inicialmente lo ocultamos
            this.Controls.Add(menu); // Agregamos el menú a los controles del UserControl

            this.AIOprincipal = AIOprincipal;

            this.Load += new EventHandler(PPPiso2_Load); // Asocia el evento de carga del UserControl

        }
        #endregion

        #region SeteoLabels
        private void InicializarLabelsP2Fila3()
        {

            int startNumber = 61;  // Comenzará desde 60

            // Para tableLayoutPanel2 
            for (int col = 0; col < tableLayoutPanel1.ColumnCount; col++)
            {
                Control control = tableLayoutPanel1.GetControlFromPosition(col, 2);
                if (control is Label label)
                {
                    label.Text = $"P2 - {startNumber}";
                    startNumber++;
                }
            }

           
            for (int col = 0; col < tableLayoutPanel2.ColumnCount; col++)
            {
                Control control = tableLayoutPanel2.GetControlFromPosition(col, 2);
                if (control is Label label)
                {
                    label.Text = $"P2 - {startNumber}";
                    startNumber++;
                }
            }
        }
        #endregion

        #region Init Personalizado
        private void InitializeComponentPersonalizado()
        {
            this.BorderStyle = BorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelBorde.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBorde.Width, panelBorde.Height, 10, 10));
            panelContenedor.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedor.Width, panelContenedor.Height, 10, 10));
        }
        #endregion

        #region Get and Set
        private class Plaza
        {
            private int id;  // ID de la plaza
            public int Id
            {
                get { return id; }
                set { id = value; }
            }

            private EstadoPlaza estado;  // Estado de la plaza
            public EstadoPlaza Estado
            {
                get { return estado; }
                set { estado = value; }
            }

            private string matricula;  // Matrícula del vehículo que ocupa la plaza
            public string Matricula
            {
                get { return matricula; }
                set { matricula = value; }
            }

            private DateTime horaInicio;  // Hora de ingreso del vehículo
            public DateTime HoraInicio
            {
                get { return horaInicio; }
                set { horaInicio = value; }
            }

            private DateTime horaSalida;  // Hora de salida del vehículo
            public DateTime HoraSalida
            {
                get { return horaSalida; }
                set { horaSalida = value; }
            }
        }

        private Image ocupadoImage;  // Imagen que representa una plaza ocupada

        // Propiedad personalizada para la imagen de plazas ocupadas
        [Category("Propiedades Personalizadas")]
        public Image OcupadoImage
        {
            get { return ocupadoImage; }
            set
            {
                ocupadoImage = value;
                UpdatePictureBoxImages(); // Actualiza las imágenes de las plazas
            }
        }
        #endregion

        #region EventoLoad
        private void PPPiso2_Load(object sender, EventArgs e)
        {
            //Cargamos los eventos de los botones del pp
            menu.botonRedondeadosIngreso.MouseClick += BotonRedondeadosIngreso_MouseClick1;
            menu.botonRedondeadosSalida.MouseClick += BotonRedondeadosSalida_MouseClick;
        }
        #endregion

        #region MouseClick Btn Ingreso y Salida y picturebox

        private void panelContenedor_MouseClick(object sender, MouseEventArgs e)
        {
            if (!menu.ClientRectangle.Contains(menu.PointToClient(this.PointToScreen(e.Location))))
            {
                menu.Hide();

            }
        }

        private void PictureBox_MouseClick(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Left)
            {
                pictureBoxClicked = sender as PictureBox; // Guardar el PictureBox clickeado

                if (plazas.TryGetValue(pictureBoxClicked, out Plaza plazaClickeada))
                {
                    Console.WriteLine($"------------------------");
                    Console.WriteLine($"Plaza clickeada:");
                    Console.WriteLine($"Nombre PictureBox: {pictureBoxClicked.Name}");
                    Console.WriteLine($"ID de la plaza: {plazaClickeada.Id}");
                    Console.WriteLine($"Estado: {plazaClickeada.Estado}");
                    Console.WriteLine($"Ubicación: ({pictureBoxClicked.Location.X}, {pictureBoxClicked.Location.Y})");
                    Console.WriteLine($"------------------------");
                }

                LocalizarMenuDesplegable(pictureBoxClicked); // Mostrar el menú en la ubicación correcta
            }
        }


        private void BotonRedondeadosIngreso_MouseClick1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && pictureBoxClicked != null)
            {
                EstadoPlaza estadoActual = GetStateForPictureBox(pictureBoxClicked);

                ValidacionesGenerales validaciones = new ValidacionesGenerales();

                if (estadoActual == EstadoPlaza.Libre)
                {
                    // Obtener la matrícula del TextBox
                    // Obtener la matrícula del TextBox del menú desplegable
                    string matricula = menu.Matricula;
                    if (validaciones.validarFormatoMatricula(matricula))
                    {
                        Logica.Altas.LogicaPlaza logicaPlaza = new Logica.Altas.LogicaPlaza();
                        int resultado = logicaPlaza.altaIngresoPlaza(plazas[pictureBoxClicked].Id, matricula);

                        switch (resultado)
                        {
                            case 1:
                                SetStateForPictureBox(pictureBoxClicked, EstadoPlaza.Ocupado);
                                plazas[pictureBoxClicked].Matricula = matricula;
                                plazas[pictureBoxClicked].HoraInicio = DateTime.Now;
                                menu.Visible = false;
                                // Actualizamos la imagen después del cambio de estado
                                UpdatePictureBoxImages();
                                // Actualizar el label correspondiente
                                int plazaId = plazas[pictureBoxClicked].Id;
                                if (idToLabelMap.ContainsKey(plazaId))
                                {
                                    idToLabelMap[plazaId].Text = matricula;
                                }
                                MostrarPanelNotificaciones(4); //operacion completada
                                break;
                            case 2:
                                MostrarPanelNotificaciones(10); //Error con la BD
                                break;
                            case 3:
                                MostrarPanelNotificaciones(9); //No existe el vehiculo
                                break;
                            case 4:
                                MostrarPanelNotificaciones(15); //El vehiculo ya esta dentro del parking o algun servicio
                                break;
                            case 5:
                                MostrarPanelNotificaciones(23); //El servicio para ese vehiculo no esta disponible
                                break;
                        }
                    }
                    else
                    {
                        //El formato de la matricula no es correcto
                        MostrarPanelNotificaciones(9);
                    }

                  
                }
                else
                {
                    //La plaza ya esta ocupada
                    MostrarPanelNotificaciones(22);
                }
            }
        }

        private void BotonRedondeadosSalida_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && pictureBoxClicked != null)
            {
                EstadoPlaza estadoActual = GetStateForPictureBox(pictureBoxClicked);

                if (estadoActual == EstadoPlaza.Ocupado)
                {
                    foreach (PlazaDTO plaza in plazaDTOs)
                    {
                        if (plaza.IdPlaza == plazas[pictureBoxClicked].Id)
                        {
                            Logica.Altas.LogicaPlaza instanciaLogicaPlaza = new Logica.Altas.LogicaPlaza();
                            int resultado = instanciaLogicaPlaza.altaSalidaPlaza(plaza);
                            switch (resultado)
                            {
                                case 0:
                                    //Algo salio mal
                                    MostrarPanelNotificaciones(8);
                                    break;
                                case 1:
                                    //Todo salio bien
                                    SetStateForPictureBox(pictureBoxClicked, EstadoPlaza.Libre);
                                    idToLabelMap[plazas[pictureBoxClicked].Id].Text = "";
                                    // Actualizamos la imagen después del cambio de estado
                                    UpdatePictureBoxImages();
                                    MostrarPanelNotificaciones(4);
                                    break;
                                case 2:
                                    //Error con la BD
                                    MostrarPanelNotificaciones(10);
                                    break;
                            }
                        }
                    }

                    plazas[pictureBoxClicked].HoraSalida = DateTime.Now;
                    // Limpiar el label correspondiente
                    int plazaId = plazas[pictureBoxClicked].Id;
                    if (idToLabelMap.ContainsKey(plazaId))
                    {
                        idToLabelMap[plazaId].Text = "";
                    }

                    plazas[pictureBoxClicked].Matricula = null;
                }
                else
                {
                    //No hay vehiculo que pueda salir
                }
            }

            
        }
        #endregion


        #region Inicializar PictureBox
        private void InicializarPictureBoxes()
        {
            Logica.PP.LogicaListarPlazas logicaListarPlazas = new Logica.PP.LogicaListarPlazas();
            plazaDTOs = logicaListarPlazas.listarPlazas(61, 90);
            plazas = new Dictionary<PictureBox, Plaza>();

            // Procesar tableLayoutPanel1 (plazas 58-69)
            int index = 61; // Comenzamos desde 58
            var pictureBoxesInOrder = new List<PictureBox>();

            // Primero recolectamos todos los PictureBox del tableLayoutPanel1
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                if (control is PictureBox pictureBox)
                {
                    pictureBoxesInOrder.Add(pictureBox);
                }
            }

            // Ordenamos los PictureBox por su posición X y luego Y
            pictureBoxesInOrder = pictureBoxesInOrder
                .OrderBy(pb => pb.Location.X)
                .ThenBy(pb => pb.Location.Y)
                .ToList();

            // Asignamos los IDs en orden
            foreach (var pictureBox in pictureBoxesInOrder)
            {
                pictureBoxes.Add(pictureBox);
                pictureBox.Name = $"pictureBox{index}";
                pictureBox.MouseClick += PictureBox_MouseClick;

                Plaza plaza = new Plaza { Id = index, Estado = EstadoPlaza.Libre };
                plazas[pictureBox] = plaza;
                index++;
            }

            int index2 = 73;
            var pictureBoxesInOrder2 = new List<PictureBox>();

            foreach (Control control in tableLayoutPanel2.Controls)
            {
                if (control is PictureBox pictureBox)
                {
                    pictureBoxesInOrder2.Add(pictureBox);
                }
            }

            pictureBoxesInOrder2 = pictureBoxesInOrder2
                .OrderBy(pb => pb.Location.X)
                .ThenBy(pb => pb.Location.Y)
                .ToList();

            foreach (var pictureBox in pictureBoxesInOrder2)
            {
                pictureBoxes.Add(pictureBox);
                pictureBox.Name = $"pictureBox{index2}";
                pictureBox.MouseClick += PictureBox_MouseClick;

                Plaza plaza = new Plaza { Id = index2, Estado = EstadoPlaza.Libre };
                plazas[pictureBox] = plaza;
                index2++;
            }

            foreach (PlazaDTO plazaDTO in plazaDTOs)
            {
                if (plazaDTO.EstadoPlaza == 0)
                {
                    if (plazas.ContainsKey(pictureBoxes.Find(p => p.Name == $"pictureBox{plazaDTO.IdPlaza}")))
                    {
                        plazas[pictureBoxes.Find(p => p.Name == $"pictureBox{plazaDTO.IdPlaza}")].Estado = EstadoPlaza.Ocupado;
                        plazas[pictureBoxes.Find(p => p.Name == $"pictureBox{plazaDTO.IdPlaza}")].Matricula = plazaDTO.Matricula;
                    }
                }

                ActualizarImagenesPlazas();
            }
        }
        #endregion

        #region Ingresar matriculas
        private void ingresarMatriculas()
        {
            foreach (PlazaDTO plazaDTO in plazaDTOs)
            {
                if (plazaDTO.EstadoPlaza == 0)
                {
                    if (idToLabelMap.ContainsKey(plazaDTO.IdPlaza))
                    {
                        idToLabelMap[plazaDTO.IdPlaza].Text = plazaDTO.Matricula;
                    }
                }
            }
        }
        #endregion

        #region Inicializar Labels
        private Label[] labelsMatricula; // Array para almacenar referencias a los labels existentes

        private void InicializarLabelsMatricula()
        {
            idToLabelMap = new Dictionary<int, Label>();

            // Obtener todos los labels de la primera fila del tableLayoutPanel1
            for (int col = 0; col < tableLayoutPanel1.ColumnCount; col++)
            {
                Control control = tableLayoutPanel1.GetControlFromPosition(col, 0);
                if (control is Label label)
                {
                    // Calculamos el ID correspondiente basado en la posición
                    // Asumiendo que los IDs comienzan desde 46 para la primera fila
                    int id = 61 + col;
                    idToLabelMap[id] = label;
                    label.Text = ""; // Inicializamos el label vacío
                }
            }

            // Obtener todos los labels de la primera fila del tableLayoutPanel1
            for (int col = 0; col < tableLayoutPanel2.ColumnCount; col++)
            {
                Control control = tableLayoutPanel2.GetControlFromPosition(col, 0);
                if (control is Label label)
                {
                    // Calculamos el ID correspondiente basado en la posición
                    // Asumiendo que los IDs comienzan desde 46 para la primera fila
                    int id = 73 + col;
                    idToLabelMap[id] = label;
                    label.Text = ""; // Inicializamos el label vacío
                }
            }
        }
        #endregion


        #region ObtenerEstado
        // Devuelve el estado de la plaza asociada al PictureBox
        private EstadoPlaza GetStateForPictureBox(PictureBox pictureBox)
        {
            // Intenta obtener la plaza asociada al PictureBox del diccionario 'plazas'
            if (plazas.TryGetValue(pictureBox, out var plaza))
            {
                // Si se encuentra, devuelve el estado de la plaza
                return plaza.Estado;
            }
            // Si no se encuentra el PictureBox en el diccionario, devuelve el estado Libre por defecto
            return EstadoPlaza.Libre;
        }
        #endregion

        #region Establecer nuevo Estado
        // Establece el nuevo estado para la plaza asociada al PictureBox
        private void SetStateForPictureBox(PictureBox pictureBox, EstadoPlaza nuevoEstado)
        {

            // Intenta obtener la plaza asociada al PictureBox del diccionario 'plazas'
            // 'out' permite que el método TryGetValue devuelva el objeto 'plaza' 
            // y al mismo tiempo verifica si existe una entrada en el diccionario para el PictureBox dado
            if (plazas.TryGetValue(pictureBox, out var plaza)) // 'var' se utiliza para inferir el tipo de 'plaza' automáticamente
            {
                // Si se encuentra, actualiza el estado de la plaza con el nuevo estado
                plaza.Estado = nuevoEstado; // Se establece el nuevo estado para la plaza
            }
        }
        #endregion

        #region ActualizarPictureBox
        private void UpdatePictureBoxImages()
        {
            // Verifica si hay un PictureBox que ha sido clickeado
            if (pictureBoxClicked != null)
            {
                // Comprueba si el estado de la plaza es Ocupado
                if (GetStateForPictureBox(pictureBoxClicked) == EstadoPlaza.Ocupado)
                {
                    // Si está ocupado, establece la imagen correspondiente desde los recursos del proyecto.
                    pictureBoxClicked.Image = Properties.Resources.autoPlazaHaciaArriba40;

                }
                else
                {
                    // Si no está ocupado, establece la imagen que representa el estado de la plaza libre o reservada
                    pictureBoxClicked.Image = ocupadoImage; // Vaciamos el picturebox
                }
            }
        }
        #endregion

        #region LocalizarMenu
        private void LocalizarMenuDesplegable(PictureBox selectedPictureBox)
        {
            Point locationOnForm = selectedPictureBox.PointToScreen(Point.Empty);
            Point locationOnControl = this.PointToClient(locationOnForm);

            int menuX = locationOnControl.X + (selectedPictureBox.Width / 2) - (menu.Width / 2);

            menu.Location = new Point(
                menuX,
                locationOnControl.Y + selectedPictureBox.Height
            );

            // Ajustar la posición del menú si se sale de los límites
            if (menu.Location.X < 0)
                menu.Location = new Point(0, menu.Location.Y);
            if (menu.Location.X + menu.Width > this.Width)
                menu.Location = new Point(this.Width - menu.Width, menu.Location.Y);
            if (menu.Location.Y + menu.Height > this.Height)
                menu.Location = new Point(menu.Location.X, this.Height - menu.Height - 2);

            menu.Show();
            menu.BringToFront();
        }
        #endregion

        #region Actualizar imagenes plazas
        private void ActualizarImagenesPlazas()
        {
            foreach (var pictureBox in pictureBoxes)
            {
                if (plazas.TryGetValue(pictureBox, out var plaza))
                {
                    if (plaza.Estado == EstadoPlaza.Ocupado)
                    {
                        pictureBox.Image = Properties.Resources.autoPlazaHaciaArriba40;
                    }
                    else
                    {
                        pictureBox.Image = ocupadoImage;
                    }
                }
            }
        }
        #endregion

        #region Método Mostrar Notificaciones
        private void MostrarPanelNotificaciones(int idError)
        {
            PopUpAll_InOne popups = new PopUpAll_InOne(AIOprincipal, idError);
            popups.MostrarNotificacion();
        }
        #endregion
    }
}

