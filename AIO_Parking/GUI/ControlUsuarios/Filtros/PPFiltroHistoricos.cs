using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios.Filtros
{
    public partial class PPFiltroHistoricos : UserControl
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

        private bool filtroAplicado = false;

        #region Constructor principal
        public PPFiltroHistoricos()
        {
            InitializeComponent();
            InitializeComponentFiltro();
        }
        #endregion

        #region InitPersonalizado
        private void InitializeComponentFiltro()
        {
            //Bordes redondos
            this.BorderStyle = BorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelContenedor.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedor.Width, panelContenedor.Height, 10, 10));
            panelAlta.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelAlta.Width, panelAlta.Height, 10, 10));
            panelBaja.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBaja.Width, panelBaja.Height, 10, 10));
            panelModificacion.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelModificacion.Width, panelModificacion.Height, 10, 10));

            // Si se desmarca, cambia la imagen y oculta la contraseña con puntos
            checkBoxAlta.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxBaja.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxModificacion.Image = Properties.Resources.iconoFiltroCheck20;


        }
        #endregion

        #region Getters and Setters
        [Category("Propiedades Personalizadas")]
        public bool IsCheckedAlta
        {
            get
            {
                return checkBoxAlta.Checked;
            }

            set
            {
                checkBoxAlta.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedBaja
        {
            get
            {
                return checkBoxBaja.Checked;
            }

            set
            {
                checkBoxBaja.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedModificacion
        {
            get
            {
                return checkBoxModificacion.Checked;
            }

            set
            {
                checkBoxModificacion.Checked = value;

            }
        }

        #endregion

        #region DesclickearOtroCheckBox
        private void DesclickearOtrosChecksBox(CheckBox selectedCheckBox)
        {
            // Lista de todos los checkbox
            var checkBoxes = new[]
            {
            checkBoxAlta,
            checkBoxBaja,
            checkBoxModificacion,

        };

            foreach (var checkBox in checkBoxes)
            {
                if (checkBox != selectedCheckBox)
                {
                    checkBox.Checked = false;
                    checkBox.Image = Properties.Resources.iconoFiltroCheck20;

                }
            }
        }


        #endregion

        #region Checkbox Changed

        private void checkBoxAlta_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAlta.Checked)
            {
                checkBoxAlta.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxAlta);
            }
            else
            {
                checkBoxAlta.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }

        private void checkBoxBaja_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxBaja.Checked)
            {
                checkBoxBaja.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxBaja);
            }
            else
            {
                checkBoxBaja.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }

        private void checkBoxModificacion_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxModificacion.Checked)
            {
                checkBoxModificacion.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxModificacion);
            }
            else
            {
                checkBoxModificacion.Image = Properties.Resources.iconoFiltroCheck20;
            }

        }
        #endregion


    }
}

