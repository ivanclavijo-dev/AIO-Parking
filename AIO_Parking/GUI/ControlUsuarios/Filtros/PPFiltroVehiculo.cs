using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios.Filtros
{
    public partial class PPFiltroVehiculo : UserControl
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
        public PPFiltroVehiculo()
        {
            InitializeComponent();
            InitializeComponentFiltro();
        }


        private void InitializeComponentFiltro()
        {
            //Bordes redondos
            this.BorderStyle = BorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelContenedor.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedor.Width, panelContenedor.Height, 10, 10));

            panelAuto.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelAuto.Width, panelAuto.Height, 10, 10));
            panelMoto.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelMoto.Width, panelMoto.Height, 10, 10));
            panelCamionP.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelCamionP.Width, panelCamionP.Height, 10, 10));
            panelCamionU.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelCamionU.Width, panelCamionU.Height, 10, 10));
            panelCamioneta.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelCamioneta.Width, panelCamioneta.Height, 10, 10));

            checkBoxAuto.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxMoto.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxCamioneta.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxCamionP.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxCamionU.Image = Properties.Resources.iconoFiltroCheck20;


        }

        #region Get and Set
        [Category("Propiedades Personalizadas")]
        public bool IsCheckedAuto
        {
            get
            {
                return checkBoxAuto.Checked;
            }

            set
            {
                checkBoxAuto.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedMoto
        {
            get
            {
                return checkBoxMoto.Checked;
            }

            set
            {
                checkBoxMoto.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedCamioneta
        {
            get
            {
                return checkBoxCamioneta.Checked;
            }

            set
            {
                checkBoxCamioneta.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedCamionP
        {
            get
            {
                return checkBoxCamionP.Checked;
            }

            set
            {
                checkBoxCamionP.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedCamionU
        {
            get
            {
                return checkBoxCamionU.Checked;
            }

            set
            {
                checkBoxCamionU.Checked = value;

            }
        }
        #endregion

        #region Método desclickeado
        private void DesclickearOtrosChecksBox(CheckBox selectedCheckBox)
        {
            // Lista de todos los checkbox
            var checkBoxes = new[]
            {


            checkBoxAuto,
            checkBoxMoto,
            checkBoxCamioneta,
            checkBoxCamionP,
            checkBoxCamionU,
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

        private void checkBoxAuto_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAuto.Checked)
            {
                checkBoxAuto.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxAuto);
            }
            else
            {
                checkBoxAuto.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }

        private void checkBoxMoto_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxMoto.Checked)
            {
                checkBoxMoto.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxMoto);
            }
            else
            {
                checkBoxMoto.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }

        private void checkBoxCamioneta_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxCamioneta.Checked)
            {
                checkBoxCamioneta.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxCamioneta);
            }
            else
            {
                checkBoxCamioneta.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }

        private void checkBoxCamionP_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxCamionP.Checked)
            {
                checkBoxCamionP.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxCamionP);
            }
            else
            {
                checkBoxCamionP.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }

        private void checkBoxCamionU_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxCamionU.Checked)
            {
                checkBoxCamionU.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxCamionU);
            }
            else
            {
                checkBoxCamionU.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }
    }
}
