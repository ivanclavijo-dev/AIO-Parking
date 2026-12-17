using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.ControlUsuarios.Filtros
{
    public partial class PPFiltroNeumatico : UserControl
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
        public PPFiltroNeumatico()
        {

            InitializeComponent();
            InitializeComponentFiltro();
        }

        #region InitComponent personalizado
        private void InitializeComponentFiltro()
        {
            //Bordes redondos
            this.BorderStyle = BorderStyle.None;
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            panelContenedor.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelContenedor.Width, panelContenedor.Height, 10, 10));

            panelPirelli.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelPirelli.Width, panelPirelli.Height, 10, 10));
            panelMichelin.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelMichelin.Width, panelMichelin.Height, 10, 10));
            panelBridgestone.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBridgestone.Width, panelBridgestone.Height, 10, 10));

            panelDisponible.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelDisponible.Width, panelDisponible.Height, 10, 10));
            panelNoDisponible.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelDisponible.Width, panelDisponible.Height, 10, 10));

            checkBoxPirelli.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxMichelin.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxBridgestone.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxDisponible.Image = Properties.Resources.iconoFiltroCheck20;
            checkBoxNoDisponible.Image = Properties.Resources.iconoFiltroCheck20;
        }

        #endregion

        #region Get and Set
        [Category("Propiedades Personalizadas")]
        public bool IsCheckedPirelli
        {
            get
            {
                return checkBoxPirelli.Checked;
            }

            set
            {
                checkBoxPirelli.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedMichelin
        {
            get
            {
                return checkBoxMichelin.Checked;
            }

            set
            {
                checkBoxMichelin.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedBridgestone
        {
            get
            {
                return checkBoxBridgestone.Checked;
            }

            set
            {
                checkBoxBridgestone.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedDisponible
        {
            get
            {
                return checkBoxDisponible.Checked;
            }

            set
            {
                checkBoxDisponible.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public bool IsCheckedNoDisponible
        {
            get
            {
                return checkBoxNoDisponible.Checked;
            }

            set
            {
                checkBoxNoDisponible.Checked = value;

            }
        }

        [Category("Propiedades Personalizadas")]
        public string PrecioMinimo
        {
            get
            {
                return textBoxBordesRedondeadosMinimo.Textos;
            }

            set
            {
                textBoxBordesRedondeadosMinimo.Textos = value;

            }
        }


        [Category("Propiedades Personalizadas")]
        public string PrecioMaximo
        {
            get
            {
                return textBoxBordesRedondeadosMaximo.Textos;
            }

            set
            {
                textBoxBordesRedondeadosMaximo.Textos = value;

            }
        }
        #endregion


        #region Método desclickeado
        public void DesclickearOtrosChecksBox(CheckBox selectedCheckBox)
        {
            // Lista de todos los checkbox
            var checkBoxes = new[]
            {
            checkBoxPirelli,
            checkBoxMichelin,
            checkBoxBridgestone,
            checkBoxDisponible,
            checkBoxNoDisponible,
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

        #region MouseClick de los checkbox      
        private void checkBoxPirelli_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxPirelli.Checked)
            {
                checkBoxPirelli.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxPirelli);
            }
            else
            {
                checkBoxPirelli.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }

        private void checkBoxMichelin_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxMichelin.Checked)
            {
                checkBoxMichelin.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxMichelin);
            }
            else
            {
                checkBoxMichelin.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }

        private void checkBoxBridgestone_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxBridgestone.Checked)
            {
                checkBoxBridgestone.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxBridgestone);
            }
            else
            {
                checkBoxBridgestone.Image = Properties.Resources.iconoFiltroCheck20;
            }
        }

        private void checkBoxDisponible_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxDisponible.Checked)
            {
                checkBoxDisponible.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxDisponible);
            }
            else
            {
                checkBoxDisponible.Image = Properties.Resources.iconoFiltroCheck20;
            }

        }

        private void checkBoxNoDisponible_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxNoDisponible.Checked)
            {
                checkBoxNoDisponible.Image = Properties.Resources.iconFiltroChecked20;

                DesclickearOtrosChecksBox(checkBoxNoDisponible);
            }
            else
            {
                checkBoxNoDisponible.Image = Properties.Resources.iconoFiltroCheck20;
            }

        }
        #endregion


        #region Enter y Leave Events
        private void textBoxBordesRedondeadosMinimo_Enter(object sender, EventArgs e)
        {
            if (textBoxBordesRedondeadosMinimo.Textos == "Mín.")
                textBoxBordesRedondeadosMinimo.Textos = "";
            textBoxBordesRedondeadosMinimo.ForeColor = Color.FromArgb(70, 80, 100);
        }
        private void textBoxBordesRedondeadosMinimo_Leave(object sender, EventArgs e)
        {
            if (textBoxBordesRedondeadosMinimo.Textos == "")

                textBoxBordesRedondeadosMinimo.Textos = "Mín.";
            textBoxBordesRedondeadosMinimo.ForeColor = Color.DimGray;

        }


        private void textBoxBordesRedondeadosMaximo_Enter(object sender, EventArgs e)
        {
            if (textBoxBordesRedondeadosMaximo.Textos == "Máx.")
            {
                textBoxBordesRedondeadosMaximo.Textos = "";
                textBoxBordesRedondeadosMaximo.ForeColor = Color.FromArgb(70, 80, 100);

            }
        }



        private void textBoxBordesRedondeadosMaximo_Leave(object sender, EventArgs e)
        {
            if (textBoxBordesRedondeadosMaximo.Textos == "")

                textBoxBordesRedondeadosMaximo.Textos = "Máx.";
            textBoxBordesRedondeadosMaximo.ForeColor = Color.DimGray;
        }

        private void textBoxBordesRedondeadosMinimo__TextChanged(object sender, EventArgs e)
        {
        }

        private void textBoxBordesRedondeadosMaximo__TextChanged(object sender, EventArgs e)
        {
        }
    }
    #endregion
}