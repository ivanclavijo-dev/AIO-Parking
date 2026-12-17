using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios.Filtros
{
    public partial class PPFiltroUsuario : UserControl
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
        public PPFiltroUsuario()
        {
            InitializeComponent();
            InitializeComponentFiltro();
        }
        #endregion

        #region InitiPersonalizado
        private void InitializeComponentFiltro()
        {
            //Bordes redondos
            this.BorderStyle = BorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelContenedor.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedor.Width, panelContenedor.Height, 10, 10));
            panelCajero.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelCajero.Width, panelCajero.Height, 10, 10));
            panelGerente.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelGerente.Width, panelGerente.Height, 10, 10));
            panelJefeServicio.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelJefeServicio.Width, panelJefeServicio.Height, 10, 10));
            panelEjecutivoServicio.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelEjecutivoServicio.Width, panelEjecutivoServicio.Height, 10, 10));

            // Si se desmarca, cambia la imagen y oculta la contraseña con puntos
            checkBoxCajero.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxGerente.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxJefeServicio.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxEjecutivoServicio.Image = Properties.Resources.iconoFiltroCheck20;


        }
        #endregion

        #region Getters and Setters
        [Category("Propiedades Personalizadas")]
        public bool IsCheckedCajero
        {
            get
            {
                return checkBoxCajero.Checked;
            }

            set
            {
                checkBoxCajero.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedEjecutivoServicio
        {
            get
            {
                return checkBoxEjecutivoServicio.Checked;
            }

            set
            {
                checkBoxEjecutivoServicio.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedJefeServicio
        {
            get
            {
                return checkBoxJefeServicio.Checked;
            }

            set
            {
                checkBoxJefeServicio.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedGerente
        {
            get
            {
                return checkBoxGerente.Checked;
            }

            set
            {
                checkBoxGerente.Checked = value;

            }
        }

        #endregion

        #region DesclickearOtroCheckBox
        private void DesclickearOtrosChecksBox(CheckBox selectedCheckBox)
        {
            // Lista de todos los checkbox
            var checkBoxes = new[]
            {
            checkBoxCajero,
            checkBoxGerente,
            checkBoxJefeServicio,
            checkBoxEjecutivoServicio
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
        private void checkBoxCajero_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxCajero.Checked)
            {
                checkBoxCajero.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxCajero);
            }
            else
            {
                checkBoxCajero.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }

        private void checkBoxGerente_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxGerente.Checked)
            {
                checkBoxGerente.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxGerente);
            }
            else
            {
                checkBoxGerente.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }

        private void checkBoxJefeServicio_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxJefeServicio.Checked)
            {
                checkBoxJefeServicio.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxJefeServicio);
            }
            else
            {
                checkBoxJefeServicio.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }

        private void checkBoxEjecutivoServicio_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxEjecutivoServicio.Checked)
            {
                checkBoxEjecutivoServicio.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxEjecutivoServicio);
            }
            else
            {
                checkBoxEjecutivoServicio.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }
        #endregion
    }
}
