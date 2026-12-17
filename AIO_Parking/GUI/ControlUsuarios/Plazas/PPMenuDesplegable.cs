using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios.Plazas
{
    public partial class PPMenuDesplegable : UserControl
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



        public PPMenuDesplegable()
        {
            InitializeComponent();
            InitializeComponentPersonalizado();

     

        }



        #region InitPersonalizado
        private void InitializeComponentPersonalizado()
        {
            this.BorderStyle = BorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelMenu.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelMenu.Width, panelMenu.Height, 10, 10));


        }
        #endregion

        #region Get and Set
        private int id;

        private int estadoPlaza;
        private string matricula;
        private DateTime horaInicio;
        private DateTime horaSalida;
        private PictureBox pictureBoxControl;

        public int Id
        {
            get
            {
                return id;
            }

            set
            {
                id = value;
            }
        }

        public int EstadoPlaza
        {
            get
            {
                return estadoPlaza;
            }

            set
            {
                estadoPlaza = value;
            }
        }


        public string Matricula
        {
            get
            {
                return textBoxBordesRedondeadosMatricula.Textos;
            }

            set
            {
                textBoxBordesRedondeadosMatricula.Textos = value;
            }
        }

        public DateTime HoraInicio
        {
            get
            {
                return horaInicio;
            }

            set
            {
                horaInicio = value;
            }
        }

        public DateTime HoraSalida
        {
            get
            {
                return horaSalida;
            }

            set
            {
                horaSalida = value;
            }
        }

        public PictureBox PictureBoxControl
        {
            get
            {
                return pictureBoxControl;
            }

            set
            {
                pictureBoxControl = value;
            }
        }
        #endregion



    }


}
